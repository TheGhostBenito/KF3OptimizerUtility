using UE5MultiGameOptimizer.Services;

namespace UE5MultiGameOptimizer.Models;

/// <summary>
/// Nombres, descripciones y categorías bilingües de los ajustes de los juegos soportados.
/// </summary>
public static class TweakLocalization
{
    public static string Name(string key)
    {
        var primary = Localization.Current == AppLanguage.EN ? EN_Names : ES_Names;
        var fallback = Localization.Current == AppLanguage.EN ? ES_Names : EN_Names;

        if (primary.TryGetValue(key, out var value)) return value;
        return fallback.TryGetValue(key, out var fallbackValue) ? fallbackValue : key;
    }

    public static string Description(string key)
    {
        var primary = Localization.Current == AppLanguage.EN ? EN_Desc : ES_Desc;
        var fallback = Localization.Current == AppLanguage.EN ? ES_Desc : EN_Desc;

        if (primary.TryGetValue(key, out var value)) return value;
        return fallback.TryGetValue(key, out var fallbackValue) ? fallbackValue : "";
    }

    public static string Category(string categoryEs)
    {
        if (Localization.Current != AppLanguage.EN) return categoryEs;

        return categoryEs switch
        {
            "Calidad (Scalability)" => "Quality (Scalability)",
            "Rendimiento" => "Performance",
            "Post-proceso" => "Post-processing",
            "Efectos" => "Effects",
            "Sombras" => "Shadows",
            "Reflejos/GI" => "Reflections/GI",
            "Calidad" => "Quality",
            "Streaming/Stutter" => "Streaming/Stutter",
            "CPU/Latencia" => "CPU/Latency",
            "Resolución" => "Resolution",
            _ => categoryEs
        };
    }

    private static readonly Dictionary<string, string> ES_Names = new()
    {
        ["sg.ShadowQuality"] = "Sombras",
        ["sg.GlobalIlluminationQuality"] = "Iluminación global (Lumen/GI)",
        ["sg.ReflectionQuality"] = "Reflejos",
        ["sg.PostProcessQuality"] = "Post-procesado",
        ["sg.TextureQuality"] = "Texturas",
        ["sg.EffectsQuality"] = "Efectos (partículas)",
        ["sg.FoliageQuality"] = "Follaje",
        ["sg.ShadingQuality"] = "Calidad de sombreado",
        ["sg.ViewDistanceQuality"] = "Distancia de visión",
        ["sg.AntiAliasingQuality"] = "Anti-Aliasing",
        ["sg.LandscapeQuality"] = "Calidad del terreno",
        ["gus.bUseDynamicResolution"] = "Resolución dinámica",
        ["gus.FrameRateLimit"] = "Límite de FPS (0 = sin límite)",
        ["gus.bUseMotionBlur"] = "Motion Blur (juego)",
        ["gus.bUseDepthOfField"] = "Profundidad de campo (juego)",
        ["gus.bUseChromaticAberration"] = "Aberración cromática (juego)",
        ["gus.ScreenPercentage"] = "Resolución interna (%)",
        ["gus.bNvidiaReflex"] = "NVIDIA Reflex (baja latencia)",
        ["eng.r.MotionBlurQuality"] = "Motion Blur",
        ["eng.r.DepthOfFieldQuality"] = "Profundidad de campo (DOF)",
        ["eng.r.LensFlareQuality"] = "Lens Flare",
        ["eng.r.SceneColorFringeQuality"] = "Aberración cromática",
        ["eng.r.FilmGrain"] = "Film Grain",
        ["eng.r.Tonemapper.GrainQuantization"] = "Grain Quantization",
        ["eng.r.BloomQuality"] = "Bloom",
        ["eng.r.VolumetricFog"] = "Niebla volumétrica",
        ["eng.r.VolumetricCloud"] = "Nubes volumétricas",
        ["eng.r.DisableDistortion"] = "Desactivar distorsión",
        ["eng.r.Fog"] = "Niebla simple",
        ["eng.r.ContactShadows"] = "Contact Shadows",
        ["eng.r.Shadow.MaxResolution"] = "Resolución máxima de sombras",
        ["eng.r.Shadow.CSM.MaxCascades"] = "Cascadas de sombras (CSM)",
        ["eng.r.Shadow.DistanceScale"] = "Escala distancia sombras",
        ["eng.r.ShadowQuality"] = "Calidad de sombras (r.ShadowQuality)",
        ["eng.r.DynamicShadows"] = "Sombras dinámicas (global)",
        ["eng.r.DistanceFieldShadowing"] = "Sombras por Distance Field",
        ["eng.r.SSR.Quality"] = "SSR (reflejos en pantalla)",
        ["eng.r.SSR.Temporal"] = "SSR temporal (estabilidad/reflejos)",
        ["eng.r.Lumen.Reflections.Allow"] = "Reflejos Lumen",
        ["eng.r.AmbientOcclusionLevels"] = "Ambient Occlusion",
        ["eng.r.SSS.Scale"] = "Subsurface Scattering Scale",
        ["eng.r.SSS.SampleSet"] = "SSS Sample Set",
        ["eng.r.Streaming.LimitPoolSizeToVRAM"] = "Limitar pool de streaming a VRAM",
        ["eng.r.Streaming.PoolSize"] = "Pool de streaming de texturas (MB)",
        ["eng.r.Streaming.MipBias"] = "Mip Bias (texturas más agresivas)",
        ["eng.r.OneFrameThreadLag"] = "One Frame Thread Lag",
        ["eng.r.FinishCurrentFrame"] = "Finish Current Frame",
        ["eng.r.MaxAnisotropy"] = "Filtrado anisotrópico",
    };

