# Tasks: Retratos Close-Up Pixel Art — Juanchi, Gachi y Pachi (F19)

> Plan: @../../PLAN.md
> Spec: @spec.md
> Status: In Progress (pendiente verificación PlayMode en Unity Editor)

## Requirement Coverage

| Requirement | Tasks | Notes |
|-------------|-------|-------|
| FR-001 | T1, T2.1, T2.2, T3 | 3 archivos `.aseprite` × 3 expresiones = 9 retratos definitivos |
| FR-002 | T1, T2.1, T2.2, T3 | Identidad fiel al póster y color predominante (`azul`, `morado`, `amarillo`) |
| FR-003 | T1, T2.1, T2.2, T3 | Busto recortado en 3/4 sobre fondo transparente y contorno `1 px` |
| FR-004 | T1, T2.1, T2.2, T3 | Registro/alineación estable entre frames (`y = 0..383`) + auditoría `get_bounds`/`view_sprite` |
| FR-005 | T4 | Conexión de `Perfil_Juanchi`, `Perfil_Gachi` y `Perfil_Pachi` al frame `Neutral` + sub-sprites `Serio`/`Sorprendido` |
| FR-006 | T5 | Secuencia demostrativa en `PruebaDialogoJRPG.unity` con 3 personajes simultáneos × 3 expresiones |
| FR-007 | T4, T5 | Cero cambios en `Dialogo.cs` y `Nivel_00_Intro.unity`; 7 pruebas previas de `F06` intactas |
| FR-008 | T1, T2.1, T2.2, T3, T4 | Arte base mirando a `+X` 3/4 derecha + `voltearEnDerecha = true` en los 3 perfiles |
| NFR-001 | T1, T2.1, T2.2, T3, T4 | Pixel art `384×384` Full RGB (`1×` exacto en UI `384×384`), `Point`, `Compression: None`, `MipMaps: Off` |
| NFR-002 | T1, T2.1, T2.2, T3, T4, T5 | Contraste calibrado para atenuación al 45% y geometría `2+1` verificada en `1920×1080` |
| NFR-003 | T1, T2.1, T2.2, T3, T4, T5 | Flujo híbrido (`P-006` / `D-006`): base en Nano Banana fuera de `Assets/`, adaptación `384×384` Full RGB en `.aseprite` y cero imágenes crudas/previews en `Assets/` |
| NFR-004 | T4, T5 | 8/8 casos PASS en `ValidadorDialogoJRPGPlayMode`, cero errores de consola y cero referencias faltantes (`P-005`) |

## Implementation Readiness Check

| Check | Status | Notes |
|-------|--------|-------|
| Must Have requirements have tasks | Pass | `FR-001`..`FR-007` y `FR-008` (Should Have) están cubiertos por `T1`, `T2.1`, `T2.2`, `T3`, `T4` y `T5` |
| Requirements are covered by design | Pass | Todas las FR y NFR mapean a §§3–15 y `TD-001`..`TD-005` de `design.md` |
| Critical Questions are answered | Pass | `Q-001`..`Q-005` respondidas y cerradas en `D-001`..`D-005` |
| Tasks have dependencies, acceptance criteria, files, and verification | Pass | `T1`, `T2.1`, `T2.2`, `T3`–`T5` especifican dependencias acíclicas, checkpoint visual tras `T2.1`, archivos exactos y verificación concreta |
| Verification commands are known or marked manual/N/A | Pass | MCP Aseprite Quality Gates, auditoría PowerShell de `.meta`, PlayMode `ValidadorDialogoJRPGPlayMode` y revisión visual 16:9 |

## Implementation Slices

### Slice 1 — Arte Pixel Art de Retratos en Flujo Híbrido (`US-001`, `US-002`, `US-003`)

- **Goal:** Convertir las imágenes base generadas en Nano Banana en 3 archivos maestros `.aseprite` (`384×384` Full RGB, 3 expresiones cada uno = 9 retratos) limpios, sin halos y validados con los Quality Gates de Aseprite MCP.
- **User Stories:** `US-001`, `US-002`, `US-003`
- **Tasks:** `T1`, `T2.1`, `T2.2`, `T3`
- **Independent validation:** Inspección visual con `view_sprite` (completo + zoom facial), `get_color_stats`, `lint_sprite`, `get_bounds` y `compare_frames` sobre los 3 `.aseprite`.

