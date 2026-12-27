using System.IO;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>A single file that contains the whole folder of a game. Its files can be read without unpacking it.</summary>
internal abstract class GameContainer : IDisposable
{
    private static readonly string[] Extensions = [".zar", ".exfat"];

    /// <summary>Checks only the name.</summary>
    public static bool IsContainer(string path) => Extensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);

    /// <summary>Returns null when the file is damaged or has another format.</summary>
    public static GameContainer? Open(string path)
    {
        try
        {
            return Path.GetExtension(path).ToLowerInvariant() switch
            {
                ".zar" => new ZArchive(path),
                ".exfat" => new ExFatImage(path),
                _ => null
            };
        }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            Log.Warn($"{path} could not be opened", e);
            return null;
        }
    }

    /// <param name="name">Path below the folder of the game, for example "sce_sys/param.json". Upper and lower case are equal.</param>
    public abstract bool Contains(string name);

    /// <summary>Content of a file, or null when it does not exist, is damaged or is larger than expected.</summary>
    public byte[]? Read(string name, int largestSize)
    {
        try
        {
            return ReadFile(name, largestSize);
        }
        catch (Exception e) when (e is IOException or InvalidDataException)
        {
            Log.Warn($"{name} could not be read", e);
            return null;
        }
    }

    public abstract void Dispose();

    protected abstract byte[]? ReadFile(string name, int largestSize);
}
