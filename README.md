# UE5 Multi-Game Optimizer

---

## Español

### Descripción

Herramienta para **Killing Floor 3**, **PAYDAY 3**, **Marvel Rivals** y **cualquier otro juego UE5** (perfil Custom) que modifica exclusivamente los archivos de configuración `.ini` del usuario para mejorar los FPS y reducir los tirones (stutter), sin tocar ejecutables ni archivos del juego.

### Juegos soportados y expansión (UE5)

La aplicación incluye un **selector de juego** y un perfil independiente para cada título:

- **Killing Floor 3** (Nightfall): `GameUserSettings.ini` + `Engine.ini` (se marca como Solo lectura).
- **PAYDAY 3**: `GameUserSettings.ini` + `Engine.ini` (se marca como Solo lectura).
- **Marvel Rivals**: `GameUserSettings.ini` + `Engine.ini` (**experimental**: el juego puede ignorarlo o reescribirlo).
- **Custom UE5 Game (experimental)**: perfil genérico para cualquier otro juego Unreal Engine 5. El usuario elige la carpeta del juego y la carpeta de config; el programa aplica solo ajustes UE5 comunes/seguros, comprueba que `GameUserSettings.ini` parezca de Unreal Engine y avisa (sin bloquear) si el nombre de la config no parece corresponder al juego.

Cada juego se define con un perfil (`IGameProfile`) que aporta rutas, validación, detección, catálogo y política de `Engine.ini`:

- `GameProfileRegistry` centraliza los juegos registrados.
- `Games/Ue5TweakFactory.cs` contiene los ajustes UE5 comunes; cada catálogo añade o quita solo lo propio de su juego.
- La localización, la persistencia por juego y la interfaz son componentes reutilizables.


### Uso

1. Ejecutar `UE5MultiGameOptimizer.exe` (o abrir la solución en Visual Studio).
2. Seleccionar el idioma al inicio (cambiable posteriormente desde la aplicación).
3. Elegir el juego en el selector **Juego:** (Killing Floor 3, PAYDAY 3, Marvel Rivals o Custom UE5 Game).
4. En el primer arranque de cada juego la carpeta aparece **vacía**: usa **Examinar...** para elegirla o **Detectar** para buscarla en las bibliotecas de Steam.
   - Killing Floor 3: `…\steamapps\common\Nightfall`
   - PAYDAY 3: `…\steamapps\common\PAYDAY3`
   - Marvel Rivals: `…\steamapps\common\MarvelRivals`
   - Custom UE5 Game: sin ruta fija; usa **Examinar...** para elegir la raíz del juego. **Detectar** intenta encontrar la config en `%LOCALAPPDATA%`.
5. Verificar la carpeta de configuración (por defecto, la de ese juego):
   - Killing Floor 3: `%LOCALAPPDATA%\Nightfall\Saved\Config\WindowsClient`
   - PAYDAY 3: `%LOCALAPPDATA%\PAYDAY3\Saved\Config\Windows`
   - Marvel Rivals: `%LOCALAPPDATA%\Marvel\Saved\Config\Windows`
   - Custom UE5 Game: la carpeta que elijas (debe contener `GameUserSettings.ini`).
6. Seleccionar un preset o ajustar los parámetros manualmente.
7. Marcar/desmarcar **Aplicar** por ajuste y hacer doble clic en una fila para cambiar el nivel.
8. Pulsar **Aplicar cambios seleccionados** (con el juego cerrado). Se crea una copia de seguridad automáticamente.

### Primera ejecución y persistencia

- La carpeta del juego **no tiene ruta fija** de fábrica: en el primer arranque de cada juego está vacía y la eliges con **Examinar...** o **Detectar**.
- **Detectar** localiza la instalación en las bibliotecas de Steam, incluidas las de otras unidades.
- La carpeta de configuración propone por defecto la ruta de ese juego (ver tabla en **Uso**).
- Las preferencias se guardan por juego en `%LOCALAPPDATA%\UE5MultiGameOptimizer\settings.json`: rutas, estado y nivel de cada ajuste, preset elegido, casilla de backup, idioma y último juego abierto.
- Al cambiar de juego **no se pierde nada**: cada juego conserva sus propias rutas, selección de ajustes y preset.
- En **Custom UE5 Game**, el juego y la config se eligen manualmente; al usar **Detectar** o **Examinar...** la app intenta encontrar también la carpeta de config UE5 en `%LOCALAPPDATA%`.
- En **Marvel Rivals**, `Engine.ini` es experimental: el juego puede ignorarlo o reescribirlo. Si no notas cambios, vuelve a aplicar o prueba solo `GameUserSettings.ini`.

### Perfil Custom UE5 (cualquier otro juego UE5)

No hace falta programar un perfil nuevo: selecciona **Custom UE5 Game** en el selector y elige las rutas.

- **Carpeta del juego:** raíz del juego; se acepta cualquier carpeta existente porque los títulos UE5 no siguen todos la misma estructura (`Binaries/Win64`, `Content/Paks`, etc.).
- **Carpeta de config:** la que contiene `GameUserSettings.ini` (normalmente `%LOCALAPPDATA%\<Proyecto>\Saved\Config\Windows*`). Si falta, **Detectar** busca candidatos UE5 en `%LOCALAPPDATA%`.
- **Validación:** el requisito real es que `GameUserSettings.ini` tenga secciones típicas de Unreal (`[ScalabilityGroups]` o `[/Script/Engine.GameUserSettings]`). Un config que no parezca UE5 bloquea la aplicación.
- **Aviso orientativo:** si el nombre del proyecto en AppData no coincide con el juego, se muestra un aviso en el log, pero no se bloquea. Comprueba tú que la config pertenece al mismo juego antes de aplicar.
- **Ajustes:** usa el catálogo UE5 común (escalabilidad + `Engine.ini` seguro), sin claves propietarias de KF3/PAYDAY 3/Marvel Rivals. `Engine.ini` se marca como solo lectura tras aplicar.

