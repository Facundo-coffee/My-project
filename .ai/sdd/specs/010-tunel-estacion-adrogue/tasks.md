# Tasks: Atlas y Props del Túnel Peatonal de la Estación de Adrogué — Subnivel 01-02

> Spec: @spec.md
> Pipeline 2.5D: @art-pipeline.md (§3.1)
> Referencia visual aprobada: Preview 2.5D oblicuo **v7** (`16 colores` exactos)
> Status: Approved

## Requirement Coverage

| Requirement | Tasks | Notes |
|---|---|---|
| FR-001 | T1 | Tileset `256×160`, 10 filas temáticas (§3.3) en proyección 2.5D oblicua `1:1` |
| FR-002 | T2 | 5 props `1:1` con pivote `Bottom Center` |
| FR-003 | T1, T2, T3 | Paleta exacta 16 colores y Quality Gates Aseprite MCP |
| FR-004 | T3, T4 | `.meta`, paleta `.tileset`, Sprite Atlas, `mapa-tiles.md` |
| NFR-001 | T3 | `PPU = 16` / `Point` / `None` / `MipMaps Off` |
| NFR-002 | T1, T2 | `lint_sprite` limpio (`0` píxeles sueltos; `0` huérfanos en props) |
| NFR-003 | T1, T2 | Superficies limpias sin dithering, coherentes con Estación (`006`) |

## Implementation Readiness Check

| Check | Status | Notes |
|---|---|---|
| Must Have requirements have tasks | Pass | FR-001→T1, FR-002→T2, FR-003→T1–T3, FR-004→T3–T4 |
| Requirements are covered by design | Pass | §3.3–§3.6 de `spec.md` + `art-pipeline.md` §3.1 |
| Critical Questions are answered | Pass | Q-001–Q-004 answered |
| Tasks have dependencies, acceptance criteria, files, and verification | Pass | |
| Verification commands are known or marked manual/N/A | Pass | Solo arte: auditoría `.meta` + Quality Gates Aseprite MCP (`art-pipeline.md` §5); PlayMode N/A |

## Task Summary

| Task | Title | Discipline | Dependencies | Status |
|---|---|---|---|---|
| T1 | Dibujar el tileset 2.5D oblicuo del túnel (`256×160`, v7) | Art / Aseprite | none | done |
| T2 | Dibujar los 5 props `1:1` del túnel (v7) | Art / Aseprite | none | done |
| T3 | Importar `.meta` + paleta + Sprite Atlas | Art / Import | T1, T2 | in-progress (pendiente check en Unity Editor) |
| T4 | Mapa de tiles + guía de capas + verificación final | Art / Docs | T1, T2, T3 | done |

## Task T1: Dibujar el tileset del túnel (`EstacionAdrogue_Tunel_Tileset.aseprite`, `256×160`)

**Discipline:** Art / Aseprite
**Dependencies:** none
**Covers:** FR-001, FR-003, NFR-002, NFR-003

### Work
- [x] Rehacer `EstacionAdrogue_Tunel_Tileset.aseprite` (`256×160`, grilla 16×10 de `16×16`) alineado a la referencia 2.5D oblicua **v7** con los 16 colores exactos de §3.4.
- [x] Pintar filas `0–1`: bóveda cañón sin ruido, arcos curvados hacia `+X` y bandeja/soportes metálicos.
- [x] Pintar filas `2–3`: muro yeso plano, zócalo negro `#231F1E`, grafitis originales y cañerías con AO.
- [x] Pintar fila `4`: piso `#556177` limpio con juntas `1:1` `#6E7378`, sombra bajo zócalo, rejilla oblicua y borde primer plano.
- [x] Pintar fila `5`: escalones 2.5D izq./der. con contrahuellas sólidas cerradas, rellanos (`#4A4F55`) y uniones AO a piso.
- [x] Pintar filas `6–7`: barandas estructurales `1:2` y luminarias fluorescentes con halo sólido `#DCE4E0`.
- [x] Pintar filas `8–9`: cartelería 2.5D coherente (`Top + Left + Front`) y transiciones estructurales sin pórtico.
- [x] Verificación automática de costuras horizontales en todos los tiles repetibles H y lectura a `1x`.

### Acceptance Criteria
- [x] `view_sprite` muestra las 10 filas (84 tiles `_0.._83`) fieles al estilo v7.
- [x] `get_color_stats` reporta `16 / 16` colores exactos de la paleta (`extra=0`), `16911` píxeles opacos.
- [x] `lint_sprite` reporta `lone_pixel_count: 0` (solo 2 esquinas de borde en diagonal `x=111`).
- [x] Cero dithering/ruido y alpha binario `0 | 255`.

### Files
- `Assets/Environment/EstacionAdrogue/Tunel/EstacionAdrogue_Tunel_Tileset.aseprite` — updated (v7)

### Verification
- [x] Aseprite MCP: `view_sprite`, `get_color_stats` (`unique_colors: 16`), `lint_sprite`, `get_bounds` (`186×160`).
- [x] Script de generación: `[OK] EstacionAdrogue_Tunel_Tileset.png: 256x160, colors=16/16, extra=0, binary_alpha=True`.

## Task T2: Dibujar los 5 props del túnel (`Props/`)

**Discipline:** Art / Aseprite
**Dependencies:** none
**Covers:** FR-002, FR-003, NFR-002, NFR-003

