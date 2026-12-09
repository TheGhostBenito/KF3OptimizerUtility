namespace KF3Optimizer.Services;

public enum AppLanguage
{
    ES,
    EN
}

public static class L
{
    public static AppLanguage Current { get; private set; } = AppLanguage.ES;

    public static void Set(AppLanguage lang) => Current = lang;

    public static string Get(string key)
    {
        if (EN.TryGetValue(key, out var en) && Current == AppLanguage.EN) return en;
        if (ES.TryGetValue(key, out var es)) return es;
        // fallback: try EN then key
        if (EN.TryGetValue(key, out var en2)) return en2;
        return key;
    }

    // Helper for level names
    public static string LevelName(Models.OptimizationLevel lvl) => lvl switch
    {
        Models.OptimizationLevel.Off => Get("level.off"),
        Models.OptimizationLevel.Conservative => Get("level.conservative"),
        Models.OptimizationLevel.Balanced => Get("level.balanced"),
        Models.OptimizationLevel.Aggressive => Get("level.aggressive"),
        Models.OptimizationLevel.Ultra => Get("level.ultra"),
        _ => lvl.ToString()
    };

    private static readonly Dictionary<string, string> ES = new()
    {
        ["app.title"] = "KF3 Optimizer - Killing Floor 3 (ajustes seguros .ini)",
        ["lang.select.title"] = "Idioma / Language",
        ["lang.select.prompt"] = "Selecciona un idioma / Select a language",
        ["lang.spanish"] = "Español",
        ["lang.english"] = "English",
        ["lang.menu"] = "Idioma:",
        ["ui.gameFolder"] = "Carpeta del juego:",
        ["ui.configFolder"] = "Carpeta config (ini):",
        ["ui.browse"] = "Examinar...",
        ["ui.detect"] = "Detectar",
        ["ui.openFolder"] = "Abrir carpeta",
        ["ui.preset"] = "Preset rápido:",
        ["ui.applyPreset"] = "Aplicar preset a la lista",
        ["ui.backupAuto"] = "Crear backup automático antes de aplicar",
        ["ui.apply"] = "Aplicar cambios seleccionados",
        ["ui.reload"] = "Recargar estado actual",
        ["ui.openGame"] = "Abrir carpeta juego",
        ["ui.backupNow"] = "Crear backup ahora",
        ["ui.backupLabel"] = "Backup:",
        ["ui.restore"] = "Restaurar",
        ["ui.hint"] = "Doble clic en una fila para cambiar el nivel del ajuste (Off/Conservador/Balanceado/Agresivo/Ultra). Marca/desmarca 'Aplicar' para incluirlo.",
        ["ui.status.ready"] = "Listo. Selecciona la carpeta del juego y aplica los ajustes.",
        ["ui.notes"] = "Notas importantes:\r\n• SOLO modifica .ini de usuario (GameUserSettings.ini / Engine.ini). No toca .exe/.pak/EasyAntiCheat.\r\n• Cierra el juego antes de aplicar. No uses 'Solo lectura' en los .ini.\r\n• 'Distancia de visión' muy baja puede ocultar enemigos (no competitivo).\r\n• Ajustes de Streaming/VRAM ayudan a tirones por carga de texturas.\r\n• Si algo va mal, usa 'Restaurar backup'.",
        ["grid.apply"] = "Aplicar",
        ["grid.category"] = "Categoría",
        ["grid.tweak"] = "Ajuste",
        ["grid.level"] = "Nivel (si aplica)",
        ["grid.file"] = "Archivo",
        ["grid.key"] = "Clave",
        ["grid.desc"] = "Descripción",
        ["preset.custom"] = "Personalizado (no tocar selecciones)",
        ["preset.max"] = "Máximo rendimiento (competitivo, seguro)",
        ["preset.balanced"] = "Balanceado (mejor FPS sin verse tan mal)",
        ["preset.conservative"] = "Conservador (solo stutter/post-proceso)",
        ["preset.revert"] = "Restaurar valores seguros (revertir tweaks)",
        ["level.off"] = "Off (revertir)",
        ["level.conservative"] = "Conservador",
        ["level.balanced"] = "Balanceado",
        ["level.aggressive"] = "Agresivo",
        ["level.ultra"] = "Ultra (máx rendimiento)",
        ["level.onoff"] = "(on/off)",
        ["log.loaded"] = "Herramienta cargada. Directorio de juego por defecto: ",
        ["log.defaultConfig"] = "Config por defecto: ",
        ["log.closeGame"] = "IMPORTANTE: Cierra el juego antes de aplicar cambios.",
        ["log.detectError"] = "Error al detectar: ",
        ["log.gameSet"] = "Carpeta de juego establecida: ",
        ["log.configSet"] = "Carpeta de config establecida: ",
        ["log.invalidFolder"] = "Carpeta inválida",
        ["log.presetApplied"] = "Preset aplicado a la lista (no se ha escrito en disco aún). Revisa y pulsa 'Aplicar cambios seleccionados'.",
        ["log.stateRead"] = "Estado leído. {0} ajustes encontrados en los .ini actuales.",
        ["log.stateReadFail"] = "No se pudo leer estado: ",
        ["log.backupCreated"] = "Backup manual creado: ",
        ["log.error"] = "ERROR: ",
        ["msg.reviewBefore"] = "Revisa lo siguiente antes de aplicar:\n- ",
        ["msg.missingReq"] = "Faltan requisitos",
        ["msg.confirmApply"] = "Se aplicarán los ajustes seleccionados a:\n{0}\n{1}\n\nRecomendación: cierra Killing Floor 3 antes de continuar.\n\n¿Continuar?",
        ["msg.confirm"] = "Confirmar",
        ["msg.done"] = "Listo",
        ["msg.error"] = "Error",
        ["msg.configNotFound"] = "No existe la carpeta de config: ",
        ["msg.backupCreated"] = "Backup creado:\n",
        ["msg.backup"] = "Backup",
        ["msg.noBackup"] = "No hay backup seleccionado.",
        ["msg.confirmRestore"] = "Se restaurará este backup:\n{0}\n\n¿Continuar?",
        ["msg.restoreTitle"] = "Restaurar backup",
        ["msg.restored"] = "Restaurado",
        ["msg.folderNotFound"] = "La carpeta no existe: ",
        ["status.gameConfig"] = "Juego: {0} | Config: {1}",
        ["status.read"] = "Estado leído desde config. {0} ajustes detectados.",
        ["browse.game"] = "Selecciona la carpeta de instalación de Killing Floor 3 (Nightfall)",
        ["browse.config"] = "Selecciona la carpeta de configuración (WindowsClient)",
    };