### Seguridad

Solo se modifican archivos de configuración del usuario. No se modifican archivos `.exe`, `.pak`, plugins ni la carpeta `EasyAntiCheat/`.

- **Killing Floor 3** y **PAYDAY 3**: `GameUserSettings.ini` y `Engine.ini`.
- **Marvel Rivals**: `GameUserSettings.ini` y `Engine.ini` (experimental).
- **Custom UE5 Game**: `GameUserSettings.ini` y `Engine.ini` (perfil genérico; revisa los avisos del log).

### Niveles

| Nivel | Descripción |
|---|---|
| **Off (revertir)** | Escribe el valor seguro/predeterminado definido por la aplicación para ese ajuste (revierte el cambio). |
| **Conservador** | Mejora ligera; prioriza la calidad visual. |
| **Balanceado** | Punto intermedio entre calidad y rendimiento. |
| **Agresivo** | Mayor rendimiento con pérdida visual más notable. |
| **Ultra (rendimiento máximo)** | Rendimiento máximo / costo visual mínimo para ese ajuste. |
| **(activado/desactivado)** | Ajuste sin niveles: activado aplica el valor recomendado; Off aplica el valor de reversión. |

### Notas importantes

- Casilla "Aplicar" desmarcada = la aplicación **no modifica** esa clave (la deja como está).
- Casilla marcada + nivel Off = la aplicación **escribe** el valor de reversión/predeterminado de esa clave.
- Los valores predeterminados reales pueden variar según el equipo; la aplicación crea copias de seguridad antes de aplicar los cambios.

### Visualización de valores (columna "Nivel / valor")

- Los ajustes con valor numérico muestran el valor que se escribirá: límite de FPS (`Sin límite`, `120 FPS`, `90 FPS`, `60 FPS`), pool de texturas (`El juego lo maneja`, `3072 MB`, ...), resolución máxima de sombras (`2048 px`, ...), escala de distancia de sombras (`0.85x`, ...) y filtrado anisotrópico (`16x`, ...).
- Cuando varios niveles escriben exactamente el mismo valor, la aplicación los agrupa en una sola opción (ejemplo: `Off/Conservador/Balanceado`) y el doble clic solo recorre los grupos que modifican el resultado.

### Ajustes disponibles

#### Calidad (Scalability) — `GameUserSettings.ini` `[ScalabilityGroups]`

| Ajuste (clave) | Descripción | Niveles (Off / Conservador / Balanceado / Agresivo / Ultra) |
|---|---|---|
| Sombras (`sg.ShadowQuality`) | Calidad de sombras dinámicas. Alto impacto en GPU. | 3 / 2 / 1 / 1 / 0 |
| Iluminación global (`sg.GlobalIlluminationQuality`) | Calidad de iluminación global/Lumen. Alto impacto en GPU/CPU. | 3 / 2 / 1 / 1 / 0 |
| Reflejos (`sg.ReflectionQuality`) | Calidad de reflejos. Impacto medio/alto. | 3 / 2 / 1 / 1 / 0 |
| Post-procesado (`sg.PostProcessQuality`) | Calidad de efectos de post-proceso. | 3 / 2 / 1 / 1 / 0 |
| Texturas (`sg.TextureQuality`) | Calidad de texturas. Valores más bajos ahorran VRAM pero reducen la nitidez. | 3 / 2 / 2 / 1 / 0 |
| Efectos/partículas (`sg.EffectsQuality`) | Calidad de partículas y efectos. | 3 / 2 / 1 / 1 / 0 |
| Follaje (`sg.FoliageQuality`) | Densidad y calidad del follaje. | 3 / 2 / 1 / 1 / 0 |
| Calidad de sombreado (`sg.ShadingQuality`) | Calidad de materiales y sombreado. | 3 / 2 / 1 / 1 / 0 |
| Distancia de visión (`sg.ViewDistanceQuality`) | Distancia de dibujado/renderizado de efectos (por ejemplo, manchas de sangre). | 3 / 2 / 2 / 1 / 0 |
| Anti-Aliasing (`sg.AntiAliasingQuality`) | Calidad de anti-aliasing (PAYDAY 3 y Marvel Rivals). | 3 / 2 / 1 / 1 / 0 |
| Calidad del terreno (`sg.LandscapeQuality`) | Calidad del terreno (solo PAYDAY 3). | 3 / 2 / 1 / 1 / 0 |

La lista exacta depende del juego: Killing Floor 3 no expone Anti-Aliasing ni Landscape, y Marvel Rivals no expone Landscape.

#### Rendimiento — `GameUserSettings.ini`

| Ajuste (clave) | Descripción | Valores |
|---|---|---|
| Resolución dinámica (`bUseDynamicResolution`) | Permite que el juego reduzca la resolución automáticamente para mantener los FPS. | Activado = `True` / Desactivado = `False` (activado/desactivado) |
| Límite de FPS (`FrameRateLimit`) | Limita los FPS para mayor estabilidad. `0` = sin límite. | Off=0 (`Sin límite`), Cons=120 FPS, Bal=90 FPS, Agr=60 FPS, Ultra=60 FPS (Agr/Ultra agrupados) |

