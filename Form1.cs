using KF3Optimizer.Models;
using KF3Optimizer.Services;
using System.Diagnostics;

namespace KF3Optimizer;

public partial class Form1 : Form
{
    private readonly GameLocator _locator = new();
    private readonly OptimizerService _optimizer;
    private List<TweakOption> _tweaks = new();
    private bool _updatingLang;

    public Form1()
    {
        InitializeComponent();
        _optimizer = new OptimizerService(_locator);

        // Defaults (designer holds layout; we set runtime defaults)
        _txtGameDir.Text = GameLocator.DefaultGameDir;
        _txtConfigDir.Text = GameLocator.DefaultConfigDir;

        LoadDefaults();
        ApplyLanguage();
    }

    // Designer event handlers
    private void btnBrowseGame_Click(object? sender, EventArgs e) => BrowseGame();
    private void btnDetect_Click(object? sender, EventArgs e) => DetectDefaults();
    private void btnBrowseCfg_Click(object? sender, EventArgs e) => BrowseConfig();
    private void btnOpenCfg_Click(object? sender, EventArgs e) => OpenConfigFolder();
    private void btnApplyPreset_Click(object? sender, EventArgs e) => ApplyPresetToList();
    private void btnApply_Click(object? sender, EventArgs e) => ApplySelected();
    private void btnRefresh_Click(object? sender, EventArgs e) => RefreshCurrentState();
    private void btnBackupNow_Click(object? sender, EventArgs e) => BackupNow();
    private void btnOpenGame_Click(object? sender, EventArgs e) => OpenGameFolder();
    private void btnRestore_Click(object? sender, EventArgs e) => RestoreSelectedBackup();
    private void cmbLang_SelectedIndexChanged(object? sender, EventArgs e) => ChangeLanguageFromUi();
    private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) => Grid_CellDoubleClick(sender, e);
    private void grid_CellValueChanged(object? sender, DataGridViewCellEventArgs e) => Grid_CellValueChanged(sender, e);
    private void grid_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (_grid.IsCurrentCellDirty) _grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    private void ChangeLanguageFromUi()
    {
        if (_updatingLang) return;
        var lang = _cmbLang.SelectedIndex == 1 ? AppLanguage.EN : AppLanguage.ES;
        if (lang == L.Current) return;
        L.Set(lang);
        ApplyLanguage();
    }

    private void ApplyLanguage()
    {
        _updatingLang = true;
        Text = L.Get("app.title");
        _lblGame.Text = L.Get("ui.gameFolder");
        _lblConfig.Text = L.Get("ui.configFolder");
        _btnBrowseGame.Text = L.Get("ui.browse");
        _btnBrowseCfg.Text = L.Get("ui.browse");
        _btnDetect.Text = L.Get("ui.detect");
        _btnOpenCfg.Text = L.Get("ui.openFolder");
        _lblPreset.Text = L.Get("ui.preset");
        _btnApplyPreset.Text = L.Get("ui.applyPreset");
        _chkBackup.Text = L.Get("ui.backupAuto");
        _lblLang.Text = L.Get("lang.menu");
        _hint.Text = L.Get("ui.hint");
        _btnApply.Text = L.Get("ui.apply");
        _btnRefresh.Text = L.Get("ui.reload");
        _btnOpenGame.Text = L.Get("ui.openGame");
        _btnBackupNow.Text = L.Get("ui.backupNow");
        _lblBackup.Text = L.Get("ui.backupLabel");
        _btnRestore.Text = L.Get("ui.restore");
        _notesBox.Text = L.Get("ui.notes");
        _lblStatus.Text = L.Get("ui.status.ready");

        // grid headers
        if (_grid.Columns["colApply"] is { } c0) c0.HeaderText = L.Get("grid.apply");
        if (_grid.Columns["colCategory"] is { } c1) c1.HeaderText = L.Get("grid.category");
        if (_grid.Columns["colName"] is { } c2) c2.HeaderText = L.Get("grid.tweak");
        if (_grid.Columns["colLevel"] is { } c3) c3.HeaderText = L.Get("grid.level");
        if (_grid.Columns["colFile"] is { } c4) c4.HeaderText = L.Get("grid.file");
        if (_grid.Columns["colKey"] is { } c5) c5.HeaderText = L.Get("grid.key");
        if (_grid.Columns["colDesc"] is { } c6) c6.HeaderText = L.Get("grid.desc");

        // preset items (preserve index)
        var presetIndex = _cmbPreset.SelectedIndex < 0 ? 1 : _cmbPreset.SelectedIndex;
        _cmbPreset.Items.Clear();
        _cmbPreset.Items.Add(L.Get("preset.custom"));
        _cmbPreset.Items.Add(L.Get("preset.max"));
        _cmbPreset.Items.Add(L.Get("preset.balanced"));
        _cmbPreset.Items.Add(L.Get("preset.conservative"));
        _cmbPreset.Items.Add(L.Get("preset.revert"));
        _cmbPreset.SelectedIndex = Math.Clamp(presetIndex, 0, _cmbPreset.Items.Count - 1);

        _cmbLang.SelectedIndex = L.Current == AppLanguage.EN ? 1 : 0;
        _updatingLang = false;

        RefreshRowsFromModels();
    }

    private void LoadDefaults()
    {
        _tweaks = TweakCatalog.CreateDefaults();
        BindGrid();
        RefreshBackups();
        Log(L.Get("log.loaded") + GameLocator.DefaultGameDir);
        Log(L.Get("log.defaultConfig") + GameLocator.DefaultConfigDir);
        Log(L.Get("log.closeGame"));
        DetectDefaults();
    }

    private void BindGrid()
    {
        _grid.DataSource = null;
        _grid.DataSource = _tweaks.Select(t => new TweakRow(t)).ToList();
    }

    private void RefreshRowsFromModels()
    {
        if (_tweaks.Count == 0) return;
        var scroll = _grid.FirstDisplayedScrollingRowIndex;
        var selectedKey = (_grid.CurrentRow?.DataBoundItem as TweakRow)?.Model.Key;
        BindGrid();
        if (scroll >= 0 && scroll < _grid.RowCount) { try { _grid.FirstDisplayedScrollingRowIndex = scroll; } catch { } }
        if (selectedKey != null)
        {
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.DataBoundItem is TweakRow tr && tr.Model.Key == selectedKey)
                {
                    row.Selected = true;
                    try { _grid.CurrentCell = row.Cells[0]; } catch { }
                    break;
                }
            }
        }
    }

    private void DetectDefaults()
    {
        try
        {
            if (_locator.ValidateGameDir(_txtGameDir.Text.Trim()))
            {
                _locator.SetGameDir(_txtGameDir.Text.Trim());
            }
            else if (_locator.ValidateGameDir(GameLocator.DefaultGameDir))
            {
                _txtGameDir.Text = GameLocator.DefaultGameDir;
                _locator.SetGameDir(GameLocator.DefaultGameDir);
            }
            _txtConfigDir.Text = _locator.ConfigDir;
            _lblStatus.Text = string.Format(L.Get("status.gameConfig"), _locator.GameDir ?? "(n/a)", _locator.ConfigDir);
            RefreshBackups();
            RefreshCurrentState();
        }
        catch (Exception ex)
        {
            Log(L.Get("log.detectError") + ex.Message);
        }
    }

    private void BrowseGame()
    {
        using var dlg = new FolderBrowserDialog { Description = L.Get("browse.game"), UseDescriptionForTitle = true, SelectedPath = _txtGameDir.Text };
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            _txtGameDir.Text = dlg.SelectedPath;
            try
            {
                _locator.SetGameDir(dlg.SelectedPath);
                _txtConfigDir.Text = _locator.ConfigDir;
                Log(L.Get("log.gameSet") + dlg.SelectedPath);
                RefreshBackups();
                RefreshCurrentState();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, L.Get("log.invalidFolder"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    private void BrowseConfig()
    {
        using var dlg = new FolderBrowserDialog { Description = L.Get("browse.config"), UseDescriptionForTitle = true, SelectedPath = _txtConfigDir.Text };
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            _txtConfigDir.Text = dlg.SelectedPath;
            try
            {
                _locator.SetConfigDir(dlg.SelectedPath);
                Log(L.Get("log.configSet") + dlg.SelectedPath);
                RefreshBackups();
                RefreshCurrentState();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, L.Get("log.invalidFolder"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    private void OpenConfigFolder()
    {
        var path = _txtConfigDir.Text.Trim();
        if (Directory.Exists(path)) Process.Start(new ProcessStartInfo("explorer.exe", path) { UseShellExecute = true });
        else MessageBox.Show(this, L.Get("msg.folderNotFound") + path);
    }

    private void OpenGameFolder()
    {
        var path = _txtGameDir.Text.Trim();
        if (Directory.Exists(path)) Process.Start(new ProcessStartInfo("explorer.exe", path) { UseShellExecute = true });
        else MessageBox.Show(this, L.Get("msg.folderNotFound") + path);
    }

    private void ApplyPresetToList()
    {
        var preset = _cmbPreset.SelectedIndex;
        foreach (var t in _tweaks)
        {
            switch (preset)
            {
                case 0: // custom
                    break;
                case 1: // max performance
                    ApplyMaxPerformancePreset(t);
                    break;
                case 2: // balanced
                    ApplyBalancedPreset(t);
                    break;
                case 3: // conservative
                    ApplyConservativePreset(t);
                    break;
                case 4: // revert
                    t.Enabled = true;
                    t.Level = OptimizationLevel.Off;
                    break;
            }
        }
        RefreshRowsFromModels();
        Log(L.Get("log.presetApplied"));
    }

    private static void ApplyMaxPerformancePreset(TweakOption t)
    {
        if (t.Key == "sg.ViewDistanceQuality") { t.Enabled = true; t.Level = OptimizationLevel.Conservative; return; } // 2
        if (t.Key == "sg.TextureQuality") { t.Enabled = true; t.Level = OptimizationLevel.Balanced; return; } // 2
        if (t.Key == "gus.FrameRateLimit") { t.Enabled = false; t.Level = OptimizationLevel.Off; return; }
        if (t.Key == "eng.r.OneFrameThreadLag" || t.Key == "eng.r.FinishCurrentFrame") { t.Enabled = false; t.Level = OptimizationLevel.Off; return; }
        if (t.Key == "eng.r.Streaming.PoolSize") { t.Enabled = true; t.Level = OptimizationLevel.Balanced; return; }
        if (t.Key == "eng.r.Streaming.MipBias") { t.Enabled = false; t.Level = OptimizationLevel.Off; return; }
        t.Enabled = t.EnabledByDefault || t.Category.Contains("Post-proceso") || t.Category.Contains("Sombras") || t.Category.Contains("Reflejos") || t.Category.Contains("Efectos") || t.Category.Contains("Streaming");
        t.Level = t.SupportsLevels ? OptimizationLevel.Ultra : t.Level;
        if (t.Key == "eng.r.Fog") { t.Enabled = false; t.Level = OptimizationLevel.Off; }
    }

    private static void ApplyBalancedPreset(TweakOption t)
    {
        if (t.Key == "sg.ViewDistanceQuality") { t.Enabled = true; t.Level = OptimizationLevel.Off; return; }
        if (t.Key == "sg.TextureQuality") { t.Enabled = true; t.Level = OptimizationLevel.Off; return; }
        if (t.Key == "gus.FrameRateLimit") { t.Enabled = false; t.Level = OptimizationLevel.Off; return; }
        if (t.Key.StartsWith("eng.r.MotionBlur") || t.Key.Contains("DepthOfField") || t.Key.Contains("LensFlare") || t.Key.Contains("FilmGrain") || t.Key.Contains("Chromatic") || t.Key.Contains("SceneColorFringe"))
        { t.Enabled = true; t.Level = OptimizationLevel.Ultra; return; }
        if (t.Category.Contains("Streaming")) { t.Enabled = true; t.Level = OptimizationLevel.Balanced; return; }
        t.Enabled = true;
        t.Level = t.SupportsLevels ? OptimizationLevel.Balanced : t.Level;
        if (t.Key == "eng.r.MaxAnisotropy") { t.Enabled = false; t.Level = OptimizationLevel.Off; }
        if (t.Key == "eng.r.OneFrameThreadLag" || t.Key == "eng.r.FinishCurrentFrame") { t.Enabled = false; t.Level = OptimizationLevel.Off; }
        if (t.Key == "eng.r.Streaming.MipBias") { t.Enabled = false; t.Level = OptimizationLevel.Off; }
    }

    private static void ApplyConservativePreset(TweakOption t)
    {
        bool isStutter = t.Category.Contains("Streaming") || t.Key == "eng.r.DisableDistortion";
        bool isAnnoying = t.Key.Contains("MotionBlur") || t.Key.Contains("DepthOfField") || t.Key.Contains("LensFlare") || t.Key.Contains("SceneColorFringe") || t.Key.Contains("FilmGrain") || t.Key == "eng.r.Tonemapper.GrainQuantization";
        bool isDynRes = t.Key == "gus.bUseDynamicResolution";
        t.Enabled = isStutter || isAnnoying || isDynRes;
        t.Level = t.SupportsLevels ? OptimizationLevel.Conservative : OptimizationLevel.Ultra;
        if (t.Key == "eng.r.Streaming.PoolSize") { t.Enabled = true; t.Level = OptimizationLevel.Balanced; }
        if (t.Key == "eng.r.Streaming.LimitPoolSizeToVRAM") { t.Enabled = true; t.Level = OptimizationLevel.Ultra; }
    }

    private void ApplySelected()
    {
        try
        {
            SyncFromGrid();
            EnsureLocator();
            var (ok, problems) = _locator.CheckEnvironment();
            var blocking = problems.Where(p => !p.Contains("Engine.ini")).ToList();
            if (blocking.Count > 0)
            {
                MessageBox.Show(this, L.Get("msg.reviewBefore") + string.Join("\n- ", blocking),
                    L.Get("msg.missingReq"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                foreach (var p in problems) Log("[!] " + p);
                return;
            }

            var confirm = MessageBox.Show(this,
                string.Format(L.Get("msg.confirmApply"), _locator.GameUserSettingsPath, _locator.EngineIniPath),
                L.Get("msg.confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var result = _optimizer.Apply(_tweaks, _chkBackup.Checked);
            foreach (var c in result.Changed) Log("[OK] " + c);
            foreach (var w in result.Warnings) Log("[WARN] " + w);
            Log(result.Message);
            if (result.BackupPath != null) Log("Backup: " + result.BackupPath);
            _lblStatus.Text = result.Message;
            RefreshBackups();

            MessageBox.Show(this, result.Message + (result.BackupPath != null ? "\n\nBackup: " + result.BackupPath : ""),
                result.Success ? L.Get("msg.done") : L.Get("msg.error"),
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            Log(L.Get("log.error") + ex);
            MessageBox.Show(this, ex.Message, L.Get("msg.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BackupNow()
    {
        try
        {
            EnsureLocator();
            if (!Directory.Exists(_locator.ConfigDir))
            {
                MessageBox.Show(this, L.Get("msg.configNotFound") + _locator.ConfigDir);
                return;
            }
            var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var backupDir = System.IO.Path.Combine(_optimizer.BackupFolderRoot, stamp);
            Directory.CreateDirectory(backupDir);
            if (File.Exists(_locator.GameUserSettingsPath)) File.Copy(_locator.GameUserSettingsPath, Path.Combine(backupDir, "GameUserSettings.ini"), true);
            if (File.Exists(_locator.EngineIniPath)) File.Copy(_locator.EngineIniPath, Path.Combine(backupDir, "Engine.ini"), true);
            File.WriteAllText(Path.Combine(backupDir, "manifest.txt"), $"Manual backup {DateTime.Now:O}\nConfigDir={_locator.ConfigDir}\nGameDir={_locator.GameDir}\n");
            Log(L.Get("log.backupCreated") + backupDir);
            RefreshBackups();
            MessageBox.Show(this, L.Get("msg.backupCreated") + backupDir, L.Get("msg.backup"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, L.Get("msg.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshBackups()
    {
        _cmbBackup.Items.Clear();
        foreach (var b in _optimizer.ListBackups())
            _cmbBackup.Items.Add(b);
        if (_cmbBackup.Items.Count > 0) _cmbBackup.SelectedIndex = 0;
    }

    private void RestoreSelectedBackup()
    {
        try
        {
            EnsureLocator();
            if (_cmbBackup.SelectedItem is not string path)
            {
                MessageBox.Show(this, L.Get("msg.noBackup"));
                return;
            }
            var confirm = MessageBox.Show(this, string.Format(L.Get("msg.confirmRestore"), path), L.Get("msg.restoreTitle"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;
            var result = _optimizer.RestoreBackup(path);
            foreach (var c in result.Changed) Log("[OK] " + c);
            Log(result.Message);
            MessageBox.Show(this, result.Message, result.Success ? L.Get("msg.restored") : L.Get("msg.error"), MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, L.Get("msg.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshCurrentState()
    {
        try
        {
            EnsureLocator();
            var gus = IniFile.Load(_locator.GameUserSettingsPath);
            var eng = IniFile.Load(_locator.EngineIniPath);
            int found = 0;
            foreach (var t in _tweaks)
            {
                var target = t.TargetFile.Equals("Engine", StringComparison.OrdinalIgnoreCase) ? eng : gus;
                var val = target.Get(t.Section, t.IniKey);
                if (val != null)
                {
                    found++;
                    t.Enabled = true;
                    t.Level = InferLevel(t, val);
                }
            }
            RefreshRowsFromModels();
            Log(string.Format(L.Get("log.stateRead"), found));
            _lblStatus.Text = string.Format(L.Get("status.read"), found);
        }
        catch (Exception ex)
        {
            Log(L.Get("log.stateReadFail") + ex.Message);
        }
    }

    private static OptimizationLevel InferLevel(TweakOption t, string value)
    {
        if (!t.SupportsLevels || t.ValueForLevel == null)
        {
            if (string.Equals(value, t.OffValue, StringComparison.OrdinalIgnoreCase)) return OptimizationLevel.Off;
            return OptimizationLevel.Ultra;
        }
        foreach (OptimizationLevel lvl in Enum.GetValues(typeof(OptimizationLevel)))
        {
            var v = t.ValueForLevel(lvl);
            if (string.Equals(v?.Trim(), value.Trim(), StringComparison.OrdinalIgnoreCase))
                return lvl;
        }
        if (int.TryParse(value.Trim(), out var n) && t.IniKey.StartsWith("sg."))
        {
            return n switch { 0 => OptimizationLevel.Ultra, 1 => OptimizationLevel.Aggressive, 2 => OptimizationLevel.Balanced, 3 => OptimizationLevel.Off, _ => OptimizationLevel.Off };
        }
        return t.DefaultLevel;
    }

    private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (_grid.DataSource is not List<TweakRow> rows) return;
        var row = rows[e.RowIndex];
        var t = row.Model;
        if (!t.SupportsLevels)
        {
            t.Enabled = !t.Enabled;
            RefreshRowsFromModels();
            return;
        }

        // Cycle only through levels that actually change the written value.
        var groups = BuildLevelGroups(t);
        var index = groups.FindIndex(g => g.Levels.Contains(t.Level));
        var next = groups[(index + 1) % groups.Count];
        t.Level = next.Levels[0];
        RefreshRowsFromModels();
    }

    private sealed class LevelGroup
    {
        public List<OptimizationLevel> Levels { get; } = new();
        public string Value { get; }
        public LevelGroup(string value) => Value = value;
    }

    // Groups consecutive levels that write the exact same value, so the UI can
    // show them together (e.g. MipBias Off/Cons/Bal = 0) and skip them when cycling.
    private static List<LevelGroup> BuildLevelGroups(TweakOption t)
    {
        var groups = new List<LevelGroup>();
        foreach (var lvl in Enum.GetValues<OptimizationLevel>())
        {
            var value = t.ValueForLevel?.Invoke(lvl) ?? t.OffValue ?? "";
            if (groups.Count > 0 && string.Equals(groups[^1].Value, value, StringComparison.OrdinalIgnoreCase))
            {
                groups[^1].Levels.Add(lvl);
            }
            else
            {
                var group = new LevelGroup(value);
                group.Levels.Add(lvl);
                groups.Add(group);
            }
        }
        return groups;
    }

    private static string LevelGroupLabel(TweakOption t, LevelGroup group)
    {
        if (t.ShowValueInLevel)
        {
            if (group.Levels.Count == 1 && group.Levels[0] == OptimizationLevel.Off && !string.IsNullOrEmpty(t.OffLabelKey))
                return L.Get(t.OffLabelKey);
            var value = t.ValueDisplay != null ? t.ValueDisplay(group.Value) : group.Value;
            return value + t.ValueUnit;
        }
        return string.Join("/", group.Levels.Select(L.LevelName));
    }

    private void Grid_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        SyncFromGrid();
    }

    private void SyncFromGrid()
    {
        if (_grid.DataSource is not List<TweakRow> rows) return;
        foreach (var r in rows) r.ApplyToModel();
    }

    private void EnsureLocator()
    {
        var gameDir = _txtGameDir.Text.Trim();
        var cfgDir = _txtConfigDir.Text.Trim();
        if (!string.IsNullOrWhiteSpace(gameDir) && Directory.Exists(gameDir))
        {
            if (_locator.ValidateGameDir(gameDir)) _locator.SetGameDir(gameDir);
            else _locator.SetGameDir(gameDir); // will throw with clear message
        }
        if (!string.IsNullOrWhiteSpace(cfgDir))
            _locator.SetConfigDir(cfgDir);
    }

    private void Log(string msg)
    {
        var line = $"[{DateTime.Now:HH:mm:ss}] {msg}";
        _txtLog.AppendText(line + Environment.NewLine);
    }

    private sealed class TweakRow
    {
        public TweakOption Model { get; }
        public bool Enabled { get; set; }
        public string Category => TweakText.Category(Model.Category);
        public string Name => TweakText.Name(Model.Key);
        public string LevelText { get; private set; } = "";
        public string TargetFile => Model.TargetFile == "Engine" ? "Engine.ini" : "GameUserSettings.ini";
        public string IniKey => Model.IniKey;
        public string Description => TweakText.Description(Model.Key);

        public TweakRow(TweakOption model)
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
                LevelText = L.Get("level.onoff");
                return;
            }
            var groups = BuildLevelGroups(Model);
            var group = groups.FirstOrDefault(g => g.Levels.Contains(Model.Level)) ?? groups[0];
            LevelText = LevelGroupLabel(Model, group);
        }

        public void ApplyToModel()
        {
            Model.Enabled = Enabled;
        }
    }
}
