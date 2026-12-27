namespace OrbisPro.Config;

/// <summary>
/// A configuration file whose values can be read and changed one by one.
/// Comments, order and formatting of everything else stay untouched.
/// </summary>
internal interface IConfigDocument
{
    /// <summary>Returns the value, or null when the key does not exist.</summary>
    string? Get(string section, string key);

    void Set(string section, string key, string value);

    /// <summary>Stores a text that must not turn into a number, for example the user name "123".</summary>
    void SetText(string section, string key, string value) => Set(section, key, value);

    void Save();
}
