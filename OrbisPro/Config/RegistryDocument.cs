using Microsoft.Win32;

namespace OrbisPro.Config;

/// <summary>Reads and edits string values below HKEY_CURRENT_USER. ePSXe keeps its settings there.</summary>
internal sealed class RegistryDocument(string keyPath) : IConfigDocument
{
    public string? Get(string section, string key)
    {
        using var registryKey = Registry.CurrentUser.OpenSubKey(keyPath);
        return registryKey?.GetValue(key)?.ToString();
    }

    public void Set(string section, string key, string value)
    {
        using var registryKey = Registry.CurrentUser.CreateSubKey(keyPath);
        var kind = registryKey.GetValue(key) is int ? RegistryValueKind.DWord : RegistryValueKind.String;
        registryKey.SetValue(key, kind == RegistryValueKind.DWord && int.TryParse(value, out var number) ? number : value, kind);
    }

    public void Save()
    {
        // The registry stores every value immediately.
    }
}
