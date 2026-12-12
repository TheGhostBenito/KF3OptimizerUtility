using KF3Optimizer.Models;

namespace KF3Optimizer.Services;

public sealed class GameLocator
{
    public string? GameDir { get; private set; }

    public static string DefaultGameDir => @"F:\SteamLibrary\steamapps\common\Nightfall";
    public static string DefaultConfigDir => System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Nightfall", "Saved", "Config", "WindowsClient");

    public string ConfigDir { get; private set; } = DefaultConfigDir;

    public string GameUserSettingsPath => System.IO.Path.Combine(ConfigDir, "GameUserSettings.ini");
    public string EngineIniPath => System.IO.Path.Combine(ConfigDir, "Engine.ini");

    public bool ValidateGameDir(string dir)
    {
        if (string.IsNullOrWhiteSpace(dir)) return false;
        // Heuristics: Nightfall folder + exe present
        bool hasNightfall = Directory.Exists(System.IO.Path.Combine(dir, "Nightfall"));
        bool hasExe = File.Exists(System.IO.Path.Combine(dir, "start_protected_game.exe")) ||
                      File.Exists(System.IO.Path.Combine(dir, "Nightfall.exe"));
        return Directory.Exists(dir) && (hasNightfall || hasExe);
    }

    public void SetGameDir(string dir)
    {
        if (!ValidateGameDir(dir))
            throw new DirectoryNotFoundException("La carpeta no parece ser la instalación de Killing Floor 3 (Nightfall).");
        GameDir = dir;
        // Config dir is per-user in LocalAppData for UE games, not inside game dir.
        // But we keep a fallback: if a local config exists inside game dir, allow it.
        var localCandidate = System.IO.Path.Combine(dir, "Nightfall", "Saved", "Config", "WindowsClient");
        ConfigDir = Directory.Exists(DefaultConfigDir) ? DefaultConfigDir :
                    (Directory.Exists(localCandidate) ? localCandidate : DefaultConfigDir);
    }

    public void SetConfigDir(string dir)
    {
        if (!Directory.Exists(dir))
            throw new DirectoryNotFoundException("La carpeta de configuración no existe.");
        ConfigDir = dir;
    }