    private static readonly Dictionary<string, string> EN_Names = new()
    {
        ["sg.ShadowQuality"] = "Shadows",
        ["sg.GlobalIlluminationQuality"] = "Global Illumination (Lumen/GI)",
        ["sg.ReflectionQuality"] = "Reflections",
        ["sg.PostProcessQuality"] = "Post-processing",
        ["sg.TextureQuality"] = "Textures",
        ["sg.EffectsQuality"] = "Effects (particles)",
        ["sg.FoliageQuality"] = "Foliage",
        ["sg.ShadingQuality"] = "Shading quality",
        ["sg.ViewDistanceQuality"] = "View distance",
        ["sg.AntiAliasingQuality"] = "Anti-Aliasing",
        ["sg.LandscapeQuality"] = "Landscape quality",
        ["gus.bUseDynamicResolution"] = "Dynamic resolution",
        ["gus.FrameRateLimit"] = "FPS limit (0 = unlimited)",
        ["gus.bUseMotionBlur"] = "Motion Blur (in-game)",
        ["gus.bUseDepthOfField"] = "Depth of Field (in-game)",
        ["gus.bUseChromaticAberration"] = "Chromatic aberration (in-game)",
        ["gus.ScreenPercentage"] = "Internal resolution (%)",
        ["gus.bNvidiaReflex"] = "NVIDIA Reflex (low latency)",
        ["eng.r.MotionBlurQuality"] = "Motion Blur",
        ["eng.r.DepthOfFieldQuality"] = "Depth of Field (DOF)",
        ["eng.r.LensFlareQuality"] = "Lens Flare",
        ["eng.r.SceneColorFringeQuality"] = "Chromatic aberration",
        ["eng.r.FilmGrain"] = "Film Grain",
        ["eng.r.Tonemapper.GrainQuantization"] = "Grain Quantization",
        ["eng.r.BloomQuality"] = "Bloom",
        ["eng.r.VolumetricFog"] = "Volumetric fog",
        ["eng.r.VolumetricCloud"] = "Volumetric clouds",
        ["eng.r.DisableDistortion"] = "Disable distortion",
        ["eng.r.Fog"] = "Simple fog",
        ["eng.r.ContactShadows"] = "Contact Shadows",
        ["eng.r.Shadow.MaxResolution"] = "Max shadow resolution",
        ["eng.r.Shadow.CSM.MaxCascades"] = "Shadow cascades (CSM)",
        ["eng.r.Shadow.DistanceScale"] = "Shadow distance scale",
        ["eng.r.ShadowQuality"] = "Shadow quality (r.ShadowQuality)",
        ["eng.r.DynamicShadows"] = "Dynamic shadows (global)",
        ["eng.r.DistanceFieldShadowing"] = "Distance Field shadows",
        ["eng.r.SSR.Quality"] = "SSR (screen-space reflections)",
        ["eng.r.SSR.Temporal"] = "Temporal SSR (stability/reflections)",
        ["eng.r.Lumen.Reflections.Allow"] = "Lumen reflections",
        ["eng.r.AmbientOcclusionLevels"] = "Ambient Occlusion",
        ["eng.r.SSS.Scale"] = "Subsurface Scattering Scale",
        ["eng.r.SSS.SampleSet"] = "SSS Sample Set",
        ["eng.r.Streaming.LimitPoolSizeToVRAM"] = "Limit streaming pool to VRAM",
        ["eng.r.Streaming.PoolSize"] = "Texture streaming pool (MB)",
        ["eng.r.Streaming.MipBias"] = "Mip Bias (more aggressive textures)",
        ["eng.r.OneFrameThreadLag"] = "One Frame Thread Lag",
        ["eng.r.FinishCurrentFrame"] = "Finish Current Frame",
        ["eng.r.MaxAnisotropy"] = "Anisotropic filtering",
    };

