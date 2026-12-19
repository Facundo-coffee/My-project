# Tasks: Tileset y Props 2.5D (oblicuos) de Estación de Adrogué y Cámara 480×270 (F18 — Estación)

> Spec: @spec.md
> Status: Approved
> Re-spec: 2026-12-18 — revisión para cumplir `art-pipeline.md` §3.1 (proyección oblicua 2.5D).

## Requirement Coverage

| Requirement | Tasks | Notes |
|---|---|---|
| FR-001 | T1 | Cámaras `480×270` (`Ortho = 8.4375`) en las 9 escenas y límites en `Nivel_01` (ya hecho, se conserva) |
| FR-002 | T2, T5 | Tileset `EstacionAdrogue_Tileset.aseprite` (`256×128`, tiles `16×16`) redibujado en oblicuo 2.5D |
| FR-003 | T3, T4, T5 | 4 props modulares `1:1` en 2.5D (`Boleteria`, `Refugio`, `Tacho`, `CartelAdrogue`) |
| FR-004 | T2, T3, T4, T5, T6 | `.meta` `PPU = 16` / `Point` / sin compresión + guía de `Tilemap` y `Sprite Atlas` |
| NFR-001 | T2, T3, T4, T5 | Cero *mixels* y paleta ≤ 16 colores |
| NFR-002 | T1, T4, T5 | `0` `fileID` duplicados en escenas y props limpios en `lint_sprite` |
| NFR-003 | T2, T3, T4, T5 | Coherencia de ángulo `0.5x`, sin mezclar "picado"/"perfil", sin contorno negro en piso |

## Implementation Readiness Check

| Check | Status | Notes |
|-------|--------|-------|
| Must Have requirements have tasks | Pass | FR-001→T1, FR-002→T2, FR-003→T3/T4, FR-004→T2/T3/T4/T5/T6 |
| Requirements are covered by design | Pass | §3.1–§3.4 + D-003…D-006 |
| Critical Questions are answered | Pass | Sin `Questions` abiertas; decisiones `D-003`–`D-006` resueltas |
| Tasks have dependencies, acceptance criteria, files, and verification | Pass | Ver cada tarea |
| Verification commands are known or marked manual/N/A | Pass | `tech-stack.md` no define comando para pixel art → manual + Quality Gates Aseprite MCP (`art-pipeline.md` §5) |

## Task Summary

| Task | Title | Discipline | Dependencies | Status |
|------|-------|------------|--------------|--------|
| T1 | Cámaras y límites a `480×270` | Scene | none | done |
| T2 | Tileset `256×128` en oblicuo 2.5D | Art / Aseprite | none | done |
| T3 | Props `Boleteria` + `Refugio` en 2.5D | Art / Aseprite | none | done |
| T4 | Props `Tacho` + `CartelAdrogue` en 2.5D | Art / Aseprite | none | done |
| T5 | Auditoría oblíqua + Quality Gates + verificación `.meta`/mock | Art / QA | T2, T3, T4 | done |
| T6 | Verificación final en Unity Editor (Tile Palette + Atlas + Inspector/Console) | Scene | T5 | pending |

## Task T1: Actualizar cámaras y límites a `480×270` (`Ortho = 8.4375`) en todas las escenas

**Discipline:** Scene | **Dependencies:** none | **Covers:** FR-001, NFR-002
- [x] Actualizar `PixelPerfectCamera` a `m_RefResolutionX: 480`, `m_RefResolutionY: 270` y `Camera.orthographicSize = 8.4375` en las 9 escenas `.unity`.
- [x] Actualizar `CamaraPrincipal` y `CamaraCombate_01` en `Nivel_01.unity` a `OrthographicSize: 8.4375` y ampliar `LimiteCamaraPrincipal` / `Pared Izquierda` / `Pared Derecha` a altura `18` (`> 16.875 u`).
- **Verification:** Auditoría PowerShell de las 9 escenas (`480×270`, `Ortho = 8.4375`, `DupID = 0`).

## Task T2: Redibujar `EstacionAdrogue_Tileset.aseprite` (`256×128 px`, tiles `16×16`) en oblicuo 2.5D

