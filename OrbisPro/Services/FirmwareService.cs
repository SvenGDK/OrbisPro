using System.IO;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace OrbisPro.Services;

/// <param name="Size">Size in bytes, or 0 when the list does not contain it.</param>
internal sealed record FirmwareInfo(string Version, string Address, long Size);

/// <summary>Reads the official lists of system software from the PlayStation servers.</summary>
internal static partial class FirmwareService
{
    private const string Ps3List = "http://fus01.ps3.update.playstation.net/update/ps3/list/us/ps3-updatelist.txt";
    private const string VitaList = "http://fus01.psp2.update.playstation.net/update/psp2/list/us/psp2-updatelist.xml";

    /// <exception cref="InvalidDataException">The list has an unknown format.</exception>
    public static async Task<FirmwareInfo> FindPs3Async() => ReadPs3List(await Http.Client.GetStringAsync(Ps3List));

    /// <summary>System software and the font package, which Vita3K needs in addition.</summary>
    /// <exception cref="InvalidDataException">The list has an unknown format.</exception>
    public static async Task<(FirmwareInfo System, FirmwareInfo Fonts)> FindVitaAsync() => ReadVitaList(await Http.Client.GetStringAsync(VitaList));

    internal static FirmwareInfo ReadPs3List(string text)
    {
        var match = Ps3Entry().Match(text);
        if (!match.Success)
            throw new InvalidDataException("The list of PS3 system software has an unknown format.");

        // The list writes 4.93 as 4.9300.
        var version = match.Groups["version"].Value;
        return new FirmwareInfo(version.Length > 4 ? version[..4] : version, match.Groups["address"].Value, 0);
    }

    internal static (FirmwareInfo System, FirmwareInfo Fonts) ReadVitaList(string text)
    {
        try
        {
            var root = XDocument.Parse(text).Root!;
            var version = root.Descendants("version").First().Attribute("label")!.Value;
            var system = root.Descendants("update_data").SelectMany(data => data.Elements("image")).First();
            var fonts = root.Descendants("recovery").First(entry => entry.Attribute("spkg_type")?.Value == "systemdata").Elements("image").First();
            return (Read(version, system), Read(version, fonts));
        }
        catch (Exception e) when (e is XmlException or InvalidOperationException or NullReferenceException or FormatException)
        {
            throw new InvalidDataException("The list of PS Vita system software has an unknown format.", e);
        }

        static FirmwareInfo Read(string version, XElement image) =>
            new(version, image.Value.Trim(), long.Parse(image.Attribute("size")!.Value, System.Globalization.CultureInfo.InvariantCulture));
    }

    [GeneratedRegex(@"SystemSoftwareVersion=(?<version>[\d.]+);CDN=(?<address>https?://[^;\s]+PS3UPDAT\.PUP)", RegexOptions.IgnoreCase)]
    private static partial Regex Ps3Entry();
}
