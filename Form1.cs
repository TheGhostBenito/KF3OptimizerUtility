using UE5MultiGameOptimizer.Games;
using UE5MultiGameOptimizer.Models;
using UE5MultiGameOptimizer.Services;
using System.Diagnostics;

namespace UE5MultiGameOptimizer;

public partial class Form1 : Form
{
    private readonly IGameProfile _gameProfile;
    private readonly AppSettings _appSettings;
    private readonly AppSettingsStore _settingsStore;
    private readonly GameSettings _gameSettings;
    private readonly GameLocator _gameLocator;
    private readonly OptimizerService _optimizerService;

    private List<TweakOption> _tweaks = new();
    private bool _updatingLanguage;
    private bool _updatingGameSelector;
    private bool _suppressPersistence;

    /// <summary>
    /// Perfil solicitado desde el selector de juego. Program lo usa para reabrir la ventana
    /// con el perfil nuevo sin perder el estado guardado del juego anterior.
    /// </summary>
    public IGameProfile? RequestedGameProfile { get; private set; }

    // Constructor sin parámetros requerido por el diseñador de Visual Studio.
    public Form1() : this(GameProfileRegistry.Default, new AppSettings(), new AppSettingsStore())
    {
    }

    public Form1(IGameProfile gameProfile, AppSettings appSettings, AppSettingsStore settingsStore)
    {
        InitializeComponent();

        _gameProfile = gameProfile;
        _appSettings = appSettings;
        _settingsStore = settingsStore;
        _gameSettings = appSettings.GetOrCreateGame(gameProfile.Id);
        _gameSettings.Tweaks ??= new Dictionary<string, TweakState>();
        _gameLocator = new GameLocator(gameProfile);
        _optimizerService = new OptimizerService(_gameLocator);

        _txtGameDir.Text = _gameSettings.GameDirectory ?? _gameProfile.DefaultGameDirectory ?? "";
        _txtConfigDir.Text = string.IsNullOrWhiteSpace(_gameSettings.ConfigDirectory)
            ? gameProfile.DefaultConfigDirectory
            : _gameSettings.ConfigDirectory;
        _chkBackup.Checked = _gameSettings.CreateBackupBeforeApply;

        InitializeGameSelector();
        bool isFirstRunForThisGame = _gameSettings.Tweaks.Count == 0;

        LoadTweaks();
        ApplyLanguage();
        RestoreSavedPresetSelection();
        InitializeLocation(loadCurrentState: isFirstRunForThisGame);

        FormClosing += Form1_FormClosing;
    }

