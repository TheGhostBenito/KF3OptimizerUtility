using UE5MultiGameOptimizer.Games;
using UE5MultiGameOptimizer.Models;

namespace UE5MultiGameOptimizer.Services;

/// <summary>
/// Resuelve y valida las rutas de un juego concreto usando su perfil.
/// </summary>
public sealed class GameLocator
{
    private readonly IGameProfile _profile;

    public GameLocator(IGameProfile profile)
    {
        _profile = profile;
        ConfigDir = profile.DefaultConfigDirectory;
    }

    public IGameProfile Profile => _profile;
    public string? GameDir { get; private set; }
    public string ConfigDir { get; private set; }

    public string GameUserSettingsPath => System.IO.Path.Combine(ConfigDir, _profile.GameUserSettingsFileName);
    public string EngineIniPath => System.IO.Path.Combine(ConfigDir, _profile.EngineIniFileName);

    public bool ValidateGameDir(string dir) => _profile.ValidateGameDirectory(dir);

    public void SetGameDir(string dir)
    {
        if (!_profile.ValidateGameDirectory(dir))
            throw new DirectoryNotFoundException(Localization.Get("error.invalidGameFolder", _profile.DisplayName));

        GameDir = dir;
    }

    public void SetConfigDir(string dir)
    {
        if (!Directory.Exists(dir))
            throw new DirectoryNotFoundException(Localization.Get("error.configFolderMissing", dir));

        ConfigDir = dir;
    }

    public (bool ok, List<string> problems) CheckEnvironment()
    {
        var problems = _profile.GetEnvironmentProblems(GameDir, ConfigDir, GameUserSettingsPath).ToList();
        return (problems.Count == 0, problems);
    }
}

public sealed class ApplyResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public string? BackupPath { get; set; }
    public List<string> Changed { get; } = new();
    public List<string> Warnings { get; } = new();
}

public sealed class OptimizerService
{
    private readonly GameLocator _gameLocator;

    public OptimizerService(GameLocator locator)
    {
        _gameLocator = locator;
    }

    public string BackupFolderRoot => System.IO.Path.Combine(_gameLocator.ConfigDir, _gameLocator.Profile.BackupFolderName);

    public string CreateBackup()
    {
        Directory.CreateDirectory(_gameLocator.ConfigDir);

        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var backupDir = System.IO.Path.Combine(BackupFolderRoot, timestamp);
        Directory.CreateDirectory(backupDir);

        BackupIfExists(_gameLocator.GameUserSettingsPath, backupDir);

        if (_gameLocator.Profile.SupportsEngineIni)
            BackupIfExists(_gameLocator.EngineIniPath, backupDir);

        File.WriteAllText(System.IO.Path.Combine(backupDir, "manifest.txt"),
            $"{AppInfo.Name} backup\n" +
            $"Game: {_gameLocator.Profile.DisplayName}\n" +
            $"Date: {DateTime.Now:O}\n" +
            $"ConfigDir: {_gameLocator.ConfigDir}\n" +
            $"GameDir: {_gameLocator.GameDir}\n" +
            $"Engine.ini used: {_gameLocator.Profile.SupportsEngineIni}\n");

        return backupDir;
    }

