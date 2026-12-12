# KF3 Optimizer / Optimizador de KF3

---

## Español

Herramienta para **Killing Floor 3** (UE5 / Nightfall) que ajusta únicamente archivos `.ini` de configuración del usuario para mejorar FPS y reducir tirones (stutter), sin tocar ejecutables ni archivos del juego (seguro frente a Easy Anti-Cheat).

### Cómo usar
1. Abre `KF3Optimizer.exe` (o la solución en Visual Studio).
2. Selecciona el idioma al iniciar (puedes cambiarlo luego dentro de la app).
3. Elige la carpeta del juego (ej. `F:\SteamLibrary\steamapps\common\Nightfall`).
4. Verifica la carpeta de config: `%LOCALAPPDATA%\Nightfall\Saved\Config\WindowsClient`.
5. Elige un preset o ajusta manualmente.
6. Marca/desmarca **Aplicar** por ajuste y haz **doble clic** en una fila para cambiar su nivel.
7. Pulsa **Aplicar cambios seleccionados** (con el juego cerrado). Se crea backup automático.

> **Seguridad:** solo modifica `GameUserSettings.ini` y `Engine.ini` del usuario. No modifica `.exe`, `.pak`, plugins ni la carpeta `EasyAntiCheat/`.

### Qué significa cada nivel

| Nivel | Significado |
|---|---|
| **Off (revertir)** | Escribe el valor "seguro/por defecto" definido por la app para ese ajuste (revierte el tweak). |
| **Conservador** | Mejora ligera, prioriza mantener la calidad visual. |
| **Balanceado** | Punto medio entre calidad y rendimiento. |
| **Agresivo** | Más rendimiento, pérdida visual más notoria. |
| **Ultra (máx rendimiento)** | Máximo rendimiento / mínimo costo visual para ese ajuste. |
| **(on/off)** | El ajuste no tiene niveles: si está marcado se aplica el valor recomendado; si eliges Off se aplica el valor de reversión. |

**Notas importantes:**
- **Checkbox "Aplicar" desmarcado** = la app **no toca** esa clave (la deja como esté).
- **Checkbox marcado + nivel Off** = la app **escribe** el valor de reversión/por defecto de esa clave.
- Algunos valores "por defecto" reales dependen de tu PC; por eso la app crea backups antes de aplicar.

**Visualización de valores (columna "Nivel / valor"):**
- Los ajustes con valor numérico muestran el valor real que se escribirá: **Límite de FPS** (`Sin límite`, `120 FPS`, `90 FPS`, `60 FPS`), **Pool de texturas** (`El juego lo maneja`, `3072 MB`, ...), **Resolución máx. sombras** (`2048 px`, ...), **Escala distancia sombras** (`0.85x`, ...) y **Filtrado anisotrópico** (`16x`, ...).
- Si varios niveles escriben exactamente el mismo valor, la app los agrupa en una sola opción (ej. `Off/Conservador/Balanceado`) y el doble clic solo recorre los grupos que cambian el resultado.

### Ajustes disponibles (DataGridView)

#### Calidad (Scalability) — `GameUserSettings.ini` `[ScalabilityGroups]`
| Ajuste (clave) | Qué hace | Niveles (Off / Conservador / Balanceado / Agresivo / Ultra) |
|---|---|---|
| Sombras (`sg.ShadowQuality`) | Calidad de sombras dinámicas. Alto impacto en GPU. | 3 / 2 / 1 / 1 / 0 |
| Iluminación global (`sg.GlobalIlluminationQuality`) | Calidad de GI/Lumen. Alto impacto en GPU/CPU. | 3 / 2 / 1 / 1 / 0 |
| Reflejos (`sg.ReflectionQuality`) | Calidad de reflejos. Impacto medio/alto. | 3 / 2 / 1 / 1 / 0 |
| Post-procesado (`sg.PostProcessQuality`) | Calidad de efectos de post-proceso. | 3 / 2 / 1 / 1 / 0 |
| Texturas (`sg.TextureQuality`) | Calidad de texturas. Bajar ahorra VRAM pero se ve más borroso. | 3 / 2 / 2 / 1 / 0 |
| Efectos/partículas (`sg.EffectsQuality`) | Calidad de partículas/efectos. | 3 / 2 / 1 / 1 / 0 |
| Follaje (`sg.FoliageQuality`) | Densidad/calidad de follaje. | 3 / 2 / 1 / 1 / 0 |
| Calidad de sombreado (`sg.ShadingQuality`) | Calidad de materiales/shading. | 3 / 2 / 1 / 1 / 0 |
| Distancia de visión (`sg.ViewDistanceQuality`) | Distancia de dibujado. **Ultra = 0** (equivalente a Bajo en juego): máximo rendimiento con poco impacto visual. Para margen competitivo extra usa Conservador/Balanceado. | 3 / 2 / 2 / 1 / 0 |