    // Designer event handlers
    private void btnBrowseGame_Click(object? sender, EventArgs e) => BrowseGame();
    private void btnDetect_Click(object? sender, EventArgs e) => DetectGameLocation();
    private void btnBrowseCfg_Click(object? sender, EventArgs e) => BrowseConfig();
    private void btnOpenCfg_Click(object? sender, EventArgs e) => OpenConfigFolder();
    private void btnApplyPreset_Click(object? sender, EventArgs e) => ApplyPresetToList();
    private void btnApply_Click(object? sender, EventArgs e) => ApplySelected();
    private void btnRefresh_Click(object? sender, EventArgs e) => RefreshCurrentState();
    private void btnBackupNow_Click(object? sender, EventArgs e) => BackupNow();
    private void btnOpenGame_Click(object? sender, EventArgs e) => OpenGameFolder();
    private void btnRestore_Click(object? sender, EventArgs e) => RestoreSelectedBackup();
    private void cmbLang_SelectedIndexChanged(object? sender, EventArgs e) => ChangeLanguageFromUi();
    private void cmbGame_SelectedIndexChanged(object? sender, EventArgs e) => ChangeGameFromUi();
    private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) => Grid_CellDoubleClick(sender, e);
    private void grid_CellValueChanged(object? sender, DataGridViewCellEventArgs e) => Grid_CellValueChanged(sender, e);

    private void InitializeGameSelector()
    {
        _updatingGameSelector = true;
        try
        {
            _cmbGame.DataSource = null;
            _cmbGame.DataSource = GameProfileRegistry.All.ToList();
            _cmbGame.DisplayMember = nameof(IGameProfile.DisplayName);
            _cmbGame.ValueMember = nameof(IGameProfile.Id);
            _cmbGame.SelectedItem = GameProfileRegistry.All
                .FirstOrDefault(profile => profile.Id.Equals(_gameProfile.Id, StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            _updatingGameSelector = false;
        }
    }

    private void ChangeGameFromUi()
    {
        if (_updatingGameSelector) return;
        if (_cmbGame.SelectedItem is not IGameProfile selected) return;
        if (selected.Id.Equals(_gameProfile.Id, StringComparison.OrdinalIgnoreCase)) return;

        // Guarda selección/rutas/preset del juego actual y deja que Program reabra la
        // ventana con el perfil nuevo. El estado del juego anterior no se toca.
        PersistSettings();
        RequestedGameProfile = selected;
        Close();
    }

    private void grid_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (_grid.IsCurrentCellDirty) _grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    private void ChangeLanguageFromUi()
    {
        if (_updatingLanguage) return;

        var language = _cmbLang.SelectedIndex == 1 ? AppLanguage.EN : AppLanguage.ES;
        if (language == Localization.Current) return;

        Localization.Set(language);
        ApplyLanguage();
        PersistSettings();
    }

    private void ApplyLanguage()
    {
        _updatingLanguage = true;

        Text = string.Format(Localization.Get("app.titleFormat"), AppInfo.Name, _gameProfile.DisplayName);

        _lblGame.Text = Localization.Get("ui.gameFolder");
        _lblGameSelect.Text = Localization.Get("ui.gameSelect");
        _lblConfig.Text = Localization.Get("ui.configFolder");
        _btnBrowseGame.Text = Localization.Get("ui.browse");
        _btnBrowseCfg.Text = Localization.Get("ui.browse");
        _btnDetect.Text = Localization.Get("ui.detect");
        _btnOpenCfg.Text = Localization.Get("ui.openFolder");
        _lblPreset.Text = Localization.Get("ui.preset");
        _btnApplyPreset.Text = Localization.Get("ui.applyPreset");
        _chkBackup.Text = Localization.Get("ui.backupAuto");
        _lblLang.Text = Localization.Get("lang.menu");
        _hint.Text = Localization.Get("ui.hint");
        _btnApply.Text = Localization.Get("ui.apply");
        _btnRefresh.Text = Localization.Get("ui.reload");
        _btnOpenGame.Text = Localization.Get("ui.openGame");
        _btnBackupNow.Text = Localization.Get("ui.backupNow");
        _lblBackup.Text = Localization.Get("ui.backupLabel");
        _btnRestore.Text = Localization.Get("ui.restore");
        _notesBox.Text = Localization.Get(_gameProfile.NoteKey);
        _lblStatus.Text = Localization.Get("ui.status.ready");

        // grid headers
        if (_grid.Columns["colApply"] is { } applyColumn) applyColumn.HeaderText = Localization.Get("grid.apply");
        if (_grid.Columns["colCategory"] is { } categoryColumn) categoryColumn.HeaderText = Localization.Get("grid.category");
        if (_grid.Columns["colName"] is { } nameColumn) nameColumn.HeaderText = Localization.Get("grid.tweak");
        if (_grid.Columns["colLevel"] is { } levelColumn) levelColumn.HeaderText = Localization.Get("grid.level");
        if (_grid.Columns["colFile"] is { } fileColumn) fileColumn.HeaderText = Localization.Get("grid.file");
        if (_grid.Columns["colKey"] is { } keyColumn) keyColumn.HeaderText = Localization.Get("grid.key");
        if (_grid.Columns["colDesc"] is { } descriptionColumn) descriptionColumn.HeaderText = Localization.Get("grid.desc");

        // preset items (preserve index)
        var presetIndex = _cmbPreset.SelectedIndex < 0 ? _gameSettings.SelectedPresetIndex : _cmbPreset.SelectedIndex;
        _cmbPreset.Items.Clear();
        _cmbPreset.Items.Add(Localization.Get("preset.custom"));
        _cmbPreset.Items.Add(Localization.Get("preset.max"));
        _cmbPreset.Items.Add(Localization.Get("preset.balanced"));
        _cmbPreset.Items.Add(Localization.Get("preset.conservative"));
        _cmbPreset.Items.Add(Localization.Get("preset.revert"));
        _cmbPreset.SelectedIndex = Math.Clamp(presetIndex, 0, _cmbPreset.Items.Count - 1);

        _cmbLang.SelectedIndex = Localization.Current == AppLanguage.EN ? 1 : 0;
        _updatingLanguage = false;

        RefreshRowsFromModels();
    }

    private void LoadTweaks()
    {
        _tweaks = _gameProfile.CreateTweaks().ToList();
        ApplySavedTweakStates();
        BindGrid();
        RefreshBackups();

        Log(Localization.Get("log.profileLoaded", _gameProfile.DisplayName));
        if (string.IsNullOrWhiteSpace(_txtGameDir.Text))
            Log(Localization.Get("log.noGameFolderSelected"));
        Log(Localization.Get("log.defaultConfig") + _gameProfile.DefaultConfigDirectory);
        Log(Localization.Get("log.closeGame"));
    }

    private void ApplySavedTweakStates()
    {
        foreach (var tweak in _tweaks)
        {
            if (!_gameSettings.Tweaks.TryGetValue(tweak.Key, out var state)) continue;

            tweak.Enabled = state.Enabled;
            if (Enum.IsDefined(typeof(OptimizationLevel), state.Level))
                tweak.Level = state.Level;
        }
    }

    private void RestoreSavedPresetSelection()
    {
        if (_cmbPreset.Items.Count == 0) return;

        var presetIndex = Math.Clamp(_gameSettings.SelectedPresetIndex, 0, _cmbPreset.Items.Count - 1);

        _suppressPersistence = true;
        try
        {
            _cmbPreset.SelectedIndex = presetIndex;
        }
        finally
        {
            _suppressPersistence = false;
        }
    }

    private void BindGrid()
    {
        _suppressPersistence = true;
        try
        {
            _grid.DataSource = null;
            _grid.DataSource = _tweaks.Select(tweak => new TweakGridRow(tweak)).ToList();
        }
        finally
        {
            _suppressPersistence = false;
        }
    }

    private void RefreshRowsFromModels()
    {
        if (_tweaks.Count == 0) return;

        var scroll = _grid.FirstDisplayedScrollingRowIndex;
        var selectedKey = (_grid.CurrentRow?.DataBoundItem as TweakGridRow)?.Model.Key;
        BindGrid();

        if (scroll >= 0 && scroll < _grid.RowCount)
        {
            try { _grid.FirstDisplayedScrollingRowIndex = scroll; } catch { }
        }

        if (selectedKey != null)
        {
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.DataBoundItem is TweakGridRow gridRow && gridRow.Model.Key == selectedKey)
                {
                    row.Selected = true;
                    try { _grid.CurrentCell = row.Cells[0]; } catch { }
                    break;
                }
            }
        }
    }

    private void InitializeLocation(bool loadCurrentState)
    {
        try
        {
            var gameDir = _txtGameDir.Text.Trim();
            if (!string.IsNullOrWhiteSpace(gameDir) && _gameLocator.ValidateGameDir(gameDir))
                _gameLocator.SetGameDir(gameDir);

            var configDir = _txtConfigDir.Text.Trim();
            if (string.IsNullOrWhiteSpace(configDir) || !Directory.Exists(configDir))
            {
                configDir = _gameProfile.DefaultConfigDirectory;
                _txtConfigDir.Text = configDir;
            }

            if (Directory.Exists(configDir))
                _gameLocator.SetConfigDir(configDir);

            if (_gameProfile.Id == "custom-ue5")
                WarnIfCustomConfigMismatch();

            _lblStatus.Text = string.Format(Localization.Get("status.gameConfig"),
                _gameLocator.GameDir ?? Localization.Get("status.noGame"),
                _gameLocator.ConfigDir);

            RefreshBackups();

            if (loadCurrentState)
                RefreshCurrentState();
            else
                PersistSettings();
        }
        catch (Exception ex)
        {
            Log(Localization.Get("log.detectError") + ex.Message);
        }
    }

    /// <summary>
    /// Aviso orientativo para el perfil custom: el nombre del proyecto en AppData no siempre
    /// coincide con el nombre comercial del juego. No bloquea la aplicación de tweaks.
    /// </summary>
    private void WarnIfCustomConfigMismatch()
    {
        try
        {
            var gameDir = _txtGameDir.Text.Trim();
            var configDir = _txtConfigDir.Text.Trim();
            if (!Directory.Exists(gameDir) || !Directory.Exists(configDir)) return;

            var gameUserSettings = Path.Combine(configDir, _gameProfile.GameUserSettingsFileName);
            if (!File.Exists(gameUserSettings)) return;

            var (match, reasonKey) = CustomUe5Profile.ConfigLikelyMatchesGame(gameDir, configDir, gameUserSettings);
            if (!match && reasonKey == "error.customConfigMismatch")
                Log("[!] " + Localization.Get(reasonKey));
        }
        catch
        {
            // El aviso es best-effort; no debe impedir usar el perfil.
        }
    }

    private void DetectGameLocation()
    {
        try
        {
            var detectedGameDir = _gameProfile.DetectGameDirectory();
            if (!string.IsNullOrWhiteSpace(detectedGameDir))
            {
                _txtGameDir.Text = detectedGameDir;
                _gameLocator.SetGameDir(detectedGameDir);
                Log(Localization.Get("log.gameDetected") + detectedGameDir);
            }
            else
            {
                Log(Localization.Get("log.gameDetectNotFound"));
            }

            // Para perfil custom (o si falta config), intentar detectar config UE5 en LocalAppData.
            if (string.IsNullOrWhiteSpace(_txtConfigDir.Text.Trim()) || !Directory.Exists(_txtConfigDir.Text.Trim()))
            {
                var gameDir = _txtGameDir.Text.Trim();
                if (!string.IsNullOrWhiteSpace(gameDir) && Directory.Exists(gameDir))
                {
                    var detectedConfig = CustomUe5Profile.TryDetectConfigDirectory(gameDir);
                    if (!string.IsNullOrWhiteSpace(detectedConfig))
                    {
                        _txtConfigDir.Text = detectedConfig;
                        Log(Localization.Get("log.configDetected") + detectedConfig);
                    }
                }
            }

            InitializeLocation(loadCurrentState: true);
        }
        catch (Exception ex)
        {
            Log(Localization.Get("log.detectError") + ex.Message);
        }
    }

    private void BrowseGame()
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = Localization.Get(_gameProfile.GameFolderBrowseDescriptionKey),
            UseDescriptionForTitle = true,
            SelectedPath = _txtGameDir.Text
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        _txtGameDir.Text = dialog.SelectedPath;

        try
        {
            _gameLocator.SetGameDir(dialog.SelectedPath);

            if (string.IsNullOrWhiteSpace(_txtConfigDir.Text) || !Directory.Exists(_txtConfigDir.Text.Trim()))
            {
                _txtConfigDir.Text = _gameProfile.DefaultConfigDirectory;

                // Para perfil custom, intentar auto-detectar la config UE5 en LocalAppData.
                if ((string.IsNullOrWhiteSpace(_txtConfigDir.Text) || !Directory.Exists(_txtConfigDir.Text.Trim()))
                    && _gameProfile.Id == "custom-ue5")
                {
                    var detectedConfig = CustomUe5Profile.TryDetectConfigDirectory(dialog.SelectedPath);
                    if (!string.IsNullOrWhiteSpace(detectedConfig))
                    {
                        _txtConfigDir.Text = detectedConfig;
                        Log(Localization.Get("log.configDetected") + detectedConfig);
                    }
                }
            }

            if (Directory.Exists(_txtConfigDir.Text.Trim()))
                _gameLocator.SetConfigDir(_txtConfigDir.Text.Trim());

            Log(Localization.Get("log.gameSet") + dialog.SelectedPath);
            RefreshBackups();
            PersistSettings();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, Localization.Get("log.invalidFolder"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BrowseConfig()
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = Localization.Get(_gameProfile.ConfigFolderBrowseDescriptionKey),
            UseDescriptionForTitle = true,
            SelectedPath = _txtConfigDir.Text
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        _txtConfigDir.Text = dialog.SelectedPath;

        try
        {
            _gameLocator.SetConfigDir(dialog.SelectedPath);
            Log(Localization.Get("log.configSet") + dialog.SelectedPath);
            if (_gameProfile.Id == "custom-ue5")
                WarnIfCustomConfigMismatch();
            RefreshBackups();
            PersistSettings();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, Localization.Get("log.invalidFolder"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OpenConfigFolder()
    {
        var path = _txtConfigDir.Text.Trim();
        if (Directory.Exists(path))
            Process.Start(new ProcessStartInfo("explorer.exe", path) { UseShellExecute = true });
        else
            MessageBox.Show(this, Localization.Get("msg.folderNotFound") + path);
    }

    private void OpenGameFolder()
    {
        var path = _txtGameDir.Text.Trim();
        if (Directory.Exists(path))
            Process.Start(new ProcessStartInfo("explorer.exe", path) { UseShellExecute = true });
        else
            MessageBox.Show(this, Localization.Get("msg.folderNotFound") + path);
    }

    private void ApplyPresetToList()
    {
        var preset = _cmbPreset.SelectedIndex;

        foreach (var tweak in _tweaks)
        {
            switch (preset)
            {
                case 0: // custom
                    break;
                case 1: // max performance
                    ApplyMaxPerformancePreset(tweak);
                    break;
                case 2: // balanced
                    ApplyBalancedPreset(tweak);
                    break;
                case 3: // conservative
                    ApplyConservativePreset(tweak);
                    break;
                case 4: // revert
                    tweak.Enabled = true;
                    tweak.Level = OptimizationLevel.Off;
                    break;
            }
        }

        RefreshRowsFromModels();
        Log(Localization.Get("log.presetApplied"));
        PersistSettings();
    }

    private static void ApplyMaxPerformancePreset(TweakOption tweak)
    {
        if (tweak.Key == "sg.ViewDistanceQuality") { tweak.Enabled = true; tweak.Level = OptimizationLevel.Conservative; return; } // 2
        if (tweak.Key == "sg.TextureQuality") { tweak.Enabled = true; tweak.Level = OptimizationLevel.Balanced; return; } // 2
        if (tweak.Key == "gus.FrameRateLimit") { tweak.Enabled = false; tweak.Level = OptimizationLevel.Off; return; }
        if (tweak.Key == "eng.r.OneFrameThreadLag" || tweak.Key == "eng.r.FinishCurrentFrame") { tweak.Enabled = false; tweak.Level = OptimizationLevel.Off; return; }
        if (tweak.Key == "eng.r.Streaming.PoolSize") { tweak.Enabled = true; tweak.Level = OptimizationLevel.Balanced; return; }
        if (tweak.Key == "eng.r.Streaming.MipBias") { tweak.Enabled = false; tweak.Level = OptimizationLevel.Off; return; }
        // Nuclear shadow toggles: only manual (they remove all dynamic/character shadows and may look broken).
        if (tweak.Key == "eng.r.DynamicShadows" || tweak.Key == "eng.r.ShadowQuality") { tweak.Enabled = false; tweak.Level = OptimizationLevel.Off; return; }

        tweak.Enabled = tweak.EnabledByDefault || tweak.Category.Contains("Post-proceso") || tweak.Category.Contains("Sombras") || tweak.Category.Contains("Reflejos") || tweak.Category.Contains("Efectos") || tweak.Category.Contains("Streaming");
        tweak.Level = tweak.SupportsLevels ? OptimizationLevel.Ultra : tweak.Level;

        if (tweak.Key == "eng.r.Fog") { tweak.Enabled = false; tweak.Level = OptimizationLevel.Off; }
    }

    private static void ApplyBalancedPreset(TweakOption tweak)
    {
        if (tweak.Key == "sg.ViewDistanceQuality") { tweak.Enabled = true; tweak.Level = OptimizationLevel.Off; return; }
        if (tweak.Key == "sg.TextureQuality") { tweak.Enabled = true; tweak.Level = OptimizationLevel.Off; return; }
        if (tweak.Key == "gus.FrameRateLimit") { tweak.Enabled = false; tweak.Level = OptimizationLevel.Off; return; }
        if (tweak.Key.StartsWith("eng.r.MotionBlur") || tweak.Key.Contains("DepthOfField") || tweak.Key.Contains("LensFlare") || tweak.Key.Contains("FilmGrain") || tweak.Key.Contains("Chromatic") || tweak.Key.Contains("SceneColorFringe"))
        {
            tweak.Enabled = true;
            tweak.Level = OptimizationLevel.Ultra;
            return;
        }
        if (tweak.Category.Contains("Streaming")) { tweak.Enabled = true; tweak.Level = OptimizationLevel.Balanced; return; }
        // Nuclear/experimental shadow toggles: never auto-enable on Balanced.
        if (tweak.Key == "eng.r.DynamicShadows" || tweak.Key == "eng.r.ShadowQuality") { tweak.Enabled = false; tweak.Level = OptimizationLevel.Off; return; }

        tweak.Enabled = true;
        tweak.Level = tweak.SupportsLevels ? OptimizationLevel.Balanced : tweak.Level;

        if (tweak.Key == "eng.r.MaxAnisotropy") { tweak.Enabled = false; tweak.Level = OptimizationLevel.Off; }
        if (tweak.Key == "eng.r.OneFrameThreadLag" || tweak.Key == "eng.r.FinishCurrentFrame") { tweak.Enabled = false; tweak.Level = OptimizationLevel.Off; }
        if (tweak.Key == "eng.r.Streaming.MipBias") { tweak.Enabled = false; tweak.Level = OptimizationLevel.Off; }
    }

    private static void ApplyConservativePreset(TweakOption tweak)
    {
        bool isStutter = tweak.Category.Contains("Streaming") || tweak.Key == "eng.r.DisableDistortion";
        bool isAnnoying = tweak.Key.Contains("MotionBlur") || tweak.Key.Contains("DepthOfField") || tweak.Key.Contains("LensFlare") || tweak.Key.Contains("SceneColorFringe") || tweak.Key.Contains("Chromatic") || tweak.Key.Contains("FilmGrain") || tweak.Key == "eng.r.Tonemapper.GrainQuantization";
        bool isDynamicResolution = tweak.Key == "gus.bUseDynamicResolution";

        tweak.Enabled = isStutter || isAnnoying || isDynamicResolution;
        tweak.Level = tweak.SupportsLevels ? OptimizationLevel.Conservative : OptimizationLevel.Ultra;

        if (tweak.Key == "eng.r.Streaming.PoolSize") { tweak.Enabled = true; tweak.Level = OptimizationLevel.Balanced; }
        if (tweak.Key == "eng.r.Streaming.LimitPoolSizeToVRAM") { tweak.Enabled = true; tweak.Level = OptimizationLevel.Ultra; }
    }

    private void ApplySelected()
    {
        try
        {
            SyncFromGrid();
            EnsureLocator();

            var (ok, problems) = _gameLocator.CheckEnvironment();
            if (!ok && problems.Count > 0)
            {
                MessageBox.Show(this, Localization.Get("msg.reviewBefore") + string.Join("\n- ", problems),
                    Localization.Get("msg.missingReq"), MessageBoxButtons.OK, MessageBoxIcon.Warning);

                foreach (var problem in problems) Log("[!] " + problem);
                return;
            }

            var confirm = MessageBox.Show(this,
                string.Format(Localization.Get("msg.confirmApply"),
                    _gameLocator.GameUserSettingsPath,
                    _gameProfile.SupportsEngineIni ? _gameLocator.EngineIniPath : Localization.Get("status.engineNotUsed"),
                    _gameProfile.DisplayName),
                Localization.Get("msg.confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            var result = _optimizerService.Apply(_tweaks, _chkBackup.Checked);

            foreach (var change in result.Changed) Log("[OK] " + change);
            foreach (var warning in result.Warnings) Log("[WARN] " + warning);
            Log(result.Message);
            if (result.BackupPath != null) Log("Backup: " + result.BackupPath);

            _lblStatus.Text = result.Message;
            RefreshBackups();
            PersistSettings();

            MessageBox.Show(this, result.Message + (result.BackupPath != null ? "\n\nBackup: " + result.BackupPath : ""),
                result.Success ? Localization.Get("msg.done") : Localization.Get("msg.error"),
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            Log(Localization.Get("log.error") + ex);
            MessageBox.Show(this, ex.Message, Localization.Get("msg.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BackupNow()
    {
        try
        {
            EnsureLocator();

            if (!Directory.Exists(_gameLocator.ConfigDir))
            {
                MessageBox.Show(this, Localization.Get("msg.configNotFound") + _gameLocator.ConfigDir);
                return;
            }

            var backupDir = _optimizerService.CreateBackup();

            Log(Localization.Get("log.backupCreated") + backupDir);
            RefreshBackups();
            MessageBox.Show(this, Localization.Get("msg.backupCreated") + backupDir, Localization.Get("msg.backup"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, Localization.Get("msg.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshBackups()
    {
        _cmbBackup.Items.Clear();

        foreach (var backup in _optimizerService.ListBackups())
            _cmbBackup.Items.Add(backup);

        if (_cmbBackup.Items.Count > 0)
            _cmbBackup.SelectedIndex = 0;
    }

    private void RestoreSelectedBackup()
    {
        try
        {
            EnsureLocator();

            if (_cmbBackup.SelectedItem is not string path)
            {
                MessageBox.Show(this, Localization.Get("msg.noBackup"));
                return;
            }

            var confirm = MessageBox.Show(this,
                string.Format(Localization.Get("msg.confirmRestore"), path),
                Localization.Get("msg.restoreTitle"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            var result = _optimizerService.RestoreBackup(path);

            foreach (var change in result.Changed) Log("[OK] " + change);
            Log(result.Message);

            MessageBox.Show(this, result.Message,
                result.Success ? Localization.Get("msg.restored") : Localization.Get("msg.error"),
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, Localization.Get("msg.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshCurrentState()
    {
        try
        {
            EnsureLocator();

            var gameUserSettings = IniFile.Load(_gameLocator.GameUserSettingsPath);
            IniFile? engineIni = _gameProfile.SupportsEngineIni
                ? IniFile.Load(_gameLocator.EngineIniPath)
                : null;
            int found = 0;

            foreach (var tweak in _tweaks)
            {
                var target = tweak.TargetFile.Equals("Engine", StringComparison.OrdinalIgnoreCase)
                    ? engineIni
                    : gameUserSettings;
                if (target == null) continue;

                var value = target.Get(tweak.Section, tweak.IniKey);

                if (value != null)
                {
                    found++;
                    tweak.Enabled = true;
                    tweak.Level = InferLevel(tweak, value);
                }
            }

            RefreshRowsFromModels();
            Log(string.Format(Localization.Get("log.stateRead"), found));
            _lblStatus.Text = string.Format(Localization.Get("status.read"), found);
            PersistSettings();
        }
        catch (Exception ex)
        {
            Log(Localization.Get("log.stateReadFail") + ex.Message);
        }
    }

    private static OptimizationLevel InferLevel(TweakOption tweak, string value)
    {
        if (!tweak.SupportsLevels || tweak.ValueForLevel == null)
        {
            if (string.Equals(value, tweak.OffValue, StringComparison.OrdinalIgnoreCase)) return OptimizationLevel.Off;
            return OptimizationLevel.Ultra;
        }

        foreach (OptimizationLevel level in Enum.GetValues(typeof(OptimizationLevel)))
        {
            var levelValue = tweak.ValueForLevel(level);
            if (string.Equals(levelValue?.Trim(), value.Trim(), StringComparison.OrdinalIgnoreCase))
                return level;
        }

        if (int.TryParse(value.Trim(), out var number) && tweak.IniKey.StartsWith("sg."))
        {
            return number switch
            {
                0 => OptimizationLevel.Ultra,
                1 => OptimizationLevel.Aggressive,
                2 => OptimizationLevel.Balanced,
                3 => OptimizationLevel.Off,
                _ => OptimizationLevel.Off
            };
        }

        return tweak.DefaultLevel;
    }

    private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (_grid.DataSource is not List<TweakGridRow> rows) return;

        var row = rows[e.RowIndex];
        var tweak = row.Model;

        if (!tweak.SupportsLevels)
        {
            tweak.Enabled = !tweak.Enabled;
            RefreshRowsFromModels();
            PersistSettings();
            return;
        }

        // Cycle only through levels that actually change the written value.
        var groups = BuildLevelGroups(tweak);
        var index = groups.FindIndex(group => group.Levels.Contains(tweak.Level));
        var next = groups[(index + 1) % groups.Count];
        tweak.Level = next.Levels[0];

        RefreshRowsFromModels();
        PersistSettings();
    }

    private sealed class LevelGroup
    {
        public List<OptimizationLevel> Levels { get; } = new();
        public string Value { get; }

        public LevelGroup(string value) => Value = value;
    }

    // Groups consecutive levels that write the exact same value, so the UI can
    // show them together (e.g. MipBias Off/Cons/Bal = 0) and skip them when cycling.
    private static List<LevelGroup> BuildLevelGroups(TweakOption tweak)
    {
        var groups = new List<LevelGroup>();

        foreach (var level in Enum.GetValues<OptimizationLevel>())
        {
            var value = tweak.ValueForLevel?.Invoke(level) ?? tweak.OffValue ?? "";

            if (groups.Count > 0 && string.Equals(groups[^1].Value, value, StringComparison.OrdinalIgnoreCase))
            {
                groups[^1].Levels.Add(level);
            }
            else
            {
                var group = new LevelGroup(value);
                group.Levels.Add(level);
                groups.Add(group);
            }
        }

        return groups;
    }

    private static string LevelGroupLabel(TweakOption tweak, LevelGroup group)
    {
        if (tweak.ShowValueInLevel)
        {
            if (group.Levels.Count == 1 && group.Levels[0] == OptimizationLevel.Off && !string.IsNullOrEmpty(tweak.OffLabelKey))
                return Localization.Get(tweak.OffLabelKey);

            var value = tweak.ValueDisplay != null ? tweak.ValueDisplay(group.Value) : group.Value;
            return value + tweak.ValueUnit;
        }

        return string.Join("/", group.Levels.Select(Localization.GetLevelName));
    }

    private void Grid_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        PersistSettings();
    }

    private void SyncFromGrid()
    {
        if (_grid.DataSource is not List<TweakGridRow> rows) return;

        foreach (var row in rows)
            row.ApplyToModel();
    }

    private void EnsureLocator()
    {
        var gameDir = _txtGameDir.Text.Trim();
        var configDir = _txtConfigDir.Text.Trim();

        if (!string.IsNullOrWhiteSpace(gameDir))
        {
            if (!_gameLocator.ValidateGameDir(gameDir))
                throw new DirectoryNotFoundException(Localization.Get("error.invalidGameFolder", _gameProfile.DisplayName));

            _gameLocator.SetGameDir(gameDir);
        }

        if (!string.IsNullOrWhiteSpace(configDir))
            _gameLocator.SetConfigDir(configDir);
    }

    private void PersistSettings()
    {
        if (_suppressPersistence) return;

        try
        {
            SyncFromGrid();

            _gameSettings.GameDirectory = string.IsNullOrWhiteSpace(_txtGameDir.Text) ? null : _txtGameDir.Text.Trim();
            _gameSettings.ConfigDirectory = string.IsNullOrWhiteSpace(_txtConfigDir.Text) ? null : _txtConfigDir.Text.Trim();
            _gameSettings.SelectedPresetIndex = _cmbPreset.SelectedIndex >= 0 ? _cmbPreset.SelectedIndex : 0;
            _gameSettings.CreateBackupBeforeApply = _chkBackup.Checked;
            _gameSettings.Tweaks = _tweaks.ToDictionary(
                tweak => tweak.Key,
                tweak => new TweakState { Enabled = tweak.Enabled, Level = tweak.Level });

            _appSettings.LastGameId = _gameProfile.Id;
            _appSettings.Language = Localization.Current;

            _settingsStore.Save(_appSettings);
        }
        catch (Exception ex)
        {
            Log(Localization.Get("log.settingsSaveFail") + ex.Message);
        }
    }

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        PersistSettings();
    }

    private void Log(string message)
    {
        var line = $"[{DateTime.Now:HH:mm:ss}] {message}";
        _txtLog.AppendText(line + Environment.NewLine);
    }

    private sealed class TweakGridRow
    {
        public TweakOption Model { get; }
        public bool Enabled { get; set; }
        public string Category => TweakLocalization.Category(Model.Category);
        public string Name => TweakLocalization.Name(Model.Key);
        public string LevelText { get; private set; } = "";
        public string TargetFile => Model.TargetFile == "Engine" ? "Engine.ini" : "GameUserSettings.ini";
        public string IniKey => Model.IniKey;
        public string Description => TweakLocalization.Description(Model.Key);

        public TweakGridRow(TweakOption model)
        {
            Model = model;
            Enabled = model.Enabled;
            Refresh();
        }

        public void Refresh()
        {
            Enabled = Model.Enabled;

            if (!Model.SupportsLevels)
            {
                LevelText = Localization.Get("level.onoff");
                return;
            }

            var groups = BuildLevelGroups(Model);
            var group = groups.FirstOrDefault(candidate => candidate.Levels.Contains(Model.Level)) ?? groups[0];
            LevelText = LevelGroupLabel(Model, group);
        }

        public void ApplyToModel()
        {
            Model.Enabled = Enabled;
        }
    }
}
