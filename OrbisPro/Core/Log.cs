using System.Globalization;
using System.IO;

namespace OrbisPro.Core;

/// <summary>Writes one text file per day to System\Logs and keeps the newest ten.</summary>
internal static class Log
{
    private const int FilesToKeep = 10;
    private static readonly Lock Gate = new();
    private static bool _cleaned;

    public static string CurrentFile =>
        Path.Combine(AppPaths.Logs, $"OrbisPro-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.log");

    public static void Info(string message) => Write("INFO ", message);

    public static void Warn(string message, Exception? exception = null) =>
        Write("WARN ", exception is null ? message : $"{message}: {exception.GetType().Name}: {exception.GetBaseException().Message}");

    public static void Error(string message, Exception? exception = null) =>
        Write("ERROR", exception is null ? message : $"{message}{Environment.NewLine}{exception}");

    private static void Write(string level, string message)
    {
        try
        {
            lock (Gate)
            {
                Directory.CreateDirectory(AppPaths.Logs);
                if (!_cleaned)
                {
                    _cleaned = true;
                    RemoveOldFiles();
                }

                File.AppendAllText(CurrentFile,
                    $"{DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture)} {level} {message}{Environment.NewLine}");
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Logging must never stop the application.
        }
    }

    private static void RemoveOldFiles()
    {
        foreach (var file in Directory.GetFiles(AppPaths.Logs, "OrbisPro-*.log").OrderDescending().Skip(FilesToKeep))
            File.Delete(file);
    }
}
