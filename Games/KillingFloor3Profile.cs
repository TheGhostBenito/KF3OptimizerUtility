using UE5MultiGameOptimizer.Models;
using UE5MultiGameOptimizer.Services;

namespace UE5MultiGameOptimizer.Games;

public sealed class KillingFloor3Profile : IGameProfile
{
    private const string SteamFolderName = "Nightfall";
    private const string LauncherFileName = "start_protected_game.exe";
    private const string GameSubfolderName = "Nightfall";

    public string Id => "killing-floor-3";
    public string DisplayName => "Killing Floor 3";

    // La primera vez la ruta queda vacía; el usuario puede usar "Examinar..." o "Detectar".
    public string? DefaultGameDirectory => null;

    public string DefaultConfigDirectory => System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Nightfall", "Saved", "Config", "WindowsClient");

    public string GameFolderBrowseDescriptionKey => "browse.game";
    public string ConfigFolderBrowseDescriptionKey => "browse.config";
    public string BackupFolderName => "UE5MultiGameOptimizer_Backups";
    public string GameUserSettingsFileName => "GameUserSettings.ini";
    public string EngineIniFileName => "Engine.ini";
    public string NoteKey => "notes.kf3";
    public bool SupportsEngineIni => true;
    public bool MakeEngineIniReadOnly => true;

    public bool ValidateGameDirectory(string directory)
    {
        if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory)) return false;

        bool hasGameSubfolder = Directory.Exists(System.IO.Path.Combine(directory, GameSubfolderName));
        bool hasLauncher = File.Exists(System.IO.Path.Combine(directory, LauncherFileName));
        return hasGameSubfolder || hasLauncher;
    }

    public string? DetectGameDirectory()
    {
        return SteamLibraryLocator.FindGameDirectories(SteamFolderName)
            .FirstOrDefault(ValidateGameDirectory);
    }

    public IReadOnlyList<TweakOption> CreateTweaks() => KillingFloor3TweakCatalog.CreateDefaults();

    public IReadOnlyList<string> GetEnvironmentProblems(string? gameDirectory, string configDirectory, string gameUserSettingsPath)
    {
        var problems = new List<string>();

        if (string.IsNullOrWhiteSpace(gameDirectory) || !Directory.Exists(gameDirectory))
        {
            problems.Add(Localization.Get("error.gameFolderNotSelected"));
        }
        else
        {
            if (!File.Exists(System.IO.Path.Combine(gameDirectory, LauncherFileName)))
                problems.Add(Localization.Get("error.requiredFileMissing", LauncherFileName));

            if (!Directory.Exists(System.IO.Path.Combine(gameDirectory, GameSubfolderName)))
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
