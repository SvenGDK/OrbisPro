using System.Collections.Concurrent;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>Loads pictures. Every returned picture is frozen, so it can be created on any thread.</summary>
internal static class Images
{
    private static readonly ConcurrentDictionary<string, ImageSource?> BuiltIn = new();

    /// <summary>Picture from the Icons folder inside the application, for example "Wifi/WiFiHigh.png".</summary>
    public static ImageSource? Icon(string relativePath) => BuiltIn.GetOrAdd(relativePath, static path =>
    {
        try
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri($"pack://application:,,,/OrbisPro;component/Icons/{path}", UriKind.Absolute);
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch (Exception e) when (e is IOException or NotSupportedException or UriFormatException)
        {
            Log.Warn($"Built-in icon {path} is missing", e);
            return null;
        }
    });

    /// <summary>Icon for a file extension, for example "mp4". Unknown extensions show a blank page.</summary>
    public static ImageSource? ForExtension(string extension)
    {
        var name = extension.TrimStart('.').ToLowerInvariant();
        return (KnownExtensions.Value.Contains(name) ? Icon($"FileIcons/{name}.png") : null) ?? Icon("FileIcons/blank.png");
    }

    /// <summary>
    /// Loads a picture file without keeping it open. Returns null when it cannot be decoded.
    /// A width of 0 keeps the original size.
    /// </summary>
    public static BitmapSource? FromFile(string path, int decodeWidth = 0)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            return FromStream(stream, decodeWidth);
        }
        catch (Exception e) when (IsImageError(e))
        {
            Log.Warn($"Picture {path} could not be loaded", e);
            return null;
        }
    }

    public static BitmapSource? FromBytes(byte[] data, int decodeWidth = 0)
    {
        try
        {
            using var stream = new MemoryStream(data);
            return FromStream(stream, decodeWidth);
        }
        catch (Exception e) when (IsImageError(e))
        {
            Log.Warn("Embedded picture could not be loaded", e);
            return null;
        }
    }

    /// <summary>Icon of an executable, folder or file in up to 256 pixels, exactly as Windows Explorer shows it.</summary>
    public static BitmapSource? FromShell(string path) => ShellThread.Run(() => FromShell(path, iconOnly: true));

    /// <summary>Preview of a picture or video from the cache of Windows Explorer.</summary>
    public static BitmapSource? Thumbnail(string path) => ShellThread.Run(() => FromShell(path, iconOnly: false));

    /// <summary>
    /// Clockwise angle by which a photo must be turned. Cameras store it in the file instead of turning the picture.
    /// </summary>
    public static double ReadRotation(string path)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var frame = BitmapFrame.Create(stream, BitmapCreateOptions.DelayCreation | BitmapCreateOptions.IgnoreColorProfile, BitmapCacheOption.None);
            return (frame.Metadata as BitmapMetadata)?.GetQuery("System.Photo.Orientation") switch
            {
                (ushort)3 => 180,
                (ushort)6 => 90,
                (ushort)8 => 270,
                _ => 0
            };
        }
        catch (Exception e) when (IsImageError(e))
        {
            return 0;
        }
    }

    private static BitmapSource? FromShell(string path, bool iconOnly)
    {
        const int size = 256;
        const int biggerSizeOk = 0x1;
        const int iconOnlyFlag = 0x4;

        // Windows is still reading the file.
        const int pending = unchecked((int)0x8000000A);
        const int maximumAttempts = 10;

        if (!File.Exists(path) && !Directory.Exists(path))
            return null;

        nint bitmap = 0;
        try
        {
            var factory = (Native.IShellItemImageFactory)Native.SHCreateItemFromParsingName(path, null, typeof(Native.IShellItemImageFactory).GUID);
            var result = pending;
            for (var attempt = 0; attempt < maximumAttempts && result == pending; attempt++)
            {
                if (attempt > 0)
                    Thread.Sleep(40);
                result = factory.GetImage(new Native.ImageSize(size, size), biggerSizeOk | (iconOnly ? iconOnlyFlag : 0), out bitmap);
            }

            if (result != 0 || bitmap == 0)
            {
                Log.Warn($"Windows has no icon for {path} (0x{result:X8})");
                return null;
            }

            var image = Imaging.CreateBitmapSourceFromHBitmap(bitmap, 0, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            image.Freeze();
            return image;
        }
        catch (Exception e) when (e is COMException or IOException or ArgumentException or InvalidCastException or UnauthorizedAccessException)
        {
            Log.Warn($"Icon of {path} could not be loaded", e);
            return null;
        }
        finally
        {
            if (bitmap != 0)
                Native.DeleteObject(bitmap);
        }
    }

    private static BitmapImage FromStream(Stream stream, int decodeWidth)
    {
        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
        image.StreamSource = stream;
        if (decodeWidth > 0)
            image.DecodePixelWidth = decodeWidth;
        image.EndInit();
        image.Freeze();
        return image;
    }

    private static bool IsImageError(Exception e) =>
        e is IOException or UnauthorizedAccessException or NotSupportedException or FileFormatException
            or COMException or ArgumentException or OverflowException or InvalidOperationException;

    private static readonly Lazy<HashSet<string>> KnownExtensions = new(() =>
    {
        // The names of all packed resources, for example "icons/fileicons/mp4.png".
        const string prefix = "icons/fileicons/";
        var result = new HashSet<string>();
        using var stream = typeof(Images).Assembly.GetManifestResourceStream("OrbisPro.g.resources");
        if (stream is null)
            return result;

        using var reader = new System.Resources.ResourceReader(stream);
        foreach (System.Collections.DictionaryEntry entry in reader)
        {
            if (entry.Key is string name && name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                result.Add(Path.GetFileNameWithoutExtension(Uri.UnescapeDataString(name)));
        }

        return result;
    });
}