**Discipline:** Art / Aseprite | **Dependencies:** none | **Covers:** FR-002, FR-004, NFR-001, NFR-003

### Work
- [x] Trazar guías temporales de pendiente `1:1` en capa auxiliar `_guides_oblique` (oculta/eliminada antes de guardar).
- [x] Techo (filas `0–1`): alero con cara superior `0.5x` + cara frontal + vigas que retroceden en pendiente `1:1`.
- [x] Fila `2`: viga frontal, empalmes diagonales `1:1`, columna con cara lateral derecha + AO.
- [x] Fila `3`: malla + zócalo + tile de transición pared↔piso con AO integrado (1–2 px).
- [x] Fila `4`: piso caminable con juntas/guías de profundidad oblicuas `1:1` (3 variantes + sombra bajo zócalo).
- [x] Fila `5`: borde de andén con cara superior `0.5x` + caída vertical frontal (canto iluminado top-left) + pilar con caras.
- [x] Fila `6`: vía con cara superior de riel comprimida `0.5x` + durmientes + balasto.
- [x] Fila `7`: muro lateral con cara lateral extruida en pendiente `1:1`.
- [x] Verificar wrapping módulo `16` en todos los tiles diagonales repetibles.
- [x] Pasar `view_sprite` (1x + regiones), `get_color_stats` (≤16) y `lint_sprite`; confirmar `.meta` (`PPU = 16`, `Point`, sin compresión).

### Acceptance Criteria
- [x] El tileset se lee en 2.5D oblicuo a `1x` con pendiente `1:1` consistente y paleta ≤ 16 colores.
- [x] Piso con guías de profundidad; borde de andén con cara superior + caída; pilares con caras; AO en transición pared↔piso.

### Files
- `Assets/Environment/EstacionAdrogue/EstacionAdrogue_Tileset.aseprite` (+ `.meta`)

### Verification
- [x] Quality Gates Aseprite MCP limpios; auditoría `.meta` (`PPU = 16`, `filterMode = 0`).

## Task T3: Redibujar `Estacion_Boleteria.aseprite` (`96×112`) y `Estacion_Refugio.aseprite` (`64×64`) en 2.5D

**Discipline:** Art / Aseprite | **Dependencies:** none | **Covers:** FR-003, FR-004, NFR-001, NFR-003

### Work
- [x] `Estacion_Boleteria`: añadir cara superior de techo (comprimida `0.5x`) + cara lateral derecha en pendiente `1:1` + AO en base.
- [x] `Estacion_Refugio`: añadir cara superior del asiento/módulo (comprimida) + AO en base.
- [x] Respetar jerarquía `Top > Front > Side` con luz top-left y paleta de la estación.
- [x] Pasar `view_sprite`, `get_color_stats` y `lint_sprite`; confirmar `.meta` (`PPU = 16`, `Point`, sin compresión).

### Acceptance Criteria
- [x] Ambos props muestran 2/3 caras con volumen 2.5D, pivote `Bottom Center`, proporción 1:1 con Juancito (`~54 px`) y AO en la base.

### Files
- `Assets/Environment/EstacionAdrogue/Props/Estacion_Boleteria.aseprite` (+ `.meta`)
- `Assets/Environment/EstacionAdrogue/Props/Estacion_Refugio.aseprite` (+ `.meta`)

### Verification
- [x] Quality Gates Aseprite MCP limpios; auditoría `.meta`.

## Task T4: Redibujar `Estacion_Tacho.aseprite` (`16×32`) y normalizar `Estacion_CartelAdrogue.aseprite` (`64×48`) en 2.5D

**Discipline:** Art / Aseprite | **Dependencies:** none | **Covers:** FR-003, FR-004, NFR-001, NFR-002, NFR-003, `D-006`

