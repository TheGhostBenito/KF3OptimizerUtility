using Microsoft.Win32;
using System.Text.RegularExpressions;

namespace UE5MultiGameOptimizer.Services;

/// <summary>
/// Localiza bibliotecas de Steam para poder detectar juegos instalados sin rutas fijas.
/// </summary>
public static class SteamLibraryLocator
{
    public static IEnumerable<string> FindGameDirectories(string gameFolderName)
    {
        foreach (var libraryFolder in GetLibraryFolders())
        {
            var candidate = Path.Combine(libraryFolder, "steamapps", "common", gameFolderName);
            if (Directory.Exists(candidate))
                yield return candidate;
        }
    }

    public static IReadOnlyList<string> GetLibraryFolders()
    {
        var results = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void Add(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;

            var normalized = path.Trim().TrimEnd('\\', '/');
            if (normalized.Length == 0 || !seen.Add(normalized)) return;

            results.Add(normalized);
        }

        foreach (var steamPath in GetSteamInstallPaths())
            Add(steamPath);

        foreach (var steamPath in GetSteamInstallPaths())
        {
            var libraryFoldersFile = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");
            if (!File.Exists(libraryFoldersFile)) continue;

            foreach (var line in File.ReadLines(libraryFoldersFile))
            {
                var match = Regex.Match(line, "\"path\"\\s+\"(?<path>[^\"]+)\"", RegexOptions.IgnoreCase);
                if (match.Success)
                    Add(match.Groups["path"].Value.Replace("\\\\", "\\"));
            }
        }

        foreach (var drive in GetFixedDrives())
        {
            Add(Path.Combine(drive, "SteamLibrary"));
            Add(Path.Combine(drive, "Steam"));
            Add(Path.Combine(drive, "Program Files (x86)", "Steam"));
        }

        return results.Where(Directory.Exists).ToList();
    }

    private static IEnumerable<string> GetSteamInstallPaths()
    {
        var currentUserPath = ReadRegistryValue(Registry.CurrentUser, @"Software\Valve\Steam", "SteamPath");
        if (!string.IsNullOrWhiteSpace(currentUserPath)) yield return currentUserPath;

        var machinePath = ReadRegistryValue(Registry.LocalMachine, @"SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath");
        if (!string.IsNullOrWhiteSpace(machinePath)) yield return machinePath;

        var machine64Path = ReadRegistryValue(Registry.LocalMachine, @"SOFTWARE\Valve\Steam", "InstallPath");
        if (!string.IsNullOrWhiteSpace(machine64Path)) yield return machine64Path;
    }

    private static string? ReadRegistryValue(RegistryKey root, string subKey, string valueName)
    {
        try
        {
            using var key = root.OpenSubKey(subKey);
            return key?.GetValue(valueName) as string;
        }
        catch
        {
            return null;
        }
    }

    private static IEnumerable<string> GetFixedDrives()
    {
        DriveInfo[] drives;
        try
        {
            drives = DriveInfo.GetDrives();
        }
        catch
        {
            yield break;
        }

        foreach (var drive in drives)
        {
            bool isReady;
            try
            {
                isReady = drive.IsReady && drive.DriveType == DriveType.Fixed;
            }
            catch
            {
                isReady = false;
            }

            if (isReady)
                yield return drive.RootDirectory.FullName;
        }
    }
}
