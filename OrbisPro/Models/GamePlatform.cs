namespace OrbisPro.Models;

/// <summary>Platform names as they are stored in GamesList.json.</summary>
internal static class GamePlatform
{
    public const string Pc = "PC";
    public const string Ps1 = "PS1";
    public const string Ps2 = "PS2";
    public const string Ps3 = "PS3";
    public const string Ps4 = "PS4";
    public const string Ps5 = "PS5";
    public const string Psp = "PSP";
    public const string PsVita = "PSVita";
    public const string GameCube = "GC";
    public const string Wii = "Wii";
    public const string Nes = "NES";
    public const string Snes = "SNES";
    public const string GameBoy = "GB";
    public const string GameBoyAdvance = "GBA";
    public const string VirtualBoy = "VB";
    public const string MasterSystem = "SMS";
    public const string GameGear = "GG";
    public const string MegaDrive = "MD";
    public const string Sega32X = "32X";
    public const string MegaCd = "MCD";
    public const string Saturn = "Saturn";
    public const string Dreamcast = "Dreamcast";
    public const string PcEngine = "PCE";
    public const string NeoGeoPocket = "NGP";
    public const string Lynx = "Lynx";
    public const string WonderSwan = "WS";
    public const string Xbox = "Xbox";
    public const string Xbox360 = "Xbox360";

    /// <summary>Full name for the information page.</summary>
    public static string FullName(string platform) => platform switch
    {
        Pc => "PC (Windows)",
        Ps1 => "PlayStation",
        Ps2 => "PlayStation 2",
        Ps3 => "PlayStation 3",
        Ps4 => "PlayStation 4",
        Ps5 => "PlayStation 5",
        Psp => "PlayStation Portable",
        PsVita => "PlayStation Vita",
        GameCube => "Nintendo GameCube",
        Wii => "Nintendo Wii",
        Nes => "Nintendo Entertainment System",
        Snes => "Super Nintendo",
        GameBoy => "Game Boy / Game Boy Color",
        GameBoyAdvance => "Game Boy Advance",
        VirtualBoy => "Virtual Boy",
        MasterSystem => "SEGA Master System",
        GameGear => "SEGA Game Gear",
        MegaDrive => "SEGA Mega Drive / Genesis",
        Sega32X => "SEGA 32X",
        MegaCd => "SEGA Mega CD / Sega CD",
        Saturn => "SEGA Saturn",
        Dreamcast => "SEGA Dreamcast",
        PcEngine => "PC Engine / TurboGrafx-16",
        NeoGeoPocket => "Neo Geo Pocket",
        Lynx => "Atari Lynx",
        WonderSwan => "WonderSwan",
        Xbox360 => "Xbox 360",
        _ => platform
    };

    /// <summary>Built-in picture for games without a cover.</summary>
    public static string Icon(string platform) => platform switch
    {
        Ps1 => "Media-PS1-icon.png",
        Ps2 or Psp => "PCSX2.png",
        Ps3 => "rpcs3.png",
        Ps4 => "Shadps4.png",
        Ps5 => "PS5Connect.png",
        Pc => "DiscApp.png",
        GameCube or Wii or Xbox or Xbox360 => "Media-DVD-icon.png",
        _ => "Media-CD-icon.png"
    };
}
