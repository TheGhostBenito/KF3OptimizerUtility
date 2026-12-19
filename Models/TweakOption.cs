namespace UE5MultiGameOptimizer.Models;

public enum OptimizationLevel
{
    Off = 0,
    Conservative = 1,
    Balanced = 2,
    Aggressive = 3,
    Ultra = 4
}

public sealed class TweakOption
{
    public string Key { get; init; } = "";
    public string Name { get; init; } = "";
    public string Description { get; init; } = "";
    public string Category { get; init; } = "General";
    // Which config file: "GameUserSettings" or "Engine"
    public string TargetFile { get; init; } = "GameUserSettings";
    public string Section { get; init; } = "";
    public string IniKey { get; init; } = "";
    public bool EnabledByDefault { get; init; } = true;
    public OptimizationLevel DefaultLevel { get; init; } = OptimizationLevel.Ultra;
    public bool SupportsLevels { get; init; } = true;

    // Returns the value to write for a given level. For non-level options, level is ignored.
    public Func<OptimizationLevel, string>? ValueForLevel { get; init; }
    // Optional: value to restore when disabled (null = remove key / leave alone)
    public string? OffValue { get; init; }

    // UI: show the raw ini value in the "Level" column instead of the level name (e.g. "3072 MB").
    public bool ShowValueInLevel { get; init; }
    // Suffix appended to the raw value (e.g. " MB").
    public string ValueUnit { get; init; } = "";
    // Optional formatter for the raw value (e.g. strip trailing decimals: "120.000000" -> "120").
    public Func<string, string>? ValueDisplay { get; init; }
    // UI: localization key used to label the Off level (e.g. "the game manages it").
    public string? OffLabelKey { get; init; }

    // UI state
    public bool Enabled { get; set; }
    public OptimizationLevel Level { get; set; }

    public TweakOption CloneWithState()
    {
        var clone = (TweakOption)MemberwiseClone();
        return clone;
    }
}