    public ApplyResult Apply(IEnumerable<TweakOption> tweaks, bool makeBackup)
    {
        var result = new ApplyResult();
        var list = tweaks.ToList();

        if (list.Count == 0)
        {
            result.Success = false;
            result.Message = Localization.Get("error.noTweaks");
            return result;
        }

        try
        {
            Directory.CreateDirectory(_gameLocator.ConfigDir);

            if (makeBackup)
                result.BackupPath = CreateBackup();

            var gameUserSettings = IniFile.Load(_gameLocator.GameUserSettingsPath);
            IniFile? engineIni = _gameLocator.Profile.SupportsEngineIni
                ? IniFile.Load(_gameLocator.EngineIniPath)
                : null;

            foreach (var tweak in list)
            {
                if (!tweak.Enabled) continue; // unchecked = do not touch this key

                var isEngineTweak = tweak.TargetFile.Equals("Engine", StringComparison.OrdinalIgnoreCase);
                if (isEngineTweak && engineIni == null) continue;

                var target = isEngineTweak ? engineIni! : gameUserSettings;

                var value = tweak.ValueForLevel != null ? tweak.ValueForLevel(tweak.Level) : tweak.OffValue;
                if (value == null) continue;

                target.Set(tweak.Section, tweak.IniKey, value);

                var levelTag = tweak.SupportsLevels ? $" [{tweak.Level}]" : "";
                result.Changed.Add($"{tweak.IniKey}={value}{levelTag} ({System.IO.Path.GetFileName(target.Path)})");
            }

            gameUserSettings.Save();
            if (engineIni != null)
                engineIni.Save();

            // Make Engine.ini read-only to prevent the game from resetting our tweaks when
            // in-game settings are changed. IniFile.Save() clears it temporarily when needed.
            if (engineIni != null && _gameLocator.Profile.MakeEngineIniReadOnly)
            {
                try
                {
                    TrySetReadOnly(_gameLocator.EngineIniPath, true);
                    result.Changed.Add(Localization.Get("log.engineIniReadOnly"));
                }
                catch (Exception readOnlyError)
                {
                    result.Warnings.Add(Localization.Get("error.engineIniReadOnly", readOnlyError.Message));
                }
            }

            result.Success = true;
            result.Message = Localization.Get("msg.applySuccess", result.Changed.Count);
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = Localization.Get("error.applyFailed", ex.Message);
        }

        return result;
    }

    public ApplyResult RestoreBackup(string backupDir)
    {
        var result = new ApplyResult();

        try
        {
            if (!Directory.Exists(backupDir))
            {
                result.Success = false;
                result.Message = Localization.Get("error.backupFolderMissing");
                return result;
            }

            var gameUserSettingsBackup = System.IO.Path.Combine(backupDir, _gameLocator.Profile.GameUserSettingsFileName);
            var engineIniBackup = System.IO.Path.Combine(backupDir, _gameLocator.Profile.EngineIniFileName);
            int restored = 0;

            if (File.Exists(gameUserSettingsBackup))
            {
                CopyOver(gameUserSettingsBackup, _gameLocator.GameUserSettingsPath);
                restored++;
                result.Changed.Add(Localization.Get("log.gusRestored"));
            }

            if (File.Exists(engineIniBackup) && _gameLocator.Profile.SupportsEngineIni)
            {
                CopyOver(engineIniBackup, _gameLocator.EngineIniPath);
                restored++;
                result.Changed.Add(Localization.Get("log.engineRestored"));

                if (_gameLocator.Profile.MakeEngineIniReadOnly)
                {
                    TrySetReadOnly(_gameLocator.EngineIniPath, true);
                    result.Changed.Add(Localization.Get("log.engineMarkedReadOnly"));
                }
            }

            if (restored == 0)
            {
                result.Success = false;
                result.Message = Localization.Get("error.backupEmpty");
                return result;
            }

            result.Success = true;
            result.Message = Localization.Get("msg.backupRestored", restored);
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = Localization.Get("error.restoreFailed", ex.Message);
        }

        return result;
    }

    public List<string> ListBackups()
    {
        if (!Directory.Exists(BackupFolderRoot)) return new List<string>();

        return Directory.GetDirectories(BackupFolderRoot)
            .OrderByDescending(directory => directory)
            .ToList();
    }

    private static void BackupIfExists(string source, string backupDir)
    {
        if (!File.Exists(source)) return;

        var destination = System.IO.Path.Combine(backupDir, System.IO.Path.GetFileName(source));
        File.Copy(source, destination, overwrite: true);
    }

    private static void TrySetReadOnly(string path, bool readOnly)
    {
        if (!File.Exists(path)) return;

        var attributes = File.GetAttributes(path);
        var isReadOnly = (attributes & FileAttributes.ReadOnly) != 0;

        if (readOnly && !isReadOnly)
            File.SetAttributes(path, attributes | FileAttributes.ReadOnly);
        else if (!readOnly && isReadOnly)
            File.SetAttributes(path, attributes & ~FileAttributes.ReadOnly);
    }

    private static void CopyOver(string source, string destination)
    {
        var directory = System.IO.Path.GetDirectoryName(destination);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

        if (File.Exists(destination))
        {
            var attributes = File.GetAttributes(destination);
            if ((attributes & FileAttributes.ReadOnly) != 0)
                File.SetAttributes(destination, attributes & ~FileAttributes.ReadOnly);
        }

        File.Copy(source, destination, overwrite: true);
    }
}
