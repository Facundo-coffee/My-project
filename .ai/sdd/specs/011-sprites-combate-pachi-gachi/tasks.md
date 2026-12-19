# Tasks: Sprites y Animaciones MVP de Pachi y Gachi

> Spec: @spec.md
> Status: Approved

## Requirement Coverage

| Requirement | Tasks | Notes |
|-------------|-------|-------|
| FR-001, FR-002, FR-003, FR-007 | T1, T2 | Archivos maestros, estados y habilidades por lore |
| FR-004 | T4 | Mapeo de triggers |
| FR-005 | T3, T4 | Importación y controllers |
| FR-006, FR-007, NFR-001, NFR-002 | T1, T2, T5 | Calidad, densidad y legibilidad de habilidades |
| NFR-003 | T3, T5 | Alcance e integración segura |

## Implementation Readiness Check

| Check | Status | Notes |
|-------|--------|-------|
| Must Have requirements have tasks | Pass | FR-001–FR-007 tienen tareas |
| Requirements are covered by design | Pass | El diseño cubre el contrato visual y Animator |
| Critical Questions are answered | Pass | No quedan preguntas críticas abiertas |
| Tasks have dependencies, acceptance criteria, files, and verification | Pass | Todas las tareas incluyen dependencia, criterios, archivos y verificación |
| Verification commands are known or marked manual/N/A | Pass | Unity Editor y Quality Gates MCP quedan como checks manuales |

## Task Summary

| Task | Title | Discipline | Dependencies | Status |
|------|-------|------------|--------------|--------|
| T1 | Crear maestro de Pachi | Art / Aseprite | none | done |
| T2 | Crear maestro de Gachi | Art / Aseprite | none | done |
| T3 | Importar y generar clips | Art / Unity | T1, T2 | done |
| T4 | Conectar controllers y triggers | Scene / Unity | T3 | done |
| T5 | Auditar arte e integración | Art / QA | T4 | done |

## Task T1: Crear maestro de Pachi

**Discipline:** Art / Aseprite  
**Dependencies:** none  
**Covers:** FR-001, FR-002, FR-003, FR-006, FR-007, NFR-001, NFR-002

### Work
- [x] Crear `Pachi.aseprite` a `64×64`, mirando a `+X`.
- [x] Crear tags `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`.
- [x] Mantener silueta, paleta y proporción de capoeira.
- [x] Dibujar `Ligero` como combo de patadas/capoeira, `Pesado` como deslizamiento bajo y `Defensivo` como dash/carrera defensiva.
- [x] Aplicar timings de referencia y pivote `Bottom Center`.

### Acceptance Criteria
- [x] El archivo contiene los cinco tags requeridos.
- [x] Pachi se distingue por silueta y amarillo predominante.
- [x] Las tres acciones se distinguen por poses propias de capoeira sin efectos finales.
- [x] No hay drift de piso ni píxeles huérfanos.

### Files
- `Assets/Features/Player/Sprites/Pachi.aseprite` — create
- `Assets/Features/Player/Sprites/Pachi.aseprite.meta` — create/generated

### Verification
- [x] Ejecutar `view_sprite`, `get_color_stats`, `lint_sprite`, `render_onion_skin`, `get_bounds`, `compare_frames` y `audit_animation`.
- [x] Confirmar revisión manual a zoom `1x`.

## Task T2: Crear maestro de Gachi

**Discipline:** Art / Aseprite  
**Dependencies:** none  
**Covers:** FR-001, FR-002, FR-003, FR-006, FR-007, NFR-001, NFR-002

### Work
- [x] Crear `Gachi.aseprite` a `64×64`, mirando a `+X`.
- [x] Crear tags `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`.
- [x] Mantener silueta, paleta y proporción esotérica/tarot.
- [x] Dibujar `Ligero` con cartas de tarot, `Pesado` con gato espectral y `Defensivo` con limpieza energética.
- [x] Aplicar timings de referencia y pivote `Bottom Center`.

### Acceptance Criteria
- [x] El archivo contiene los cinco tags requeridos.
- [x] Gachi se distingue por silueta y morado predominante.
- [x] Las tres acciones se distinguen por cues visuales propios de tarot sin efectos finales.
- [x] No hay drift de piso ni píxeles huérfanos.

