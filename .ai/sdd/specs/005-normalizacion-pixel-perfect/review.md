# Review: Estándar Pixel-Perfect Global, Cámara 2D y Normalización de Prefabs (F16)

> Requirements: @requirements.md
> Design: @design.md
> Tasks: @tasks.md
> Date: 2026-12-17
> Verdict: Approved with follow-ups

## Coverage Check

| Requirement | Expected Coverage | Status | Evidence / Notes |
|---|---|---|---|
| **FR-001** (Importación Pixel Art global) | `.meta` propios en `Assets/Features/`, `Assets/Environment/` y `ProyectilPlaceholder` (`T1`, `T2`, `T6`) | Pass | Auditoría PowerShell 5.1 verificada: `META_TOTAL=37 | META_ISSUES=0` (`spritePixelsToUnits: 16`, `filterMode: 0`, `enableMipMap: 0`, `compressionQuality: 0`, y `textureCompression: 0` en `.png.meta` activos). |
| **FR-002** (Escala uniforme `1:1` en prefabs y volteo `flipX`) | `MOVIMIENTO.cs`, `ProyectilPlaceholder.aseprite`, 5 prefabs jugables (`T2`, `T3`, `T4`, `T6`) | Pass | `PREFAB_NON_UNIT=0` bajo `Assets/Features/`. `MOVIMIENTO.cs` reemplaza `localScale.x *= -1` por `SpriteRenderer.flipX` + espejado de `controladorAtaque`. `ProyectilPlaceholder.prefab` apunta al sprite `8×8 px` (`guid: 136e35b58ed044ab8675b7fb98645061`). |
| **FR-003** (Encuadre Pixel-Perfect `320×180` en todas las escenas) | `PixelPerfectCamera` + `CinemachinePixelPerfect` (`T5`, `T6`) | Pass | Las `9/9` escenas del proyecto reportan `PPC=True` (`m_AssetsPPU: 16`, `m_RefResolutionX: 320`, `m_RefResolutionY: 180`, `m_CropFrame: 3` Windowbox, `m_GridSnapping: 2` UpscaleRT, `m_FilterMode: 1` Point), `Ortho=5.625`, `DupID=0`; `Nivel_01.unity` tiene `CMPP=2`. |
| **FR-004** (Recalibración de gameplay, colisiones y rangos) | Colliders, `ControladorAtaque`, `ControladorEnemigo2D`, `AlmaMula.asset` (`T4`, `T5`, `T6`) | Pass | Prefabs y Blackboard recalibrados (`RangoMinimo=3`, `DistanciaSegura=5.5`, `RangoDeseado=6.5`, `RangoAtaque=9`, `ToleranciaVertical=0.75`). Suites PlayMode y alineación de sprites confirmadas `PASS` por el usuario. |
| **FR-005** (Alineación y legibilidad de UI / HUD) | `CanvasScaler` en escenas con UI (`T5`, `T6`) | Pass | `MainMenu`, `Nivel_00_Intro`, `Nivel_01`, `Exterior`, `Interiior de CastleForte` y `primerPlano` unificados en `1920×1080` (`ScaleWithScreenSize`, `Match=0.5`, `ScreenSpaceOverlay`), normalizando `TextoGameOver` a `localScale = (1, 1, 1)`. |
| **FR-006** (Prevención de *seams* y *pixel jitter*) | `upscaleRT = true`, `Rigidbody2D.interpolation = None`, estándar `Sprite Atlas` (`T5`) | Pass | `m_GridSnapping: 2` / `m_UpscaleRT: 1` habilitados en todas las escenas y `m_Interpolate: 0` en entidades 2D; política `Sprite Atlas` (`Padding=4`) documentada para `F18`. |
| **FR-007** (Limpieza conservadora de duplicados huérfanos) | Auditoría GUID y remoción de 10 copias sin referencias (`T1`, `T6`) | Pass | `DELETED_GUID_REFS=0` para los `10` archivos eliminados; `Player_Walk.anim` conserva su referencia intacta a `Juancito Caminar.aseprite` (`guid: d7beca6725768cb489b93f0966f3b577`); `Assets/Material/` intacto. |
| **NFR-001** (Cero Mixels — `P-007`) | Auditorías PowerShell de `.meta` y `.prefab` (`T1`–`T6`) | Pass | `META_ISSUES=0` y `PREFAB_NON_UNIT=0`. |
| **NFR-002** (Estabilidad y cero errores — `P-005`) | Guardas de nulidad, compilación C# y PlayMode (`T3`–`T6`) | Pass | `dotnet build` = `0 Error(s)`; PlayMode `PASS` confirmado por el usuario sin errores bloqueantes. |
| **NFR-003** (Rendimiento fluido) | Renderizado `320×180` con `upscaleRT` (`T5`, `T6`) | Pass | Configuración estándar URP 2D aplicada y probada en PlayMode sin degradación reportada. |
| **NFR-004** (Integridad de `.meta` y GUIDs) | Conservación de GUIDs y borrado emparejado (`T1`, `T6`) | Pass | GUIDs preservados en `36` `.meta` actualizados y `10` pares archivo+`.meta` removidos limpiamente. |

