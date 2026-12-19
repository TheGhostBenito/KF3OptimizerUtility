using System.Text;

namespace UE5MultiGameOptimizer.Services;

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

    public bool SectionExists(string section) => FindSection(section) >= 0;

    public string? Get(string section, string key)
    {
        int sectionIndex = FindSection(section);
        if (sectionIndex < 0) return null;
        int sectionEnd = FindSectionEnd(sectionIndex);
        for (int i = sectionIndex + 1; i < sectionEnd; i++)
        {
            var line = _lines[i];
            if (IsCommentOrEmpty(line)) continue;
            int equalsIndex = line.IndexOf('=');
            if (equalsIndex <= 0) continue;
            var keyName = line.Substring(0, equalsIndex).Trim();
            if (keyName.Equals(key, StringComparison.OrdinalIgnoreCase))
                return line.Substring(equalsIndex + 1).Trim();
        }
        return null;
    }

    public void Set(string section, string key, string value)
    {
        int sectionIndex = FindSection(section);
        if (sectionIndex < 0)
        {
            if (_lines.Count > 0 && !string.IsNullOrWhiteSpace(_lines[^1]))
                _lines.Add("");
            _lines.Add(section);
            _lines.Add($"{key}={value}");
            return;
        }

        int sectionEnd = FindSectionEnd(sectionIndex);
        for (int i = sectionIndex + 1; i < sectionEnd; i++)
        {
            var line = _lines[i];
            if (IsCommentOrEmpty(line)) continue;
            int equalsIndex = line.IndexOf('=');
            if (equalsIndex <= 0) continue;
            var keyName = line.Substring(0, equalsIndex).Trim();
            if (keyName.Equals(key, StringComparison.OrdinalIgnoreCase))
            {
                _lines[i] = $"{key}={value}";
                return;
            }
        }

        // Insert before next section (sectionEnd)
        _lines.Insert(sectionEnd, $"{key}={value}");
    }

    public bool Remove(string section, string key)
    {
        int sectionIndex = FindSection(section);
        if (sectionIndex < 0) return false;
        int sectionEnd = FindSectionEnd(sectionIndex);
        for (int i = sectionIndex + 1; i < sectionEnd; i++)
        {
            var line = _lines[i];
            if (IsCommentOrEmpty(line)) continue;
            int equalsIndex = line.IndexOf('=');
            if (equalsIndex <= 0) continue;
            var keyName = line.Substring(0, equalsIndex).Trim();
            if (keyName.Equals(key, StringComparison.OrdinalIgnoreCase))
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
        var directory = System.IO.Path.GetDirectoryName(target);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

        // If file is read-only, remove attribute temporarily
        if (File.Exists(target))
        {
            var attributes = File.GetAttributes(target);
            if ((attributes & FileAttributes.ReadOnly) != 0)
                File.SetAttributes(target, attributes & ~FileAttributes.ReadOnly);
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
            var trimmedLine = _lines[i].Trim();
            if (trimmedLine.StartsWith("[") && trimmedLine.EndsWith("]"))
                return i;
        }
        return _lines.Count;
    }

    private static bool IsCommentOrEmpty(string line)
    {
        var trimmedLine = line.Trim();
        return trimmedLine.Length == 0 || trimmedLine.StartsWith(";") || trimmedLine.StartsWith("#");
    }
}
