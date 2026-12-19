using UE5MultiGameOptimizer.Models;
using UE5MultiGameOptimizer.Services;

namespace UE5MultiGameOptimizer.Games;

/// <summary>
/// Perfil genérico para un juego Unreal Engine 5 elegido por el usuario.
/// Usa solo tweaks UE5 comunes y detección heurística (no infalible).
/// </summary>
public sealed class CustomUe5Profile : IGameProfile
{
    private const string GameUserSettingsFile = "GameUserSettings.ini";
    private const string EngineIniFile = "Engine.ini";

    public string Id => "custom-ue5";
    public string DisplayName => "Custom UE5 Game";

    public string? DefaultGameDirectory => null;
    public string DefaultConfigDirectory => string.Empty;

    public string GameFolderBrowseDescriptionKey => "browse.game.custom";
    public string ConfigFolderBrowseDescriptionKey => "browse.config.custom";
    public string BackupFolderName => "UE5Optimizer_Custom_Backups";
    public string GameUserSettingsFileName => GameUserSettingsFile;
    public string EngineIniFileName => EngineIniFile;
    public string NoteKey => "notes.custom";
    public bool SupportsEngineIni => true;
    public bool MakeEngineIniReadOnly => true;

    public bool ValidateGameDirectory(string directory)
    {
        // El usuario elige explícitamente la carpeta. La validación real se hace en el
        // GameUserSettings.ini (que debe parecer de Unreal Engine); no bloqueamos aquí
        // layouts de juegos UE5 que no encajan con la heurística Binaries/Content.
        return !string.IsNullOrWhiteSpace(directory) && Directory.Exists(directory);
    }

    public string? DetectGameDirectory() => null;

    public IReadOnlyList<TweakOption> CreateTweaks() => CustomUe5TweakCatalog.CreateDefaults();

    public IReadOnlyList<string> GetEnvironmentProblems(string? gameDirectory, string configDirectory, string gameUserSettingsPath)
    {
        var problems = new List<string>();

        if (string.IsNullOrWhiteSpace(gameDirectory) || !Directory.Exists(gameDirectory))
        {
            problems.Add(Localization.Get("error.gameFolderNotSelected"));
        }

        if (string.IsNullOrWhiteSpace(configDirectory) || !Directory.Exists(configDirectory))
        {
            problems.Add(Localization.Get("error.configFolderMissing", configDirectory ?? ""));
        }
        else if (!File.Exists(gameUserSettingsPath))
        {
            problems.Add(Localization.Get("error.gameUserSettingsMissing",
                Path.GetFileName(gameUserSettingsPath), gameUserSettingsPath));
        }
        else if (!LooksLikeUeConfig(gameUserSettingsPath))
        {
            // Esta es la comprobación de seguridad clave: solo editamos configs UE5 reales.
            problems.Add(Localization.Get("error.customConfigNotUe"));
        }

        // La coincidencia nombre juego <-> nombre proyecto en AppData es solo orientativa:
        // se avisa en el log (Form1.WarnIfCustomConfigMismatch) pero no bloquea, porque
        // muchos juegos UE5 usan nombres de proyecto distintos al nombre comercial.

        return problems;
    }

