using System.IO;
using System.Text;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>
/// Finds cover icons and backgrounds in Assets\GameIcons and Assets\GameBackgrounds.
/// Besides the built-in names, a file named after the executable or the game title is found as well, so users can add
/// their own pictures: "MyGame_icon.jpg" for MyGame.exe or "MyGame_BG.jpg" as its background.
/// </summary>
internal static class GameAssets
{
    private static readonly string[] Extensions = [".jpg", ".png", ".jpeg"];

    /// <summary>Asset names of known executables.</summary>
    private static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["AC4BFMP.exe"] = "ACBlackFlag",
        ["AC4BFSP.exe"] = "ACBlackFlag",
        ["ACC.exe"] = "ACRogue",
        ["ACMirage.exe"] = "ACMirage",
        ["ACOdyssey.exe"] = "ACOdyssey",
        ["ACOrigins.exe"] = "ACOrigins",
        ["ACS.exe"] = "ACSyndicate",
        ["ACU.exe"] = "ACUnity",
        ["ACValhalla.exe"] = "ACValhalla",
        ["Audiosurf.exe"] = "Audiosurf",
        ["Avowed.exe"] = "Avowed",
        ["Battle.net Launcher.exe"] = "BattleNet",
        ["Battle.net.exe"] = "BattleNet",
        ["bg3.exe"] = "BG3",
        ["bg3_dx11.exe"] = "BG3",
        ["BlackOpsColdWar.exe"] = "COD-BOCW",
        ["Blasphemous 2.exe"] = "Blasphemous2",
        ["cod22-cod.exe"] = "COD-MW2N",
        ["Croc64.exe"] = "Croc",
        ["Cyberpunk2077.exe"] = "Cyberpunk",
        ["D2R.exe"] = "Diablo2R",
        ["DarkSoulsIII.exe"] = "DarkSouls3",
        ["DarkSoulsRemastered.exe"] = "DarkSoulsRemastered",
        ["DevilMayCry5.exe"] = "DMC5",
        ["Diablo IV.exe"] = "DiabloIV",
        ["DMC-DevilMayCry.exe"] = "DMC",
        ["DragonAgeInquisition.exe"] = "DragonAgeInquisition",
        ["EADesktop.exe"] = "EALauncher",
        ["EALauncher.exe"] = "EALauncher",
        ["eldenring.exe"] = "EldenRing",
        ["EpicGamesLauncher.exe"] = "EpicGamesLauncher",
        ["FarCry4.exe"] = "FarCry4",
        ["FarCry5.exe"] = "FarCry5",
        ["ffxvi.exe"] = "FFXVI",
        ["FINAL FANTASY II.exe"] = "FFPixelRemaster",
        ["FINAL FANTASY III.exe"] = "FFPixelRemaster",
        ["FINAL FANTASY IV.exe"] = "FFPixelRemaster",
        ["FINAL FANTASY V.exe"] = "FFPixelRemaster",
        ["FINAL FANTASY VI.exe"] = "FFPixelRemaster",
        ["FINAL FANTASY.exe"] = "FFPixelRemaster",
        ["FortniteClient-Win64-Shipping.exe"] = "Fortnite",
        ["FortniteLauncher.exe"] = "Fortnite",
        ["ForzaHorizon5.exe"] = "ForzaHorizon5",
        ["GalaxyClient.exe"] = "GOGGalaxy",
        ["GameApp_PcDx11_x64Final.exe"] = "TeamSonicRacing",
        ["GhostOfTsushima.exe"] = "GhostOfTsushima",
        ["GoW.exe"] = "GoW",
        ["gta-vc.exe"] = "GTAVCDef",
        ["GTA3.exe"] = "GTA3Def",
        ["GTA5.exe"] = "GTA5",
        ["gta_sa.exe"] = "GTASADef",
        ["GTAIV.exe"] = "GTA4",
        ["GTAV.exe"] = "GTA5",
        ["GTAVLauncher.exe"] = "GTA5",
        ["Hearthstone.exe"] = "Hearthstone",
        ["HITMAN.exe"] = "Hitman",
        ["HITMAN2.exe"] = "Hitman2",
        ["HITMAN3.exe"] = "Hitman3",
        ["HitmanBloodMoney.exe"] = "HitmanBloodMoney",
        ["HMA.exe"] = "HitmanAbsolution",
        ["HorizonForbiddenWest.exe"] = "HorizonFW",
        ["HotlineGL.exe"] = "HotlineMiami",
        ["HotlineMiami.exe"] = "HotlineMiami",
        ["LANLauncher.exe"] = "LANoire",
        ["LANoire.exe"] = "LANoire",
        ["LibertyCity.exe"] = "GTA3Def",
        ["LOP-Win64-Shipping.exe"] = "LiesOfP",
        ["LOP.exe"] = "LiesOfP",
        ["LOTF2-Win64-Shipping.exe"] = "LOTF",
        ["LOTF2.exe"] = "LOTF",
        ["MaxPayne3.exe"] = "MaxPayne3",
        ["METAL GEAR SOLID.exe"] = "MGS1",
        ["METAL GEAR SOLID2.exe"] = "MGS2",
        ["METAL GEAR SOLID3.exe"] = "MGS3",
        ["mgsvmgo.exe"] = "MGSV",
        ["mgsvtpp.exe"] = "MGSV",
        ["MilesMorales.exe"] = "SpiderManMM",
        ["NFS11.exe"] = "NFSHotPursuit",
        ["Palworld.exe"] = "Palworld",
        ["PlanetSide2_x64.exe"] = "Planetside2",
        ["r5apex.exe"] = "ApexLegends",
        ["re4.exe"] = "RE4N",
        ["re8.exe"] = "REVillage",
        ["REDlauncher.exe"] = "REDlauncher",
        ["Resident Evil Village.exe"] = "REVillage",
        ["RiftApart.exe"] = "RatchetClankRA",
        ["Ronin.exe"] = "RoR",
        ["ROTTR.exe"] = "ROTombRaider",
        ["SanAndreas.exe"] = "GTASADef",
        ["sekiro.exe"] = "Sekiro",
        ["ShooterGame.exe"] = "ARKSurvivalEvolved",
        ["SHProto.exe"] = "SH2R",
        ["SkyrimSE.exe"] = "Skyrim",
        ["SkyrimSELauncher.exe"] = "Skyrim",
        ["SonicFrontiers.exe"] = "SonicFrontiers",
        ["SonicMania.exe"] = "SonicMania",
        ["SonicOrigins.exe"] = "SonicOrigins",
        ["SonicSuperstars.exe"] = "SonicSuperstars",
        ["SOTTR.exe"] = "SOTombRaider",
        ["sp22-cod.exe"] = "COD-MW2N",
        ["SquirrelGun.exe"] = "Swag",
        ["steam.exe"] = "Steam",
        ["TEKKEN 8.exe"] = "Tekken8",
        ["Terraria.exe"] = "Terraria",
        ["THPS12.exe"] = "TH1+2",
        ["tll-l.exe"] = "UnchartedLoTC",
        ["tll.exe"] = "UnchartedLoTC",
        ["tlou-i-l.exe"] = "TLOUP1",
        ["tlou-i.exe"] = "TLOUP1",
        ["tlou-ii-l.exe"] = "TLOU2",
        ["tlou-ii.exe"] = "TLOU2",
        ["Tomb Raider.exe"] = "TombRaider",
        ["tomb123.exe"] = "TR1-3",
        ["Tropico6.exe"] = "Tropico6",
        ["TslGame.exe"] = "PUBG",
        ["u4-l.exe"] = "UnchartedLoTC",
        ["u4.exe"] = "UnchartedLoTC",
        ["UbisoftConnect.exe"] = "UbisoftConnect",
        ["UnleashedRecomp.exe"] = "SonicUnleashed",
        ["Vanguard.exe"] = "COD-Vanguard",
        ["ViceCity.exe"] = "GTAVCDef",
        ["Warframe.exe"] = "Warframe",
        ["Warframe.x64.exe"] = "Warframe",
        ["witcher3.exe"] = "TW3",
        ["WRC10.exe"] = "WRC10",
        ["WRC9.exe"] = "WRC9",
        ["WRCG.exe"] = "WRCGen",
    };

    /// <summary>Some asset files carry a misspelled name since their first release.</summary>
    private static readonly Dictionary<string, string[]> AlternativeNames = new()
    {
        ["DarkSoulsRemastered"] = ["DarkSoulsRemasted"],
        ["GhostOfTsushima"] = ["GhostOfThushima"],
        ["Hearthstone"] = ["Heartstone"]
    };

    public static string? FindIcon(string executablePath, string title) =>
        Find(executablePath, title, "_icon", AppPaths.GameIcons, AppPaths.GameBackgrounds);

    public static string? FindBackground(string executablePath, string title) =>
        Find(executablePath, title, "_BG", AppPaths.GameBackgrounds);

    /// <summary>True for programs that have their own pictures in the Assets folder.</summary>
    public static bool IsKnownProgram(string fileName) => Aliases.ContainsKey(fileName);

    /// <summary>True for game stores and launchers. They keep running while a game is played, so they are never suspended.</summary>
    public static bool IsLauncher(string executablePath) =>
        Path.GetFileName(executablePath).ToLowerInvariant() is
            "steam.exe" or "epicgameslauncher.exe" or "battle.net.exe" or "battle.net launcher.exe" or "galaxyclient.exe"
            or "ubisoftconnect.exe" or "upc.exe" or "eadesktop.exe" or "ealauncher.exe" or "redlauncher.exe";

    /// <summary>
    /// True for the helper programs of game stores as well. Suspending them makes the store hang, and closing them
    /// stops its downloads.
    /// </summary>
    public static bool BelongsToStore(string executablePath) =>
        IsLauncher(executablePath)
        || StoreHelpers.Contains(Path.GetFileName(executablePath), StringComparer.OrdinalIgnoreCase)
        || StoreFolders.Any(folder => executablePath.Contains(folder, StringComparison.OrdinalIgnoreCase));

    private static readonly string[] StoreHelpers =
    [
        "steamwebhelper.exe", "steamservice.exe", "steamerrorreporter.exe", "steamerrorreporter64.exe", "gameoverlayui.exe", "gameoverlayui64.exe",
        "EpicWebHelper.exe", "EpicOnlineServices.exe", "EpicOnlineServicesUserHelper.exe",
        "GalaxyClient Helper.exe", "GalaxyCommunication.exe", "GalaxyClientService.exe",
        "UplayWebCore.exe", "UbisoftExtension.exe", "UbisoftGameLauncher.exe", "UbisoftGameLauncher64.exe",
        "EABackgroundService.exe", "EACefSubProcess.exe", "EALocalHostSvc.exe", "EALaunchHelper.exe", "SocialClubHelper.exe", "RockstarService.exe"
    ];

    private static readonly string[] StoreFolders = [@"\Battle.net\Agent\", @"\Rockstar Games\Launcher\"];

    private static string? Find(string executablePath, string title, string suffix, params string[] folders)
    {
        foreach (var name in CandidateNames(executablePath, title))
        {
            foreach (var folder in folders)
            {
                foreach (var extension in Extensions)
                {
                    var file = Path.Combine(folder, name + suffix + extension);
                    if (File.Exists(file))
                        return file;
                }

                // Two launcher pictures have no suffix. Only the first folder holds such files.
                if (suffix == "_icon" && folder == folders[0])
                {
                    var file = Extensions.Select(extension => Path.Combine(folder, name + extension)).FirstOrDefault(File.Exists);
                    if (file is not null)
                        return file;
                }
            }
        }

        return null;
    }

    private static IEnumerable<string> CandidateNames(string executablePath, string title)
    {
        var fileName = Path.GetFileName(executablePath);
        if (Aliases.TryGetValue(fileName, out var alias))
        {
            yield return alias;
            if (AlternativeNames.TryGetValue(alias, out var others))
            {
                foreach (var other in others)
                    yield return other;
            }
        }

        var baseName = Path.GetFileNameWithoutExtension(fileName);
        if (baseName.Length > 0)
            yield return baseName;

        var compact = Compact(title);
        if (compact.Length > 2)
            yield return compact;
    }

    /// <summary>"Hollow Knight: Silksong" becomes "HollowKnightSilksong".</summary>
    private static string Compact(string title)
    {
        var result = new StringBuilder(title.Length);
        foreach (var character in title)
        {
            if (char.IsLetterOrDigit(character))
                result.Append(character);
        }

        return result.ToString();
    }
}
