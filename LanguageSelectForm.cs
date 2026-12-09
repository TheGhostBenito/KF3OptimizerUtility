namespace KF3Optimizer;

using KF3Optimizer.Services;

public partial class LanguageSelectForm : Form
{
    public AppLanguage SelectedLanguage { get; private set; } = AppLanguage.ES;

    public LanguageSelectForm()
    {
        InitializeComponent();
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