Estas claves se escriben en la sección propia de cada juego:

- Killing Floor 3: `[/Script/Nightfall.NF_UserSettings]` (límite de FPS) y `[/Script/Engine.GameUserSettings]` (resolución dinámica).
- PAYDAY 3: `[/Script/Starbreeze.SBZGameUserSettings]`.
- Marvel Rivals: `[/Script/Marvel.MarvelGameUserSettings]`.

#### Específicos de PAYDAY 3 — `GameUserSettings.ini` `[/Script/Starbreeze.SBZGameUserSettings]`

| Ajuste (clave) | Descripción | Valores |
|---|---|---|
| Motion Blur (`bUseMotionBlur`) | Desactiva el motion blur del juego. | Activado = `False` / sin tocar = `True` |
| Profundidad de campo (`bUseDepthOfField`) | Desactiva la profundidad de campo del juego. | Activado = `False` / sin tocar = `True` |
| Aberración cromática (`bUseChromaticAberration`) | Desactiva la aberración cromática del juego. | Activado = `False` / sin tocar = `True` |

PAYDAY 3 no recibe los ajustes equivalentes de `Engine.ini` (`r.MotionBlurQuality`, `r.DepthOfFieldQuality`, `r.SceneColorFringeQuality`) para no duplicar claves.

#### Específicos de Marvel Rivals — `GameUserSettings.ini` `[/Script/Marvel.MarvelGameUserSettings]`

| Ajuste (clave) | Descripción | Valores |
|---|---|---|
| Resolución interna (`ScreenPercentage`) | Escala de render interno. 100% = nativo. | Off=100%, Cons=100%, Bal=90%, Agr=80%, Ultra=67% |
| NVIDIA Reflex (`bNvidiaReflex`) | Reduce latencia (solo GPUs NVIDIA compatibles). | Activado = `True` / sin tocar = `False` |

Marvel Rivals: `Engine.ini` está habilitado de forma **experimental**. El juego puede ignorarlo, bloquearlo o reescribirlo al cambiar opciones o por sincronización en la nube; si eso pasa, vuelve a aplicar o deja desmarcados los ajustes de `Engine.ini`.

Las secciones de `Engine.ini` que aparecen a continuación se aplican a **Killing Floor 3, PAYDAY 3, Marvel Rivals y Custom UE5 Game** (en Marvel Rivals y Custom, de forma experimental).

#### Post-proceso — `Engine.ini` `[SystemSettings]`

| Ajuste (clave) | Descripción | Valores/niveles |
|---|---|---|
| Desenfoque de movimiento (`r.MotionBlurQuality`) | Desactiva el desenfoque por movimiento (mayor claridad). | Ultra/activado = 0, Off = 1 |
| Profundidad de campo (`r.DepthOfFieldQuality`) | Desactiva el desenfoque de profundidad de campo. | 0 / 1 |
| Destellos de lente (`r.LensFlareQuality`) | Desactiva los destellos de lente. | 0 / 1 |
| Aberración cromática (`r.SceneColorFringeQuality`) | Desactiva la aberración cromática. | 0 / 1 |
| Grano de película (`r.FilmGrain`) | Desactiva el grano de película. | 0 / 1 |
| Cuantización de grano (`r.Tonemapper.GrainQuantization`) | Desactiva la cuantización de grano. | 0 / 1 |
| Bloom (`r.BloomQuality`) | Reduce/desactiva el bloom. | Off=5, Cons=3, Bal=1, Agr=0, Ultra=0 (Agr/Ultra agrupados) |

#### Efectos — `Engine.ini` `[SystemSettings]`

| Ajuste (clave) | Descripción | Valores/niveles |
|---|---|---|
| Niebla volumétrica (`r.VolumetricFog`) | Reduce/desactiva la niebla volumétrica (costosa en recursos). | Off=1, Cons=1, Bal=0, Agr=0, Ultra=0 (Off/Cons y Bal/Agr/Ultra agrupados) |
| Nubes volumétricas (`r.VolumetricCloud`) | Desactiva las nubes volumétricas si se usan. | 0 / 1 |
| Desactivar distorsión (`r.DisableDistortion`) | Desactiva la distorsión de pantalla. | 1 / 0 |
| Niebla simple (`r.Fog`) | Niebla no volumétrica. Se recomienda dejar en 1 salvo que sea necesario. | Off/Cons/Bal/Agr=1, Ultra=0 |

#### Sombras — `Engine.ini` `[SystemSettings]`

| Ajuste (clave) | Descripción | Valores/niveles |
|---|---|---|
| Sombras de contacto (`r.ContactShadows`) | Desactiva las sombras de contacto. | 0 / 1 |
| Resolución máxima de sombras (`r.Shadow.MaxResolution`) | Limita la resolución de las sombras. En la aplicación se muestra en píxeles. | Off=2048 px, Cons=1024 px, Bal=512 px, Agr=256 px, Ultra=128 px |
| Cascadas CSM (`r.Shadow.CSM.MaxCascades`) | Menos cascadas reducen el costo de las sombras lejanas. | Off=4, Cons=2, Bal=1, Agr=1, Ultra=1 (Bal/Agr/Ultra agrupados) |
| Escala de distancia de sombras (`r.Shadow.DistanceScale`) | Reduce la distancia de las sombras. En la aplicación se muestra como multiplicador. | Off=1x, Cons=0.85x, Bal=0.7x, Agr=0.6x, Ultra=0.5x |

