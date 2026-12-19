namespace UE5MultiGameOptimizer;

partial class LanguageSelectForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblPrompt = new Label();
        panelButtons = new FlowLayoutPanel();
        btnSpanish = new Button();
        btnEnglish = new Button();
        lblNote = new Label();
        panelButtons.SuspendLayout();
        SuspendLayout();
        // 
        // lblPrompt
        // 
        lblPrompt.Dock = DockStyle.Top;
        lblPrompt.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblPrompt.Location = new Point(0, 0);
        lblPrompt.Name = "lblPrompt";
        lblPrompt.Size = new Size(420, 60);
        lblPrompt.TabIndex = 0;
        lblPrompt.Text = "Selecciona un idioma / Select a language";
        lblPrompt.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // panelButtons
        // 
        panelButtons.Controls.Add(btnSpanish);
        panelButtons.Controls.Add(btnEnglish);
        panelButtons.Dock = DockStyle.Fill;
        panelButtons.Location = new Point(0, 60);
        panelButtons.Name = "panelButtons";
        panelButtons.Padding = new Padding(60, 20, 40, 20);
        panelButtons.Size = new Size(420, 80);
        panelButtons.TabIndex = 1;
        panelButtons.WrapContents = false;
        // 
        // btnSpanish
        // 
        btnSpanish.Font = new Font("Segoe UI", 10F);
        btnSpanish.Location = new Point(63, 23);
        btnSpanish.Name = "btnSpanish";
        btnSpanish.Size = new Size(130, 44);
        btnSpanish.TabIndex = 0;
        btnSpanish.Text = "Español";
        btnSpanish.UseVisualStyleBackColor = true;
        btnSpanish.Click += btnSpanish_Click;
        // 
        // btnEnglish
        // 
        btnEnglish.Font = new Font("Segoe UI", 10F);
        btnEnglish.Location = new Point(216, 23);
        btnEnglish.Margin = new Padding(20, 3, 3, 3);
        btnEnglish.Name = "btnEnglish";
        btnEnglish.Size = new Size(130, 44);
        btnEnglish.TabIndex = 1;
        btnEnglish.Text = "English";
        btnEnglish.UseVisualStyleBackColor = true;
        btnEnglish.Click += btnEnglish_Click;
        // 
        // lblNote
        // 
        lblNote.Dock = DockStyle.Bottom;
        lblNote.ForeColor = Color.DimGray;
        lblNote.Location = new Point(0, 140);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(420, 30);
        lblNote.TabIndex = 2;
        lblNote.Text = "You can change it later inside the app / Puedes cambiarlo luego dentro de la app.";
        lblNote.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // LanguageSelectForm
        // 
        AcceptButton = btnSpanish;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(420, 170);
        Controls.Add(panelButtons);
        Controls.Add(lblNote);
        Controls.Add(lblPrompt);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LanguageSelectForm";
        ShowInTaskbar = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Idioma / Language";
        panelButtons.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Label lblPrompt;
    private FlowLayoutPanel panelButtons;
    private Button btnSpanish;
    private Button btnEnglish;
    private Label lblNote;
}
