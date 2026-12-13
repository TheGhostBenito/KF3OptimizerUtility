using KF3Optimizer.Models;

namespace KF3Optimizer.Games;

/// <summary>
/// Define todo lo que es específico de un juego: rutas, validación y catálogo de ajustes.
/// Para añadir un juego nuevo solo hay que implementar esta interfaz y registrarlo en
/// <see cref="GameProfileRegistry"/>.
/// </summary>
public interface IGameProfile
{
    string Id { get; }
    string DisplayName { get; }

    /// <summary>Ruta de instalación sugerida. Null/vacío = el usuario debe elegirla.</summary>
    string? DefaultGameDirectory { get; }

    /// <summary>Carpeta de configuración de usuario (por defecto, la de este juego).</summary>
    string DefaultConfigDirectory { get; }

    string GameFolderBrowseDescriptionKey { get; }
    string ConfigFolderBrowseDescriptionKey { get; }

    string BackupFolderName { get; }
    string GameUserSettingsFileName { get; }
    string EngineIniFileName { get; }

    bool ValidateGameDirectory(string directory);

    /// <summary>Busca la instalación en ubicaciones conocidas (por ejemplo, bibliotecas de Steam).</summary>
    string? DetectGameDirectory();

    IReadOnlyList<TweakOption> CreateTweaks();

    IReadOnlyList<string> GetEnvironmentProblems(string? gameDirectory, string configDirectory, string gameUserSettingsPath);
}