#### Reflejos / Iluminación global — `Engine.ini` `[SystemSettings]`

| Ajuste (clave) | Descripción | Valores/niveles |
|---|---|---|
| SSR (`r.SSR.Quality`) | Reflejos en espacio de pantalla. 0 desactiva. | Off=3, Cons=2, Bal=1, Agr=0, Ultra=0 (Agr/Ultra agrupados) |
| Oclusión ambiental (`r.AmbientOcclusionLevels`) | Niveles de oclusión ambiental. 0 desactiva. | Off=3, Cons=2, Bal=1, Agr=0, Ultra=0 (Agr/Ultra agrupados) |
| Escala SSS (`r.SSS.Scale`) | Escala de dispersión subsuperficial. | Off=1, Cons=1, Bal=0.5, Agr=0, Ultra=0 (Off/Cons y Agr/Ultra agrupados) |
| Conjunto de muestras SSS (`r.SSS.SampleSet`) | Calidad del muestreo de dispersión subsuperficial. | Off=2, Cons=1, Bal=0, Agr=0, Ultra=0 (Bal/Agr/Ultra agrupados) |

#### Streaming / Stutter — `Engine.ini` `[SystemSettings]`

| Ajuste (clave) | Descripción | Valores/niveles |
|---|---|---|
| Limitar pool a VRAM (`r.Streaming.LimitPoolSizeToVRAM`) | Evita que el streaming use más VRAM de la disponible (menos tirones/bloqueos). | Activado=1 / Desactivado=0 |
| Pool de texturas MB (`r.Streaming.PoolSize`) | Tamaño del pool de texturas. Ajustar según la VRAM (6-8GB: 2048, 8-10GB: 3072, 12GB: 4096). | Off=1000 (`El juego lo maneja`), Cons=3072 MB, Bal=2048 MB, Agr=1536 MB, Ultra=1024 MB |
| Sesgo de mipmaps (`r.Streaming.MipBias`) | Fuerza mipmaps más bajos para ahorrar VRAM (puede reducirse la nitidez). | Off=0, Cons=0, Bal=0, Agr=1, Ultra=2 (Off/Cons/Bal agrupados) |

#### CPU / Latencia — `Engine.ini` `[SystemSettings]`

| Ajuste (clave) | Descripción | Valores/niveles |
|---|---|---|
| Retraso de un hilo de frame (`r.OneFrameThreadLag`) | Puede mejorar la fluidez; desactivar si se observa retraso de entrada. | Off/Cons/Bal=1, Agr/Ultra=0 |
| Finalizar frame actual (`r.FinishCurrentFrame`) | Puede estabilizar el ritmo de frames en algunos casos. | Off/Cons/Bal=0, Agr/Ultra=1 |
| Filtrado anisotrópico (`r.MaxAnisotropy`) | Bajo impacto. 16 = máximo. En la aplicación se muestra como multiplicador. | Off=16x, Cons=8x, Bal=4x, Agr=2x, Ultra=0x |

### Presets

- **Rendimiento máximo (competitivo, seguro):** reduce los ajustes de mayor impacto pero mantiene la distancia de visión en nivel conservador para no ocultar enemigos.
- **Balanceado:** mejora los FPS sin degradar demasiado la imagen.
- **Conservador:** solo cambios de stutter y post-procesado molestos.
- **Restaurar valores seguros:** aplica valores de reversión (Off) a los ajustes seleccionados.

Los presets son comunes a los cuatro perfiles. En Marvel Rivals, la resolución interna (`ScreenPercentage`) solo cambia si eliges explícitamente ese ajuste; el preset de rendimiento máximo lo deja sin tocar.

### Engine.ini

En **Killing Floor 3** y **PAYDAY 3**, la aplicación marca `Engine.ini` como **Solo lectura** al aplicar o restaurar para evitar que el juego lo reinicie al cambiar ajustes dentro del juego. Al volver a aplicar, la aplicación quita temporalmente el atributo para poder escribir los cambios.

**Marvel Rivals:** `Engine.ini` está habilitado de forma **experimental**. El juego puede ignorarlo, bloquearlo o reescribirlo; si ocurre, vuelve a aplicar. Los ajustes incluidos son los mismos seguros de rendimiento/post-proceso usados en los otros perfiles (sin ventaja competitiva).

### Estructura del proyecto

| Ruta | Contenido |
|---|---|
| `Games/IGameProfile.cs` | Contrato de un juego: rutas, validación, detección, catálogo y política de `Engine.ini`. |
| `Games/GameProfileRegistry.cs` | Registro de juegos disponibles (Killing Floor 3, PAYDAY 3 y Marvel Rivals). |
| `Games/Ue5TweakFactory.cs` | Fábrica común de ajustes UE5: escalabilidad, `Engine.ini` y claves de `GameUserSettings`. |
| `Games/KillingFloor3Profile.cs` | Perfil de KF3: carpeta Nightfall, config, requisitos. |
| `Games/KillingFloor3TweakCatalog.cs` | Catálogo de ajustes de KF3. |
| `Games/Payday3Profile.cs` | Perfil de PAYDAY 3: carpeta, config y requisitos. |
| `Games/Payday3TweakCatalog.cs` | Catálogo de PAYDAY 3 (incluye ajustes propios de Starbreeze). |
| `Games/MarvelRivalsProfile.cs` | Perfil de Marvel Rivals: carpeta, config y requisitos. |
| `Games/MarvelRivalsTweakCatalog.cs` | Catálogo de Marvel Rivals (incluye `Engine.ini` experimental). |
| `Games/CustomUe5Profile.cs` | Perfil genérico: rutas elegidas por el usuario, validación de config UE5 y detección en LocalAppData. |
| `Games/CustomUe5TweakCatalog.cs` | Catálogo UE5 común para juegos personalizados. |
| `Services/OptimizerService.cs` | `GameLocator` + `OptimizerService` guiados por el perfil: rutas, backups, aplicar/restaurar. |
| `Services/AppSettingsStore.cs` | Persistencia JSON por juego en LocalAppData. |
| `Services/SteamLibraryLocator.cs` | Detección de instalaciones en bibliotecas de Steam. |
| `Models/AppSettings.cs` | Estado persistente: idioma, último juego y datos por juego. |
| `Models/TweakLocalization.cs` | Nombres/descripciones bilingües de los ajustes. |

