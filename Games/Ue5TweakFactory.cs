using UE5MultiGameOptimizer.Models;
using System.Globalization;

namespace UE5MultiGameOptimizer.Games;

/// <summary>
/// Fábrica común de ajustes UE4/UE5. Killing Floor 3, PAYDAY 3 y Marvel Rivals comparten
/// el mismo catálogo de escalabilidad y las mismas claves de Engine.ini; cada perfil solo
/// añade o quita lo que su juego soporta.
/// </summary>
public static class Ue5TweakFactory
{
    public static List<TweakOption> CreateCommonScalability(bool includeAntiAliasing, bool includeLandscape)
    {
        var tweaks = new List<TweakOption>
        {
            ScalabilityGroup("sg.ShadowQuality", "Calidad (Scalability)", true,
                off: "3", balanced: "1", ultra: "0"),
            ScalabilityGroup("sg.GlobalIlluminationQuality", "Calidad (Scalability)", true,
                off: "3", balanced: "1", ultra: "0"),
            ScalabilityGroup("sg.ReflectionQuality", "Calidad (Scalability)", true,
                off: "3", balanced: "1", ultra: "0"),
            ScalabilityGroup("sg.PostProcessQuality", "Calidad (Scalability)", true,
                off: "3", balanced: "1", ultra: "0"),
            ScalabilityGroup("sg.TextureQuality", "Calidad (Scalability)", false,
                off: "3", balanced: "2", ultra: "0"),
            ScalabilityGroup("sg.EffectsQuality", "Calidad (Scalability)", true,
                off: "3", balanced: "1", ultra: "0"),
            ScalabilityGroup("sg.FoliageQuality", "Calidad (Scalability)", true,
                off: "3", balanced: "1", ultra: "0"),
            ScalabilityGroup("sg.ShadingQuality", "Calidad (Scalability)", true,
                off: "3", balanced: "1", ultra: "0"),
            ScalabilityGroup("sg.ViewDistanceQuality", "Calidad (Scalability)", false,
                off: "3", balanced: "2", ultra: "0"),
        };

        if (includeAntiAliasing)
        {
            tweaks.Add(ScalabilityGroup("sg.AntiAliasingQuality", "Calidad (Scalability)", false,
                off: "3", balanced: "1", ultra: "0"));
        }

        if (includeLandscape)
        {
            tweaks.Add(ScalabilityGroup("sg.LandscapeQuality", "Calidad (Scalability)", false,
                off: "3", balanced: "1", ultra: "0"));
        }

        return tweaks;
    }

    public static List<TweakOption> CreateCommonEngineSettings()
    {
        // NOTE: All tweaks target user config files under Saved/Config.
        // These are standard UE config settings; they do not touch game binaries/assets/anti-cheat.
        return new List<TweakOption>
        {
            EngineSetting("r.MotionBlurQuality", "Post-proceso", "0", "1", true, OptimizationLevel.Ultra),
            EngineSetting("r.DepthOfFieldQuality", "Post-proceso", "0", "1", true, OptimizationLevel.Ultra),
            EngineSetting("r.LensFlareQuality", "Post-proceso", "0", "1", true, OptimizationLevel.Ultra),
            EngineSetting("r.SceneColorFringeQuality", "Post-proceso", "0", "1", true, OptimizationLevel.Ultra),
            EngineSetting("r.FilmGrain", "Post-proceso", "0", "1", true, OptimizationLevel.Ultra),
            EngineSetting("r.Tonemapper.GrainQuantization", "Post-proceso", "0", "1", true, OptimizationLevel.Ultra),
            EngineSetting("r.BloomQuality", "Post-proceso", "0", "5", false, OptimizationLevel.Balanced,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "5" }, { OptimizationLevel.Conservative, "3" }, { OptimizationLevel.Balanced, "1" },
                    { OptimizationLevel.Aggressive, "0" }, { OptimizationLevel.Ultra, "0" }
                }),

