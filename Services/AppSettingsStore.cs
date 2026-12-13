using KF3Optimizer.Models;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace KF3Optimizer.Services;

/// <summary>
/// Guarda y carga <see cref="AppSettings"/> en LocalAppData para que la configuración
/// sobreviva al cerrar la app y no se mezcle entre juegos.
/// </summary>
public sealed class AppSettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public string SettingsFilePath { get; }

    public AppSettingsStore()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "KF3Optimizer", "settings.json"))
    {
    }

    public AppSettingsStore(string settingsFilePath)
    {
        SettingsFilePath = settingsFilePath;
    }

    public AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsFilePath)) return new AppSettings();

            var json = File.ReadAllText(SettingsFilePath);
            return JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
        }
        catch
        {
            // Si el archivo está corrupto, empezamos con valores por defecto.
            return new AppSettings();
        }
    }

    public void Save(AppSettings settings)
    {
        var directory = Path.GetDirectoryName(SettingsFilePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(settings, JsonOptions);
        var temporaryPath = SettingsFilePath + ".tmp";

        File.WriteAllText(temporaryPath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        File.Move(temporaryPath, SettingsFilePath, overwrite: true);
    }
}
