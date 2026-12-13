# KF3 Optimizer

---

## Español

### Descripción

Herramienta para **Killing Floor 3** (UE5 / Nightfall) que modifica exclusivamente los archivos de configuración `.ini` del usuario para mejorar los FPS y reducir los tirones (stutter), sin tocar ejecutables ni archivos del juego (compatible con Easy Anti-Cheat).

### Compatibilidad y expansión (UE5)

La aplicación sigue siendo **exclusiva para Killing Floor 3** por ahora, pero el código se ha reorganizado para poder **añadir en el futuro otros juegos de Unreal Engine 5** sin duplicar lógica:

- Cada juego se define con un perfil (`IGameProfile`) que aporta rutas, validación, detección y catálogo de ajustes.
- `GameProfileRegistry` centraliza los juegos soportados; hoy solo está registrado Killing Floor 3.
- La localización, la persistencia por juego y la interfaz son componentes reutilizables.


### Uso

1. Ejecutar `KF3Optimizer.exe` (o abrir la solución en Visual Studio).
2. Seleccionar el idioma al inicio (cambiable posteriormente desde la aplicación).
3. En el primer arranque la carpeta del juego aparece **vacía**: usa **Examinar...** para elegirla o **Detectar** para buscarla en las bibliotecas de Steam (ejemplo: `F:\SteamLibrary\steamapps\common\Nightfall`).
4. Verificar la carpeta de configuración: por defecto `%LOCALAPPDATA%\Nightfall\Saved\Config\WindowsClient`.
5. Seleccionar un preset o ajustar los parámetros manualmente.
6. Marcar/desmarcar **Aplicar** por ajuste y hacer doble clic en una fila para cambiar el nivel.
7. Pulsar **Aplicar cambios seleccionados** (con el juego cerrado). Se crea una copia de seguridad automáticamente.

### Primera ejecución y persistencia

- La carpeta del juego **no tiene ruta fija** de fábrica: en el primer arranque está vacía y la eliges con **Examinar...** o **Detectar**.
- **Detectar** localiza la instalación en las bibliotecas de Steam, incluidas las de otras unidades.
- La carpeta de configuración propone por defecto `%LOCALAPPDATA%\Nightfall\Saved\Config\WindowsClient`.
- Las preferencias se guardan por juego en `%LOCALAPPDATA%\KF3Optimizer\settings.json`: rutas, estado y nivel de cada ajuste, preset elegido, casilla de backup, idioma y último juego abierto.
- Al cambiar de juego (cuando haya más de uno) **no se pierde nada**: cada juego conserva su propia entrada.

### Seguridad

Solo se modifican `GameUserSettings.ini` y `Engine.ini` del usuario. No se modifican archivos `.exe`, `.pak`, plugins ni la carpeta `EasyAntiCheat/`.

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
| Distancia de visión (`sg.ViewDistanceQuality`) | Distancia de dibujado/renderizado de efectos (manchas de sangre sobre zeds por ejemplo).  | 3 / 2 / 2 / 1 / 0 |

#### Rendimiento — `GameUserSettings.ini`

| Ajuste (clave) | Descripción | Valores |
|---|---|---|
| Resolución dinámica (`bUseDynamicResolution`) | Permite que el juego reduzca la resolución automáticamente para mantener los FPS. | Activado = `True` / Desactivado = `False` (activado/desactivado) |
| Límite de FPS (`FrameRateLimit`) | Limita los FPS para mayor estabilidad. `0` = sin límite. | 0 (`Sin límite`), 120 FPS, Bal=90 FPS, Ultra=60 FPS |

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

### Engine.ini

La aplicación marca `Engine.ini` como **Solo lectura** al aplicar o restaurar para evitar que el juego lo reinicie al cambiar ajustes dentro del juego. Al volver a aplicar, la aplicación quita temporalmente el atributo para poder escribir los cambios.

### Estructura del proyecto

| Ruta | Contenido |
|---|---|
| `Games/IGameProfile.cs` | Contrato de un juego: rutas, validación, detección y catálogo. |
| `Games/GameProfileRegistry.cs` | Registro de juegos disponibles (hoy solo Killing Floor 3). |
| `Games/KillingFloor3Profile.cs` | Perfil de KF3: carpeta Nightfall, config, requisitos. |
| `Games/KillingFloor3TweakCatalog.cs` | Catálogo de ajustes de KF3. |
| `Services/OptimizerService.cs` | `GameLocator` + `OptimizerService` guiados por el perfil: rutas, backups, aplicar/restaurar. |
| `Services/AppSettingsStore.cs` | Persistencia JSON por juego en LocalAppData. |
| `Services/SteamLibraryLocator.cs` | Detección de instalaciones en bibliotecas de Steam. |
| `Models/AppSettings.cs` | Estado persistente: idioma, último juego y datos por juego. |
| `Models/TweakLocalization.cs` | Nombres/descripciones bilingües de los ajustes. |

