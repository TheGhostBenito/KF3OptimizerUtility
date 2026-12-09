using System.Text;

namespace KF3Optimizer.Services;

public sealed class IniFile
{
    // Preserve original lines for minimal diffs, but we operate by sections/keys.
    private readonly List<string> _lines;
    public string Path { get; }

    public IniFile(string path)
    {
        Path = path;
        _lines = File.Exists(path)
            ? File.ReadAllLines(path).ToList()
            : new List<string>();
    }

    public static IniFile Load(string path) => new IniFile(path);

    public string? Get(string section, string key)
    {
        int secIdx = FindSection(section);
        if (secIdx < 0) return null;
        int end = FindSectionEnd(secIdx);
        for (int i = secIdx + 1; i < end; i++)
        {
            var line = _lines[i];
            if (IsCommentOrEmpty(line)) continue;
            int eq = line.IndexOf('=');
            if (eq <= 0) continue;
            var k = line.Substring(0, eq).Trim();
            if (k.Equals(key, StringComparison.OrdinalIgnoreCase))
                return line.Substring(eq + 1).Trim();
        }
        return null;
    }

    public void Set(string section, string key, string value)
    {
        int secIdx = FindSection(section);
        if (secIdx < 0)
        {
            if (_lines.Count > 0 && !string.IsNullOrWhiteSpace(_lines[^1]))
                _lines.Add("");
            _lines.Add(section);
            _lines.Add($"{key}={value}");
            return;
        }

        int end = FindSectionEnd(secIdx);
        for (int i = secIdx + 1; i < end; i++)
        {
            var line = _lines[i];
            if (IsCommentOrEmpty(line)) continue;
            int eq = line.IndexOf('=');
            if (eq <= 0) continue;
            var k = line.Substring(0, eq).Trim();
            if (k.Equals(key, StringComparison.OrdinalIgnoreCase))
            {
                _lines[i] = $"{key}={value}";
                return;
            }
        }

        // Insert before next section (end)
        _lines.Insert(end, $"{key}={value}");
    }

    public bool Remove(string section, string key)
    {
        int secIdx = FindSection(section);
        if (secIdx < 0) return false;
        int end = FindSectionEnd(secIdx);
        for (int i = secIdx + 1; i < end; i++)
        {
            var line = _lines[i];
            if (IsCommentOrEmpty(line)) continue;
            int eq = line.IndexOf('=');
            if (eq <= 0) continue;
            var k = line.Substring(0, eq).Trim();
            if (k.Equals(key, StringComparison.OrdinalIgnoreCase))
            {
                _lines.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    public void Save(string? path = null)
    {
        var target = path ?? Path;
        var dir = System.IO.Path.GetDirectoryName(target);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

        // If file is read-only, remove attribute temporarily
        if (File.Exists(target))
        {
            var attrs = File.GetAttributes(target);
            if ((attrs & FileAttributes.ReadOnly) != 0)
                File.SetAttributes(target, attrs & ~FileAttributes.ReadOnly);
        }

        File.WriteAllLines(target, _lines, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    private int FindSection(string section)
    {
        for (int i = 0; i < _lines.Count; i++)
        {
            if (_lines[i].Trim().Equals(section, StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return -1;
    }

    private int FindSectionEnd(int sectionIndex)
    {
        for (int i = sectionIndex + 1; i < _lines.Count; i++)
        {
            var t = _lines[i].Trim();
            if (t.StartsWith("[") && t.EndsWith("]"))
                return i;
        }
        return _lines.Count;
    }

    private static bool IsCommentOrEmpty(string line)
    {
        var t = line.Trim();
        return t.Length == 0 || t.StartsWith(";") || t.StartsWith("#");
    }
}
