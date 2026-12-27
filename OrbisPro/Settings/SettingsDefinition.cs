using System.Reflection;
using System.Text.Json;
namespace OrbisPro.Settings;

/// <summary>
/// Description of the settings of an emulator. The files in Settings\Definitions contain them with English texts, so new
/// options need no code. The files Localization\Options contain the translations.
/// </summary>
internal sealed record SettingsDefinition
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    /// <summary>File format: ini, qt, toml, yaml, json, mednafen or registry.</summary>
    public required string Format { get; init; }

    /// <summary>File that contains the settings, when the emulator has several.</summary>
    public string? File { get; init; }

    /// <summary>Text for a switch that is on, such as "true" or "enabled".</summary>
    public required string On { get; init; }

    public required string Off { get; init; }

    /// <summary>
    /// The emulator writes all settings of its version into the file. Options that are missing there belong to other
    /// versions and are not shown.
    /// </summary>
    public bool Complete { get; init; }

    public required IReadOnlyList<PageDefinition> Pages { get; init; }

    public static SettingsDefinition Load(string name)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"Settings.{name}.json")
                           ?? throw new ArgumentException($"There is no settings definition \"{name}\".", nameof(name));
        return JsonSerializer.Deserialize<SettingsDefinition>(stream, Json)!;
    }
}

internal sealed record PageDefinition
{
    public required string Title { get; init; }

    /// <summary>The page exists once for every entry. "{0}" in its texts and keys is replaced.</summary>
    public IReadOnlyList<RepeatDefinition>? Repeat { get; init; }

    public required IReadOnlyList<ItemDefinition> Items { get; init; }
}

internal sealed record RepeatDefinition
{
    public required string Value { get; init; }

    public required string Title { get; init; }
}

internal sealed record ItemDefinition
{
    public string Section { get; init; } = string.Empty;

    public required string Key { get; init; }

    /// <summary>bool, choice, number, text, folder or files.</summary>
    public required string Type { get; init; }

    public required string Title { get; init; }

    public string? Text { get; init; }

    public string? File { get; init; }

    /// <summary>Value the emulator uses when the setting is missing.</summary>
    public string? Default { get; init; }

    /// <summary>Texts for a switch that differ from the rest of the file.</summary>
    public string? On { get; init; }

    public string? Off { get; init; }

    public IReadOnlyList<ChoiceDefinition>? Choices { get; init; }

    public double Min { get; init; }

    public double Max { get; init; }

    public double Step { get; init; } = 1;

    public int Decimals { get; init; }

    public string? Unit { get; init; }

    /// <summary>Largest size of a text in UTF-8, or 0 without a limit. Letters outside the English alphabet need several bytes.</summary>
    public int MaxBytes { get; init; }

    /// <summary>Pattern for texts with a fixed form, for example a color.</summary>
    public string? Match { get; init; }

    /// <summary>Folder whose files can be selected.</summary>
    public string? Folder { get; init; }

    public string Pattern { get; init; } = "*";

    /// <summary>Text in front of the file name when it is stored.</summary>
    public string? Prefix { get; init; }
}

internal sealed record ChoiceDefinition
{
    public required string Value { get; init; }

    /// <summary>Text for the user, or null when it is the same as the value.</summary>
    public string? Title { get; init; }
}
