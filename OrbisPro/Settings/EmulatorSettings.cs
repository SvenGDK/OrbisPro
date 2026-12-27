using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using OrbisPro.Config;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.EmulatorSetup;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Settings;

/// <summary>Creates the settings pages of all emulators from their definitions.</summary>
internal static class EmulatorSettings
{
    private static ShellWindow Shell => ShellWindow.Current;

    /// <summary>List of all emulators.</summary>
    public static IReadOnlyList<SettingItem> Overview() =>
    [
        ActionSetting.ForPage(Loc.T("Settings.SetupEmulators"), () => new EmulatorsPage(), Loc.T("Settings.SetupEmulatorsText")),
        ActionSetting.ForPage(Loc.T("Settings.PreferredEmulators"), () => new SettingsPage(() => Loc.T("Settings.PreferredEmulators"), PreferredEmulators), Loc.T("Settings.PreferredEmulatorsText")),
        .. EmulatorCatalog.All.Select(emulator => new ActionSetting(
            TitleOf(emulator), () => OpenAsync(emulator), Loc.List(emulator.Platforms.Select(GamePlatform.FullName)), IconOf(emulator),
            () => emulator.IsInstalled ? string.Empty : Loc.T("Settings.NotInstalled")))
    ];

    /// <summary>Consoles that several installed emulators can play. The user can also choose another one for a single game.</summary>
    private static IReadOnlyList<SettingItem> PreferredEmulators()
    {
        SettingItem[] rows =
        [
            .. from platform in EmulatorCatalog.All.SelectMany(emulator => emulator.Platforms).Distinct()
            let emulators = EmulatorCatalog.All.Where(emulator => emulator.IsInstalled && emulator.Platforms.Contains(platform)).ToArray()
            where emulators.Length > 1
            select new ChoiceSetting(GamePlatform.FullName(platform), () => [.. emulators.Select(emulator => new SettingChoice(emulator.Name, emulator.Name))],
                () => EmulatorCatalog.For(platform)[0].Name, name => AppSettings.Current.SetPreferredEmulator(platform, name), icon: "ControllerWhite.png")
        ];
        return rows.Length > 0 ? rows : [new InfoSetting(Loc.T("Settings.PreferredEmulators"), string.Empty, Loc.T("Settings.PreferredNone"))];
    }

    public static string IconOf(Emulator emulator) => emulator.Platforms[0] switch
    {
        GamePlatform.Ps1 => "ePSXe.png",
        GamePlatform.Ps2 => "PCSX2.png",
        GamePlatform.Ps3 => "rpcs3.png",
        GamePlatform.Ps4 => "Shadps4.png",
        GamePlatform.Ps5 => "PS5Connect.png",
        _ => "Setting.png"
    };

    private static string TitleOf(Emulator emulator) => Loc.F("Settings.EmulatorTitle", emulator.Platforms[0] switch
    {
        GamePlatform.GameCube => "GameCube / Wii",
        GamePlatform.MegaDrive => "SEGA",
        GamePlatform.Nes => Loc.T("Settings.RetroConsoles"),
        GamePlatform.PsVita => "PS Vita",
        GamePlatform.Xbox360 => "Xbox 360",
        var platform => platform
    }, emulator.Name);

    /// <summary>Opens the settings of an emulator, or offers to install it.</summary>
    public static async Task OpenAsync(Emulator emulator)
    {
        if (!emulator.IsInstalled)
        {
            await EmulatorInstaller.OfferAsync(emulator);
            return;
        }

        if (IsRunning(emulator))
        {
            await Shell.ShowMessageAsync(emulator.Name, Loc.F("Settings.EmulatorRunning", emulator.Name));
            return;
        }

        if (await CheckFilesAsync(emulator))
            Shell.Open(new SettingsPage(() => TitleOf(emulator), () => RowsOf(emulator)));
    }

    /// <summary>An emulator that was stopped while it wrote its settings leaves a damaged file. Offers to begin a new one.</summary>
    private static async Task<bool> CheckFilesAsync(Emulator emulator)
    {
        // This can start the emulator for a moment.
        await Task.Run(() => Source.PrepareSettings(emulator));
        while (Source.For(emulator).FindDamagedFile() is { } file)
        {
            var old = file + ".old";
            if (!await Shell.ConfirmAsync(emulator.Name, Loc.F("Settings.FileDamaged", emulator.Name, Path.GetFileName(old))))
                return false;

            try
            {
                File.Move(file, old, overwrite: true);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                Log.Error($"{file} could not be renamed", e);
                await Shell.ShowMessageAsync(emulator.Name, Loc.F("Settings.NotSaved", e.Message));
                return false;
            }
        }

        return true;
    }

