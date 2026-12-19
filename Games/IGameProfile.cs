using UE5MultiGameOptimizer.Models;

namespace UE5MultiGameOptimizer.Games;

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

    /// <summary>Clave de localización con las notas específicas del juego.</summary>
    string NoteKey { get; }

    /// <summary>Indica si el juego admite un Engine.ini de usuario modificable.</summary>
    bool SupportsEngineIni { get; }

    /// <summary>Indica si Engine.ini debe marcarse como Solo lectura tras aplicar/restaurar.</summary>
    bool MakeEngineIniReadOnly { get; }

    bool ValidateGameDirectory(string directory);

    /// <summary>Busca la instalación en ubicaciones conocidas (por ejemplo, bibliotecas de Steam).</summary>
    string? DetectGameDirectory();

    IReadOnlyList<TweakOption> CreateTweaks();

    IReadOnlyList<string> GetEnvironmentProblems(string? gameDirectory, string configDirectory, string gameUserSettingsPath);
}