### Work
- [x] `Tunel_Baranda.aseprite` (`48×32`): módulo estructural 2.5D poste + doble pasamanos horizontal; `get_color_stats = 4` colores, `lint_sprite = 0/0/0`.
- [x] `Tunel_Luminaria.aseprite` (`32×16`): cápsula v7 con tensores y halo sólido `#DCE4E0`; `get_color_stats = 7` colores, `lint_sprite = 0/0/0`.
- [x] `Tunel_Rejilla.aseprite` (`32×16`): rejilla metálica oblicua `1:1`; `get_color_stats = 5` colores, `lint_sprite = 0/0/0`.
- [x] `Tunel_CartelAnden.aseprite` (`64×32`): cartel `ANDEN 1 >` con perspectiva `Top + Left + Front` y tirantes; `get_color_stats = 7` colores, `lint_sprite = 0/0/0`.
- [x] `Tunel_Graffiti.aseprite` (`48×32`): grafiti limpio `#8E3B34` + `#3A3D42` (`RZV`); `get_color_stats = 2` colores, `lone=0`, `orphan=0`.

### Acceptance Criteria
- [x] Los 5 archivos existen con los lienzos indicados y pivote `Bottom Center` (`{x: 0.5, y: 0}`) en `.meta`.
- [x] Se leen a `1x` en `view_sprite` y son `1:1` con Juancito (`~54 px` en `64×64`).
- [x] Comparten exactamente la paleta de 16 colores del túnel y `get_bounds` apoya limpiamente en la base.

### Files
- `Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_Baranda.aseprite` — updated (v7)
- `Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_Luminaria.aseprite` — updated (v7)
- `Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_Rejilla.aseprite` — updated (v7)
- `Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_CartelAnden.aseprite` — updated (v7)
- `Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_Graffiti.aseprite` — updated (v7)

### Verification
- [x] Aseprite MCP por prop: `view_sprite`, `get_color_stats`, `lint_sprite`, `get_bounds`.

## Task T3: Importar `.meta` + paleta + Sprite Atlas

**Discipline:** Art / Import
**Dependencies:** T1, T2
**Covers:** FR-003, FR-004, NFR-001

### Work
- [x] `.meta` de cada `.aseprite` verificados: `spritePixelsToUnits: 16`, `filterMode: 0`, `enableMipMap: 0`, `compressionQuality: 0`, props con `spritePivot: {x: 0.5, y: 0}`.
- [x] `Assets/Environment/EstacionAdrogue/Tunel/EstacionAdrogue_Tunel_Palette.tileset` presente con los 16 colores §3.4.
- [x] `Assets/Environment/EstacionAdrogue/Tunel/Tiles/EstacionAdrogue_Tunel_Atlas.spriteatlasv2` presente con `Padding = 4`, `Point`, `Compression = None`.
- [ ] Verificar en el Inspector que el tileset importa como `Sprite Sheet` y que cada prop conserva su pivote. *(Pendiente de abrir Unity Editor)*

### Acceptance Criteria
- [x] Todos los `.meta` nuevos pasan la auditoría `PPU = 16` / `filterMode = 0` / `enableMipMap = 0` / `compressionQuality = 0`.
- [x] La paleta `.tileset` y el Sprite Atlas existen.
- [ ] Unity importa todo sin errores en la consola. *(Pendiente de abrir Unity Editor)*

### Files
- `Assets/Environment/EstacionAdrogue/Tunel/EstacionAdrogue_Tunel_Tileset.aseprite.meta` — verified
- `Assets/Environment/EstacionAdrogue/Tunel/Props/*.aseprite.meta` — verified (5)
- `Assets/Environment/EstacionAdrogue/Tunel/EstacionAdrogue_Tunel_Palette.tileset` — verified
- `Assets/Environment/EstacionAdrogue/Tunel/Tiles/EstacionAdrogue_Tunel_Atlas.spriteatlasv2` — verified

### Verification
- [ ] Manual: Inspector de cada asset (`PPU = 16`, `Point`, `None`, `MipMaps Off`); Editor Console sin errores. *(Pendiente de abrir Unity Editor)*
- [x] Auditoría PowerShell de `.meta` ejecutada tras actualización v7.

## Task T4: Mapa de tiles + guía de capas + verificación final

**Discipline:** Art / Docs
**Dependencies:** T1, T2, T3
**Covers:** FR-004, FR-003, NFR-002

### Work
- [x] Actualizar `mapa-tiles.md` acorde al kit 2.5D oblicuo **v7** (84 tiles `_0.._83`, filas `0..9`, 5 props y guía `480×270`).
- [x] Verificar que no hay `.png`, `.gif` ni archivos temporales dentro de `Assets/Environment/EstacionAdrogue/Tunel/` (`Count = 0`).

### Acceptance Criteria
- [x] Existe `mapa-tiles.md` actualizado con bandas, nombres lógicos y guía de capas `Tilemap`.
- [x] Quality Gates finales aprobados en tileset + 5 props.
- [x] Cero assets temporales/previews dentro de `Assets/`.

### Files
- `.ai/sdd/specs/010-tunel-estacion-adrogue/mapa-tiles.md` — updated (v7)
- `.ai/sdd/specs/010-tunel-estacion-adrogue/tasks.md` — updated (v7)

### Verification
- [x] Aseprite MCP: `view_sprite`, `get_color_stats`, `lint_sprite`, `get_bounds` sobre tileset y 5 props.
- [x] Auditoría de carpeta `Assets/Environment/EstacionAdrogue/Tunel/`: `0` PNG/GIF/temp.
