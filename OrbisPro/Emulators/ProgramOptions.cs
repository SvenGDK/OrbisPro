using System.Collections.Concurrent;
using System.IO;
using System.Text;

namespace OrbisPro.Emulators;

/// <summary>
/// Options that a console program knows. New versions of emulators add and rename them, and a program that receives an
/// unknown option does not start the game. The program file contains the names of all options.
/// </summary>
internal static class ProgramOptions
{
    private static readonly ConcurrentDictionary<string, (DateTime Date, HashSet<string> Names)> Known = new(StringComparer.OrdinalIgnoreCase);

    /// <param name="option">For example "--fullscreen".</param>
    public static bool Contains(string program, string option)
    {
        var date = File.GetLastWriteTimeUtc(program);
        if (!Known.TryGetValue(program, out var known) || known.Date != date)
            Known[program] = known = (date, Read(program));
        return known.Names.Contains(option);
    }

    private static HashSet<string> Read(string program)
    {
        const int longest = 48;
        var names = new HashSet<string>(StringComparer.Ordinal);
        ReadOnlySpan<byte> content = File.ReadAllBytes(program);
        for (var start = content.IndexOf("--"u8); start >= 0; start = content.IndexOf("--"u8))
        {
            var end = start + 2;
            while (end < content.Length && end - start < longest && (char.IsAsciiLetterLower((char)content[end]) || char.IsAsciiDigit((char)content[end]) || content[end] == '-'))
                end++;
            if (end > start + 2)
                names.Add(Encoding.ASCII.GetString(content[start..end]));
            content = content[end..];
        }

        return names;
    }
}