    private static bool LooksLikeUeConfig(string gameUserSettingsPath)
    {
        try
        {
            var ini = IniFile.Load(gameUserSettingsPath);
            // Señales típicas de Unreal Engine.
            bool hasScalability = ini.SectionExists("[ScalabilityGroups]");
            bool hasUeSection = ini.SectionExists("[/Script/Engine.GameUserSettings]")
                || ini.SectionExists("[/Script/Engine.Engine]");
            return hasScalability || hasUeSection;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Comprueba de forma heurística que el config de AppData parece pertenecer al juego elegido.
    /// </summary>
    public static (bool match, string reasonKey) ConfigLikelyMatchesGame(string gameDirectory, string configDirectory, string gameUserSettingsPath)
    {
        if (!File.Exists(gameUserSettingsPath)) return (false, "error.gameUserSettingsMissingSimple");

        if (!LooksLikeUeConfig(gameUserSettingsPath))
            return (false, "error.customConfigNotUe");

        var projectName = TryGetProjectName(configDirectory, gameUserSettingsPath); // carpeta bajo LocalAppData
        if (string.IsNullOrWhiteSpace(projectName))
            return (true, ""); // no pudimos inferir, no bloqueamos

        var tokens = GetGameTokens(gameDirectory);
        if (tokens.Count == 0)
            return (true, "");

        bool nameMatches = tokens.Any(token => projectName.Contains(token, StringComparison.OrdinalIgnoreCase)
            || token.Contains(projectName, StringComparison.OrdinalIgnoreCase));

        if (nameMatches)
            return (true, "");

        // Sin coincidencia de nombre: bloqueamos con mensaje claro (heurística).
        return (false, "error.customConfigMismatch");
    }

    /// <summary>
    /// Intenta sugerir una carpeta de config en LocalAppData cuyo nombre de proyecto coincida con el juego.
    /// </summary>
    public static string? TryDetectConfigDirectory(string gameDirectory)
    {
        try
        {
            var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrWhiteSpace(local) || !Directory.Exists(local)) return null;

            var tokens = GetGameTokens(gameDirectory);
            if (tokens.Count == 0) return null;

            var candidates = new List<(string path, int score)>();
            foreach (var projectDir in Directory.EnumerateDirectories(local))
            {
                var projectName = new DirectoryInfo(projectDir).Name;
                var cleanProject = new string(projectName.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
                if (cleanProject.Length < 3) continue;

                int score = 0;
                foreach (var token in tokens)
                {
                    if (cleanProject.Equals(token, StringComparison.OrdinalIgnoreCase)) score += 100;
                    else if (cleanProject.Contains(token, StringComparison.OrdinalIgnoreCase) || token.Contains(cleanProject, StringComparison.OrdinalIgnoreCase)) score += 10;
                }
                if (score <= 0) continue;

                foreach (var configDir in CandidateConfigDirs(projectDir))
                {
                    var gus = Path.Combine(configDir, GameUserSettingsFile);
                    if (!File.Exists(gus)) continue;
                    if (!LooksLikeUeConfig(gus)) continue;
                    candidates.Add((configDir, score));
                }
            }

            return candidates
                .OrderByDescending(c => c.score)
                .ThenByDescending(c => File.GetLastWriteTimeUtc(Path.Combine(c.path, GameUserSettingsFile)))
                .Select(c => c.path)
                .FirstOrDefault();
        }
        catch
        {
            return null;
        }
    }

    private static IEnumerable<string> CandidateConfigDirs(string projectDir)
    {
        var savedConfig = Path.Combine(projectDir, "Saved", "Config");
        if (!Directory.Exists(savedConfig)) yield break;

        // Prefer common Windows config folders.
        var preferred = new[] { "Windows", "WindowsClient", "WindowsNoEditor", "WinGDK", "WindowsGDK" };
        foreach (var name in preferred)
        {
            var path = Path.Combine(savedConfig, name);
            if (Directory.Exists(path)) yield return path;
        }

        // Fallback: any direct subfolder under Saved/Config.
        IEnumerable<string> others;
        try { others = Directory.EnumerateDirectories(savedConfig); }
        catch { yield break; }
        foreach (var dir in others)
        {
            var name = new DirectoryInfo(dir).Name;
            if (preferred.Contains(name, StringComparer.OrdinalIgnoreCase)) continue;
            yield return dir;
        }
    }

    private static string? TryGetProjectName(string configDirectory, string gameUserSettingsPath)
    {
        try
        {
            var full = Path.GetFullPath(configDirectory);
            var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (full.StartsWith(local, StringComparison.OrdinalIgnoreCase))
            {
                var relative = full.Substring(local.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var parts = relative.Split(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries);
                // Esperado: <Project>\Saved\Config\Windows...
                var savedIndex = Array.FindIndex(parts, p => p.Equals("Saved", StringComparison.OrdinalIgnoreCase));
                if (savedIndex > 0) return parts[savedIndex - 1];
                if (parts.Length > 0) return parts[0];
            }

            // Fallback: subir desde .../Saved/Config/<Windows...>
            var dir = new DirectoryInfo(full);
            for (int i = 0; i < 6 && dir != null; i++)
            {
                if (dir.Name.Equals("Saved", StringComparison.OrdinalIgnoreCase))
                    return dir.Parent?.Name;
                dir = dir.Parent;
            }
        }
        catch { }
        return null;
    }

    private static List<string> GetGameTokens(string gameDirectory)
    {
        var tokens = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        void AddToken(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return;
            var cleaned = new string(raw.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
            // Ignorar tokens genéricos/cortos que causarían falsos positivos.
            var generic = new HashSet<string> { "game", "win64", "shipping", "client", "windows", "ue5", "unreal", "engine", "binaries", "content" };
            if (cleaned.Length >= 4 && !generic.Contains(cleaned))
                tokens.Add(cleaned);
        }

        AddToken(new DirectoryInfo(gameDirectory).Name);

        foreach (var exe in SafeEnumerateFiles(Path.Combine(gameDirectory, "Binaries", "Win64"), "*-Win64-Shipping.exe").Take(8))
            AddToken(Path.GetFileNameWithoutExtension(exe).Replace("-Win64-Shipping", "", StringComparison.OrdinalIgnoreCase));

        // Si hay una sola subcarpeta con Binaries/Content, usarla como pista.
        try
        {
            var subDirs = Directory.GetDirectories(gameDirectory)
                .Where(d => Directory.Exists(Path.Combine(d, "Binaries")) || Directory.Exists(Path.Combine(d, "Content")))
                .Take(6)
                .ToList();
            if (subDirs.Count == 1)
                AddToken(new DirectoryInfo(subDirs[0]).Name);
        }
        catch { }

        return tokens.ToList();
    }

    private static IEnumerable<string> SafeEnumerateFiles(string dir, string pattern)
    {
        try
        {
            if (!Directory.Exists(dir)) return Array.Empty<string>();
            return Directory.EnumerateFiles(dir, pattern, SearchOption.TopDirectoryOnly);
        }
        catch
        {
            return Array.Empty<string>();
        }
    }
}