    private static readonly Dictionary<string, string> ES_Desc = new()
    {
        ["sg.ShadowQuality"] = "Calidad de sombras dinámicas. Impacto alto en GPU.",
        ["sg.GlobalIlluminationQuality"] = "Calidad de iluminación global. Impacto alto en GPU/CPU.",
        ["sg.ReflectionQuality"] = "Calidad de reflejos. Impacto medio/alto.",
        ["sg.PostProcessQuality"] = "Efectos de post-proceso (motion blur, DOF, etc. según motor).",
        ["sg.TextureQuality"] = "Calidad de texturas. Bajar ahorra VRAM pero puede verse borroso.",
        ["sg.EffectsQuality"] = "Calidad de partículas/efectos. Impacto en GPU y claridad visual.",
        ["sg.FoliageQuality"] = "Densidad/calidad de follaje. Suele afectar poco, pero ayuda.",
        ["sg.ShadingQuality"] = "Calidad de materiales/shading.",
        ["sg.ViewDistanceQuality"] = "Distancia de dibujado. En Ultra usa 0 (equivalente a Bajo en juego): máximo rendimiento con poco impacto visual. Si prefieres margen extra para visibilidad lejana, usa Conservador/Balanceado.",
        ["sg.AntiAliasingQuality"] = "Calidad de anti-aliasing. Bajarla sube FPS; valores muy bajos pueden mostrar bordes dentados.",
        ["sg.LandscapeQuality"] = "Calidad del terreno (hierba, detalles de suelo). Impacto bajo/medio.",
        ["gus.bUseDynamicResolution"] = "Permite que el juego baje la resolución automáticamente para mantener FPS.",
        ["gus.FrameRateLimit"] = "Limita FPS para estabilidad. Usa 0 para sin límite, o un valor cercano a tu monitor.",
        ["gus.bUseMotionBlur"] = "Desactiva el motion blur propio del juego (más claridad, menos coste).",
        ["gus.bUseDepthOfField"] = "Desactiva la profundidad de campo propia del juego (menos desenfoque).",
        ["gus.bUseChromaticAberration"] = "Desactiva la aberración cromática propia del juego.",
        ["gus.ScreenPercentage"] = "Escala de render interno. 100% = nativo; bajarlo reduce nitidez y sube FPS.",
        ["gus.bNvidiaReflex"] = "Activa NVIDIA Reflex para reducir latencia (solo GPUs NVIDIA compatibles).",
        ["eng.r.MotionBlurQuality"] = "Desactiva el desenfoque por movimiento (más claridad, menos costo). (Engine.ini [SystemSettings])",
        ["eng.r.DepthOfFieldQuality"] = "Desactiva el blur de profundidad de campo. (Engine.ini [SystemSettings])",
        ["eng.r.LensFlareQuality"] = "Desactiva destellos de lente. (Engine.ini [SystemSettings])",
        ["eng.r.SceneColorFringeQuality"] = "Desactiva aberración cromática. (Engine.ini [SystemSettings])",
        ["eng.r.FilmGrain"] = "Desactiva grano de película. (Engine.ini [SystemSettings])",
        ["eng.r.Tonemapper.GrainQuantization"] = "Desactiva cuantización de grano del tonemapper. (Engine.ini [SystemSettings])",
        ["eng.r.BloomQuality"] = "Reduce/desactiva bloom. Nivel 0 = apagado. (Engine.ini [SystemSettings])",
        ["eng.r.VolumetricFog"] = "Desactiva/reduce niebla volumétrica (costosa). (Engine.ini [SystemSettings])",
        ["eng.r.VolumetricCloud"] = "Desactiva nubes volumétricas si el juego las usa. (Engine.ini [SystemSettings])",
        ["eng.r.DisableDistortion"] = "Desactiva efectos de distorsión de pantalla. (Engine.ini [SystemSettings])",
        ["eng.r.Fog"] = "Controla niebla simple (no volumétrica). Mantener en 1 evita cambios visuales raros. (Engine.ini [SystemSettings])",
        ["eng.r.ContactShadows"] = "Desactiva sombras de contacto. (Engine.ini [SystemSettings])",
        ["eng.r.Shadow.MaxResolution"] = "Limita la resolución de sombras (menor = más FPS). (Engine.ini [SystemSettings])",
        ["eng.r.Shadow.CSM.MaxCascades"] = "Menos cascadas = menos costo de sombras lejanas. (Engine.ini [SystemSettings])",
        ["eng.r.Shadow.DistanceScale"] = "Reduce distancia de sombras. Valor bajo mejora FPS. (Engine.ini [SystemSettings])",
        ["eng.r.ShadowQuality"] = "Calidad global de sombras dinámicas de UE (0 desactiva). Puede eliminar sombras del sol/estructuras, pero también sombras de personajes; el juego puede ignorarlo. (Engine.ini [SystemSettings])",
        ["eng.r.DynamicShadows"] = "Desactiva TODAS las sombras dinámicas (sol, estructuras y personajes). Máximo ahorro pero cambia mucho la imagen; úsalo solo para pruebas/rendimiento. (Engine.ini [SystemSettings])",
        ["eng.r.DistanceFieldShadowing"] = "Desactiva sombras de Distance Fields (suele afectar sombras lejanas de estructuras/sol). Puede no tener efecto si el juego no usa Distance Fields. (Engine.ini [SystemSettings])",
        ["eng.r.SSR.Quality"] = "Calidad de reflejos SSR. 0 desactiva. (Engine.ini [SystemSettings])",
        ["eng.r.SSR.Temporal"] = "Filtro temporal de SSR. Desactivarlo puede reducir/refrescar distinto los reflejos, pero no siempre los elimina por completo. (Engine.ini [SystemSettings])",
        ["eng.r.Lumen.Reflections.Allow"] = "Desactiva reflejos de Lumen (si el juego usa Lumen). Puede eliminar reflejos en superficies; si Marvel no usa Lumen, no hará nada. (Engine.ini [SystemSettings])",
        ["eng.r.AmbientOcclusionLevels"] = "Niveles de AO. 0 desactiva. (Engine.ini [SystemSettings])",
        ["eng.r.SSS.Scale"] = "Reduce coste de SSS (materiales de piel/cera). 0 desactiva. (Engine.ini [SystemSettings])",
        ["eng.r.SSS.SampleSet"] = "Calidad de muestreo SSS. 0 = bajo. (Engine.ini [SystemSettings])",
        ["eng.r.Streaming.LimitPoolSizeToVRAM"] = "Evita que el streaming use más VRAM de la disponible (reduce stutter/crashes). (Engine.ini [SystemSettings])",
        ["eng.r.Streaming.PoolSize"] = "Tamaño del pool de texturas en MB. Off deja que el juego lo gestione; 3072/2048/1536/1024 según tu VRAM. (Engine.ini [SystemSettings])",
        ["eng.r.Streaming.MipBias"] = "Fuerza mipmaps más bajos para ahorrar VRAM. Puede verse más borroso. (Engine.ini [SystemSettings])",
        ["eng.r.OneFrameThreadLag"] = "Puede mejorar fluidez en algunos sistemas. Si notas input lag, desactívalo. (Engine.ini [SystemSettings])",
        ["eng.r.FinishCurrentFrame"] = "Ayuda a estabilizar frame pacing en algunos casos. (Engine.ini [SystemSettings])",
        ["eng.r.MaxAnisotropy"] = "Valor bajo ahorra un poco (mínimo impacto). 16 = máximo. (Engine.ini [SystemSettings])",
    };

