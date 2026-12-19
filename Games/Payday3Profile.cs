using UE5MultiGameOptimizer.Models;
using UE5MultiGameOptimizer.Services;

namespace UE5MultiGameOptimizer.Games;

public sealed class Payday3Profile : IGameProfile
{
    private const string SteamFolderName = "PAYDAY3";
    private const string GameSubfolderName = "PAYDAY3";
    private const string LauncherFileName = "PAYDAY3.exe";

    public string Id => "payday-3";
    public string DisplayName => "PAYDAY 3";

    // La primera vez la ruta queda vacía; el usuario puede usar "Examinar..." o "Detectar".
    public string? DefaultGameDirectory => null;

    // El juego usa "Windows" en instalaciones actuales; algunas versiones antiguas/mods
    // dejaron los .ini en "WindowsNoEditor".
    public string DefaultConfigDirectory
    {
        get
        {
            var baseDirectory = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "PAYDAY3", "Saved", "Config");
            var windowsDirectory = System.IO.Path.Combine(baseDirectory, "Windows");
            if (Directory.Exists(windowsDirectory)) return windowsDirectory;

            var noEditorDirectory = System.IO.Path.Combine(baseDirectory, "WindowsNoEditor");
            if (Directory.Exists(noEditorDirectory)) return noEditorDirectory;

            return windowsDirectory;
        }
    }

    public string GameFolderBrowseDescriptionKey => "browse.game.payday3";
    public string ConfigFolderBrowseDescriptionKey => "browse.config.payday3";
    public string BackupFolderName => "PD3Optimizer_Backups";
    public string GameUserSettingsFileName => "GameUserSettings.ini";
    public string EngineIniFileName => "Engine.ini";
    public string NoteKey => "notes.payday3";
    public bool SupportsEngineIni => true;
    public bool MakeEngineIniReadOnly => true;

    public bool ValidateGameDirectory(string directory)
    {
        if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory)) return false;

        return File.Exists(System.IO.Path.Combine(directory, LauncherFileName))
            || Directory.Exists(System.IO.Path.Combine(directory, GameSubfolderName))
            || File.Exists(System.IO.Path.Combine(directory, GameSubfolderName, "Binaries", "Win64", "PAYDAY3-Win64-Shipping.exe"));
    }

    public string? DetectGameDirectory()
    {
        return SteamLibraryLocator.FindGameDirectories(SteamFolderName)
            .FirstOrDefault(ValidateGameDirectory);
    }

    public IReadOnlyList<TweakOption> CreateTweaks() => Payday3TweakCatalog.CreateDefaults();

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
            bool hasShipping = File.Exists(System.IO.Path.Combine(gameDirectory, GameSubfolderName, "Binaries", "Win64", "PAYDAY3-Win64-Shipping.exe"));

            if (!hasLauncher && !hasGameSubfolder && !hasShipping)
                problems.Add(Localization.Get("error.requiredFileMissing", LauncherFileName));
        }

        if (!Directory.Exists(configDirectory))
            problems.Add(Localization.Get("error.configFolderMissing", configDirectory));

        if (!File.Exists(gameUserSettingsPath))
            problems.Add(Localization.Get("error.gameUserSettingsMissing",
                System.IO.Path.GetFileName(gameUserSettingsPath), gameUserSettingsPath));

        return problems;
    }
}