### Work
- [x] `Estacion_Tacho`: redibujar como cilindro con elipse superior (ángulo `0.5x` de la escena) + cara frontal + AO; sin boca "en picado".
- [x] `Estacion_CartelAdrogue`: crear `.aseprite` dedicado `64×48` (postes `#6C5726` apoyados al piso + cartel verde `#126937`, `detached_count = 0`) con cara superior del cartel + AO en la base de postes.
- [x] Reconciliar `Cartel_Estacion.prefab`/`adrogué.ase` con el nuevo `.aseprite` *(artefacto `Estacion_CartelAdrogue.aseprite` + `.meta` listos; `Cartel_Estacion.prefab` y `adrogué.ase` se conservan intactos hasta re-vincular en Unity Editor en `T6`)*.
- [x] Pasar `view_sprite`, `get_color_stats` y `lint_sprite`; confirmar `.meta` (`PPU = 16`, `Point`, sin compresión).

### Acceptance Criteria
- [x] El tacho y el cartel muestran volumen 2.5D con AO y el mismo ángulo `0.5x` que el resto de la escena; pivote `Bottom Center`.

### Files
- `Assets/Environment/EstacionAdrogue/Props/Estacion_Tacho.aseprite` (+ `.meta`)
- `Assets/Environment/EstacionAdrogue/Props/Estacion_CartelAdrogue.aseprite` (+ `.meta`, nuevo)
- `Assets/Environment/EstacionAdrogue/Props/Cartel_Estacion.prefab` (pendiente re-vincular en `T6` dentro de Unity Editor)

### Verification
- [x] Quality Gates Aseprite MCP limpios; auditoría `.meta`; `lint_sprite` sin `detached`/`lone_pixels`.

## Task T5: Auditoría oblíqua + Quality Gates integrales + verificación `.meta` y mock `480×270`

**Discipline:** Art / QA | **Dependencies:** T2, T3, T4 | **Covers:** FR-001–FR-004, NFR-001, NFR-002, NFR-003

### Work
- [x] Ejecutar la **auditoría oblíqua** (`/beatemup-oblique-tilesets` §5) sobre los 5 `.aseprite` y registrar evidencia por coordenada: piso sin líneas de profundidad, volúmenes sin cara superior/lateral, ángulos inconsistentes entre props, falta de AO, techo sin profundidad.
- [x] Inspeccionar con `view_sprite` (1x + regiones por fila/prop) los 5 `.aseprite`.
- [x] Seam test manual (repetir tiles diagonales 3–5× en horizontal) + mock `480×270` para verificar lectura y pendiente `1:1`.
- [x] Auditoría PowerShell 5.1 sobre `.meta` de `Assets/Environment/EstacionAdrogue/` (`PPU = 16`, `filterMode = 0`, `enableMipMap = 0`, `compressionQuality = 0`) y sobre las 9 escenas (`480×270`, `Ortho = 8.4375`, `DupID = 0`).

### Acceptance Criteria
- [x] Checklist oblíqua sin fallos críticos; `get_color_stats` ≤ 16 sin deriva; `lint_sprite` sin huérfanos; seam test sin cortes visibles.

### Files
- `.ai/sdd/specs/006-escenario-estacion-adrogue/auditoria-oblicua.md` (evidencia de auditoría, fuera de `Assets/`)

### Verification
- [x] Manual + Quality Gates Aseprite MCP; auditoría `.meta`/escenas PowerShell 5.1.

## Task T6: Verificación final en Unity Editor (Tile Palette + Sprite Atlas + Inspector/Console)

**Discipline:** Scene | **Dependencies:** T5 | **Covers:** FR-004

### Work
- [ ] Armar la `Tile Palette` (`16×16`) con el tileset redibujado.
- [ ] Confirmar/crear `Sprite Atlas` (`Padding = 4`, `Point`, `Compression = None`) y `Pack Preview` limpio.
- [ ] Verificar en Inspector de cada `.aseprite`: `PPU = 16`, `Filter Mode = Point`, `Compression = None`, `Generate Mip Maps = Off`, pivote `Bottom Center`.
- [ ] Confirmar que **Unity Console** no muestra errores ni advertencias de importación.

### Acceptance Criteria
- [ ] Tile Palette, Sprite Atlas e importación correctos; Consola limpia; escenario rearmable en `Nivel_01` con `localScale = (1,1,1)`.

### Files
- `Assets/Environment/EstacionAdrogue/Tiles/EstacionAdrogue_Atlas.spriteatlasv2` (+ `.meta`)

### Verification
- [ ] Manual (Unity Editor Inspector + Console).
