using UE5MultiGameOptimizer.Services;

namespace UE5MultiGameOptimizer.Models;

/// <summary>
/// Preferencias persistentes de la aplicación (idioma y estado por juego).
/// </summary>
public sealed class AppSettings
{
    public AppLanguage Language { get; set; } = AppLanguage.ES;
    public string? LastGameId { get; set; }
    public Dictionary<string, GameSettings> Games { get; set; } = new();

    public GameSettings GetOrCreateGame(string gameId)
    {
        Games ??= new Dictionary<string, GameSettings>();

        if (!Games.TryGetValue(gameId, out var gameSettings))
        {
            gameSettings = new GameSettings();
            Games[gameId] = gameSettings;
        }

        return gameSettings;
    }
}

/// <summary>
/// Estado guardado de un juego: rutas, preset y selección de cada ajuste.
/// </summary>
public sealed class GameSettings
{
    public string? GameDirectory { get; set; }
    public string? ConfigDirectory { get; set; }
    public int SelectedPresetIndex { get; set; } = 1;
    public bool CreateBackupBeforeApply { get; set; } = true;
    public Dictionary<string, TweakState> Tweaks { get; set; } = new();
}

public sealed class TweakState
{
    public bool Enabled { get; set; }
    public OptimizationLevel Level { get; set; }
}