### Slice 2 — Importación Unity, Calibración `1×` (`384×384`) y Perfiles `F06` (`US-003`, `US-004`)

- **Goal:** Integrar los `.aseprite` en Unity como `Animated Sprite` sin clips (`Point`), calibrar `SlotRetratoDialogo` (`384×384`) y `SistemaDialogoJRPG` (`400 px`) a escala entera `1×`, y conectar los 3 `Perfil_*.asset`.
- **User Stories:** `US-003`, `US-004`
- **Tasks:** `T4`
- **Independent validation:** Auditoría PowerShell de `.meta` + inspección de los 3 perfiles y prefabs sin errores de importación ni referencias nulas.

### Slice 3 — Demostración y Regresión en `PruebaDialogoJRPG` (`US-002`, `US-003`, `US-004`)

- **Goal:** Validar los 9 retratos en diálogo grupal en vivo dentro de `PruebaDialogoJRPG.unity` y automatizar las aserciones de `F19` en `ValidadorDialogoJRPGPlayMode.cs` sin regresiones.
- **User Stories:** `US-002`, `US-003`, `US-004`
- **Tasks:** `T5`
- **Independent validation:** PlayMode 8/8 PASS en `PruebaDialogoJRPG.unity`, inspección visual 16:9 (`1920×1080`) y apertura limpia de `Nivel_00_Intro.unity`.

## Dependencies

```mermaid
flowchart LR
    NB["Base usuario en Nano Banana (fuera de Assets/)"] --> T1["T1: Retrato_Juanchi.aseprite"]
    NB --> T2_1["T2.1: Gachi Base Neutral (Gate validación)"]
    T2_1 --> T2_2["T2.2: Gachi Expresiones Serio y Sorprendido"]
    NB --> T3["T3: Retrato_Pachi.aseprite"]
    T1 --> T4["T4: Importación Unity, Prefabs 3x y Perfiles"]
    T2_2 --> T4
    T3 --> T4
    T4 --> T5["T5: PruebaDialogoJRPG y Validador PlayMode"]
```

---

## Task T1: Producir `Retrato_Juanchi.aseprite` (`384×384` Full RGB, 3 expresiones, azul predominante)

**Priority:** P0  
**Dependencies:** Imágenes base de Juanchi generadas por el usuario en Nano Banana  
**Covers:** FR-001, FR-002, FR-003, FR-004, FR-008, NFR-001, NFR-002, NFR-003

### Work
- [x] Recibir las imágenes base de Juanchi generadas en Nano Banana y mantenerlas **fuera de `Assets/`** (directorio temporal/`scratch`).
- [x] Recortar individualmente las 3 expresiones (`Neutral`, `Serio`, `Sorprendido`), remover el fondo croma `#00FF00` sin halos verdes ni píxeles semitransparentes, y escalar/alinear cada panel a grilla limpia `384×384` mirando a `+X` con la base del busto apoyada en `y = 383` (`Bottom Center`).
- [x] Crear `Assets/Features/Dialogue/Portraits/Retrato_Juanchi.aseprite` (`384×384`, RGBA Full RGB, fondo 100% transparente) con 3 frames etiquetados (`Neutral`, `Serio`, `Sorprendido`), conservando todos los detalles del buzo azul marino, cierre metálico y sombreado sin cuantización destructiva.
- [x] Verificar consistencia anatómica y posicional entre frames 1–3 (`get_bounds` + hoja de contacto) y comprobar que las 3 expresiones (`Neutral`, `Serio`, `Sorprendido`) se distinguen sin ambigüedad.
- [x] Ejecutar los Quality Gates de Aseprite MCP (`view_sprite` frames 1–3, `lint_sprite`, `get_bounds`) y exportar preview temporal fuera de `Assets/` para revisión.

