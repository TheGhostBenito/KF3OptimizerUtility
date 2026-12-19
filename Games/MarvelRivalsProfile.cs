using UE5MultiGameOptimizer.Models;
using UE5MultiGameOptimizer.Services;

namespace UE5MultiGameOptimizer.Games;

public sealed class MarvelRivalsProfile : IGameProfile
{
    private const string SteamFolderName = "MarvelRivals";
    private const string GameSubfolderName = "MarvelGame";
    private const string LauncherFileName = "MarvelRivals_Launcher.exe";

    public string Id => "marvel-rivals";
    public string DisplayName => "Marvel Rivals";

    // La primera vez la ruta queda vacía; el usuario puede usar "Examinar..." o "Detectar".
    public string? DefaultGameDirectory => null;

    public string DefaultConfigDirectory => System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Marvel", "Saved", "Config", "Windows");

    public string GameFolderBrowseDescriptionKey => "browse.game.marvel";
    public string ConfigFolderBrowseDescriptionKey => "browse.config.marvel";
    public string BackupFolderName => "MarvelRivalsOptimizer_Backups";
    public string GameUserSettingsFileName => "GameUserSettings.ini";
    public string EngineIniFileName => "Engine.ini";

    // Marvel Rivals no admite Engine.ini personalizado: el juego lo bloquea/revierte y su
    // antitrampas puede considerar sospechosa la modificación del cliente.
    public string NoteKey => "notes.marvel";
    public bool SupportsEngineIni => true;
    public bool MakeEngineIniReadOnly => true;

    public bool ValidateGameDirectory(string directory)
    {
        if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory)) return false;

        return File.Exists(System.IO.Path.Combine(directory, LauncherFileName))
            || Directory.Exists(System.IO.Path.Combine(directory, GameSubfolderName))
            || File.Exists(System.IO.Path.Combine(directory, GameSubfolderName, "Marvel.exe"))
            || File.Exists(System.IO.Path.Combine(directory, "Marvel.exe"));
    }

    public string? DetectGameDirectory()
    {
        return SteamLibraryLocator.FindGameDirectories(SteamFolderName)
            .FirstOrDefault(ValidateGameDirectory);
    }

    public IReadOnlyList<TweakOption> CreateTweaks() => MarvelRivalsTweakCatalog.CreateDefaults();

    public IReadOnlyList<string> GetEnvironmentProblems(string? gameDirectory, string configDirectory, string gameUserSettingsPath)
    {
        var problems = new List<string>();

        if (string.IsNullOrWhiteSpace(gameDirectory) || !Directory.Exists(gameDirectory))
        {
            problems.Add(Localization.Get("error.gameFolderNotSelected"));
        }
        else
        {
            bool hasLauncher = File.Exists(System.IO.Path.Combine(gameDirectory, LauncherFileName));
            bool hasGameSubfolder = Directory.Exists(System.IO.Path.Combine(gameDirectory, GameSubfolderName));
            bool hasMarvelExe = File.Exists(System.IO.Path.Combine(gameDirectory, GameSubfolderName, "Marvel.exe"))
                || File.Exists(System.IO.Path.Combine(gameDirectory, "Marvel.exe"));

            if (!hasLauncher && !hasGameSubfolder && !hasMarvelExe)
                problems.Add(Localization.Get("error.requiredSubfolderMissing", GameSubfolderName));
        }

        if (!Directory.Exists(configDirectory))
            problems.Add(Localization.Get("error.configFolderMissing", configDirectory));

        if (!File.Exists(gameUserSettingsPath))
            problems.Add(Localization.Get("error.gameUserSettingsMissing",
                System.IO.Path.GetFileName(gameUserSettingsPath), gameUserSettingsPath));

        return problems;
    }
}
