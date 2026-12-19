using UE5MultiGameOptimizer.Models;

namespace UE5MultiGameOptimizer.Games;

/// <summary>
/// Catálogo de Marvel Rivals. Incluye Engine.ini de forma experimental: el juego puede
/// bloquearlo o revertirlo, pero el usuario quiere poder probarlo.
/// </summary>
public static class MarvelRivalsTweakCatalog
{
    private const string MarvelSection = "[/Script/Marvel.MarvelGameUserSettings]";

    public static List<TweakOption> CreateDefaults()
    {
        var tweaks = Ue5TweakFactory.CreateCommonScalability(
            includeAntiAliasing: true,
            includeLandscape: false);

        // --- GameUserSettings specific (Marvel section) ---
        tweaks.Add(Ue5TweakFactory.GameUserBoolean(
            "gus.bUseDynamicResolution", "Rendimiento",
            "bUseDynamicResolution", MarvelSection,
            enabledByDefault: false, optimizedValue: "True", restoredValue: "False"));

        tweaks.Add(Ue5TweakFactory.GameUserChoice(
            "gus.FrameRateLimit", "Rendimiento",
            "FrameRateLimit", MarvelSection,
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

        // Render scale. Off restores 100%; the "Max performance" preset intentionally
        // leaves this option disabled so it never blurs the image by accident.
        tweaks.Add(Ue5TweakFactory.GameUserChoice(
            "gus.ScreenPercentage", "Resolución",
            "ScreenPercentage", MarvelSection,
            enabledByDefault: false, offValue: "100.000000",
            levels: new Dictionary<OptimizationLevel, string>
            {
                { OptimizationLevel.Off, "100.000000" },
                { OptimizationLevel.Conservative, "100.000000" },
                { OptimizationLevel.Balanced, "90.000000" },
                { OptimizationLevel.Aggressive, "80.000000" },
                { OptimizationLevel.Ultra, "67.000000" },
            }, supportsLevels: true, defaultLevel: OptimizationLevel.Off,
            showValueInLevel: true, valueUnit: "%", valueDisplay: Ue5TweakFactory.TrimNumeric,
            offLabelKey: "level.native"));

        tweaks.Add(Ue5TweakFactory.GameUserBoolean(
            "gus.bNvidiaReflex", "CPU/Latencia",
            "bNvidiaReflex", MarvelSection,
            enabledByDefault: false, optimizedValue: "True", restoredValue: "False"));

        // Engine.ini tweaks (experimental): may be blocked or reset by Marvel Rivals.
        tweaks.AddRange(Ue5TweakFactory.CreateCommonEngineSettings());
        return tweaks;
    }
}