### Acceptance Criteria
- [x] Existe `Assets/Features/Dialogue/Portraits/Retrato_Juanchi.aseprite` (`384×384`) con exactamente 3 frames y tags `Neutral`, `Serio`, `Sorprendido`.
- [x] El busto mira en 3/4 hacia `+X`, tiene fondo 100% transparente sin halos de croma y conserva legibilidad del azul marino.
- [x] El busto y la cabeza mantienen alineación estable entre los 3 frames y las 3 expresiones son inequívocas entre sí.
- [x] `lint_sprite` reporta 0 piezas desconectadas y 0 píxeles aislados, y `get_bounds` confirma `height == 384` en los 3 frames.

### Files
- `Assets/Features/Dialogue/Portraits/Retrato_Juanchi.aseprite` — create

### Verification
- [x] Aseprite MCP: `view_sprite` (`frames="1-3"`), `lint_sprite` (frames 1–3), `get_bounds` -> PASS.
- [x] Confirmar cero PNG/JPG/GIF temporales guardados dentro de `Assets/`.

---

## Task T2.1: Producir retrato base `Neutral` de Gachi (`384×384` Full RGB) y validar en Unity

**Priority:** P0  
**Dependencies:** Imagen base `Neutral` de Gachi generada por el usuario en Nano Banana  
**Covers:** FR-001, FR-002, FR-003, FR-004, FR-008, NFR-001, NFR-002, NFR-003

### Work
- [x] Recibir la imagen base `Neutral` de **Gachi (femenino, tarot)** generada en Nano Banana fuera de `Assets/`.
- [x] Remover el fondo croma `#00FF00` sin halos verdes ni píxeles semitransparentes y escalar/alinear el busto a grilla limpia `384×384` mirando a `+X` apoyado en `y = 383` (`Bottom Center`).
- [x] Crear `Assets/Features/Dialogue/Portraits/Retrato_Gachi.aseprite` (`384×384`, RGBA Full RGB, fondo 100% transparente) con el **Frame 1 (`Neutral`)** conservando encaje, aritos 2+1, piercing en ceja, choker y mechón/ojos lila.
- [x] Ejecutar Quality Gates de Aseprite MCP sobre el Frame 1 (`view_sprite`, `lint_sprite`, `get_bounds`).
- [x] Validar visualmente junto al usuario en `PruebaDialogoJRPG.unity` antes de producir las expresiones restantes (`T2.2`).

### Acceptance Criteria
- [x] Existe `Assets/Features/Dialogue/Portraits/Retrato_Gachi.aseprite` (`384×384`) con el Frame 1 (`Neutral`) limpio y fondo 100% transparente.
- [x] Gachi se reconoce inequívocamente como personaje femenino (tarot) con estética dark/emo morada coherente con su barra de Espíritu.
- [x] El usuario validó visualmente el resultado en Unity (`384×384` Full RGB) antes de pasar a `T2.2`.

### Files
- `Assets/Features/Dialogue/Portraits/Retrato_Gachi.aseprite` — create (Frame 1 `Neutral`)

### Verification
- [x] Aseprite MCP: `view_sprite`, `lint_sprite`, `get_bounds` -> PASS.
- [x] Gate manual: validado por el usuario en `PruebaDialogoJRPG.unity` para continuar con `T2.2`.

---

## Task T2.2: Completar expresiones `Serio` y `Sorprendido` de `Retrato_Gachi.aseprite`

**Priority:** P0  
**Dependencies:** T2.1 (validación visual del usuario completada + imágenes `Serio`/`Sorprendido` de Gachi en Nano Banana)  
**Covers:** FR-001, FR-002, FR-003, FR-004, FR-008, NFR-001, NFR-002, NFR-003

### Work
- [x] Incorporar los 3 frames de Gachi sobre base validada `Neutral`.
- [x] Recibir las expresiones `Serio` y `Sorprendido` de Gachi generadas en Nano Banana, remover el fondo `#00FF00` y escalar/alinear exactamente contra Frame 1 (`384×384`, `y = 383`).
- [x] Completar los frames 2 y 3 con tags `Neutral`, `Serio` y `Sorprendido` asegurando alineación sin saltos de busto/cabeza.
- [x] Ejecutar los Quality Gates de Aseprite MCP (`view_sprite` frames 1–3, `lint_sprite`, `get_bounds`) y validar coherencia visual con el set.