## Task Completion Check

| Task | Status | Evidence / Notes |
|---|---|---|
| **T1** (Limpieza duplicados y `.meta` `PPU = 16`) | Pass | `10` duplicados huérfanos eliminados (`DELETED_GUID_REFS=0`); `36` `.meta` normalizados (`META_ISSUES=0`). |
| **T2** (Sprite `8×8` `ProyectilPlaceholder.aseprite`) | Pass | Creado con MCP `aseprite`; `view_sprite`, `get_color_stats` (3 colores) y `lint_sprite` (`0` sueltos) limpios; `.meta` en `PPU=16`, `Point`. |
| **T3** (Refactor `MOVIMIENTO.cs` con `flipX`) | Pass | Sin `localScale` en `MOVIMIENTO.cs`; auto-resolución segura de `spriteRenderer` y `controladorAtaque`; `dotnet build` con `0 Error(s)`. |
| **T4** (Prefabs `1:1` y Blackboard `AlmaMula.asset`) | Pass | `PREFAB_NON_UNIT=0`; colliders, `ControladorAtaque`, `ControladorEnemigo2D`, Blackboard y sprite `ProyectilPlaceholder` vinculados y validados. |
| **T5** (`PixelPerfectCamera`, `CinemachinePixelPerfect`, UI y escenas) | Pass | `9/9` escenas verificadas (`PPC=True`, `Ortho=5.625`, `DupID=0`), `CMPP=2` en `Nivel_01`, `CanvasScaler` unificados en `1920×1080`. |
| **T6** (Validación PlayMode y auditoría final `P-007`) | Pass | Auditorías PowerShell en 0 anomalías; PlayMode `PASS` y alineación visual de sprites confirmados por el usuario. |

## Design Check

| Design Area / Decision | Status | Notes |
|---|---|---|
| **TD-001** (`PixelPerfectCamera` `320×180` + `CinemachinePixelPerfect`) | Pass | Implementado en todas las escenas (`Windowbox`, `UpscaleRenderTexture`, `Point`, `ortho=5.625`) y cámaras Cinemachine de `Nivel_01`. |
| **TD-002** (Volteo vía `SpriteRenderer.flipX` en `Movimiento2D`) | Pass | Implementado con propiedad `DireccionHorizontal` y espejado de `controladorAtaque` manteniendo contratos previos. |
| **TD-003** (Sprite pixel-art propio `8×8 px` para `ProyectilPlaceholder`) | Pass | `ProyectilPlaceholder.aseprite` creado, auditado y vinculado en `ProyectilPlaceholder.prefab`. |
| **TD-004** (`CanvasScaler` `1920×1080` bajo `Screen Space - Overlay`) | Pass | Aplicado en los `Canvas` principales de UI; ver Follow-up 1 por `Canvas` World Space de asset externo en `Interiior de CastleForte`. |
| **TD-005** (Limpieza conservadora de 10 duplicados sin referencias) | Pass | `10` pares removidos sin referencias rotas; `Juancito Caminar.aseprite` y `Assets/Material/` preservados. |

## Code & Asset Quality Check

- [x] Sigue las convenciones del proyecto (`conventions.md`, `art-pipeline.md`, `P-005`, `P-006`, `P-007`).
- [x] Sin duplicación innecesaria ni sobre-ingeniería en `MOVIMIENTO.cs`.
- [x] Manejo seguro de referencias nulas (`spriteRenderer`, `controladorAtaque`, `CombateJugador`) en `MOVIMIENTO.cs` (ver Follow-up 4 como mejora menor preexistente en `FixedUpdate`).
- [x] Cero *mixels* introducidos por escala de `Transform` o filtrado bilinear en assets propios (`META_ISSUES=0`, `PREFAB_NON_UNIT=0`).
- [x] Sin assets de terceros nuevos ni violaciones de `P-006`; `.meta` y GUIDs preservados.

## Verification

