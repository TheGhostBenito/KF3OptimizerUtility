namespace KF3Optimizer;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using (var lang = new LanguageSelectForm())
        {
            var result = lang.ShowDialog();
            if (result == DialogResult.OK)
            {
                Services.L.Set(lang.SelectedLanguage);
            }
            else
            {
                // Default to Spanish if closed
                Services.L.Set(Services.AppLanguage.ES);
            }
        }

        Application.Run(new Form1());
    }
}
