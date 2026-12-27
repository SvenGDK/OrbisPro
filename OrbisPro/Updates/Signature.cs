using System.Runtime.InteropServices;

namespace OrbisPro.Updates;

/// <summary>Checks the digital signature of a program.</summary>
internal static unsafe partial class Signature
{
    private const uint NoInterface = 2, NoRevocationCheck = 0, ChooseFile = 1;
    private static readonly Guid VerifyProgram = new("00AAC56B-CD44-11D0-8CC2-00C04FC295EE");

    /// <summary>True when the file is complete and signed by a company that Windows trusts.</summary>
    public static bool IsValid(string file)
    {
        fixed (char* path = file)
        {
            var information = new FileInformation { Size = (uint)sizeof(FileInformation), Path = path };
            var data = new TrustData
            {
                Size = (uint)sizeof(TrustData), Interface = NoInterface, Revocation = NoRevocationCheck, Choice = ChooseFile, File = &information
            };
            var action = VerifyProgram;
            return WinVerifyTrust(-1, &action, &data) == 0;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct FileInformation
    {
        public uint Size;
        public char* Path;
        public nint Handle;
        public Guid* Subject;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct TrustData
    {
        public uint Size;
        public nint PolicyData;
        public nint ClientData;
        public uint Interface;
        public uint Revocation;
        public uint Choice;
        public FileInformation* File;
        public uint StateAction;
        public nint StateData;
        public char* Address;
        public uint Flags;
        public uint Context;
        public nint Settings;
    }

    [LibraryImport("wintrust.dll")]
    private static partial int WinVerifyTrust(nint window, Guid* action, TrustData* data);
}
