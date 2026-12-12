using KF3Optimizer.Models;
using System.Globalization;

namespace KF3Optimizer.Services;

public static class TweakCatalog
{
    public static List<TweakOption> CreateDefaults()
    {
        // NOTE: All tweaks target user config files under Saved/Config/WindowsClient.
        // These are standard UE5 config settings; they do not touch game binaries/assets/EAC.
        return new List<TweakOption>
        {
            // --- Scalability (GameUserSettings.ini) ---
            Sg("sg.ShadowQuality", "Sombras", "Calidad de sombras dinámicas. Impacto alto en GPU.", "Calidad (Scalability)", 0, true,
                off:"3", balanced:"1", ultra:"0"),
            Sg("sg.GlobalIlluminationQuality", "Iluminación global (Lumen/GI)", "Calidad de iluminación global. Impacto alto en GPU/CPU.", "Calidad (Scalability)", 0, true,
                off:"3", balanced:"1", ultra:"0"),
            Sg("sg.ReflectionQuality", "Reflejos", "Calidad de reflejos. Impacto medio/alto.", "Calidad (Scalability)", 0, true,
                off:"3", balanced:"1", ultra:"0"),
            Sg("sg.PostProcessQuality", "Post-procesado", "Efectos de post-proceso (motion blur, DOF, etc. según motor).", "Calidad (Scalability)", 0, true,
                off:"3", balanced:"1", ultra:"0"),
            Sg("sg.TextureQuality", "Texturas", "Calidad de texturas. Bajar ahorra VRAM pero puede verse borroso.", "Calidad (Scalability)", 2, false,
                off:"3", balanced:"2", ultra:"0", noteSupportsLevels:true),
            Sg("sg.EffectsQuality", "Efectos (partículas)", "Calidad de partículas/efectos. Impacto en GPU y claridad visual.", "Calidad (Scalability)", 1, true,
                off:"3", balanced:"1", ultra:"0"),
            Sg("sg.FoliageQuality", "Follaje", "Densidad/calidad de follaje. Suele afectar poco en KF3 pero ayuda.", "Calidad (Scalability)", 0, true,
                off:"3", balanced:"1", ultra:"0"),
            Sg("sg.ShadingQuality", "Calidad de sombreado", "Calidad de materiales/shading.", "Calidad (Scalability)", 0, true,
                off:"3", balanced:"1", ultra:"0"),
            Sg("sg.ViewDistanceQuality", "Distancia de visión", "Distancia de dibujado. En Ultra usa 0 (equivalente a Bajo en juego): máximo rendimiento con poco impacto visual. Si prefieres margen extra para visibilidad lejana, usa Conservador/Balanceado.", "Calidad (Scalability)", 2, false,
                off:"3", balanced:"2", ultra:"0", noteSupportsLevels:true),

            // --- GameUserSettings specific ---
            BoolGus("bUseDynamicResolution", "Resolución dinámica", "Permite que el juego baje la resolución automáticamente para mantener FPS.", "Rendimiento", 
                "bUseDynamicResolution", "[/Script/Engine.GameUserSettings]", true, "False"),
            ChoiceGus("FrameRateLimit", "Límite de FPS (0 = sin límite)", "Limita FPS para estabilidad. Usa 0 para sin límite, o un valor cercano a tu monitor.", "Rendimiento",
                "FrameRateLimit", "[/Script/Nightfall.NF_UserSettings]", false, "0.000000",
                new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off, "0.000000"},
                    {OptimizationLevel.Conservative, "120.000000"},
                    {OptimizationLevel.Balanced, "90.000000"},
                    {OptimizationLevel.Aggressive, "60.000000"},
                    {OptimizationLevel.Ultra, "60.000000"},
                }, supportsLevels:true, defaultLevel:OptimizationLevel.Off,
                showValueInLevel:true, valueUnit:" FPS", valueDisplay:TrimNumeric, offLabelKey:"level.noLimit"),