#### Rendimiento — `GameUserSettings.ini`
| Ajuste (clave) | Qué hace | Valores |
|---|---|---|
| Resolución dinámica (`bUseDynamicResolution`) | Permite bajar resolución automáticamente para mantener FPS. | On = `True` / Off = `False` (on/off) |
| Límite de FPS (`FrameRateLimit`) | Limita FPS para estabilidad. `0` = sin límite. | Off=0 (`Sin límite`), Cons=120 FPS, Bal=90 FPS, Agr=60 FPS, Ultra=60 FPS (Agr/Ultra agrupados) |

#### Post-proceso — `Engine.ini` `[SystemSettings]`
| Ajuste (clave) | Qué hace | Valores/niveles |
|---|---|---|
| Motion Blur (`r.MotionBlurQuality`) | Desactiva desenfoque por movimiento (más claridad). | Ultra/On = 0, Off = 1 |
| Profundidad de campo (`r.DepthOfFieldQuality`) | Desactiva blur de DOF. | 0 / 1 |
| Lens Flare (`r.LensFlareQuality`) | Desactiva destellos de lente. | 0 / 1 |
| Aberración cromática (`r.SceneColorFringeQuality`) | Desactiva aberración cromática. | 0 / 1 |
| Film Grain (`r.FilmGrain`) | Desactiva grano de película. | 0 / 1 |
| Grain Quantization (`r.Tonemapper.GrainQuantization`) | Desactiva cuantización de grano. | 0 / 1 |
| Bloom (`r.BloomQuality`) | Reduce/desactiva bloom. | Off=5, Cons=3, Bal=1, Agr=0, Ultra=0 (Agr/Ultra agrupados) |

#### Efectos — `Engine.ini` `[SystemSettings]`
| Ajuste (clave) | Qué hace | Valores/niveles |
|---|---|---|
| Niebla volumétrica (`r.VolumetricFog`) | Reduce/desactiva niebla volumétrica (costosa). | Off=1, Cons=1, Bal=0, Agr=0, Ultra=0 (Off/Cons y Bal/Agr/Ultra agrupados) |
| Nubes volumétricas (`r.VolumetricCloud`) | Desactiva nubes volumétricas si se usan. | 0 / 1 |
| Desactivar distorsión (`r.DisableDistortion`) | Desactiva distorsión de pantalla. | 1 / 0 |
| Niebla simple (`r.Fog`) | Niebla no volumétrica. Se recomienda dejar en 1 salvo necesidad. | Off/Cons/Bal/Agr=1, Ultra=0 |

#### Sombras — `Engine.ini` `[SystemSettings]`
| Ajuste (clave) | Qué hace | Valores/niveles |
|---|---|---|
| Contact Shadows (`r.ContactShadows`) | Desactiva sombras de contacto. | 0 / 1 |
| Resolución máx. sombras (`r.Shadow.MaxResolution`) | Limita resolución de sombras. En la app se muestra en píxeles. | Off=2048 px, Cons=1024 px, Bal=512 px, Agr=256 px, Ultra=128 px |
| Cascadas CSM (`r.Shadow.CSM.MaxCascades`) | Menos cascadas = menos costo de sombras lejanas. | Off=4, Cons=2, Bal=1, Agr=1, Ultra=1 (Bal/Agr/Ultra agrupados) |
| Escala distancia sombras (`r.Shadow.DistanceScale`) | Reduce distancia de sombras. En la app se muestra como multiplicador. | Off=1x, Cons=0.85x, Bal=0.7x, Agr=0.6x, Ultra=0.5x |

#### Reflejos / GI — `Engine.ini` `[SystemSettings]`
| Ajuste (clave) | Qué hace | Valores/niveles |
|---|---|---|
| SSR (`r.SSR.Quality`) | Reflejos en espacio de pantalla. 0 desactiva. | Off=3, Cons=2, Bal=1, Agr=0, Ultra=0 (Agr/Ultra agrupados) |
| Ambient Occlusion (`r.AmbientOcclusionLevels`) | Niveles de AO. 0 desactiva. | Off=3, Cons=2, Bal=1, Agr=0, Ultra=0 (Agr/Ultra agrupados) |
| SSS Scale (`r.SSS.Scale`) | Escala de Subsurface Scattering. | Off=1, Cons=1, Bal=0.5, Agr=0, Ultra=0 (Off/Cons y Agr/Ultra agrupados) |
| SSS Sample Set (`r.SSS.SampleSet`) | Calidad de muestreo SSS. | Off=2, Cons=1, Bal=0, Agr=0, Ultra=0 (Bal/Agr/Ultra agrupados) |