    private static readonly Dictionary<string, string> EN = new()
    {
        ["app.title"] = "KF3 Optimizer - Killing Floor 3 (safe .ini tweaks)",
        ["lang.select.title"] = "Language / Idioma",
        ["lang.select.prompt"] = "Select a language / Selecciona un idioma",
        ["lang.spanish"] = "Español",
        ["lang.english"] = "English",
        ["lang.menu"] = "Language:",
        ["ui.gameFolder"] = "Game folder:",
        ["ui.configFolder"] = "Config folder (ini):",
        ["ui.browse"] = "Browse...",
        ["ui.detect"] = "Detect",
        ["ui.openFolder"] = "Open folder",
        ["ui.preset"] = "Quick preset:",
        ["ui.applyPreset"] = "Apply preset to list",
        ["ui.backupAuto"] = "Create automatic backup before applying",
        ["ui.apply"] = "Apply selected changes",
        ["ui.reload"] = "Reload current state",
        ["ui.openGame"] = "Open game folder",
        ["ui.backupNow"] = "Create backup now",
        ["ui.backupLabel"] = "Backup:",
        ["ui.restore"] = "Restore",
        ["ui.hint"] = "Double-click a row to change the tweak level (Off/Conservative/Balanced/Aggressive/Ultra). Check/uncheck 'Apply' to include it.",
        ["ui.status.ready"] = "Ready. Select the game folder and apply tweaks.",
        ["ui.notes"] = "Important notes:\r\n• ONLY modifies user .ini files (GameUserSettings.ini / Engine.ini). It does NOT touch .exe/.pak/EasyAntiCheat files.\r\n• Close the game before applying. Do not use 'Read-only' on the .ini files.\r\n• Very low 'View Distance' can hide far enemies (not competitive).\r\n• Streaming/VRAM options help with texture-loading stutters.\r\n• If something goes wrong, use 'Restore backup'.",
        ["grid.apply"] = "Apply",
        ["grid.category"] = "Category",
        ["grid.tweak"] = "Tweak",
        ["grid.level"] = "Level (if applicable)",
        ["grid.file"] = "File",
        ["grid.key"] = "Key",
        ["grid.desc"] = "Description",
        ["preset.custom"] = "Custom (don't change selections)",
        ["preset.max"] = "Max performance (competitive, safe)",
        ["preset.balanced"] = "Balanced (better FPS without looking too bad)",
        ["preset.conservative"] = "Conservative (stutter/post-process only)",
        ["preset.revert"] = "Restore safe values (revert tweaks)",
        ["level.off"] = "Off (revert)",
        ["level.conservative"] = "Conservative",
        ["level.balanced"] = "Balanced",
        ["level.aggressive"] = "Aggressive",
        ["level.ultra"] = "Ultra (max performance)",
        ["level.onoff"] = "(on/off)",
        ["log.loaded"] = "Tool loaded. Default game directory: ",
        ["log.defaultConfig"] = "Default config: ",
        ["log.closeGame"] = "IMPORTANT: Close the game before applying changes.",
        ["log.detectError"] = "Detection error: ",
        ["log.gameSet"] = "Game folder set: ",
        ["log.configSet"] = "Config folder set: ",
        ["log.invalidFolder"] = "Invalid folder",
        ["log.presetApplied"] = "Preset applied to the list (not written to disk yet). Review and click 'Apply selected changes'.",
        ["log.stateRead"] = "State read. {0} tweaks found in current .ini files.",
        ["log.stateReadFail"] = "Could not read state: ",
        ["log.backupCreated"] = "Manual backup created: ",
        ["log.error"] = "ERROR: ",
        ["msg.reviewBefore"] = "Please check the following before applying:\n- ",
        ["msg.missingReq"] = "Missing requirements",
        ["msg.confirmApply"] = "The selected tweaks will be applied to:\n{0}\n{1}\n\nRecommendation: close Killing Floor 3 before continuing.\n\nContinue?",
        ["msg.confirm"] = "Confirm",
        ["msg.done"] = "Done",
        ["msg.error"] = "Error",
        ["msg.configNotFound"] = "Config folder does not exist: ",
        ["msg.backupCreated"] = "Backup created:\n",
        ["msg.backup"] = "Backup",
        ["msg.noBackup"] = "No backup selected.",
        ["msg.confirmRestore"] = "This backup will be restored:\n{0}\n\nContinue?",
        ["msg.restoreTitle"] = "Restore backup",
        ["msg.restored"] = "Restored",
        ["msg.folderNotFound"] = "Folder does not exist: ",
        ["status.gameConfig"] = "Game: {0} | Config: {1}",
        ["status.read"] = "State read from config. {0} tweaks detected.",
        ["browse.game"] = "Select the Killing Floor 3 (Nightfall) installation folder",
        ["browse.config"] = "Select the config folder (WindowsClient)",
    };
}
