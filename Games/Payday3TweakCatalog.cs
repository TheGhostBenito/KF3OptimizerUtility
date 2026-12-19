using UE5MultiGameOptimizer.Models;

namespace UE5MultiGameOptimizer.Games;

/// <summary>
/// Catálogo de PAYDAY 3. Reutiliza los ajustes UE5 comunes y añade las opciones propias
/// que Starbreeze guarda en [/Script/Starbreeze.SBZGameUserSettings].
/// </summary>
public static class Payday3TweakCatalog
{
    private const string SbzSection = "[/Script/Starbreeze.SBZGameUserSettings]";

    public static List<TweakOption> CreateDefaults()
    {
        var tweaks = Ue5TweakFactory.CreateCommonScalability(
            includeAntiAliasing: true,
            includeLandscape: true);

        // --- GameUserSettings specific (Starbreeze section) ---
        tweaks.Add(Ue5TweakFactory.GameUserBoolean(
            "gus.bUseMotionBlur", "Post-proceso",
            "bUseMotionBlur", SbzSection,
            enabledByDefault: true, optimizedValue: "False", restoredValue: "True"));

        tweaks.Add(Ue5TweakFactory.GameUserBoolean(
            "gus.bUseDepthOfField", "Post-proceso",
            "bUseDepthOfField", SbzSection,
            enabledByDefault: true, optimizedValue: "False", restoredValue: "True"));

        tweaks.Add(Ue5TweakFactory.GameUserBoolean(
            "gus.bUseChromaticAberration", "Post-proceso",
            "bUseChromaticAberration", SbzSection,
            enabledByDefault: true, optimizedValue: "False", restoredValue: "True"));

        tweaks.Add(Ue5TweakFactory.GameUserBoolean(
            "gus.bUseDynamicResolution", "Rendimiento",
            "bUseDynamicResolution", SbzSection,
            enabledByDefault: false, optimizedValue: "True", restoredValue: "False"));

        tweaks.Add(Ue5TweakFactory.GameUserChoice(
            "gus.FrameRateLimit", "Rendimiento",
            "FrameRateLimit", SbzSection,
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

        // Motion blur, DOF and chromatic aberration are already controlled by the
        // first-party SBZ settings above; avoid writing duplicate Engine.ini keys.
        var engineTweaks = Ue5TweakFactory.CreateCommonEngineSettings();
        engineTweaks.RemoveAll(tweak =>
            tweak.Key is "eng.r.MotionBlurQuality" or "eng.r.DepthOfFieldQuality" or "eng.r.SceneColorFringeQuality");
        tweaks.AddRange(engineTweaks);

        return tweaks;
    }
}
