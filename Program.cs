using KF3Optimizer.Games;
using KF3Optimizer.Services;

namespace KF3Optimizer;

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
        settings.LastGameId = gameProfile.Id;
        settingsStore.Save(settings);

        Application.Run(new Form1(gameProfile, settings, settingsStore));
    }
}