#### Streaming / Stutter — `Engine.ini` `[SystemSettings]`
| Ajuste (clave) | Qué hace | Valores/niveles |
|---|---|---|
| Limitar pool a VRAM (`r.Streaming.LimitPoolSizeToVRAM`) | Evita que el streaming use más VRAM de la disponible (menos stutter/crashes). | On=1 / Off=0 |
| Pool de texturas MB (`r.Streaming.PoolSize`) | Tamaño del pool de texturas. Ajustar según VRAM (6-8GB: 2048, 8-10GB: 3072, 12GB: 4096). | Off=1000 (`El juego lo maneja`), Cons=3072 MB, Bal=2048 MB, Agr=1536 MB, Ultra=1024 MB |
| Mip Bias (`r.Streaming.MipBias`) | Fuerza mipmaps más bajos para ahorrar VRAM (puede verse borroso). | Off=0, Cons=0, Bal=0, Agr=1, Ultra=2 (Off/Cons/Bal agrupados) |

#### CPU / Latencia — `Engine.ini` `[SystemSettings]`
| Ajuste (clave) | Qué hace | Valores/niveles |
|---|---|---|
| One Frame Thread Lag (`r.OneFrameThreadLag`) | Puede mejorar fluidez; si notas input lag, desactívalo. | Off/Cons/Bal=1, Agr/Ultra=0 |
| Finish Current Frame (`r.FinishCurrentFrame`) | Puede estabilizar frame pacing en algunos casos. | Off/Cons/Bal=0, Agr/Ultra=1 |
| Filtrado anisotrópico (`r.MaxAnisotropy`) | Bajo impacto. 16 = máximo. En la app se muestra como multiplicador. | Off=16x, Cons=8x, Bal=4x, Agr=2x, Ultra=0x |

### Presets
- **Máximo rendimiento (competitivo, seguro):** baja calidad donde más rinde pero mantiene distancia de visión en nivel conservador para no ocultar enemigos.
- **Balanceado:** mejor FPS sin degradar tanto la imagen.
- **Conservador:** solo cambios de stutter/post-proceso molestos.
- **Restaurar valores seguros:** aplica valores de reversión (Off) a los ajustes marcados.

---


- **Nota Engine.ini:** la app marca Engine.ini como **Solo lectura** al aplicar/restaurar para evitar que el juego lo reinicie al cambiar ajustes dentro del juego. Al volver a aplicar, la app quita temporalmente el atributo para poder escribir.

---

## English

Tool for **Killing Floor 3** (UE5 / Nightfall) that adjusts only user `.ini` config files to improve FPS and reduce stutter, without touching game executables/assets (safe regarding Easy Anti-Cheat).

### How to use
1. Open `KF3Optimizer.exe` (or the solution in Visual Studio).
2. Select the language at startup (you can change it later inside the app).
3. Pick the game folder (e.g. `F:\SteamLibrary\steamapps\common\Nightfall`).
4. Verify the config folder: `%LOCALAPPDATA%\Nightfall\Saved\Config\WindowsClient`.
5. Choose a preset or tweak manually.
6. Check/uncheck **Apply** per tweak and **double-click** a row to change its level.
7. Click **Apply selected changes** (with the game closed). An automatic backup is created.

> **Safety:** it only modifies the user's `GameUserSettings.ini` and `Engine.ini`. It does NOT modify `.exe`, `.pak`, plugins, or the `EasyAntiCheat/` folder.

### What each level means

| Level | Meaning |
|---|---|
| **Off (revert)** | Writes the app-defined "safe/default" value for that tweak (reverts the tweak). |
| **Conservative** | Light improvement, prioritizes keeping visual quality. |
| **Balanced** | Middle ground between quality and performance. |
| **Aggressive** | More performance, more noticeable visual loss. |
| **Ultra (max performance)** | Maximum performance / lowest visual cost for that tweak. |
| **(on/off)** | The tweak has no levels: when checked it applies the recommended value; when set to Off it applies the revert value. |