            // --- Engine.ini [SystemSettings] safe toggles ---
            Eng("r.MotionBlurQuality","Motion Blur","Desactiva el desenfoque por movimiento (más claridad, menos costo).","Post-proceso", "0", "1", true, OptimizationLevel.Ultra),
            Eng("r.DepthOfFieldQuality","Profundidad de campo (DOF)","Desactiva el blur de profundidad de campo.","Post-proceso","0","1", true, OptimizationLevel.Ultra),
            Eng("r.LensFlareQuality","Lens Flare","Desactiva destellos de lente.","Post-proceso","0","1", true, OptimizationLevel.Ultra),
            Eng("r.SceneColorFringeQuality","Aberración cromática","Desactiva aberración cromática.","Post-proceso","0","1", true, OptimizationLevel.Ultra),
            Eng("r.FilmGrain","Film Grain","Desactiva grano de película.","Post-proceso","0","1", true, OptimizationLevel.Ultra),
            Eng("r.Tonemapper.GrainQuantization","Grain Quantization","Desactiva cuantización de grano del tonemapper.","Post-proceso","0","1", true, OptimizationLevel.Ultra),
            Eng("r.BloomQuality","Bloom","Reduce/desactiva bloom. Nivel 0 = apagado.","Post-proceso","0","5", false, OptimizationLevel.Balanced,
                levels: new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"5"}, {OptimizationLevel.Conservative,"3"}, {OptimizationLevel.Balanced,"1"}, {OptimizationLevel.Aggressive,"0"}, {OptimizationLevel.Ultra,"0"}
                }),

            Eng("r.VolumetricFog","Niebla volumétrica","Desactiva/reduce niebla volumétrica (costosa).","Efectos","0","1", true, OptimizationLevel.Ultra,
                levels: new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"1"}, {OptimizationLevel.Conservative,"1"}, {OptimizationLevel.Balanced,"0"}, {OptimizationLevel.Aggressive,"0"}, {OptimizationLevel.Ultra,"0"}
                }),
            Eng("r.VolumetricCloud","Nubes volumétricas","Desactiva nubes volumétricas si el juego las usa.","Efectos","0","1", true, OptimizationLevel.Ultra),
            Eng("r.DisableDistortion","Desactivar distorsión","Desactiva efectos de distorsión de pantalla.","Efectos","1","0", true, OptimizationLevel.Ultra),
            Eng("r.Fog","Niebla simple","Controla niebla simple (no volumétrica). Mantener en 1 evita cambios visuales raros.","Efectos","1","1", false, OptimizationLevel.Off,
                levels:new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"1"},{OptimizationLevel.Conservative,"1"},{OptimizationLevel.Balanced,"1"},{OptimizationLevel.Aggressive,"1"},{OptimizationLevel.Ultra,"0"}
                }),

            Eng("r.ContactShadows","Contact Shadows","Desactiva sombras de contacto.","Sombras","0","1", true, OptimizationLevel.Ultra),
            Eng("r.Shadow.MaxResolution","Resolución máxima de sombras","Limita la resolución de sombras (menor = más FPS).","Sombras","256","2048", true, OptimizationLevel.Aggressive,
                levels:new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"2048"},{OptimizationLevel.Conservative,"1024"},{OptimizationLevel.Balanced,"512"},{OptimizationLevel.Aggressive,"256"},{OptimizationLevel.Ultra,"128"}
                }, showValueInLevel:true, valueUnit:" px"),
            Eng("r.Shadow.CSM.MaxCascades","Cascadas de sombras (CSM)","Menos cascadas = menos costo de sombras lejanas.","Sombras","1","4", true, OptimizationLevel.Aggressive,
                levels:new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"4"},{OptimizationLevel.Conservative,"2"},{OptimizationLevel.Balanced,"1"},{OptimizationLevel.Aggressive,"1"},{OptimizationLevel.Ultra,"1"}
                }),
            Eng("r.Shadow.DistanceScale","Escala distancia sombras","Reduce distancia de sombras. Valor bajo mejora FPS.","Sombras","0.6","1.0", false, OptimizationLevel.Balanced,
                levels:new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"1.0"},{OptimizationLevel.Conservative,"0.85"},{OptimizationLevel.Balanced,"0.7"},{OptimizationLevel.Aggressive,"0.6"},{OptimizationLevel.Ultra,"0.5"}
                }, showValueInLevel:true, valueUnit:"x", valueDisplay:TrimNumeric),

            Eng("r.SSR.Quality","SSR (reflejos en pantalla)","Calidad de reflejos SSR. 0 desactiva.","Reflejos/GI","0","3", true, OptimizationLevel.Ultra,
                levels:new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"3"},{OptimizationLevel.Conservative,"2"},{OptimizationLevel.Balanced,"1"},{OptimizationLevel.Aggressive,"0"},{OptimizationLevel.Ultra,"0"}
                }),
            Eng("r.AmbientOcclusionLevels","Ambient Occlusion","Niveles de AO. 0 desactiva.","Reflejos/GI","0","3", true, OptimizationLevel.Ultra,
                levels:new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"3"},{OptimizationLevel.Conservative,"2"},{OptimizationLevel.Balanced,"1"},{OptimizationLevel.Aggressive,"0"},{OptimizationLevel.Ultra,"0"}
                }),
            Eng("r.SSS.Scale","Subsurface Scattering Scale","Reduce coste de SSS (materiales de piel/cera). 0 desactiva.","Calidad","0","1", false, OptimizationLevel.Balanced,
                levels:new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"1"},{OptimizationLevel.Conservative,"1"},{OptimizationLevel.Balanced,"0.5"},{OptimizationLevel.Aggressive,"0"},{OptimizationLevel.Ultra,"0"}
                }),
            Eng("r.SSS.SampleSet","SSS Sample Set","Calidad de muestreo SSS. 0 = bajo.","Calidad","0","2", false, OptimizationLevel.Balanced,
                levels:new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"2"},{OptimizationLevel.Conservative,"1"},{OptimizationLevel.Balanced,"0"},{OptimizationLevel.Aggressive,"0"},{OptimizationLevel.Ultra,"0"}
                }),

            // Streaming / stutter
            Eng("r.Streaming.LimitPoolSizeToVRAM","Limitar pool de streaming a VRAM","Evita que el streaming use más VRAM de la disponible (reduce stutter/crashes).","Streaming/Stutter","1","0", true, OptimizationLevel.Ultra),
            Eng("r.Streaming.PoolSize","Pool de streaming de texturas (MB)","Tamaño del pool de texturas en MB. Off deja que el juego lo gestione; 3072/2048/1536/1024 según tu VRAM.","Streaming/Stutter","2048","1000", false, OptimizationLevel.Balanced,
                levels:new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"1000"},{OptimizationLevel.Conservative,"3072"},{OptimizationLevel.Balanced,"2048"},{OptimizationLevel.Aggressive,"1536"},{OptimizationLevel.Ultra,"1024"}
                }, showValueInLevel:true, valueUnit:" MB", offLabelKey:"level.gameManaged"),
            Eng("r.Streaming.MipBias","Mip Bias (texturas más agresivas)","Fuerza mipmaps más bajos para ahorrar VRAM. Puede verse más borroso.","Streaming/Stutter","1","0", false, OptimizationLevel.Aggressive,
                levels:new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"0"},{OptimizationLevel.Conservative,"0"},{OptimizationLevel.Balanced,"0"},{OptimizationLevel.Aggressive,"1"},{OptimizationLevel.Ultra,"2"}
                }),

            // CPU/GPU sync / smoothness
            Eng("r.OneFrameThreadLag","One Frame Thread Lag","Puede mejorar fluidez en algunos sistemas. Si notas input lag, desactívalo.","CPU/Latencia","1","1", false, OptimizationLevel.Conservative,
                levels:new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"1"},{OptimizationLevel.Conservative,"1"},{OptimizationLevel.Balanced,"1"},{OptimizationLevel.Aggressive,"0"},{OptimizationLevel.Ultra,"0"}
                }),
            Eng("r.FinishCurrentFrame","Finish Current Frame","Ayuda a estabilizar frame pacing en algunos casos.","CPU/Latencia","0","0", false, OptimizationLevel.Balanced,
                levels:new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"0"},{OptimizationLevel.Conservative,"0"},{OptimizationLevel.Balanced,"0"},{OptimizationLevel.Aggressive,"1"},{OptimizationLevel.Ultra,"1"}
                }),
            Eng("r.MaxAnisotropy","Filtrado anisotrópico","Valor bajo ahorra un poco (mínimo impacto). 16 = máximo.","Calidad","4","16", false, OptimizationLevel.Off,
                levels:new Dictionary<OptimizationLevel,string>{
                    {OptimizationLevel.Off,"16"},{OptimizationLevel.Conservative,"8"},{OptimizationLevel.Balanced,"4"},{OptimizationLevel.Aggressive,"2"},{OptimizationLevel.Ultra,"0"}
                }, showValueInLevel:true, valueUnit:"x"),
        };
    }

    private static TweakOption Sg(string key, string name, string desc, string cat, int defaultVal, bool enabledByDefault, string off, string balanced, string ultra, bool noteSupportsLevels=true)
    {
        return new TweakOption
        {
            Key = key,
            Name = name,
            Description = desc,
            Category = cat,
            TargetFile = "GameUserSettings",
            Section = "[ScalabilityGroups]",
            IniKey = key,
            Enabled = enabledByDefault,
            EnabledByDefault = enabledByDefault,
            SupportsLevels = true,
            DefaultLevel = enabledByDefault ? OptimizationLevel.Ultra : OptimizationLevel.Off,
            Level = enabledByDefault ? OptimizationLevel.Ultra : OptimizationLevel.Off,
            OffValue = off,
            ValueForLevel = lvl => lvl switch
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

    private static TweakOption Eng(string iniKey, string name, string desc, string cat, string ultraValue, string offValue, bool enabledByDefault, OptimizationLevel defaultLevel, Dictionary<OptimizationLevel,string>? levels = null, bool showValueInLevel = false, string valueUnit = "", Func<string,string>? valueDisplay = null, string? offLabelKey = null)
    {
        return new TweakOption
        {
            Key = "eng." + iniKey,
            Name = name,
            Description = desc + " (Engine.ini [SystemSettings])",
            Category = cat,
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
            ValueForLevel = lvl =>
            {
                if (levels != null && levels.TryGetValue(lvl, out var v)) return v;
                return lvl == OptimizationLevel.Off ? offValue : ultraValue;
            }
        };
    }

    private static TweakOption BoolGus(string key, string name, string desc, string cat, string iniKey, string section, bool enabledByDefault, string offValue)
    {
        return new TweakOption
        {
            Key = "gus." + key,
            Name = name,
            Description = desc,
            Category = cat,
            TargetFile = "GameUserSettings",
            Section = section,
            IniKey = iniKey,
            Enabled = enabledByDefault,
            EnabledByDefault = enabledByDefault,
            SupportsLevels = false,
            DefaultLevel = OptimizationLevel.Ultra,
            Level = OptimizationLevel.Ultra,
            OffValue = offValue,
            ValueForLevel = _ => "True"
        };
    }

    private static TweakOption ChoiceGus(string key, string name, string desc, string cat, string iniKey, string section, bool enabledByDefault, string offValue, Dictionary<OptimizationLevel,string> levels, bool supportsLevels, OptimizationLevel defaultLevel, bool showValueInLevel = false, string valueUnit = "", Func<string,string>? valueDisplay = null, string? offLabelKey = null)
    {
        return new TweakOption
        {
            Key = "gus." + key,
            Name = name,
            Description = desc,
            Category = cat,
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
            ValueForLevel = lvl => levels.TryGetValue(lvl, out var v) ? v : offValue
        };
    }

    // "120.000000" -> "120", "0.850000" -> "0.85"
    private static string TrimNumeric(string value) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var n)
            ? n.ToString("0.##", CultureInfo.InvariantCulture)
            : value;
}