    private static readonly Dictionary<string, string> EN_Desc = new()
    {
        ["sg.ShadowQuality"] = "Dynamic shadow quality. High GPU impact.",
        ["sg.GlobalIlluminationQuality"] = "Global illumination quality. High GPU/CPU impact.",
        ["sg.ReflectionQuality"] = "Reflection quality. Medium/high impact.",
        ["sg.PostProcessQuality"] = "Post-process effects (motion blur, DOF, etc., depending on engine).",
        ["sg.TextureQuality"] = "Texture quality. Lower saves VRAM but can look blurry.",
        ["sg.EffectsQuality"] = "Particle/effects quality. Impacts GPU and visual clarity.",
        ["sg.FoliageQuality"] = "Foliage density/quality. Usually minor, but helps.",
        ["sg.ShadingQuality"] = "Material/shading quality.",
        ["sg.ViewDistanceQuality"] = "Draw distance. Ultra uses 0 (equivalent to Low in-game): max performance with little visual impact. If you want extra margin for far visibility, use Conservative/Balanced.",
        ["sg.AntiAliasingQuality"] = "Anti-aliasing quality. Lower raises FPS; very low values can show jagged edges.",
        ["sg.LandscapeQuality"] = "Landscape quality (grass, ground detail). Low/medium impact.",
        ["gus.bUseDynamicResolution"] = "Lets the game lower resolution automatically to maintain FPS.",
        ["gus.FrameRateLimit"] = "Limits FPS for stability. Use 0 for unlimited, or a value near your monitor refresh rate.",
        ["gus.bUseMotionBlur"] = "Disables the game's own motion blur (more clarity, less cost).",
        ["gus.bUseDepthOfField"] = "Disables the game's own depth of field (less blur).",
        ["gus.bUseChromaticAberration"] = "Disables the game's own chromatic aberration.",
        ["gus.ScreenPercentage"] = "Internal render scale. 100% = native; lowering it reduces sharpness and raises FPS.",
        ["gus.bNvidiaReflex"] = "Enables NVIDIA Reflex to reduce latency (compatible NVIDIA GPUs only).",
        ["eng.r.MotionBlurQuality"] = "Disables motion blur (more clarity, less cost). (Engine.ini [SystemSettings])",
        ["eng.r.DepthOfFieldQuality"] = "Disables depth of field blur. (Engine.ini [SystemSettings])",
        ["eng.r.LensFlareQuality"] = "Disables lens flares. (Engine.ini [SystemSettings])",
        ["eng.r.SceneColorFringeQuality"] = "Disables chromatic aberration. (Engine.ini [SystemSettings])",
        ["eng.r.FilmGrain"] = "Disables film grain. (Engine.ini [SystemSettings])",
        ["eng.r.Tonemapper.GrainQuantization"] = "Disables tonemapper grain quantization. (Engine.ini [SystemSettings])",
        ["eng.r.BloomQuality"] = "Reduces/disables bloom. 0 = off. (Engine.ini [SystemSettings])",
        ["eng.r.VolumetricFog"] = "Disables/reduces volumetric fog (expensive). (Engine.ini [SystemSettings])",
        ["eng.r.VolumetricCloud"] = "Disables volumetric clouds if used by the game. (Engine.ini [SystemSettings])",
        ["eng.r.DisableDistortion"] = "Disables screen distortion effects. (Engine.ini [SystemSettings])",
        ["eng.r.Fog"] = "Controls simple (non-volumetric) fog. Keeping 1 avoids odd visual changes. (Engine.ini [SystemSettings])",
        ["eng.r.ContactShadows"] = "Disables contact shadows. (Engine.ini [SystemSettings])",
        ["eng.r.Shadow.MaxResolution"] = "Caps shadow resolution (lower = more FPS). (Engine.ini [SystemSettings])",
        ["eng.r.Shadow.CSM.MaxCascades"] = "Fewer cascades = less distant-shadow cost. (Engine.ini [SystemSettings])",
        ["eng.r.Shadow.DistanceScale"] = "Reduces shadow distance. Lower improves FPS. (Engine.ini [SystemSettings])",
        ["eng.r.ShadowQuality"] = "Global UE dynamic shadow quality (0 disables). Can remove sun/structure shadows, but also character shadows; the game may ignore it. (Engine.ini [SystemSettings])",
        ["eng.r.DynamicShadows"] = "Disables ALL dynamic shadows (sun, structures, and characters). Maximum savings but big visual change; use only for testing/performance. (Engine.ini [SystemSettings])",
        ["eng.r.DistanceFieldShadowing"] = "Disables Distance Field shadows (often affects distant structure/sun shadows). May have no effect if the game doesn't use Distance Fields. (Engine.ini [SystemSettings])",
        ["eng.r.SSR.Quality"] = "SSR reflection quality. 0 disables. (Engine.ini [SystemSettings])",
        ["eng.r.SSR.Temporal"] = "SSR temporal filter. Disabling it can reduce/change reflections, but doesn't always remove them completely. (Engine.ini [SystemSettings])",
        ["eng.r.Lumen.Reflections.Allow"] = "Disables Lumen reflections (if the game uses Lumen). Can remove surface reflections; if Marvel doesn't use Lumen, it does nothing. (Engine.ini [SystemSettings])",
        ["eng.r.AmbientOcclusionLevels"] = "AO levels. 0 disables. (Engine.ini [SystemSettings])",
        ["eng.r.SSS.Scale"] = "Reduces SSS cost (skin/wax materials). 0 disables. (Engine.ini [SystemSettings])",
        ["eng.r.SSS.SampleSet"] = "SSS sample quality. 0 = low. (Engine.ini [SystemSettings])",
        ["eng.r.Streaming.LimitPoolSizeToVRAM"] = "Prevents texture streaming from using more than available VRAM (reduces stutter/crashes). (Engine.ini [SystemSettings])",
        ["eng.r.Streaming.PoolSize"] = "Texture pool size in MB. Off lets the game manage it; 3072/2048/1536/1024 depending on your VRAM. (Engine.ini [SystemSettings])",
        ["eng.r.Streaming.MipBias"] = "Forces lower mipmaps to save VRAM. Can look blurrier. (Engine.ini [SystemSettings])",
        ["eng.r.OneFrameThreadLag"] = "May improve smoothness on some systems. Disable if you feel input lag. (Engine.ini [SystemSettings])",
        ["eng.r.FinishCurrentFrame"] = "Helps stabilize frame pacing in some cases. (Engine.ini [SystemSettings])",
        ["eng.r.MaxAnisotropy"] = "Lower saves a bit (minimal impact). 16 = max. (Engine.ini [SystemSettings])",
    };
}