### Acceptance Criteria
- [x] `Assets/Features/Dialogue/Portraits/Retrato_Gachi.aseprite` (`384×384`) contiene exactamente 3 frames con tags `Neutral`, `Serio`, `Sorprendido`.
- [x] Busto y cabeza mantienen alineación estable (cero saltos anatómicos entre frames) y las 3 expresiones son inequívocas entre sí.
- [x] `lint_sprite` reporta 0 piezas desconectadas/aisladas, `get_bounds` confirma `height == 384` y hay cero archivos temporales dentro de `Assets/`.

### Files
- `Assets/Features/Dialogue/Portraits/Retrato_Gachi.aseprite` — modify (completar frames 2 y 3)

### Verification
- [x] Aseprite MCP: `view_sprite` (`frames="1-3"`), `lint_sprite` (frames 1–3), `get_bounds` -> PASS.
- [x] Confirmar cero PNG/JPG/GIF temporales guardados dentro de `Assets/`.

---

## Task T3: Producir `Retrato_Pachi.aseprite` (`384×384` Full RGB, 3 expresiones, amarillo dinámico)

**Priority:** P0  
**Dependencies:** Imágenes base de Pachi generadas por el usuario en Nano Banana  
**Covers:** FR-001, FR-002, FR-003, FR-004, FR-008, NFR-001, NFR-002, NFR-003

### Work
- [x] Recibir las imágenes base de **Pachi (masculino afrodescendiente, capoeira)** generadas en Nano Banana fuera de `Assets/`.
- [x] Recortar individualmente las 3 expresiones (`Neutral`, `Serio`, `Sorprendido`), remover el fondo croma `#00FF00` sin halos verdes ni píxeles semitransparentes, y escalar/alinear cada panel a grilla limpia `384×384` mirando a `+X` apoyado en `y = 383` (`Bottom Center`).
- [x] Crear `Assets/Features/Dialogue/Portraits/Retrato_Pachi.aseprite` (`384×384`, RGBA Full RGB, fondo transparente) con 3 frames etiquetados (`Neutral` con sonrisa confiada, `Serio` determinado, `Sorprendido` en exclamación dinámica), conservando el chaleco amarillo predominante, trenzas con *fade* y hombros atléticos.
- [x] Ejecutar los Quality Gates de Aseprite MCP (`view_sprite` frames 1–3, `lint_sprite`, `get_bounds`) y validar cohesión del trío completo (`Juanchi`, `Gachi`, `Pachi`).

### Acceptance Criteria
- [x] Existe `Assets/Features/Dialogue/Portraits/Retrato_Pachi.aseprite` (`384×384`) con exactamente 3 frames y tags `Neutral`, `Serio`, `Sorprendido`.
- [x] Pachi se reconoce inequívocamente como personaje masculino afrodescendiente (capoeira) con **amarillo** predominante coherente con su barra de Estamina.
- [x] Proporción de cabeza/hombros y trazo son consistentes con `Retrato_Juanchi.aseprite` y `Retrato_Gachi.aseprite`, con 0 saltos entre expresiones.
- [x] `lint_sprite` reporta 0 piezas desconectadas/aisladas y `get_bounds` confirma `height == 384`.

### Files
- `Assets/Features/Dialogue/Portraits/Retrato_Pachi.aseprite` — create

### Verification
- [x] Aseprite MCP: `view_sprite` (`frames="1-3"`), `lint_sprite` (frames 1–3), `get_bounds` -> PASS.
- [x] Confirmar cero PNG/JPG/GIF temporales guardados dentro de `Assets/`.

---

## Task T4: Configurar importación Unity, calibrar prefabs `384×384` y conectar perfiles `F06`

**Priority:** P0  
**Dependencies:** T1, T2.2, T3  
**Covers:** FR-005, FR-007, FR-008, NFR-001, NFR-002, NFR-004

### Work
- [x] Configurar los 3 `.aseprite.meta` de `Assets/Features/Dialogue/Portraits/` conforme a `spec.md` §5.5:
  - `File Import Mode`: `Animated Sprite` (`1`) con `Generate Animation Clips`: `Off` (`0`), `Generate Model Prefab`: `Off` (`0`), `Generate Sprite Atlas`: `Off` (`0`)
  - `Layer Import Mode`: `Merge Frame` (`1`), `Default Pivot Alignment`: `Bottom Center` (`7`)
  - `Filter Mode`: `Point` (`0`), `Compression`: `None` (`0`), `Generate Mip Maps`: `Off` (`0`), `Pixels Per Unit`: `16`.