### Cómo añadir un juego nuevo

1. Implementa `IGameProfile` con las rutas, validación, detección y catálogo del juego (puedes basarte en `KillingFloor3Profile`).
2. Regístralo en `GameProfileRegistry`.
3. Añade sus textos a `Localization` y `TweakLocalization`.

No hace falta tocar la interfaz ni la lógica de aplicación, backups o restauración.

---

## English

### Description

Tool for **Killing Floor 3** (UE5 / Nightfall) that modifies only user `.ini` configuration files to improve FPS and reduce stutter, without touching game executables or assets (compatible with Easy Anti-Cheat).

### Compatibility and expansion (UE5)

The app is still **exclusive to Killing Floor 3** for now, but the code has been reorganized so **future Unreal Engine 5 games** can be added without duplicating logic:

- Each game is defined by an `IGameProfile` profile that provides its paths, validation, detection and tweak catalog.
- `GameProfileRegistry` lists the supported games; only Killing Floor 3 is registered today.
- Localization, per-game persistence and the UI are reusable components.


### How to use

1. Open `KF3Optimizer.exe` (or the solution in Visual Studio).
2. Select the language at startup (changeable later from the app).
3. On first launch the game folder is **empty**: use **Browse...** to pick it or **Detect** to search your Steam libraries (e.g. `F:\SteamLibrary\steamapps\common\Nightfall`).
4. Check the config folder: defaults to `%LOCALAPPDATA%\Nightfall\Saved\Config\WindowsClient`.
5. Choose a preset or tweak manually.
6. Check/uncheck **Apply** per tweak and **double-click** a row to change its level.
7. Click **Apply selected changes** (with the game closed). An automatic backup is created.

### First run and persistence

- The game folder has **no hardcoded path**: it starts empty and you choose it with **Browse...** or **Detect**.
- **Detect** finds the installation in Steam libraries, including those on other drives.
- The config folder defaults to `%LOCALAPPDATA%\Nightfall\Saved\Config\WindowsClient`.
- Preferences are stored per game in `%LOCALAPPDATA%\KF3Optimizer\settings.json`: paths, each tweak's state and level, selected preset, backup checkbox, language and last opened game.
- Switching games (once more are available) **loses nothing**: every game keeps its own entry.

### Safety

It only modifies the user's `GameUserSettings.ini` and `Engine.ini`. It does NOT modify `.exe`, `.pak` files, plugins, or the `EasyAntiCheat/` folder.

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
| View distance (`sg.ViewDistanceQuality`) | drawing/rendering distance of effects (blood splatter on zeds, for example). | 3 / 2 / 2 / 1 / 0 |

#### Performance — `GameUserSettings.ini`

| Tweak (key) | Description | Values |
|---|---|---|
| Dynamic resolution (`bUseDynamicResolution`) | Lets the game lower resolution automatically to keep FPS. | On = `True` / Off = `False` (on/off) |
| FPS limit (`FrameRateLimit`) | Limits FPS for stability. `0` = unlimited. | Off=0 (`Unlimited`), 120 FPS, 90 FPS, 60 FPS |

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

### Engine.ini note

The app sets `Engine.ini` to **Read-only** after apply/restore so the game doesn't reset it when you change in-game settings. On the next apply, the app temporarily removes the attribute to write changes.

### Project structure

| Path | Contents |
|---|---|
| `Games/IGameProfile.cs` | Contract for a game: paths, validation, detection and catalog. |
| `Games/GameProfileRegistry.cs` | Registry of supported games (only Killing Floor 3 today). |
| `Games/KillingFloor3Profile.cs` | KF3 profile: Nightfall folder, config, requirements. |
| `Games/KillingFloor3TweakCatalog.cs` | KF3 tweak catalog. |
| `Services/OptimizerService.cs` | `GameLocator` + `OptimizerService` driven by the profile: paths, backups, apply/restore. |
| `Services/AppSettingsStore.cs` | Per-game JSON persistence in LocalAppData. |
| `Services/SteamLibraryLocator.cs` | Detects installations in Steam libraries. |
| `Models/AppSettings.cs` | Persistent state: language, last game and per-game data. |
| `Models/TweakLocalization.cs` | Bilingual tweak names/descriptions. |

### How to add a new game

1. Implement `IGameProfile` with the game's paths, validation, detection and tweak catalog (use `KillingFloor3Profile` as a reference).
2. Register it in `GameProfileRegistry`.
3. Add its texts to `Localization` and `TweakLocalization`.

The UI and the apply/backup/restore logic do not need to be changed.

---

## Build / Compilar

```powershell
dotnet build "KF3Optimizer/KF3Optimizer.sln" -c Release
```

Single-file EXE:

```powershell
dotnet publish "KF3Optimizer/KF3Optimizer.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ".\publish"
```
