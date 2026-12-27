using System.IO;
using System.IO.Enumeration;

namespace OrbisPro.Core;

/// <summary>Reads folders without following links, because those lead out of the folder or in circles.</summary>
internal static class FolderWalk
{
    /// <summary>
    /// Files and folders of OneDrive and similar services have the same attribute as links, but they lead nowhere else.
    /// </summary>
    public static bool IsLink(FileSystemInfo entry)
    {
        if ((entry.Attributes & FileAttributes.ReparsePoint) == 0)
            return false;

        try
        {
            return entry.LinkTarget is not null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return true;
        }
    }

    /// <summary>All files in a folder and its subfolders. Folders without access are skipped.</summary>
    /// <param name="pattern">File name with wildcards, for example "*.exe".</param>
    public static IEnumerable<FileInfo> Files(string folder, string pattern = "*", int maximumDepth = int.MaxValue)
    {
        var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, MaxRecursionDepth = maximumDepth, AttributesToSkip = 0 };
        return new FileSystemEnumerable<FileInfo>(folder, (ref FileSystemEntry entry) => (FileInfo)entry.ToFileSystemInfo(), options)
        {
            ShouldIncludePredicate = (ref FileSystemEntry entry) => !entry.IsDirectory && FileSystemName.MatchesSimpleExpression(pattern, entry.FileName),
            ShouldRecursePredicate = (ref FileSystemEntry entry) => (entry.Attributes & FileAttributes.ReparsePoint) == 0 || !IsLink(entry.ToFileSystemInfo())
        };
    }

    /// <summary>Paths of the files and folders directly inside of a folder.</summary>
    /// <param name="skip">Entries with one of these attributes are left out.</param>
    public static (string[] Files, string[] Folders) Entries(string folder, FileAttributes skip = 0)
    {
        var options = new EnumerationOptions { IgnoreInaccessible = true, AttributesToSkip = skip };
        var entries = new DirectoryInfo(folder).EnumerateFileSystemInfos("*", options).Where(entry => !IsLink(entry)).ToLookup(entry => entry is DirectoryInfo, entry => entry.FullName);
        return ([.. entries[false]], [.. entries[true]]);
    }
}