**Important notes:**
- **"Apply" checkbox unchecked** = the app **does not touch** that key (leaves it as-is).
- **Checked + Off level** = the app **writes** the revert/default value for that key.
- Real "stock" values can vary by PC; that's why the app creates backups before applying.

**Value display ("Level / value" column):**
- Numeric tweaks show the actual value that will be written: **FPS limit** (`Unlimited`, `120 FPS`, `90 FPS`, `60 FPS`), **Texture pool** (`Game-managed`, `3072 MB`, ...), **Max shadow resolution** (`2048 px`, ...), **Shadow distance scale** (`0.85x`, ...) and **Anisotropic filtering** (`16x`, ...).
- If several levels write exactly the same value, the app groups them into a single option (e.g. `Off/Conservative/Balanced`) and double-click only cycles through groups that change the result.

### Available tweaks (DataGridView)

#### Quality (Scalability) — `GameUserSettings.ini` `[ScalabilityGroups]`
| Tweak (key) | What it does | Levels (Off / Conservative / Balanced / Aggressive / Ultra) |
|---|---|---|
| Shadows (`sg.ShadowQuality`) | Dynamic shadow quality. High GPU impact. | 3 / 2 / 1 / 1 / 0 |
| Global Illumination (`sg.GlobalIlluminationQuality`) | GI/Lumen quality. High GPU/CPU impact. | 3 / 2 / 1 / 1 / 0 |
| Reflections (`sg.ReflectionQuality`) | Reflection quality. Medium/high impact. | 3 / 2 / 1 / 1 / 0 |
| Post-processing (`sg.PostProcessQuality`) | Post-process effects quality. | 3 / 2 / 1 / 1 / 0 |
| Textures (`sg.TextureQuality`) | Texture quality. Lower saves VRAM but looks blurrier. | 3 / 2 / 2 / 1 / 0 |
| Effects/particles (`sg.EffectsQuality`) | Particle/effects quality. | 3 / 2 / 1 / 1 / 0 |
| Foliage (`sg.FoliageQuality`) | Foliage density/quality. | 3 / 2 / 1 / 1 / 0 |
| Shading quality (`sg.ShadingQuality`) | Material/shading quality. | 3 / 2 / 1 / 1 / 0 |
| View distance (`sg.ViewDistanceQuality`) | Draw distance. **Ultra = 0** (equivalent to Low in-game): max performance with little visual impact. For extra competitive margin use Conservative/Balanced. | 3 / 2 / 2 / 1 / 0 |

#### Performance — `GameUserSettings.ini`
| Tweak (key) | What it does | Values |
|---|---|---|
| Dynamic resolution (`bUseDynamicResolution`) | Lets the game lower resolution automatically to keep FPS. | On = `True` / Off = `False` (on/off) |
| FPS limit (`FrameRateLimit`) | Limits FPS for stability. `0` = unlimited. | Off=0 (`Unlimited`), Cons=120 FPS, Bal=90 FPS, Agr=60 FPS, Ultra=60 FPS (Agr/Ultra grouped) |

#### Post-processing — `Engine.ini` `[SystemSettings]`
| Tweak (key) | What it does | Values/levels |
|---|---|---|
| Motion Blur (`r.MotionBlurQuality`) | Disables motion blur (more clarity). | Ultra/On = 0, Off = 1 |
| Depth of Field (`r.DepthOfFieldQuality`) | Disables DOF blur. | 0 / 1 |
| Lens Flare (`r.LensFlareQuality`) | Disables lens flares. | 0 / 1 |
| Chromatic aberration (`r.SceneColorFringeQuality`) | Disables chromatic aberration. | 0 / 1 |
| Film Grain (`r.FilmGrain`) | Disables film grain. | 0 / 1 |
| Grain Quantization (`r.Tonemapper.GrainQuantization`) | Disables grain quantization. | 0 / 1 |
| Bloom (`r.BloomQuality`) | Reduces/disables bloom. | Off=5, Cons=3, Bal=1, Agr=0, Ultra=0 (Agr/Ultra grouped) |

#### Effects — `Engine.ini` `[SystemSettings]`
| Tweak (key) | What it does | Values/levels |
|---|---|---|
| Volumetric fog (`r.VolumetricFog`) | Reduces/disables volumetric fog (expensive). | Off=1, Cons=1, Bal=0, Agr=0, Ultra=0 (Off/Cons and Bal/Agr/Ultra grouped) |
| Volumetric clouds (`r.VolumetricCloud`) | Disables volumetric clouds if used. | 0 / 1 |
| Disable distortion (`r.DisableDistortion`) | Disables screen distortion. | 1 / 0 |
| Simple fog (`r.Fog`) | Non-volumetric fog. Recommended to keep at 1 unless needed. | Off/Cons/Bal/Agr=1, Ultra=0 |