    /// <summary>An open emulator writes its own values into the file when it closes, so changes would be lost.</summary>
    private static bool IsRunning(Emulator emulator) => GameSession.Current.Program is { } program && InstalledPrograms.IsBelow(program, emulator.Folder);

    /// <summary>Groups of settings of an emulator, or its settings when there is only one group.</summary>
    private static IReadOnlyList<SettingItem> RowsOf(Emulator emulator)
    {
        var rows = new List<SettingItem>();
        if (emulator.HasWindow)
            rows.Add(new ActionSetting(Loc.F("Settings.OpenEmulator", emulator.Name), () => Shell.OpenEmulatorAsync(emulator), Loc.T("Settings.OpenEmulatorText"), "ControllerWhite.png"));

        var source = Source.For(emulator);
        if (source.Definition.Complete && !File.Exists(source.PathOf(null)))
        {
            rows.Add(new InfoSetting(Loc.T("Settings.NoFile"), string.Empty, Loc.F("Settings.NoFileText", emulator.Name)));
            return rows;
        }

        var pages = source.Definition.Pages.SelectMany(page => page.Repeat is { } entries
            ? entries.Select(entry => (Page: page, Entry: (RepeatDefinition?)entry))
            : [(Page: page, Entry: null)]).ToArray();
        if (pages.Length == 1)
        {
            rows.AddRange(source.CreateRows(pages[0].Page, pages[0].Entry));
            return rows;
        }

        foreach (var (page, entry) in pages)
        {
            if (source.CreateRows(page, entry).Count == 0)
                continue;

            string Title() => entry?.Title ?? Loc.Option(page.Title);
            rows.Add(ActionSetting.ForPage(Title(), () => new SettingsPage(() => Loc.F("Format.Pair", emulator.Name, Title()), () => Source.For(emulator).CreateRows(page, entry))));
        }

        return rows;
    }

    /// <summary>Definition and files of one emulator. The files are read when the page opens.</summary>
    private sealed class Source(Emulator emulator, SettingsDefinition definition, string file)
    {
        private readonly Dictionary<string, IConfigDocument> _documents = [];

        public SettingsDefinition Definition => definition;

        public static Source For(Emulator emulator)
        {
            PrepareSettings(emulator);
            var (name, file) = emulator switch
            {
                Epsxe => ("epsxe", string.Empty),
                Pcsx2 pcsx2 => (pcsx2.IsNew ? "pcsx2" : "pcsx2-1.6", pcsx2.SettingsFile),
                Rpcs3 rpcs3 => ("rpcs3", rpcs3.SettingsFile),
                ShadPs4 shadPs4 => (shadPs4.IsNew ? "shadps4-json" : "shadps4-toml", shadPs4.SettingsFile),
                KytyPs5 kytyPs5 => ("kytyps5", kytyPs5.SettingsFile),
                SharpEmu sharpEmu => ("sharpemu", sharpEmu.SettingsFile),
                Ppsspp ppsspp => ("ppsspp", ppsspp.SettingsFile),
                Vita3K vita3K => ("vita3k", vita3K.SettingsFile),
                Dolphin dolphin => ("dolphin", Path.Combine(dolphin.SettingsFolder, "Dolphin.ini")),
                Fusion fusion => ("fusion", fusion.SettingsFile),
                Mednafen mednafen => ("mednafen", mednafen.SettingsFile),
                Flycast flycast => ("flycast", flycast.SettingsFile),
                Xemu xemu => ("xemu", xemu.SettingsFile),
                Xenia xenia => ("xenia", xenia.SettingsFile),
                _ => throw new ArgumentOutOfRangeException(nameof(emulator))
            };
            return new Source(emulator, SettingsDefinition.Load(name), file);
        }