            EngineSetting("r.VolumetricFog", "Efectos", "0", "1", true, OptimizationLevel.Ultra,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "1" }, { OptimizationLevel.Conservative, "1" }, { OptimizationLevel.Balanced, "0" },
                    { OptimizationLevel.Aggressive, "0" }, { OptimizationLevel.Ultra, "0" }
                }),
            EngineSetting("r.VolumetricCloud", "Efectos", "0", "1", true, OptimizationLevel.Ultra),
            EngineSetting("r.DisableDistortion", "Efectos", "1", "0", true, OptimizationLevel.Ultra),
            EngineSetting("r.Fog", "Efectos", "1", "1", false, OptimizationLevel.Off,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "1" }, { OptimizationLevel.Conservative, "1" }, { OptimizationLevel.Balanced, "1" },
                    { OptimizationLevel.Aggressive, "1" }, { OptimizationLevel.Ultra, "0" }
                }),

            EngineSetting("r.ContactShadows", "Sombras", "0", "1", true, OptimizationLevel.Ultra),
            EngineSetting("r.Shadow.MaxResolution", "Sombras", "256", "2048", true, OptimizationLevel.Aggressive,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "2048" }, { OptimizationLevel.Conservative, "1024" }, { OptimizationLevel.Balanced, "512" },
                    { OptimizationLevel.Aggressive, "256" }, { OptimizationLevel.Ultra, "128" }
                }, showValueInLevel: true, valueUnit: " px"),
            EngineSetting("r.Shadow.CSM.MaxCascades", "Sombras", "1", "4", true, OptimizationLevel.Aggressive,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "4" }, { OptimizationLevel.Conservative, "2" }, { OptimizationLevel.Balanced, "1" },
                    { OptimizationLevel.Aggressive, "1" }, { OptimizationLevel.Ultra, "1" }
                }),
            EngineSetting("r.Shadow.DistanceScale", "Sombras", "0.6", "1.0", false, OptimizationLevel.Balanced,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "1.0" }, { OptimizationLevel.Conservative, "0.85" }, { OptimizationLevel.Balanced, "0.7" },
                    { OptimizationLevel.Aggressive, "0.6" }, { OptimizationLevel.Ultra, "0.5" }
                }, showValueInLevel: true, valueUnit: "x", valueDisplay: TrimNumeric),
            EngineSetting("r.ShadowQuality", "Sombras", "0", "5", false, OptimizationLevel.Ultra,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "5" }, { OptimizationLevel.Conservative, "3" }, { OptimizationLevel.Balanced, "2" },
                    { OptimizationLevel.Aggressive, "1" }, { OptimizationLevel.Ultra, "0" }
                }),
            EngineSetting("r.DynamicShadows", "Sombras", "0", "1", false, OptimizationLevel.Ultra),
            EngineSetting("r.DistanceFieldShadowing", "Sombras", "0", "1", false, OptimizationLevel.Ultra),

            EngineSetting("r.SSR.Quality", "Reflejos/GI", "0", "3", true, OptimizationLevel.Ultra,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "3" }, { OptimizationLevel.Conservative, "2" }, { OptimizationLevel.Balanced, "1" },
                    { OptimizationLevel.Aggressive, "0" }, { OptimizationLevel.Ultra, "0" }
                }),
            EngineSetting("r.SSR.Temporal", "Reflejos/GI", "0", "1", false, OptimizationLevel.Ultra),
            EngineSetting("r.AmbientOcclusionLevels", "Reflejos/GI", "0", "3", true, OptimizationLevel.Ultra,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "3" }, { OptimizationLevel.Conservative, "2" }, { OptimizationLevel.Balanced, "1" },
                    { OptimizationLevel.Aggressive, "0" }, { OptimizationLevel.Ultra, "0" }
                }),
            EngineSetting("r.Lumen.Reflections.Allow", "Reflejos/GI", "0", "1", false, OptimizationLevel.Ultra),
            EngineSetting("r.SSS.Scale", "Calidad", "0", "1", false, OptimizationLevel.Balanced,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "1" }, { OptimizationLevel.Conservative, "1" }, { OptimizationLevel.Balanced, "0.5" },
                    { OptimizationLevel.Aggressive, "0" }, { OptimizationLevel.Ultra, "0" }
                }),
            EngineSetting("r.SSS.SampleSet", "Calidad", "0", "2", false, OptimizationLevel.Balanced,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "2" }, { OptimizationLevel.Conservative, "1" }, { OptimizationLevel.Balanced, "0" },
                    { OptimizationLevel.Aggressive, "0" }, { OptimizationLevel.Ultra, "0" }
                }),

            // Streaming / stutter
            EngineSetting("r.Streaming.LimitPoolSizeToVRAM", "Streaming/Stutter", "1", "0", true, OptimizationLevel.Ultra),
            EngineSetting("r.Streaming.PoolSize", "Streaming/Stutter", "2048", "1000", false, OptimizationLevel.Balanced,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "1000" }, { OptimizationLevel.Conservative, "3072" }, { OptimizationLevel.Balanced, "2048" },
                    { OptimizationLevel.Aggressive, "1536" }, { OptimizationLevel.Ultra, "1024" }
                }, showValueInLevel: true, valueUnit: " MB", offLabelKey: "level.gameManaged"),
            EngineSetting("r.Streaming.MipBias", "Streaming/Stutter", "1", "0", false, OptimizationLevel.Aggressive,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "0" }, { OptimizationLevel.Conservative, "0" }, { OptimizationLevel.Balanced, "0" },
                    { OptimizationLevel.Aggressive, "1" }, { OptimizationLevel.Ultra, "2" }
                }),

            // CPU/GPU sync / smoothness
            EngineSetting("r.OneFrameThreadLag", "CPU/Latencia", "1", "1", false, OptimizationLevel.Conservative,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "1" }, { OptimizationLevel.Conservative, "1" }, { OptimizationLevel.Balanced, "1" },
                    { OptimizationLevel.Aggressive, "0" }, { OptimizationLevel.Ultra, "0" }
                }),
            EngineSetting("r.FinishCurrentFrame", "CPU/Latencia", "0", "0", false, OptimizationLevel.Balanced,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "0" }, { OptimizationLevel.Conservative, "0" }, { OptimizationLevel.Balanced, "0" },
                    { OptimizationLevel.Aggressive, "1" }, { OptimizationLevel.Ultra, "1" }
                }),
            EngineSetting("r.MaxAnisotropy", "Calidad", "4", "16", false, OptimizationLevel.Off,
                levels: new Dictionary<OptimizationLevel, string>
                {
                    { OptimizationLevel.Off, "16" }, { OptimizationLevel.Conservative, "8" }, { OptimizationLevel.Balanced, "4" },
                    { OptimizationLevel.Aggressive, "2" }, { OptimizationLevel.Ultra, "0" }
                }, showValueInLevel: true, valueUnit: "x"),
        };
    }

    /// <summary>Crea un ajuste de la sección [ScalabilityGroups] de GameUserSettings.ini.</summary>
    public static TweakOption ScalabilityGroup(string key, string category,
        bool enabledByDefault, string off, string balanced, string ultra)
    {
        return new TweakOption
        {
            Key = key,
            Name = key,
            Description = "",
            Category = category,
            TargetFile = "GameUserSettings",
            Section = "[ScalabilityGroups]",
            IniKey = key,
            Enabled = enabledByDefault,
            EnabledByDefault = enabledByDefault,
            SupportsLevels = true,
            DefaultLevel = enabledByDefault ? OptimizationLevel.Ultra : OptimizationLevel.Off,
            Level = enabledByDefault ? OptimizationLevel.Ultra : OptimizationLevel.Off,
            OffValue = off,
            ValueForLevel = level => level switch
            {
                OptimizationLevel.Off => off,
                OptimizationLevel.Conservative => "2",
                OptimizationLevel.Balanced => balanced,
                OptimizationLevel.Aggressive => "1",
                OptimizationLevel.Ultra => ultra,
                _ => ultra
            }
        };
    }

    /// <summary>Crea un ajuste de Engine.ini en [SystemSettings].</summary>
    public static TweakOption EngineSetting(string iniKey, string category,
        string ultraValue, string offValue, bool enabledByDefault, OptimizationLevel defaultLevel,
        Dictionary<OptimizationLevel, string>? levels = null, bool showValueInLevel = false,
        string valueUnit = "", Func<string, string>? valueDisplay = null, string? offLabelKey = null)
    {
        return new TweakOption
        {
            Key = "eng." + iniKey,
            Name = iniKey,
            Description = "",
            Category = category,
            TargetFile = "Engine",
            Section = "[SystemSettings]",
            IniKey = iniKey,
            Enabled = enabledByDefault,
            EnabledByDefault = enabledByDefault,
            SupportsLevels = levels != null,
            DefaultLevel = defaultLevel,
            Level = defaultLevel,
            OffValue = offValue,
            ShowValueInLevel = showValueInLevel,
            ValueUnit = valueUnit,
            ValueDisplay = valueDisplay,
            OffLabelKey = offLabelKey,
            ValueForLevel = level =>
            {
                if (levels != null && levels.TryGetValue(level, out var value)) return value;
                return level == OptimizationLevel.Off ? offValue : ultraValue;
            }
        };
    }

    /// <summary>
    /// Crea un ajuste booleano de GameUserSettings.ini. <paramref name="optimizedValue"/> es el
    /// valor que se escribe al activarlo y <paramref name="restoredValue"/> el valor seguro al revertir.
    /// </summary>
    public static TweakOption GameUserBoolean(string key, string category, string iniKey, string section,
        bool enabledByDefault, string optimizedValue, string restoredValue)
    {
        return new TweakOption
        {
            Key = key,
            Name = key,
            Description = "",
            Category = category,
            TargetFile = "GameUserSettings",
            Section = section,
            IniKey = iniKey,
            Enabled = enabledByDefault,
            EnabledByDefault = enabledByDefault,
            SupportsLevels = false,
            DefaultLevel = OptimizationLevel.Ultra,
            Level = OptimizationLevel.Ultra,
            OffValue = restoredValue,
            ValueForLevel = _ => optimizedValue
        };
    }

    /// <summary>Crea un ajuste numérico/de elección de GameUserSettings.ini.</summary>
    public static TweakOption GameUserChoice(string key, string category, string iniKey, string section,
        bool enabledByDefault, string offValue, Dictionary<OptimizationLevel, string> levels,
        bool supportsLevels, OptimizationLevel defaultLevel, bool showValueInLevel = false,
        string valueUnit = "", Func<string, string>? valueDisplay = null, string? offLabelKey = null)
    {
        return new TweakOption
        {
            Key = key,
            Name = key,
            Description = "",
            Category = category,
            TargetFile = "GameUserSettings",
            Section = section,
            IniKey = iniKey,
            Enabled = enabledByDefault,
            EnabledByDefault = enabledByDefault,
            SupportsLevels = supportsLevels,
            DefaultLevel = defaultLevel,
            Level = defaultLevel,
            OffValue = offValue,
            ShowValueInLevel = showValueInLevel,
            ValueUnit = valueUnit,
            ValueDisplay = valueDisplay,
            OffLabelKey = offLabelKey,
            ValueForLevel = level => levels.TryGetValue(level, out var value) ? value : offValue
        };
    }

    // "120.000000" -> "120", "0.850000" -> "0.85"
    public static string TrimNumeric(string value) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
            ? number.ToString("0.##", CultureInfo.InvariantCulture)
            : value;
}
