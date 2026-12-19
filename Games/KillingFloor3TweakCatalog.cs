using UE5MultiGameOptimizer.Models;

namespace UE5MultiGameOptimizer.Games;

public static class KillingFloor3TweakCatalog
{
    public static List<TweakOption> CreateDefaults()
    {
        // Common UE5 scalability + Engine.ini settings, shared with the other game profiles.
        var tweaks = Ue5TweakFactory.CreateCommonScalability(
            includeAntiAliasing: false,
            includeLandscape: false);

        // --- GameUserSettings specific ---
        tweaks.Add(Ue5TweakFactory.GameUserBoolean(
            "gus.bUseDynamicResolution", "Rendimiento",
            "bUseDynamicResolution", "[/Script/Engine.GameUserSettings]",
            enabledByDefault: true, optimizedValue: "True", restoredValue: "False"));

        tweaks.Add(Ue5TweakFactory.GameUserChoice(
            "gus.FrameRateLimit", "Rendimiento",
            "FrameRateLimit", "[/Script/Nightfall.NF_UserSettings]",
            enabledByDefault: false, offValue: "0.000000",
            levels: new Dictionary<OptimizationLevel, string>
            {
                { OptimizationLevel.Off, "0.000000" },
                { OptimizationLevel.Conservative, "120.000000" },
                { OptimizationLevel.Balanced, "90.000000" },
                { OptimizationLevel.Aggressive, "60.000000" },
                { OptimizationLevel.Ultra, "60.000000" },
            }, supportsLevels: true, defaultLevel: OptimizationLevel.Off,
            showValueInLevel: true, valueUnit: " FPS", valueDisplay: Ue5TweakFactory.TrimNumeric,
            offLabelKey: "level.noLimit"));

        tweaks.AddRange(Ue5TweakFactory.CreateCommonEngineSettings());

        return tweaks;
    }
}