### Files
- `Assets/Features/Player/Sprites/Gachi.aseprite` — create
- `Assets/Features/Player/Sprites/Gachi.aseprite.meta` — create/generated

### Verification
- [x] Ejecutar `view_sprite`, `get_color_stats`, `lint_sprite`, `render_onion_skin`, `get_bounds`, `compare_frames` y `audit_animation`.
- [x] Confirmar revisión manual a zoom `1x`.

## Task T3: Importar y generar clips

**Discipline:** Art / Unity  
**Dependencies:** T1, T2  
**Covers:** FR-005, NFR-002, NFR-003

### Work
- [x] Importar ambos `.aseprite` con `Animated Sprite`, `Merge Frame` y clips generados.
- [x] Configurar `Filter Mode: Point`, `Compression: None`, `MipMaps: Off`.
- [x] Confirmar pivote `Bottom Center` y PPU uniforme.
- [x] Conservar pares `.aseprite` + `.meta`.

### Acceptance Criteria
- [x] Los clips de los cinco estados existen para Pachi y Gachi.
- [x] El importer conserva el pivote y la densidad acordada.
- [x] No se generan GIFs ni PNGs intermedios dentro de `Assets/`.

### Files
- `Assets/Features/Player/Sprites/Pachi.aseprite.meta` — modify/generated
- `Assets/Features/Player/Sprites/Gachi.aseprite.meta` — modify/generated

### Verification
- [x] Revisar el Inspector de ambos importers.
- [x] Confirmar que no aparecen referencias rotas ni warnings críticos.

## Task T4: Conectar controllers y triggers

**Discipline:** Scene / Unity  
**Dependencies:** T3  
**Covers:** FR-004, FR-005

### Work
- [x] Crear `Pachi.controller` y `Gachi.controller`.
- [x] Conectar `EstaCaminando`, `Ataque`, `AtaquePesado` y `Defensivo`.
- [x] Conectar eventos de finalización a `AnimacionJugador.FinalizarAccion(...)`.
- [x] Mantener `Idle`/`Walk` como estados base y las acciones como estados únicos.

### Acceptance Criteria
- [x] Cada trigger activa el clip correcto.
- [x] Cada acción termina y vuelve a un estado base válido.
- [x] Los nombres de parámetros coinciden con `AnimacionJugador`.

### Files
- `Assets/Features/Player/Animations/Pachi.controller` — create
- `Assets/Features/Player/Animations/Gachi.controller` — create
- `Assets/Features/Player/Animations/Pachi.controller.meta` — create/generated
- `Assets/Features/Player/Animations/Gachi.controller.meta` — create/generated

### Verification
- [x] Abrir ambos controllers y revisar estados/transiciones.
- [x] Compilar en Unity Editor sin errores `CS0xxx`.

## Task T5: Auditar arte e integración

**Discipline:** Art / QA  
**Dependencies:** T4  
**Covers:** FR-006, FR-007, NFR-001, NFR-002, NFR-003

### Work
- [x] Revisar los cinco estados de Pachi y Gachi a zoom `1x`.
- [x] Confirmar que `Ligero`, `Pesado` y `Defensivo` respetan el mapeo de habilidades por lore.
- [x] Verificar densidad, pivote, PPU, filtros y escalas.
- [x] Confirmar que no se modificaron escenas o prefabs ajenos.
- [x] Registrar cualquier defecto visual como bloqueo de aprobación.

### Acceptance Criteria
- [x] Las cinco animaciones de cada personaje pasan los Quality Gates.
- [x] Las tres acciones de cada personaje son visualmente distinguibles y respetan su lore.
- [x] No hay mixels, halos, drift ni cels faltantes.
- [x] El alcance quedó limitado a arte y controllers.

### Files
- `Assets/Features/Player/Sprites/Pachi.aseprite`
- `Assets/Features/Player/Sprites/Gachi.aseprite`
- `Assets/Features/Player/Animations/Pachi.controller`
- `Assets/Features/Player/Animations/Gachi.controller`

### Verification
- [x] Ejecutar los Quality Gates MCP completos.
- [x] Compilar en Unity Editor.
- [x] Revisar `git diff --check`.