        /// <summary>Some emulators have no window that could create their settings, so OrbisPro does this.</summary>
        public static void PrepareSettings(Emulator emulator)
        {
            try
            {
                switch (emulator)
                {
                    case ShadPs4 shadPs4:
                        shadPs4.PrepareSettings();
                        break;
                    case KytyPs5 kytyPs5:
                        kytyPs5.PrepareSettings();
                        break;
                    case SharpEmu sharpEmu:
                        sharpEmu.PrepareSettings();
                        break;
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
            {
                Log.Warn($"The settings of {emulator.Name} could not be created", e);
            }
        }

        /// <summary>Reads all files of the definition. Returns the first damaged one, or null.</summary>
        public string? FindDamagedFile()
        {
            foreach (var name in definition.Pages.SelectMany(page => page.Items).Select(item => item.File).Distinct())
            {
                try
                {
                    _ = Open(name);
                }
                catch (InvalidDataException e)
                {
                    Log.Warn($"{PathOf(name)} is damaged", e);
                    return PathOf(name);
                }
            }

            return null;
        }

        /// <param name="name">Name of another file in the same folder, or null for the main file.</param>
        public string PathOf(string? name) => name is null ? file : Path.Combine(Path.GetDirectoryName(file)!, name);

        public IReadOnlyList<SettingItem> CreateRows(PageDefinition page, RepeatDefinition? entry)
        {
            var rows = new List<SettingItem>();
            foreach (var definitionItem in page.Items)
            {
                var item = entry is null ? definitionItem : definitionItem with { Key = definitionItem.Key.Replace("{0}", entry.Value, StringComparison.Ordinal) };
                var document = Open(item.File);
                if (!definition.Complete || document.Get(item.Section, item.Key) is not null)
                    rows.Add(CreateRow(item, document));
            }

            return rows;
        }

        private SettingItem CreateRow(ItemDefinition item, IConfigDocument document)
        {
            var title = Loc.Option(item.Title);
            var text = item.Text is null ? string.Empty : Loc.Option(item.Text);
            return item.Type switch
            {
                "bool" => new SwitchSetting(title, () => AppSettings.ParseBool(Get()) ?? false, value => Set(value ? item.On ?? definition.On : item.Off ?? definition.Off), text),
                "choice" => new ChoiceSetting(title, () => ChoicesOf(item), Get, Set, text),
                "files" => new ChoiceSetting(title, () => FilesOf(item), Get, Set, text),
                "folder" => new PathSetting(title, Get, SetText, null, text),
                "number" => new NumberSetting(title, item.Min, item.Max, item.Step, item.Unit ?? string.Empty, item.Decimals, GetNumber,
                    value => Set(value.ToString($"F{item.Decimals}", CultureInfo.InvariantCulture)), text),
                _ => new TextSetting(title, Get, SetText, text, isValid: IsValid)
            };

            bool IsValid(string value) =>
                (item.MaxBytes == 0 || Encoding.UTF8.GetByteCount(value) <= item.MaxBytes) && (item.Match is null || Regex.IsMatch(value, item.Match));

            string Get() => document.Get(item.Section, item.Key) ?? item.Default ?? string.Empty;

            double? GetNumber() => double.TryParse(Get(), NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;

            void Set(string value) => Change(() => document.Set(item.Section, item.Key, value));

            void SetText(string value) => Change(() => document.SetText(item.Section, item.Key, value));

            void Change(Action change)
            {
                // The page can still be open after the emulator was opened from it.
                if (IsRunning(emulator))
                {
                    _ = Shell.ShowMessageAsync(emulator.Name, Loc.F("Settings.EmulatorRunning", emulator.Name));
                    return;
                }

                try
                {
                    change();
                    document.Save();
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    Log.Error($"The settings of {emulator.Name} could not be saved", e);
                    _ = Shell.ShowMessageAsync(emulator.Name, Loc.F("Settings.NotSaved", e.Message));
                }
            }
        }

        private static IReadOnlyList<SettingChoice> ChoicesOf(ItemDefinition item) =>
            [.. item.Choices?.Select(choice => new SettingChoice(choice.Value, choice.Title is null ? choice.Value : Loc.Option(choice.Title))) ?? []];

        private IReadOnlyList<SettingChoice> FilesOf(ItemDefinition item)
        {
            var folder = emulator is Pcsx2 pcsx2 ? pcsx2.BiosFolder : Path.Combine(emulator.Folder, item.Folder!);
            IEnumerable<string> files = Directory.Exists(folder) ? Directory.EnumerateFiles(folder, item.Pattern).Select(Path.GetFileName).OfType<string>().Order() : [];
            return [.. ChoicesOf(item), .. files.Select(name => new SettingChoice(item.Prefix + name, name))];
        }

        private IConfigDocument Open(string? name)
        {
            var path = PathOf(name);
            if (_documents.TryGetValue(path, out var document))
                return document;

            document = definition.Format switch
            {
                "registry" => Epsxe.Settings,
                "yaml" => YamlDocument.Load(path),
                "qt" => QtDocument.Load(path),
                "toml" => IniDocument.LoadToml(path),
                "json" => JsonDocumentFile.Load(path),
                "mednafen" => MednafenDocument.Load(path),
                _ => IniDocument.Load(path)
            };
            _documents[path] = document;
            return document;
        }
    }
}
