using UE5MultiGameOptimizer.Games;
using UE5MultiGameOptimizer.Services;

namespace UE5MultiGameOptimizer;

static class Program
{
    /// <summary>
    /// Punto de entrada: carga preferencias, pide idioma y abre el perfil de juego guardado.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var settingsStore = new AppSettingsStore();
        var settings = settingsStore.Load();

        using (var languageDialog = new LanguageSelectForm(settings.Language))
        {
            var result = languageDialog.ShowDialog();
            settings.Language = result == DialogResult.OK ? languageDialog.SelectedLanguage : AppLanguage.ES;
        }

        Localization.Set(settings.Language);

        var gameProfile = GameProfileRegistry.FindById(settings.LastGameId) ?? GameProfileRegistry.Default;

        // El selector de juego cierra la ventana y solicita otro perfil; reabrimos con el
        // estado persistido para no perder rutas/presets/selecciones del juego anterior.
        while (true)
        {
            settings.LastGameId = gameProfile.Id;
            settingsStore.Save(settings);

            using var form = new Form1(gameProfile, settings, settingsStore);
            Application.Run(form);

            var requestedProfile = form.RequestedGameProfile;
            if (requestedProfile == null ||
                requestedProfile.Id.Equals(gameProfile.Id, StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            gameProfile = requestedProfile;
        }
    }
}