- [x] Mapear los 3 sub-sprites de `384 px` de alto en orden estable (`21300000 = Neutral`, `21300001 = Serio`, `21300002 = Sorprendido`).
- [x] Actualizar `Assets/Features/Dialogue/Prefabs/SlotRetratoDialogo.prefab`: cambiar `m_SizeDelta` de `{x: 288, y: 288}` a **`{x: 384, y: 384}`** (`1×` entero exacto de `384×384`, `TD-001`).
- [x] Actualizar `Assets/Features/Dialogue/Prefabs/SistemaDialogoJRPG.prefab`: subir `m_SizeDelta.y` de `ContenedorRetratosIzquierda` y `ContenedorRetratosDerecha` de `320` a **`400`** (`384 + 12 = 396 ≤ 400`).
- [x] Actualizar `Perfil_Juanchi.asset`, `Perfil_Gachi.asset` y `Perfil_Pachi.asset`: asignar a `retratoPorDefecto` el sub-sprite `Neutral` (`21300000`) del `.aseprite` correspondiente y establecer `voltearEnDerecha: 1` en los tres perfiles (`TD-004`).
- [x] Verificar que `Assets/Features/Dialogue/Sprites/Placeholders/` y `Dialogo.cs` permanezcan intactos.

### Acceptance Criteria
- [x] Los 3 `.aseprite.meta` cumplen los parámetros del importer (`Point`, `Compression: None`, `MipMaps: Off`, `PPU: 16`, `Animated Sprite` sin clips/prefabs, `Merge Frame`, `Bottom Center`) y exponen 9 sub-sprites de altura `384`.
- [x] `SlotRetratoDialogo.prefab` mide `384×384` y `ContenedorRetratosIzquierda`/`Derecha` en `SistemaDialogoJRPG.prefab` miden `400` de alto.
- [x] `Perfil_Juanchi`, `Perfil_Gachi` y `Perfil_Pachi` referencian los nuevos sub-sprites `Neutral` y tienen `voltearEnDerecha = true`.
- [x] No se modificaron scripts de producción de `F06`, `Dialogo.cs` ni `Sprites/Placeholders/`.

### Files
- `Assets/Features/Dialogue/Portraits/Retrato_Juanchi.aseprite.meta` — create/modify
- `Assets/Features/Dialogue/Portraits/Retrato_Gachi.aseprite.meta` — create/modify
- `Assets/Features/Dialogue/Portraits/Retrato_Pachi.aseprite.meta` — create/modify
- `Assets/Features/Dialogue/Prefabs/SlotRetratoDialogo.prefab` — modify
- `Assets/Features/Dialogue/Prefabs/SistemaDialogoJRPG.prefab` — modify
- `Assets/Features/Dialogue/Data/Perfiles/Perfil_Juanchi.asset` — modify
- `Assets/Features/Dialogue/Data/Perfiles/Perfil_Gachi.asset` — modify
- `Assets/Features/Dialogue/Data/Perfiles/Perfil_Pachi.asset` — modify

