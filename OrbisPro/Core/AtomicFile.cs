using System.IO;
using System.Text;

namespace OrbisPro.Core;

/// <summary>Replaces a file in one step, so a crash or power loss never leaves a half-written file.</summary>
internal static class AtomicFile
{
    public static void WriteAllText(string path, string content, Encoding? encoding = null)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporary = path + ".tmp";
        using (var stream = File.Create(temporary))
        {
            encoding ??= new UTF8Encoding(false);
            stream.Write(encoding.GetPreamble());
            stream.Write(encoding.GetBytes(content));

            // Without this, Windows may rename the file before its content has reached the drive.
            stream.Flush(flushToDisk: true);
        }

        File.Move(temporary, path, overwrite: true);
    }
}