### Cómo añadir un juego nuevo

1. Implementa `IGameProfile` con las rutas, validación, detección y catálogo del juego, e indica si admite `Engine.ini` (`SupportsEngineIni`/`MakeEngineIniReadOnly`) (puedes basarte en `KillingFloor3Profile`).
2. Regístralo en `GameProfileRegistry`.
3. Reutiliza `Ue5TweakFactory` para los ajustes UE5 comunes y añade solo los específicos del juego.
4. Añade sus textos a `Localization` y `TweakLocalization`.

No hace falta tocar la interfaz ni la lógica de aplicación, backups o restauración.

Si solo quieres optimizar **otro juego UE5 sin programar nada**, elige el perfil **Custom UE5 Game**: ya usa rutas propias y el catálogo UE5 común.

---

## English

### Description

Tool for **Killing Floor 3**, **PAYDAY 3**, **Marvel Rivals** and **any other UE5 game** (Custom profile) that modifies only user `.ini` configuration files to improve FPS and reduce stutter, without touching game executables or assets.

### Supported games and expansion (UE5)

The app includes a **game selector** and an independent profile for each title:

- **Killing Floor 3** (Nightfall): `GameUserSettings.ini` + `Engine.ini` (marked Read-only).
- **PAYDAY 3**: `GameUserSettings.ini` + `Engine.ini` (marked Read-only).
- **Marvel Rivals**: `GameUserSettings.ini` + `Engine.ini` (**experimental**: the game may ignore or rewrite it).
- **Custom UE5 Game (experimental)**: generic profile for any other Unreal Engine 5 game. You pick the game folder and config folder; the app applies only common/safe UE5 tweaks, checks that `GameUserSettings.ini` looks like an Unreal config and warns (without blocking) if the config name does not seem to match the game.

Each game is defined by an `IGameProfile` profile that provides its paths, validation, detection, catalog and `Engine.ini` policy:

- `GameProfileRegistry` lists the registered games.
- `Games/Ue5TweakFactory.cs` holds the shared UE5 tweaks; each catalog only adds or removes what its game supports.
- Localization, per-game persistence and the UI are reusable components.


### How to use

1. Open `UE5MultiGameOptimizer.exe` (or the solution in Visual Studio).
2. Select the language at startup (changeable later from the app).
3. Choose the game in the **Game:** selector (Killing Floor 3, PAYDAY 3, Marvel Rivals or Custom UE5 Game).
4. On each game's first launch the folder is **empty**: use **Browse...** to pick it or **Detect** to search your Steam libraries.
   - Killing Floor 3: `…\steamapps\common\Nightfall`
   - PAYDAY 3: `…\steamapps\common\PAYDAY3`
   - Marvel Rivals: `…\steamapps\common\MarvelRivals`
   - Custom UE5 Game: no fixed path; use **Browse...** to pick the game root. **Detect** tries to find the UE5 config in `%LOCALAPPDATA%`.
5. Check the config folder (defaults per game):
   - Killing Floor 3: `%LOCALAPPDATA%\Nightfall\Saved\Config\WindowsClient`
   - PAYDAY 3: `%LOCALAPPDATA%\PAYDAY3\Saved\Config\Windows`
   - Marvel Rivals: `%LOCALAPPDATA%\Marvel\Saved\Config\Windows`
   - Custom UE5 Game: the folder you choose (it must contain `GameUserSettings.ini`).
6. Choose a preset or tweak manually.
7. Check/uncheck **Apply** per tweak and **double-click** a row to change its level.
8. Click **Apply selected changes** (with the game closed). An automatic backup is created.

### First run and persistence