### Verification
- [x] Auditoría PowerShell solo lectura sobre `Assets\Features\Dialogue\Portraits\*.aseprite.meta` comprobando `spritePixelsToUnits: 16`, `filterMode: 0`, `textureCompression: 0`, `enableMipMap: 0`, `fileImportMode: 1`, `layerImportMode: 1`, `defaultPivotAlignment: 7`, `generateAnimationClips: 0`, `generateModelPrefab: 0` -> PASS.
- [x] Auditoría PowerShell comprobando ausencia de archivos `.png`/`.jpg`/`.gif` temporales dentro de `Assets\Features\Dialogue\Portraits\` -> PASS (`0`).
- [ ] Revisión en Unity Inspector de los 3 `Perfil_*.asset` y ambos prefabs: cero `Missing Sprite` / `Missing Reference` y cero errores de consola.

---

## Task T5: Actualizar `PruebaDialogoJRPG.unity` (9 expresiones en vivo) y ampliar `ValidadorDialogoJRPGPlayMode.cs`

**Priority:** P0  
**Dependencies:** T4  
**Covers:** FR-006, FR-007, NFR-002, NFR-003, NFR-004

### Work
- [x] Actualizar `DemoSecuenciaPrincipal` (`DisparadorSecuenciaDialogo`) en `Assets/Features/Dialogue/Tests/Scenes/PruebaDialogoJRPG.unity` para que la secuencia demostrativa:
  - Muestre a **Juanchi** (Izq), **Gachi** (Izq) y **Pachi** (Der, volteado mirando al centro) simultáneamente.
  - Recorra las 3 expresiones de cada personaje: `Neutral` (por defecto del perfil), `Serio` y `Sorprendido` (mediante `IntervencionDialogo.retratoOverride` apuntando a los sub-sprites `21300001` y `21300002` de cada `.aseprite`).
  - Conserve los turnos existentes de `ObjetoTurnoDemo` (`GameObjectTurno`) y `Narrador` para no perder cobertura visual de `F06`.
- [x] Ampliar `Assets/Features/Dialogue/Tests/PlayMode/ValidadorDialogoJRPGPlayMode.cs` conservando los 7 casos existentes intactos y agregando el caso 8 (`RetratosF19PerfilesYExpresiones`) que valide:
  - `Perfil_Juanchi`, `Perfil_Gachi` y `Perfil_Pachi` tienen `RetratoPorDefecto != null` perteneciente a `Assets/Features/Dialogue/Portraits/`, `VoltearEnDerecha == true`, `texture.filterMode == FilterMode.Point` y `Mathf.RoundToInt(rect.height) == 384`.
  - Cada archivo `.aseprite` bajo `Assets/Features/Dialogue/Portraits/` expone 3 sub-sprites de altura `384` con `FilterMode.Point`.
  - `SlotRetratoDialogo.prefab` tiene `sizeDelta == (384, 384)` y `ContenedorRetratosIzquierda`/`Derecha` en `SistemaDialogoJRPG.prefab` tienen altura `>= 400`.
  - `DemoSecuenciaPrincipal` referencia los 3 perfiles y cubre las 9 variantes (3 por defecto + 6 overrides no nulos y distintos).
- [ ] Ejecutar `PruebaDialogoJRPG.unity` en PlayMode (Unity Editor) y confirmar `8/8 casos PASS` en consola sin errores ni advertencias críticas.
- [ ] Realizar inspección visual manual en resolución 16:9 (`1920×1080`) recorriendo toda `DemoSecuenciaPrincipal`: confirmar nitidez `1×` sin mixels, distinción de azul/morado/amarillo en foco activo y atenuado al 45%, ausencia de solapamiento sobre el cuadro de texto y consistencia de las 9 expresiones.
- [ ] Abrir `Assets/Scenes/Nivel_00_Intro.unity` y verificar que no arroja errores de consola (`FR-007`).

### Acceptance Criteria
- [ ] `ValidadorDialogoJRPGPlayMode` reporta `RESULTADO FINAL: 8/8 casos PASS` en PlayMode sin excepciones ni errores `CS0xxx`.
- [ ] En `PruebaDialogoJRPG.unity` (16:9), se visualizan los 3 personajes simultáneos (Juanchi izq, Gachi izq, Pachi der mirando hacia el centro) y se comprueban las 9 expresiones con nitidez pixel art y sin recortes.
- [ ] Inspección de proyecto confirma `Dialogo.cs` intacto y cero errores en `Nivel_00_Intro.unity`.

### Files
- `Assets/Features/Dialogue/Tests/Scenes/PruebaDialogoJRPG.unity` — modify
- `Assets/Features/Dialogue/Tests/PlayMode/ValidadorDialogoJRPGPlayMode.cs` — modify

### Verification
- [ ] Unity Editor Console: compilación limpia (0 errores `CS0xxx`).
- [ ] Unity PlayMode (`PruebaDialogoJRPG.unity`): `[DialogoJRPG] RESULTADO FINAL: 8/8 casos PASS`.
- [ ] Manual (Unity Game View `1920×1080`): recorrido visual completo de los 9 retratos (activo y atenuado) + apertura sin errores de `Nivel_00_Intro.unity`.
