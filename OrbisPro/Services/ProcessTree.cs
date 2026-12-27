using System.IO;
using System.Runtime.InteropServices;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>Finds and controls the processes that belong to a started game.</summary>
internal static class ProcessTree
{
    private const uint SnapshotProcesses = 2;

    internal readonly record struct ProcessInfo(uint Id, uint ParentId, string Name);

    public static List<ProcessInfo> Snapshot()
    {
        var result = new List<ProcessInfo>();
        var snapshot = Native.CreateToolhelp32Snapshot(SnapshotProcesses, 0);
        if (snapshot is 0 or -1)
            return result;

        try
        {
            var entry = new Native.ProcessEntry { Size = (uint)Marshal.SizeOf<Native.ProcessEntry>() };
            if (!Native.Process32First(snapshot, ref entry))
                return result;

            do
            {
                unsafe
                {
                    result.Add(new ProcessInfo(entry.ProcessId, entry.ParentProcessId, new string(entry.ExeFile)));
                }
            }
            while (Native.Process32Next(snapshot, ref entry));
        }
        finally
        {
            Native.CloseHandle(snapshot);
        }

        return result;
    }

    /// <summary>Adds all running children of the given processes to the set.</summary>
    public static void AddChildren(HashSet<uint> processes, IReadOnlyList<ProcessInfo> snapshot)
    {
        bool added;
        do
        {
            added = false;
            foreach (var process in snapshot)
            {
                if (process.ParentId != 0 && processes.Contains(process.ParentId) && processes.Add(process.Id))
                    added = true;
            }
        }
        while (added);
    }

    /// <summary>Full path of a running program, or null when Windows denies access.</summary>
    public static string? PathOf(uint processId)
    {
        var handle = Native.OpenProcess(Native.ProcessQueryLimitedInformation, false, processId);
        if (handle == 0)
            return null;

        try
        {
            var buffer = new char[1024];
            var size = (uint)buffer.Length;
            return Native.QueryFullProcessImageName(handle, 0, buffer, ref size) ? new string(buffer, 0, (int)size) : null;
        }
        finally
        {
            Native.CloseHandle(handle);
        }
    }

    /// <summary>Running programs whose file lies in the given folder.</summary>
    public static IEnumerable<uint> RunningIn(string folder, IEnumerable<ProcessInfo> snapshot)
    {
        var prefix = Path.TrimEndingDirectorySeparator(folder) + Path.DirectorySeparatorChar;
        return snapshot
            .Where(process => process.Id > 4 && process.Id != Environment.ProcessId)
            .Where(process => PathOf(process.Id)?.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) == true)
            .Select(process => process.Id);
    }

    public static void Suspend(IEnumerable<uint> processes) => Control(processes, Native.NtSuspendProcess, "suspend");

    public static void Resume(IEnumerable<uint> processes) => Control(processes, Native.NtResumeProcess, "resume");

    private static void Control(IEnumerable<uint> processes, Func<nint, int> action, string name)
    {
        foreach (var id in processes)
        {
            var handle = Native.OpenProcess(Native.ProcessSuspendResume, false, id);
            if (handle == 0)
            {
                Log.Warn($"Could not {name} process {id}: access denied");
                continue;
            }

            try
            {
                var status = action(handle);
                if (status != 0)
                    Log.Warn($"Could not {name} process {id}: status 0x{status:X8}");
            }
            finally
            {
                Native.CloseHandle(handle);
            }
        }
    }
}