```text
VERIFICATION REPORT
Claim: Compilación C# tras implementación de Spec 005
Command: dotnet build Assembly-CSharp.csproj -nologo
Exit code: 0
Summary: Build succeeded. 0 Error(s), 1 Warning(s) (CS0618 preexistente fuera de alcance en Assets/_Core/SceneManagement/AdministradorEscenas.cs:36).
Verdict: PASS
```

```text
VERIFICATION REPORT
Claim: Auditoría global de .meta, .prefab, escenas .unity y GUIDs eliminados
Command: Auditoría PowerShell 5.1 (.meta, .prefab, escenas, DELETED_GUID_REFS, Player_Walk.anim, ProyectilPlaceholder.prefab)
Exit code: 0
Summary: META_TOTAL=37 | META_ISSUES=0; PREFAB_NON_UNIT=0; 9/9 escenas con PPC=True, Ortho=5.625, DupID=0 (CMPP=2 en Nivel_01); DELETED_GUID_REFS=0; PLAYER_WALK_REF_OK=Player_Walk.anim; PROJ_SPRITE vinculado a guid 136e35b58ed044ab8675b7fb98645061.
Verdict: PASS
```

```text
VERIFICATION REPORT
Claim: Validación PlayMode y alineación visual en Unity Editor
Command: Ejecución manual PlayMode (PruebaProyectiles.unity, PruebaAlmaMula.unity y revisión visual de sprites)
Exit code: not applicable
Summary: Confirmado PASS por el usuario ("tengo los pass, los sprites parecieran estar correctamente alineados"); rearmado visual de composición de escenas diferido al flujo de escenarios / F18.
Verdict: PASS
```

## Issues Found

### Follow-up 1 (Baja): `HumongousEttin` y su barra `800×600` World Space en `Interiior de CastleForte.unity`
- **Descripción:** La escena `Assets/Scenes/Interiior de CastleForte.unity` conserva un segundo `CanvasScaler` (`800×600`) en World Space perteneciente al enemigo placeholder externo `HumongousEttin` (`Assets/Material/`).
- **Impacto:** Ninguno en el estándar propio (`Assets/Material/` quedó explícitamente fuera de alcance en `D-003` / `Out of Scope`).
- **Recomendación:** Reemplazar `HumongousEttin` por el jefe final **Segundo** y su barra propia al ejecutar `F11` / `F17`.

### Follow-up 2 (Baja / Esperado): Rearmado visual de escenas y proporciones de dibujo pendientes (`F17`, `F18`)
- **Descripción:** Al llevar prefabs e instancias a `1:1` con `PPU = 16`, quedan expuestas las diferencias intrínsecas de lienzo (`Mate` en `32×32`, fondos de `Estación`/`Castillo` en `750×563`) y se requiere rearmar la puesta en escena de los niveles.
- **Impacto:** Esperado y documentado en `requirements.md` (`Overview`, `Out of Scope`) y `D-001`.
- **Recomendación:** Continuar con el rearmado de escenas junto a `F17` (redibujo de sprites `1:1` con MCP `aseprite`) y `F18` (escenarios `320×180`).

### Follow-up 3 (Baja): Ubicación de `Juancito Caminar.aseprite` en `Assets/Arte/`
- **Descripción:** `Assets/Arte/Animaciones/AnimacionesDrive/Juancito Caminar.aseprite` se conservó fuera de `Assets/Features/Player/` para no alterar `Player_Walk.anim`.
- **Impacto:** Bajo; el archivo está normalizado a `PPU = 16`, `Point` y sin compresión.
- **Recomendación:** Consolidarlo dentro de `Assets/Features/Player/Sprites/` (junto con su `.meta` preservando GUID) al unificar los clips de Juancito en `F17`.

### Follow-up 4 (Baja, preexistente): Validación defensiva de `rb` en `MOVIMIENTO.cs`
- **Descripción:** `Movimiento2D.FixedUpdate()` ejecuta `rb.MovePosition(...)` asumiendo que `Rigidbody2D` existe en el mismo `GameObject`.
- **Impacto:** Ninguno en el prefab `Juancito.prefab` (posee `Rigidbody2D`), aunque añadir `if (rb == null) return;` o `[RequireComponent(typeof(Rigidbody2D))]` reforzaría `P-005` en futuros prefabs.
- **Recomendación:** Incorporar esa guarda menor en una próxima edición de `MOVIMIENTO.cs`.

## Verdict & Merge Readiness

- **Verdict:** **`Approved with follow-ups`**
- **Merge Readiness:** Listo para commitear/integrar; todas las condiciones bloqueantes de `F16` están cumplidas y los 4 follow-ups son no bloqueantes (fuera de alcance o previstos para `F17`/`F18`).