    public (bool ok, List<string> problems) CheckEnvironment()
    {
        var problems = new List<string>();
        if (GameDir == null || !Directory.Exists(GameDir))
            problems.Add("No se ha seleccionado una carpeta de juego válida.");
        else
        {
            if (!File.Exists(System.IO.Path.Combine(GameDir, "start_protected_game.exe")))
                problems.Add("No se encontró start_protected_game.exe (EAC launcher). Verifica el directorio.");
            if (!Directory.Exists(System.IO.Path.Combine(GameDir, "Nightfall")))
                problems.Add("No se encontró la carpeta Nightfall dentro del juego.");
        }

        if (!Directory.Exists(ConfigDir))
            problems.Add($"No existe la carpeta de config: {ConfigDir}");
        if (!File.Exists(GameUserSettingsPath))
            problems.Add($"No se encontró GameUserSettings.ini en: {GameUserSettingsPath}");

        // Engine.ini may not exist yet; that's ok (we can create it)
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
    private readonly GameLocator _locator;
    public OptimizerService(GameLocator locator) { _locator = locator; }

    public string BackupFolderRoot => System.IO.Path.Combine(_locator.ConfigDir, "KF3Optimizer_Backups");

    public ApplyResult Apply(IEnumerable<TweakOption> tweaks, bool makeBackup)
    {
        var result = new ApplyResult();
        var list = tweaks.ToList();
        if (list.Count == 0)
        {
            result.Success = false;
            result.Message = "No hay ajustes para aplicar.";
            return result;
        }

        try
        {
            Directory.CreateDirectory(_locator.ConfigDir);
            if (makeBackup)
            {
                var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var backupDir = System.IO.Path.Combine(BackupFolderRoot, stamp);
                Directory.CreateDirectory(backupDir);
                BackupIfExists(_locator.GameUserSettingsPath, backupDir);
                BackupIfExists(_locator.EngineIniPath, backupDir);
                // also save a manifest
                File.WriteAllText(System.IO.Path.Combine(backupDir, "manifest.txt"),
                    "KF3 Optimizer backup\n" +
                    $"Date: {DateTime.Now:O}\n" +
                    $"ConfigDir: {_locator.ConfigDir}\n" +
                    $"GameDir: {_locator.GameDir}\n");
                result.BackupPath = backupDir;
            }

            var gus = IniFile.Load(_locator.GameUserSettingsPath);
            var eng = IniFile.Load(_locator.EngineIniPath);

            foreach (var t in list)
            {
                if (!t.Enabled) continue; // unchecked = do not touch this key

                var target = t.TargetFile.Equals("Engine", StringComparison.OrdinalIgnoreCase) ? eng : gus;
                var value = t.ValueForLevel != null ? t.ValueForLevel(t.Level) : t.OffValue;
                if (value == null) continue;
                target.Set(t.Section, t.IniKey, value);
                var levelTag = t.SupportsLevels ? $" [{t.Level}]" : "";
                result.Changed.Add($"{t.IniKey}={value}{levelTag} ({System.IO.Path.GetFileName(target.Path)})");
            }

            gus.Save();
            eng.Save();

            // Make Engine.ini read-only to prevent the game from resetting our tweaks when in-game settings are changed.
            try
            {
                TrySetReadOnly(_locator.EngineIniPath, true);
                result.Changed.Add("Engine.ini marcado como Solo lectura (evita que el juego lo reinicie)");
            }
            catch (Exception exRo)
            {
                result.Warnings.Add("No se pudo marcar Engine.ini como Solo lectura: " + exRo.Message);
            }

            result.Success = true;
            result.Message = $"Aplicado correctamente. {result.Changed.Count} cambios escritos.";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = "Error al aplicar: " + ex.Message;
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
                result.Message = "La carpeta de backup no existe.";
                return result;
            }

            var gus = System.IO.Path.Combine(backupDir, "GameUserSettings.ini");
            var eng = System.IO.Path.Combine(backupDir, "Engine.ini");
            int restored = 0;
            if (File.Exists(gus)) { CopyOver(gus, _locator.GameUserSettingsPath); restored++; result.Changed.Add("GameUserSettings.ini restaurado"); }
            if (File.Exists(eng)) { CopyOver(eng, _locator.EngineIniPath); restored++; result.Changed.Add("Engine.ini restaurado"); TrySetReadOnly(_locator.EngineIniPath, true); result.Changed.Add("Engine.ini marcado como Solo lectura"); }

            if (restored == 0)
            {
                result.Success = false;
                result.Message = "El backup no contiene archivos .ini para restaurar.";
                return result;
            }

            result.Success = true;
            result.Message = $"Backup restaurado ({restored} archivo/s).";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = "Error al restaurar: " + ex.Message;
        }
        return result;
    }

    public List<string> ListBackups()
    {
        if (!Directory.Exists(BackupFolderRoot)) return new List<string>();
        return Directory.GetDirectories(BackupFolderRoot)
            .OrderByDescending(d => d)
            .ToList();
    }

    private static void BackupIfExists(string source, string backupDir)
    {
        if (!File.Exists(source)) return;
        var dest = System.IO.Path.Combine(backupDir, System.IO.Path.GetFileName(source));
        File.Copy(source, dest, overwrite: true);
    }

    private static void TrySetReadOnly(string path, bool readOnly)
    {
        if (!File.Exists(path)) return;
        var attrs = File.GetAttributes(path);
        var isReadOnly = (attrs & FileAttributes.ReadOnly) != 0;
        if (readOnly && !isReadOnly) File.SetAttributes(path, attrs | FileAttributes.ReadOnly);
        else if (!readOnly && isReadOnly) File.SetAttributes(path, attrs & ~FileAttributes.ReadOnly);
    }

    private static void CopyOver(string source, string dest)
    {
        var dir = System.IO.Path.GetDirectoryName(dest);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        if (File.Exists(dest))
        {
            var attrs = File.GetAttributes(dest);
            if ((attrs & FileAttributes.ReadOnly) != 0)
                File.SetAttributes(dest, attrs & ~FileAttributes.ReadOnly);
        }
        File.Copy(source, dest, overwrite: true);
    }
}
