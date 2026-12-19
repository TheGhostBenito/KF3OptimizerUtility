namespace UE5MultiGameOptimizer;

partial class Form1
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
        root = new TableLayoutPanel();
        top = new TableLayoutPanel();
        _lblGameSelect = new Label();
        _cmbGame = new ComboBox();
        _lblGame = new Label();
        _txtGameDir = new TextBox();
        _btnBrowseGame = new Button();
        _btnDetect = new Button();
        _lblConfig = new Label();
        _txtConfigDir = new TextBox();
        _btnBrowseCfg = new Button();
        _btnOpenCfg = new Button();
        _lblPreset = new Label();
        presetPanel = new FlowLayoutPanel();
        _cmbPreset = new ComboBox();
        _btnApplyPreset = new Button();
        _chkBackup = new CheckBox();
        _lblLang = new Label();
        _cmbLang = new ComboBox();
        _hint = new Label();
        _grid = new DataGridView();
        colApply = new DataGridViewCheckBoxColumn();
        colCategory = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colLevel = new DataGridViewTextBoxColumn();
        colFile = new DataGridViewTextBoxColumn();
        colKey = new DataGridViewTextBoxColumn();
        colDesc = new DataGridViewTextBoxColumn();
        bottom = new TableLayoutPanel();
        actions = new FlowLayoutPanel();
        _btnApply = new Button();
        _btnRefresh = new Button();
        _btnBackupNow = new Button();
        _btnOpenGame = new Button();
        restorePanel = new FlowLayoutPanel();
        _lblBackup = new Label();
        _cmbBackup = new ComboBox();
        _btnRestore = new Button();
        _txtLog = new TextBox();
        _notesBox = new TextBox();
        statusPanel = new Panel();
        _lblStatus = new Label();
        root.SuspendLayout();
        top.SuspendLayout();
        presetPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        bottom.SuspendLayout();
        actions.SuspendLayout();
        restorePanel.SuspendLayout();
        statusPanel.SuspendLayout();
        SuspendLayout();
        // 
        // root
        // 
        root.ColumnCount = 1;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.Controls.Add(top, 0, 0);
        root.Controls.Add(_hint, 0, 1);
        root.Controls.Add(_grid, 0, 2);
        root.Controls.Add(bottom, 0, 3);
        root.Controls.Add(statusPanel, 0, 4);
        root.Dock = DockStyle.Fill;
        root.Location = new Point(0, 0);
        root.Margin = new Padding(0);
        root.Name = "root";
        root.RowCount = 5;
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 152F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        root.Size = new Size(1204, 749);
        root.TabIndex = 0;
        // 
        // top
        // 
        top.ColumnCount = 4;
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        top.Controls.Add(_lblGameSelect, 0, 0);
        top.Controls.Add(_cmbGame, 1, 0);
        top.Controls.Add(_lblGame, 0, 1);
        top.Controls.Add(_txtGameDir, 1, 1);
        top.Controls.Add(_btnBrowseGame, 2, 1);
        top.Controls.Add(_btnDetect, 3, 1);
        top.Controls.Add(_lblConfig, 0, 2);
        top.Controls.Add(_txtConfigDir, 1, 2);
        top.Controls.Add(_btnBrowseCfg, 2, 2);
        top.Controls.Add(_btnOpenCfg, 3, 2);
        top.Controls.Add(_lblPreset, 0, 3);
        top.Controls.Add(presetPanel, 1, 3);
        top.Dock = DockStyle.Fill;
        top.Location = new Point(0, 0);
        top.Margin = new Padding(0);
        top.Name = "top";
        top.Padding = new Padding(10, 10, 10, 0);
        top.RowCount = 4;
        top.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        top.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        top.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        top.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        top.Size = new Size(1204, 152);
        top.TabIndex = 0;
        // 
        // _lblGameSelect
        // 
        _lblGameSelect.Anchor = AnchorStyles.Left;
        _lblGameSelect.AutoSize = true;
        _lblGameSelect.Location = new Point(13, 18);
        _lblGameSelect.Name = "_lblGameSelect";
        _lblGameSelect.Size = new Size(42, 15);
        _lblGameSelect.TabIndex = 10;
        _lblGameSelect.Text = "Juego:";
        // 
        // _cmbGame
        // 
        top.SetColumnSpan(_cmbGame, 3);
        _cmbGame.Dock = DockStyle.Fill;
        _cmbGame.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbGame.FormattingEnabled = true;
        _cmbGame.Location = new Point(163, 13);
        _cmbGame.Name = "_cmbGame";
        _cmbGame.Size = new Size(1028, 23);
        _cmbGame.TabIndex = 11;
        _cmbGame.SelectedIndexChanged += cmbGame_SelectedIndexChanged;
        // 
        // _lblGame
        // 
        _lblGame.Anchor = AnchorStyles.Left;
        _lblGame.AutoSize = true;
        _lblGame.Location = new Point(13, 50);
        _lblGame.Name = "_lblGame";
        _lblGame.Size = new Size(103, 15);
        _lblGame.TabIndex = 0;
        _lblGame.Text = "Carpeta del juego:";
        // 
        // _txtGameDir
        // 
        _txtGameDir.Dock = DockStyle.Fill;
        _txtGameDir.Location = new Point(163, 45);
        _txtGameDir.Name = "_txtGameDir";
        _txtGameDir.Size = new Size(808, 23);
        _txtGameDir.TabIndex = 1;
        // 
        // _btnBrowseGame
        // 
        _btnBrowseGame.Dock = DockStyle.Fill;
        _btnBrowseGame.Location = new Point(977, 45);
        _btnBrowseGame.Name = "_btnBrowseGame";
        _btnBrowseGame.Size = new Size(104, 26);
        _btnBrowseGame.TabIndex = 2;
        _btnBrowseGame.Text = "Examinar...";
        _btnBrowseGame.UseVisualStyleBackColor = true;
        _btnBrowseGame.Click += btnBrowseGame_Click;
        // 
        // _btnDetect
        // 
        _btnDetect.Dock = DockStyle.Fill;
        _btnDetect.Location = new Point(1087, 45);
        _btnDetect.Name = "_btnDetect";
        _btnDetect.Size = new Size(104, 26);
        _btnDetect.TabIndex = 3;
        _btnDetect.Text = "Detectar";
        _btnDetect.UseVisualStyleBackColor = true;
        _btnDetect.Click += btnDetect_Click;
        // 
        // _lblConfig
        // 
        _lblConfig.Anchor = AnchorStyles.Left;
        _lblConfig.AutoSize = true;
        _lblConfig.Location = new Point(13, 82);
        _lblConfig.Name = "_lblConfig";
        _lblConfig.Size = new Size(112, 15);
        _lblConfig.TabIndex = 4;
        _lblConfig.Text = "Carpeta config (ini):";
        // 
        // _txtConfigDir
        // 
        _txtConfigDir.Dock = DockStyle.Fill;
        _txtConfigDir.Location = new Point(163, 77);
        _txtConfigDir.Name = "_txtConfigDir";
        _txtConfigDir.Size = new Size(808, 23);
        _txtConfigDir.TabIndex = 5;
        // 
        // _btnBrowseCfg
        // 
        _btnBrowseCfg.Dock = DockStyle.Fill;
        _btnBrowseCfg.Location = new Point(977, 77);
        _btnBrowseCfg.Name = "_btnBrowseCfg";
        _btnBrowseCfg.Size = new Size(104, 26);
        _btnBrowseCfg.TabIndex = 6;
        _btnBrowseCfg.Text = "Examinar...";
        _btnBrowseCfg.UseVisualStyleBackColor = true;
        _btnBrowseCfg.Click += btnBrowseCfg_Click;
        // 
        // _btnOpenCfg
        // 
        _btnOpenCfg.Dock = DockStyle.Fill;
        _btnOpenCfg.Location = new Point(1087, 77);
        _btnOpenCfg.Name = "_btnOpenCfg";
        _btnOpenCfg.Size = new Size(104, 26);
        _btnOpenCfg.TabIndex = 7;
        _btnOpenCfg.Text = "Abrir carpeta";
        _btnOpenCfg.UseVisualStyleBackColor = true;
        _btnOpenCfg.Click += btnOpenCfg_Click;
        // 
        // _lblPreset
        // 
        _lblPreset.Anchor = AnchorStyles.Left;
        _lblPreset.AutoSize = true;
        _lblPreset.Location = new Point(13, 121);
        _lblPreset.Name = "_lblPreset";
        _lblPreset.Size = new Size(79, 15);
        _lblPreset.TabIndex = 8;
        _lblPreset.Text = "Preset rápido:";
        // 
        // presetPanel
        // 
        top.SetColumnSpan(presetPanel, 3);
        presetPanel.Controls.Add(_cmbPreset);
        presetPanel.Controls.Add(_btnApplyPreset);
        presetPanel.Controls.Add(_chkBackup);
        presetPanel.Controls.Add(_lblLang);
        presetPanel.Controls.Add(_cmbLang);
        presetPanel.Dock = DockStyle.Fill;
        presetPanel.Location = new Point(160, 106);
        presetPanel.Margin = new Padding(0);
        presetPanel.Name = "presetPanel";
        presetPanel.Size = new Size(1034, 46);
        presetPanel.TabIndex = 9;
        presetPanel.WrapContents = false;
        // 
        // _cmbPreset
        // 
        _cmbPreset.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbPreset.FormattingEnabled = true;
        _cmbPreset.Location = new Point(3, 3);
        _cmbPreset.Name = "_cmbPreset";
        _cmbPreset.Size = new Size(280, 23);
        _cmbPreset.TabIndex = 0;
        // 
        // _btnApplyPreset
        // 
        _btnApplyPreset.Location = new Point(289, 3);
        _btnApplyPreset.Name = "_btnApplyPreset";
        _btnApplyPreset.Size = new Size(170, 26);
        _btnApplyPreset.TabIndex = 1;
        _btnApplyPreset.Text = "Aplicar preset a la lista";
        _btnApplyPreset.UseVisualStyleBackColor = true;
        _btnApplyPreset.Click += btnApplyPreset_Click;
        // 
        // _chkBackup
        // 
        _chkBackup.AutoSize = true;
        _chkBackup.Checked = true;
        _chkBackup.CheckState = CheckState.Checked;
        _chkBackup.Location = new Point(465, 3);
        _chkBackup.Name = "_chkBackup";
        _chkBackup.Padding = new Padding(10, 4, 0, 0);
        _chkBackup.Size = new Size(255, 23);
        _chkBackup.TabIndex = 2;
        _chkBackup.Text = "Crear backup automático antes de aplicar";
        _chkBackup.UseVisualStyleBackColor = true;
        // 
        // _lblLang
        // 
        _lblLang.AutoSize = true;
        _lblLang.Location = new Point(726, 0);
        _lblLang.Name = "_lblLang";
        _lblLang.Padding = new Padding(14, 6, 0, 0);
        _lblLang.Size = new Size(61, 21);
        _lblLang.TabIndex = 3;
        _lblLang.Text = "Idioma:";
        // 
        // _cmbLang
        // 
        _cmbLang.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbLang.FormattingEnabled = true;
        _cmbLang.Items.AddRange(new object[] { "Español", "English" });
        _cmbLang.Location = new Point(793, 3);
        _cmbLang.Name = "_cmbLang";
        _cmbLang.Size = new Size(110, 23);
        _cmbLang.TabIndex = 4;
        _cmbLang.SelectedIndexChanged += cmbLang_SelectedIndexChanged;
        // 
        // _hint
        // 
        _hint.AutoEllipsis = true;
        _hint.Dock = DockStyle.Fill;
        _hint.Location = new Point(0, 152);
        _hint.Margin = new Padding(0);
        _hint.Name = "_hint";
        _hint.Padding = new Padding(10, 6, 10, 0);
        _hint.Size = new Size(1204, 28);
        _hint.TabIndex = 1;
        _hint.Text = "Doble clic en una fila para cambiar el nivel del ajuste...";
        // 
        // _grid
        // 
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _grid.Columns.AddRange(new DataGridViewColumn[] { colApply, colCategory, colName, colLevel, colFile, colKey, colDesc });
        _grid.Dock = DockStyle.Fill;
        _grid.Location = new Point(10, 180);
        _grid.Margin = new Padding(10, 0, 10, 6);
        _grid.MinimumSize = new Size(0, 200);
        _grid.MultiSelect = false;
        _grid.Name = "_grid";
        _grid.RowHeadersVisible = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(1184, 367);
        _grid.TabIndex = 2;
        _grid.CellDoubleClick += grid_CellDoubleClick;
        _grid.CellValueChanged += grid_CellValueChanged;
        _grid.CurrentCellDirtyStateChanged += grid_CurrentCellDirtyStateChanged;
        // 
        // colApply
        // 
        colApply.DataPropertyName = "Enabled";
        colApply.FillWeight = 8F;
        colApply.HeaderText = "Aplicar";
        colApply.Name = "colApply";
        // 
        // colCategory
        // 
        colCategory.DataPropertyName = "Category";
        colCategory.FillWeight = 14F;
        colCategory.HeaderText = "Categoría";
        colCategory.Name = "colCategory";
        colCategory.ReadOnly = true;
        // 
        // colName
        // 
        colName.DataPropertyName = "Name";
        colName.FillWeight = 18F;
        colName.HeaderText = "Ajuste";
        colName.Name = "colName";
        colName.ReadOnly = true;
        // 
        // colLevel
        // 
        colLevel.DataPropertyName = "LevelText";
        colLevel.FillWeight = 18F;
        colLevel.HeaderText = "Nivel / valor";
        colLevel.Name = "colLevel";
        colLevel.ReadOnly = true;
        // 
        // colFile
        // 
        colFile.DataPropertyName = "TargetFile";
        colFile.FillWeight = 10F;
        colFile.HeaderText = "Archivo";
        colFile.Name = "colFile";
        colFile.ReadOnly = true;
        // 
        // colKey
        // 
        colKey.DataPropertyName = "IniKey";
        colKey.FillWeight = 18F;
        colKey.HeaderText = "Clave";
        colKey.Name = "colKey";
        colKey.ReadOnly = true;
        // 
        // colDesc
        // 
        colDesc.DataPropertyName = "Description";
        colDesc.FillWeight = 24F;
        colDesc.HeaderText = "Descripción";
        colDesc.Name = "colDesc";
        colDesc.ReadOnly = true;
        // 
        // bottom
        // 
        bottom.ColumnCount = 2;
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        bottom.Controls.Add(actions, 0, 0);
        bottom.Controls.Add(restorePanel, 1, 0);
        bottom.Controls.Add(_txtLog, 0, 1);
        bottom.Controls.Add(_notesBox, 1, 1);
        bottom.Dock = DockStyle.Fill;
        bottom.Location = new Point(0, 553);
        bottom.Margin = new Padding(0);
        bottom.Name = "bottom";
        bottom.Padding = new Padding(10, 0, 10, 0);
        bottom.RowCount = 2;
        bottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        bottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bottom.Size = new Size(1204, 170);
        bottom.TabIndex = 3;
        // 
        // actions
        // 
        actions.Controls.Add(_btnApply);
        actions.Controls.Add(_btnRefresh);
        actions.Controls.Add(_btnBackupNow);
        actions.Controls.Add(_btnOpenGame);
        actions.Dock = DockStyle.Fill;
        actions.Location = new Point(10, 0);
        actions.Margin = new Padding(0);
        actions.Name = "actions";
        actions.Size = new Size(769, 40);
        actions.TabIndex = 0;
        actions.WrapContents = false;
        // 
        // _btnApply
        // 
        _btnApply.BackColor = Color.FromArgb(30, 120, 60);
        _btnApply.FlatStyle = FlatStyle.Flat;
        _btnApply.ForeColor = Color.White;
        _btnApply.Location = new Point(3, 3);
        _btnApply.Name = "_btnApply";
        _btnApply.Size = new Size(220, 32);
        _btnApply.TabIndex = 0;
        _btnApply.Text = "Aplicar cambios seleccionados";
        _btnApply.UseVisualStyleBackColor = false;
        _btnApply.Click += btnApply_Click;
        // 
        // _btnRefresh
        // 
        _btnRefresh.Location = new Point(229, 3);
        _btnRefresh.Name = "_btnRefresh";
        _btnRefresh.Size = new Size(160, 32);
        _btnRefresh.TabIndex = 1;
        _btnRefresh.Text = "Recargar estado actual";
        _btnRefresh.UseVisualStyleBackColor = true;
        _btnRefresh.Click += btnRefresh_Click;
        // 
        // _btnBackupNow
        // 
        _btnBackupNow.Location = new Point(395, 3);
        _btnBackupNow.Name = "_btnBackupNow";
        _btnBackupNow.Size = new Size(150, 32);
        _btnBackupNow.TabIndex = 2;
        _btnBackupNow.Text = "Crear backup ahora";
        _btnBackupNow.UseVisualStyleBackColor = true;
        _btnBackupNow.Click += btnBackupNow_Click;
        // 
        // _btnOpenGame
        // 
        _btnOpenGame.Location = new Point(551, 3);
        _btnOpenGame.Name = "_btnOpenGame";
        _btnOpenGame.Size = new Size(150, 32);
        _btnOpenGame.TabIndex = 3;
        _btnOpenGame.Text = "Abrir carpeta juego";
        _btnOpenGame.UseVisualStyleBackColor = true;
        _btnOpenGame.Click += btnOpenGame_Click;
        // 
        // restorePanel
        // 
        restorePanel.Controls.Add(_lblBackup);
        restorePanel.Controls.Add(_cmbBackup);
        restorePanel.Controls.Add(_btnRestore);
        restorePanel.Dock = DockStyle.Fill;
        restorePanel.Location = new Point(779, 0);
        restorePanel.Margin = new Padding(0);
        restorePanel.Name = "restorePanel";
        restorePanel.Size = new Size(415, 40);
        restorePanel.TabIndex = 1;
        restorePanel.WrapContents = false;
        // 
        // _lblBackup
        // 
        _lblBackup.AutoSize = true;
        _lblBackup.Location = new Point(3, 0);
        _lblBackup.Name = "_lblBackup";
        _lblBackup.Padding = new Padding(0, 8, 0, 0);
        _lblBackup.Size = new Size(49, 23);
        _lblBackup.TabIndex = 0;
        _lblBackup.Text = "Backup:";
        // 
        // _cmbBackup
        // 
        _cmbBackup.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbBackup.FormattingEnabled = true;
        _cmbBackup.Location = new Point(58, 3);
        _cmbBackup.Name = "_cmbBackup";
        _cmbBackup.Size = new Size(260, 23);
        _cmbBackup.TabIndex = 1;
        // 
        // _btnRestore
        // 
        _btnRestore.Location = new Point(324, 3);
        _btnRestore.Name = "_btnRestore";
        _btnRestore.Size = new Size(100, 32);
        _btnRestore.TabIndex = 2;
        _btnRestore.Text = "Restaurar";
        _btnRestore.UseVisualStyleBackColor = true;
        _btnRestore.Click += btnRestore_Click;
        // 
        // _txtLog
        // 
        _txtLog.Dock = DockStyle.Fill;
        _txtLog.Font = new Font("Consolas", 9F);
        _txtLog.Location = new Point(13, 43);
        _txtLog.Multiline = true;
        _txtLog.Name = "_txtLog";
        _txtLog.ReadOnly = true;
        _txtLog.ScrollBars = ScrollBars.Vertical;
        _txtLog.Size = new Size(763, 124);
        _txtLog.TabIndex = 2;
        // 
        // _notesBox
        // 
        _notesBox.BackColor = SystemColors.ControlLightLight;
        _notesBox.Dock = DockStyle.Fill;
        _notesBox.Location = new Point(782, 43);
        _notesBox.Multiline = true;
        _notesBox.Name = "_notesBox";
        _notesBox.ReadOnly = true;
        _notesBox.ScrollBars = ScrollBars.Vertical;
        _notesBox.Size = new Size(409, 124);
        _notesBox.TabIndex = 3;
        // 
        // statusPanel
        // 
        statusPanel.Controls.Add(_lblStatus);
        statusPanel.Dock = DockStyle.Fill;
        statusPanel.Location = new Point(0, 723);
        statusPanel.Margin = new Padding(0);
        statusPanel.Name = "statusPanel";
        statusPanel.Padding = new Padding(10, 4, 10, 0);
        statusPanel.Size = new Size(1204, 26);
        statusPanel.TabIndex = 4;
        // 
        // _lblStatus
        // 
        _lblStatus.AutoEllipsis = true;
        _lblStatus.Dock = DockStyle.Fill;
        _lblStatus.Location = new Point(10, 4);
        _lblStatus.Name = "_lblStatus";
        _lblStatus.Size = new Size(1184, 22);
        _lblStatus.TabIndex = 0;
        _lblStatus.Text = "Listo.";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1204, 749);
        Controls.Add(root);
        MinimumSize = new Size(1100, 720);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "UE5 Multi-Game Optimizer";
        root.ResumeLayout(false);
        top.ResumeLayout(false);
        top.PerformLayout();
        presetPanel.ResumeLayout(false);
        presetPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        bottom.ResumeLayout(false);
        bottom.PerformLayout();
        actions.ResumeLayout(false);
        restorePanel.ResumeLayout(false);
        restorePanel.PerformLayout();
        statusPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel root;
    private TableLayoutPanel top;
    private Label _lblGameSelect;
    private ComboBox _cmbGame;
    private Label _lblGame;
    private TextBox _txtGameDir;
    private Button _btnBrowseGame;
    private Button _btnDetect;
    private Label _lblConfig;
    private TextBox _txtConfigDir;
    private Button _btnBrowseCfg;
    private Button _btnOpenCfg;
    private Label _lblPreset;
    private FlowLayoutPanel presetPanel;
    private ComboBox _cmbPreset;
    private Button _btnApplyPreset;
    private CheckBox _chkBackup;
    private Label _lblLang;
    private ComboBox _cmbLang;
    private Label _hint;
    private DataGridView _grid;
    private DataGridViewCheckBoxColumn colApply;
    private DataGridViewTextBoxColumn colCategory;
    private DataGridViewTextBoxColumn colName;
    private DataGridViewTextBoxColumn colLevel;
    private DataGridViewTextBoxColumn colFile;
    private DataGridViewTextBoxColumn colKey;
    private DataGridViewTextBoxColumn colDesc;
    private TableLayoutPanel bottom;
    private FlowLayoutPanel actions;
    private Button _btnApply;
    private Button _btnRefresh;
    private Button _btnBackupNow;
    private Button _btnOpenGame;
    private FlowLayoutPanel restorePanel;
    private Label _lblBackup;
    private ComboBox _cmbBackup;
    private Button _btnRestore;
    private TextBox _txtLog;
    private TextBox _notesBox;
    private Panel statusPanel;
    private Label _lblStatus;
}
