namespace UE5MultiGameOptimizer;

using UE5MultiGameOptimizer.Services;

public partial class LanguageSelectForm : Form
{
    public AppLanguage SelectedLanguage { get; private set; } = AppLanguage.ES;

    // Constructor sin parámetros requerido por el diseñador de Visual Studio.
    public LanguageSelectForm() : this(AppLanguage.ES)
    {
    }

    public LanguageSelectForm(AppLanguage defaultLanguage)
    {
        InitializeComponent();

        SelectedLanguage = defaultLanguage;

        if (defaultLanguage == AppLanguage.EN)
        {
            AcceptButton = btnEnglish;
            btnEnglish.Select();
        }
        else
        {
            AcceptButton = btnSpanish;
            btnSpanish.Select();
        }
    }

    private void btnSpanish_Click(object? sender, EventArgs e)
    {
        SelectedLanguage = AppLanguage.ES;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnEnglish_Click(object? sender, EventArgs e)
    {
        SelectedLanguage = AppLanguage.EN;
        DialogResult = DialogResult.OK;
        Close();
    }
}