- The game folder has **no hardcoded path**: on each game's first launch it starts empty and you choose it with **Browse...** or **Detect**.
- **Detect** finds the installation in Steam libraries, including those on other drives.
- The config folder defaults to that game's path (see the table under **How to use**).
- Preferences are stored per game in `%LOCALAPPDATA%\UE5MultiGameOptimizer\settings.json`: paths, each tweak's state and level, selected preset, backup checkbox, language and last opened game.
- Switching games **loses nothing**: every game keeps its own paths, tweak selection and preset.
- In **Custom UE5 Game**, you choose the game and config folders; **Detect**/**Browse...** also tries to locate the UE5 config folder in `%LOCALAPPDATA%`.
- For **Marvel Rivals**, `Engine.ini` is experimental: the game may ignore or rewrite it. If you don't see changes, reapply or try using only `GameUserSettings.ini` tweaks.

### Custom UE5 profile (any other UE5 game)

No new profile needs to be coded: select **Custom UE5 Game** in the game selector and choose the paths.

- **Game folder:** the game root; any existing folder is accepted because UE5 titles do not all follow the same layout (`Binaries/Win64`, `Content/Paks`, etc.).
- **Config folder:** the one containing `GameUserSettings.ini` (usually `%LOCALAPPDATA%\<Project>\Saved\Config\Windows*`). If missing, **Detect** looks for UE5 candidates in `%LOCALAPPDATA%`.
- **Validation:** the real requirement is that `GameUserSettings.ini` has typical Unreal sections (`[ScalabilityGroups]` or `[/Script/Engine.GameUserSettings]`). A config that does not look like UE5 blocks applying.
- **Advisory warning:** if the AppData project name does not match the game, a warning is logged but applying is not blocked. Check that the config belongs to the same game before applying.
- **Tweaks:** uses the shared UE5 catalog (scalability + safe `Engine.ini`), with no KF3/PAYDAY 3/Marvel Rivals proprietary keys. `Engine.ini` is set read-only after apply.

### Safety

It only modifies user configuration files. It does NOT modify `.exe`, `.pak` files, plugins, or the `EasyAntiCheat/` folder.

- **Killing Floor 3** and **PAYDAY 3**: `GameUserSettings.ini` and `Engine.ini`.
- **Marvel Rivals**: `GameUserSettings.ini` and `Engine.ini` (experimental).
- **Custom UE5 Game**: `GameUserSettings.ini` and `Engine.ini` (generic profile; check the log warnings).

### Levels

| Level | Description |
|---|---|
| **Off (revert)** | Writes the app-defined "safe/default" value for that tweak (reverts the tweak). |
| **Conservative** | Light improvement; prioritizes visual quality. |
| **Balanced** | Middle ground between quality and performance. |
| **Aggressive** | More performance, more noticeable visual loss. |
| **Ultra (max performance)** | Maximum performance / lowest visual cost for that tweak. |
| **(on/off)** | The tweak has no levels: when checked it applies the recommended value; when set to Off it applies the revert value. |

### Important notes

- **"Apply" checkbox unchecked** = the app **does not touch** that key (leaves it as-is).
- **Checked + Off level** = the app **writes** the revert/default value for that key.
- Real "stock" values can vary by PC; that's why the app creates backups before applying.

### Value display ("Level / value" column)

- Numeric tweaks show the actual value that will be written: **FPS limit** (`Unlimited`, `120 FPS`, `90 FPS`, `60 FPS`), **Texture pool** (`Game-managed`, `3072 MB`, ...), **Max shadow resolution** (`2048 px`, ...), **Shadow distance scale** (`0.85x`, ...) and **Anisotropic filtering** (`16x`, ...).
- If several levels write exactly the same value, the app groups them into a single option (e.g. `Off/Conservative/Balanced`) and double-click only cycles through groups that change the result.

### Available tweaks

#### Quality (Scalability) — `GameUserSettings.ini` `[ScalabilityGroups]`

| Tweak (key) | Description | Levels (Off / Conservative / Balanced / Aggressive / Ultra) |
|---|---|---|
| Shadows (`sg.ShadowQuality`) | Dynamic shadow quality. High GPU impact. | 3 / 2 / 1 / 1 / 0 |
| Global Illumination (`sg.GlobalIlluminationQuality`) | GI/Lumen quality. High GPU/CPU impact. | 3 / 2 / 1 / 1 / 0 |
| Reflections (`sg.ReflectionQuality`) | Reflection quality. Medium/high impact. | 3 / 2 / 1 / 1 / 0 |
| Post-processing (`sg.PostProcessQuality`) | Post-process effects quality. | 3 / 2 / 1 / 1 / 0 |
| Textures (`sg.TextureQuality`) | Texture quality. Lower values save VRAM but reduce sharpness. | 3 / 2 / 2 / 1 / 0 |
| Effects/particles (`sg.EffectsQuality`) | Particle/effects quality. | 3 / 2 / 1 / 1 / 0 |
| Foliage (`sg.FoliageQuality`) | Foliage density/quality. | 3 / 2 / 1 / 1 / 0 |
| Shading quality (`sg.ShadingQuality`) | Material/shading quality. | 3 / 2 / 1 / 1 / 0 |
| View distance (`sg.ViewDistanceQuality`) | Drawing/rendering distance of effects (for example, blood splatter). | 3 / 2 / 2 / 1 / 0 |
| Anti-Aliasing (`sg.AntiAliasingQuality`) | Anti-aliasing quality (PAYDAY 3 and Marvel Rivals). | 3 / 2 / 1 / 1 / 0 |
| Landscape quality (`sg.LandscapeQuality`) | Landscape quality (PAYDAY 3 only). | 3 / 2 / 1 / 1 / 0 |

The exact list depends on the game: Killing Floor 3 does not expose Anti-Aliasing or Landscape, and Marvel Rivals does not expose Landscape.

#### Performance — `GameUserSettings.ini`

| Tweak (key) | Description | Values |
|---|---|---|
| Dynamic resolution (`bUseDynamicResolution`) | Lets the game lower resolution automatically to keep FPS. | On = `True` / Off = `False` (on/off) |
| FPS limit (`FrameRateLimit`) | Limits FPS for stability. `0` = unlimited. | Off=0 (`Unlimited`), Cons=120 FPS, Bal=90 FPS, Agr=60 FPS, Ultra=60 FPS (Agr/Ultra grouped) |

These keys are written in each game's own section:

- Killing Floor 3: `[/Script/Nightfall.NF_UserSettings]` (FPS limit) and `[/Script/Engine.GameUserSettings]` (dynamic resolution).
- PAYDAY 3: `[/Script/Starbreeze.SBZGameUserSettings]`.
- Marvel Rivals: `[/Script/Marvel.MarvelGameUserSettings]`.

#### PAYDAY 3 specific — `GameUserSettings.ini` `[/Script/Starbreeze.SBZGameUserSettings]`

| Tweak (key) | Description | Values |
|---|---|---|
| Motion Blur (`bUseMotionBlur`) | Disables the game's motion blur. | Checked = `False` / untouched = `True` |
| Depth of Field (`bUseDepthOfField`) | Disables the game's depth of field. | Checked = `False` / untouched = `True` |
| Chromatic aberration (`bUseChromaticAberration`) | Disables the game's chromatic aberration. | Checked = `False` / untouched = `True` |

PAYDAY 3 does not get the equivalent `Engine.ini` tweaks (`r.MotionBlurQuality`, `r.DepthOfFieldQuality`, `r.SceneColorFringeQuality`) to avoid duplicate keys.

#### Marvel Rivals specific — `GameUserSettings.ini` `[/Script/Marvel.MarvelGameUserSettings]`

| Tweak (key) | Description | Values |
|---|---|---|
| Internal resolution (`ScreenPercentage`) | Internal render scale. 100% = native. | Off=100%, Cons=100%, Bal=90%, Agr=80%, Ultra=67% |
| NVIDIA Reflex (`bNvidiaReflex`) | Reduces latency (compatible NVIDIA GPUs only). | Checked = `True` / untouched = `False` |

Marvel Rivals: `Engine.ini` is enabled as **experimental**. The game may ignore, block, or rewrite it when changing options or through cloud sync; if that happens, reapply or leave `Engine.ini` tweaks unchecked.

The `Engine.ini` sections below apply to **Killing Floor 3, PAYDAY 3, Marvel Rivals and Custom UE5 Game** (experimental for Marvel Rivals and Custom).

#### Post-processing — `Engine.ini` `[SystemSettings]`

| Tweak (key) | Description | Values/levels |
|---|---|---|
| Motion Blur (`r.MotionBlurQuality`) | Disables motion blur (more clarity). | Ultra/On = 0, Off = 1 |
| Depth of Field (`r.DepthOfFieldQuality`) | Disables DOF blur. | 0 / 1 |
| Lens Flare (`r.LensFlareQuality`) | Disables lens flares. | 0 / 1 |
| Chromatic aberration (`r.SceneColorFringeQuality`) | Disables chromatic aberration. | 0 / 1 |
| Film Grain (`r.FilmGrain`) | Disables film grain. | 0 / 1 |
| Grain Quantization (`r.Tonemapper.GrainQuantization`) | Disables grain quantization. | 0 / 1 |
| Bloom (`r.BloomQuality`) | Reduces/disables bloom. | Off=5, Cons=3, Bal=1, Agr=0, Ultra=0 (Agr/Ultra grouped) |

#### Effects — `Engine.ini` `[SystemSettings]`

| Tweak (key) | Description | Values/levels |
|---|---|---|
| Volumetric fog (`r.VolumetricFog`) | Reduces/disables volumetric fog (expensive). | Off=1, Cons=1, Bal=0, Agr=0, Ultra=0 (Off/Cons and Bal/Agr/Ultra grouped) |
| Volumetric clouds (`r.VolumetricCloud`) | Disables volumetric clouds if used. | 0 / 1 |
| Disable distortion (`r.DisableDistortion`) | Disables screen distortion. | 1 / 0 |
| Simple fog (`r.Fog`) | Non-volumetric fog. Recommended to keep at 1 unless needed. | Off/Cons/Bal/Agr=1, Ultra=0 |

#### Shadows — `Engine.ini` `[SystemSettings]`

| Tweak (key) | Description | Values/levels |
|---|---|---|
| Contact Shadows (`r.ContactShadows`) | Disables contact shadows. | 0 / 1 |
| Max shadow resolution (`r.Shadow.MaxResolution`) | Caps shadow resolution. Shown in pixels in the app. | Off=2048 px, Cons=1024 px, Bal=512 px, Agr=256 px, Ultra=128 px |
| CSM cascades (`r.Shadow.CSM.MaxCascades`) | Fewer cascades = less distant-shadow cost. | Off=4, Cons=2, Bal=1, Agr=1, Ultra=1 (Bal/Agr/Ultra grouped) |
| Shadow distance scale (`r.Shadow.DistanceScale`) | Reduces shadow distance. Shown as a multiplier in the app. | Off=1x, Cons=0.85x, Bal=0.7x, Agr=0.6x, Ultra=0.5x |

#### Reflections / GI — `Engine.ini` `[SystemSettings]`

| Tweak (key) | Description | Values/levels |
|---|---|---|
| SSR (`r.SSR.Quality`) | Screen-space reflections. 0 disables. | Off=3, Cons=2, Bal=1, Agr=0, Ultra=0 (Agr/Ultra grouped) |
| Ambient Occlusion (`r.AmbientOcclusionLevels`) | AO levels. 0 disables. | Off=3, Cons=2, Bal=1, Agr=0, Ultra=0 (Agr/Ultra grouped) |
| SSS Scale (`r.SSS.Scale`) | Subsurface Scattering scale. | Off=1, Cons=1, Bal=0.5, Agr=0, Ultra=0 (Off/Cons and Agr/Ultra grouped) |
| SSS Sample Set (`r.SSS.SampleSet`) | SSS sample quality. | Off=2, Cons=1, Bal=0, Agr=0, Ultra=0 (Bal/Agr/Ultra grouped) |

#### Streaming / Stutter — `Engine.ini` `[SystemSettings]`

| Tweak (key) | Description | Values/levels |
|---|---|---|
| Limit pool to VRAM (`r.Streaming.LimitPoolSizeToVRAM`) | Prevents streaming from using more than available VRAM (less stutter/crashes). | On=1 / Off=0 |
| Texture pool MB (`r.Streaming.PoolSize`) | Texture pool size. Set per your VRAM (6-8GB: 2048, 8-10GB: 3072, 12GB: 4096). | Off=1000 (`Game-managed`), Cons=3072 MB, Bal=2048 MB, Agr=1536 MB, Ultra=1024 MB |
| Mip Bias (`r.Streaming.MipBias`) | Forces lower mipmaps to save VRAM (can look blurrier). | Off=0, Cons=0, Bal=0, Agr=1, Ultra=2 (Off/Cons/Bal grouped) |

#### CPU / Latency — `Engine.ini` `[SystemSettings]`

| Tweak (key) | Description | Values/levels |
|---|---|---|
| One Frame Thread Lag (`r.OneFrameThreadLag`) | May improve smoothness; disable if input lag is observed. | Off/Cons/Bal=1, Agr/Ultra=0 |
| Finish Current Frame (`r.FinishCurrentFrame`) | May stabilize frame pacing in some cases. | Off/Cons/Bal=0, Agr/Ultra=1 |
| Anisotropic filtering (`r.MaxAnisotropy`) | Low impact. 16 = max. Shown as a multiplier in the app. | Off=16x, Cons=8x, Bal=4x, Agr=2x, Ultra=0x |

### Presets

- **Max performance (competitive, safe):** lowers the heaviest settings but keeps view distance at a conservative level so enemies are not hidden.
- **Balanced:** better FPS without degrading visuals too much.
- **Conservative:** only stutter and annoying post-process changes.
- **Restore safe values:** applies revert (Off) values to the selected tweaks.

Presets are shared by all four profiles. In Marvel Rivals, internal resolution (`ScreenPercentage`) only changes if you explicitly select that tweak; the max-performance preset leaves it untouched.

### Engine.ini note

In **Killing Floor 3** and **PAYDAY 3**, the app sets `Engine.ini` to **Read-only** after apply/restore so the game doesn't reset it when you change in-game settings. On the next apply, the app temporarily removes the attribute to write changes.

**Marvel Rivals:** `Engine.ini` is enabled as **experimental**. The game may ignore, block, or rewrite it; if it does, reapply. The included tweaks are the same safe performance/post-process settings used by the other profiles (no competitive advantage).

### Project structure

| Path | Contents |
|---|---|
| `Games/IGameProfile.cs` | Contract for a game: paths, validation, detection, catalog and `Engine.ini` policy. |
| `Games/GameProfileRegistry.cs` | Registry of supported games (Killing Floor 3, PAYDAY 3 and Marvel Rivals). |
| `Games/Ue5TweakFactory.cs` | Shared UE5 tweak factory: scalability, `Engine.ini` and `GameUserSettings` keys. |
| `Games/KillingFloor3Profile.cs` | KF3 profile: Nightfall folder, config, requirements. |
| `Games/KillingFloor3TweakCatalog.cs` | KF3 tweak catalog. |
| `Games/Payday3Profile.cs` | PAYDAY 3 profile: folder, config and requirements. |
| `Games/Payday3TweakCatalog.cs` | PAYDAY 3 catalog (includes Starbreeze-specific settings). |
| `Games/MarvelRivalsProfile.cs` | Marvel Rivals profile: folder, config and requirements. |
| `Games/MarvelRivalsTweakCatalog.cs` | Marvel Rivals catalog (includes experimental `Engine.ini`). |
| `Games/CustomUe5Profile.cs` | Generic profile: user-chosen paths, UE5 config validation and LocalAppData detection. |
| `Games/CustomUe5TweakCatalog.cs` | Shared UE5 catalog for custom games. |
| `Services/OptimizerService.cs` | `GameLocator` + `OptimizerService` driven by the profile: paths, backups, apply/restore. |
| `Services/AppSettingsStore.cs` | Per-game JSON persistence in LocalAppData. |
| `Services/SteamLibraryLocator.cs` | Detects installations in Steam libraries. |
| `Models/AppSettings.cs` | Persistent state: language, last game and per-game data. |
| `Models/TweakLocalization.cs` | Bilingual tweak names/descriptions. |

### How to add a new game

1. Implement `IGameProfile` with the game's paths, validation, detection and tweak catalog, and state whether it supports `Engine.ini` (`SupportsEngineIni`/`MakeEngineIniReadOnly`) (use `KillingFloor3Profile` as a reference).
2. Register it in `GameProfileRegistry`.
3. Reuse `Ue5TweakFactory` for the common UE5 tweaks and add only the game-specific ones.
4. Add its texts to `Localization` and `TweakLocalization`.

The UI and the apply/backup/restore logic do not need to be changed.

If you just want to optimize **another UE5 game without coding**, select the **Custom UE5 Game** profile: it already uses your own paths and the shared UE5 catalog.

---

## Build / Compilar

```powershell
dotnet build "UE5MultiGameOptimizer/UE5MultiGameOptimizer.sln" -c Release
```

Single-file EXE:

```powershell
dotnet publish "UE5MultiGameOptimizer/UE5MultiGameOptimizer.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ".\publish"
```