#### Shadows — `Engine.ini` `[SystemSettings]`
| Tweak (key) | What it does | Values/levels |
|---|---|---|
| Contact Shadows (`r.ContactShadows`) | Disables contact shadows. | 0 / 1 |
| Max shadow resolution (`r.Shadow.MaxResolution`) | Caps shadow resolution. Shown in pixels in the app. | Off=2048 px, Cons=1024 px, Bal=512 px, Agr=256 px, Ultra=128 px |
| CSM cascades (`r.Shadow.CSM.MaxCascades`) | Fewer cascades = less distant-shadow cost. | Off=4, Cons=2, Bal=1, Agr=1, Ultra=1 (Bal/Agr/Ultra grouped) |
| Shadow distance scale (`r.Shadow.DistanceScale`) | Reduces shadow distance. Shown as a multiplier in the app. | Off=1x, Cons=0.85x, Bal=0.7x, Agr=0.6x, Ultra=0.5x |

#### Reflections / GI — `Engine.ini` `[SystemSettings]`
| Tweak (key) | What it does | Values/levels |
|---|---|---|
| SSR (`r.SSR.Quality`) | Screen-space reflections. 0 disables. | Off=3, Cons=2, Bal=1, Agr=0, Ultra=0 (Agr/Ultra grouped) |
| Ambient Occlusion (`r.AmbientOcclusionLevels`) | AO levels. 0 disables. | Off=3, Cons=2, Bal=1, Agr=0, Ultra=0 (Agr/Ultra grouped) |
| SSS Scale (`r.SSS.Scale`) | Subsurface Scattering scale. | Off=1, Cons=1, Bal=0.5, Agr=0, Ultra=0 (Off/Cons and Agr/Ultra grouped) |
| SSS Sample Set (`r.SSS.SampleSet`) | SSS sample quality. | Off=2, Cons=1, Bal=0, Agr=0, Ultra=0 (Bal/Agr/Ultra grouped) |

#### Streaming / Stutter — `Engine.ini` `[SystemSettings]`
| Tweak (key) | What it does | Values/levels |
|---|---|---|
| Limit pool to VRAM (`r.Streaming.LimitPoolSizeToVRAM`) | Prevents streaming from using more than available VRAM (less stutter/crashes). | On=1 / Off=0 |
| Texture pool MB (`r.Streaming.PoolSize`) | Texture pool size. Set per your VRAM (6-8GB: 2048, 8-10GB: 3072, 12GB: 4096). | Off=1000 (`Game-managed`), Cons=3072 MB, Bal=2048 MB, Agr=1536 MB, Ultra=1024 MB |
| Mip Bias (`r.Streaming.MipBias`) | Forces lower mipmaps to save VRAM (can look blurrier). | Off=0, Cons=0, Bal=0, Agr=1, Ultra=2 (Off/Cons/Bal grouped) |

#### CPU / Latency — `Engine.ini` `[SystemSettings]`
| Tweak (key) | What it does | Values/levels |
|---|---|---|
| One Frame Thread Lag (`r.OneFrameThreadLag`) | May improve smoothness; disable if you feel input lag. | Off/Cons/Bal=1, Agr/Ultra=0 |
| Finish Current Frame (`r.FinishCurrentFrame`) | May stabilize frame pacing in some cases. | Off/Cons/Bal=0, Agr/Ultra=1 |
| Anisotropic filtering (`r.MaxAnisotropy`) | Low impact. 16 = max. Shown as a multiplier in the app. | Off=16x, Cons=8x, Bal=4x, Agr=2x, Ultra=0x |

### Presets
- **Max performance (competitive, safe):** lowers the heaviest settings but keeps view distance at a conservative level so enemies aren't hidden.
- **Balanced:** better FPS without degrading visuals too much.
- **Conservative:** only stutter/annoying post-process changes.
- **Restore safe values:** applies revert (Off) values to the selected tweaks.

---


- **Engine.ini note:** the app sets Engine.ini to **Read-only** after apply/restore so the game doesn't reset it when you change in-game settings. On the next apply, the app temporarily removes the attribute to write changes.

---

## Build / Compilar

```powershell
dotnet build "KF3Optimizer/KF3Optimizer.sln" -c Release
```

Single-file EXE:
```powershell
dotnet publish "KF3Optimizer/KF3Optimizer.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ".\publish"
```
