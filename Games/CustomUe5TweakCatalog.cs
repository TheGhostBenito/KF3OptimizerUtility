using UE5MultiGameOptimizer.Models;

namespace UE5MultiGameOptimizer.Games;

public static class CustomUe5TweakCatalog
{
    public static List<TweakOption> CreateDefaults()
    {
        // Catálogo genérico para juegos UE5: escalabilidad común + opciones seguras de Engine.ini.
        // No incluye límites FPS/ajustes propietarios porque la sección varía por juego.
        var tweaks = Ue5TweakFactory.CreateCommonScalability(
            includeAntiAliasing: true,
            includeLandscape: true);

        tweaks.Add(Ue5TweakFactory.GameUserBoolean(
            "gus.bUseDynamicResolution", "Rendimiento",
            "bUseDynamicResolution", "[/Script/Engine.GameUserSettings]",
            enabledByDefault: false, optimizedValue: "True", restoredValue: "False"));

        tweaks.AddRange(Ue5TweakFactory.CreateCommonEngineSettings());
        return tweaks;
    }
}
