# Tasks: Sprites y Animaciones MVP de Pachi y Gachi

> Spec: @spec.md
> Status: Approved
> Actualización de gates y T6: aprobada explícitamente junto con `spec.md`.

Los checks de Pachi en T1, T3 y T4 y el estado original de T5 son registros históricos; no acreditan por sí solos los nuevos gates por animación. El arte de combate de Gachi fue descartado por indicación del usuario: T2 y las partes correspondientes de T3 y T4 quedan pendientes. Se conserva su imagen de referencia. La feature continúa `implementation:in-progress`.

## Requirement Coverage

| Requirement | Tasks | Notes |
|-------------|-------|-------|
| FR-001, FR-002, FR-003, FR-007 | T1, T2, T6 | Archivos maestros, estados y habilidades por lore |
| FR-004 | T4, T6 | Mapeo de triggers |
| FR-005 | T3, T4, T6 | Importación y controllers |
| FR-006, FR-007, NFR-001, NFR-002 | T1, T2, T5, T6 | Calidad, densidad y legibilidad de habilidades |
| NFR-003 | T3, T5, T6 | Alcance e integración segura |

## Implementation Readiness Check

| Check | Status | Notes |
|-------|--------|-------|
| Must Have requirements have tasks | Pass | FR-001–FR-007 tienen tareas |
| Requirements are covered by design | Pass | El diseño cubre el contrato visual y Animator |
| Aprobación de actualización | Pass | Gates y T6 aprobados explícitamente junto con la spec |
| Tasks have dependencies, acceptance criteria, files, and verification | Pass | Todas las tareas incluyen dependencia, criterios, archivos y verificación |
| Verification commands are known or marked manual/N/A | Pass | Unity Editor y Quality Gates MCP quedan como checks manuales |

## Task Summary

| Task | Title | Discipline | Dependencies | Status |
|------|-------|------------|--------------|--------|
| T1 | Crear maestro de Pachi | Art / Aseprite | none | done |
| T2 | Crear maestro de Gachi | Art / Aseprite | MCP `aseprite` y `/pixel-art-sprites` disponibles | pending |
| T3 | Importar y generar clips | Art / Unity | T1, T2 | pending: Gachi |
| T4 | Conectar controllers y triggers | Scene / Unity | T3 | pending: Gachi |
| T5 | Auditar arte e integración | Art / QA | T4; T6 para revalidar Pachi | pending: revalidación |
| T6 | Completar archivos de Pachi e importar en Unity | Art / Aseprite / Unity | Actualización aprobada; MCP `aseprite` y `/pixel-art-sprites` disponibles | pending: bloqueada |

## Task T1: Crear maestro de Pachi

**Discipline:** Art / Aseprite  
**Dependencies:** none  
**Covers:** FR-001, FR-002, FR-003, FR-006, FR-007, NFR-001, NFR-002

**Revalidación pendiente:** una inspección de los datos del maestro detectó cinco frames fuente completamente transparentes: índices `1`, `2`, `3`, `17` y `21` contando desde cero, en `Idle`, `Pesado` y `Defensivo`. T6 debe corregirlos y comprobar su reproducción en Unity; los checks históricos no demuestran que el arte actual cumpla los gates.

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
**Dependencies:** MCP `aseprite` y `/pixel-art-sprites` disponibles

**Covers:** FR-001, FR-002, FR-003, FR-006, FR-007, NFR-001, NFR-002

### Work
- [ ] Crear `Gachi.aseprite` a `64×64`, mirando a `+X`, a partir de la referencia conservada.
- [ ] Crear tags `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`.
- [ ] Mantener silueta, paleta y proporción esotérica/tarot.
- [ ] Dibujar `Ligero` con cartas de tarot, `Pesado` con gato espectral y `Defensivo` con limpieza energética.
- [ ] Aplicar timings de referencia y pivote `Bottom Center`.

### Acceptance Criteria
- [ ] El archivo contiene los cinco tags requeridos.
- [ ] Gachi se distingue por silueta y morado predominante.
- [ ] Las tres acciones se distinguen por cues visuales propios de tarot sin efectos finales.
- [ ] No hay drift de piso ni píxeles huérfanos.

### Files
- `Assets/Features/Player/Sprites/Gachi.aseprite` — create
- `Assets/Features/Player/Sprites/Gachi.aseprite.meta` — create/generated

### Verification
- [ ] Ejecutar `view_sprite`, `get_color_stats`, `lint_sprite`, `render_onion_skin`, `get_bounds`, `compare_frames` y `audit_animation`.
- [ ] Confirmar revisión manual a zoom `1x`.

## Task T3: Importar y generar clips

**Discipline:** Art / Unity  
**Dependencies:** T1, T2  
**Covers:** FR-005, NFR-002, NFR-003

### Work
- [ ] Importar ambos `.aseprite` con `Animated Sprite`, `Merge Frame` y clips generados.
- [ ] Configurar `Filter Mode: Point`, `Compression: None`, `MipMaps: Off`.
- [ ] Confirmar pivote `Bottom Center` y PPU uniforme.
- [ ] Conservar pares `.aseprite` + `.meta`.

### Acceptance Criteria
- [ ] Los clips de los cinco estados existen para Pachi y Gachi.
- [ ] El importer conserva el pivote y la densidad acordada.
- [ ] No se generan GIFs ni PNGs intermedios dentro de `Assets/`.

### Files
- `Assets/Features/Player/Sprites/Pachi.aseprite.meta` — modify/generated
- `Assets/Features/Player/Sprites/Gachi.aseprite.meta` — modify/generated

### Verification
- [ ] Revisar el Inspector de ambos importers.
- [ ] Confirmar que no aparecen referencias rotas ni warnings críticos.

## Task T4: Conectar controllers y triggers

**Discipline:** Scene / Unity  
**Dependencies:** T3  
**Covers:** FR-004, FR-005

### Work
- [ ] Crear `Pachi.controller` y `Gachi.controller`.
- [ ] Conectar `EstaCaminando`, `Ataque`, `AtaquePesado` y `Defensivo`.
- [ ] Conectar eventos de finalización a `AnimacionJugador.FinalizarAccion(...)`.
- [ ] Mantener `Idle`/`Walk` como estados base y las acciones como estados únicos.

### Acceptance Criteria
- [ ] Cada trigger activa el clip correcto.
- [ ] Cada acción termina y vuelve a un estado base válido.
- [ ] Los nombres de parámetros coinciden con `AnimacionJugador`.

### Files
- `Assets/Features/Player/Animations/Pachi.controller` — create
- `Assets/Features/Player/Animations/Gachi.controller` — create
- `Assets/Features/Player/Animations/Pachi.controller.meta` — create/generated
- `Assets/Features/Player/Animations/Gachi.controller.meta` — create/generated

### Verification
- [ ] Abrir ambos controllers y revisar estados/transiciones.
- [ ] Compilar en Unity Editor sin errores `CS0xxx`.

## Task T5: Auditar arte e integración

**Discipline:** Art / QA  
**Dependencies:** T4; T6 para la revalidación de Pachi

**Covers:** FR-006, FR-007, NFR-001, NFR-002, NFR-003

Los checks siguientes se reabren para registrar evidencia frente a los gates de la sección 3.8.1 de la spec. Su estado anterior era `done`; pendiente no implica que nunca se hayan realizado.

### Work
- [ ] Revisar los cinco estados de Pachi y Gachi a zoom `1x`.
- [ ] Confirmar que `Ligero`, `Pesado` y `Defensivo` respetan el mapeo de habilidades por lore.
- [ ] Verificar densidad, pivote, PPU, filtros y escalas cuando corresponda.
- [ ] Confirmar que no se modificaron escenas o prefabs ajenos, salvo el reemplazo documentado del material descartado en `Nivel_01_Estacion_Adrogue`.
- [ ] Registrar cualquier defecto visual como bloqueo de aprobación.

### Acceptance Criteria
- [ ] Las cinco animaciones de cada personaje pasan los Quality Gates con evidencia individual.
- [ ] Las tres acciones de cada personaje son visualmente distinguibles y respetan su lore.
- [ ] No hay mixels, halos, drift accidental ni cels faltantes o completamente transparentes.
- [ ] El alcance quedó limitado a arte y controllers.

### Files
- `Assets/Features/Player/Sprites/Pachi.aseprite`
- `Assets/Features/Player/Sprites/Gachi.aseprite`
- `Assets/Features/Player/Animations/Pachi.controller`
- `Assets/Features/Player/Animations/Gachi.controller`

### Verification
- [ ] Ejecutar los Quality Gates MCP completos por tag y registrar los resultados.
- [ ] Compilar en Unity Editor.
- [ ] Revisar `git diff --check`.

### Registro de gates por personaje y animación

Todos los estados siguientes están pendientes de revalidación: no se encontró evidencia persistida para el contrato detallado en esta actualización. Para aprobar una fila registrar fecha, responsable, versión del maestro e importación examinada, resultado y evidencia de **cada** control de la sección 3.8.1 (lectura visual, paleta/limpieza, movimiento/estructura, ritmo y Unity). Anotar fallos, correcciones y controles repetidos; indicar N/A y su motivo cuando corresponda. No subir previews a `Assets/`.

| Personaje | Tag | Estado | Fecha / responsable | Evidencia y observaciones |
|-----------|-----|--------|---------------------|---------------------------|
| Pachi | `Idle` | pendiente | — | Base aprobada; borrador PNG preparado, revisión visual y gates pendientes |
| Pachi | `Walk` | pendiente | — | — |
| Pachi | `Ligero` | pendiente | — | — |
| Pachi | `Pesado` | pendiente | — | Frame transparente; corrección en T6 |
| Pachi | `Defensivo` | pendiente | — | Frame transparente; corrección en T6 |
| Gachi | `Idle` | pendiente | — | Base aprobada; borrador PNG preparado, revisión visual y gates pendientes |
| Gachi | `Walk` | pendiente | — | Arte descartado; pendiente T2 |
| Gachi | `Ligero` | pendiente | — | Arte descartado; pendiente T2 |
| Gachi | `Pesado` | pendiente | — | Arte descartado; pendiente T2 |
| Gachi | `Defensivo` | pendiente | — | Arte descartado; pendiente T2 |

**Borradores `Idle` de ambos personajes:** el usuario aprobó las bases visuales y solicitó adelantar los frames. Cada carpeta `scratch/011-sprites-combate-pachi-gachi/<personaje>/idle/frames/` contiene cuatro PNG `64×64`, previews GIF y `timing.json`: `220 ms` por frame y loop. La verificación independiente `verificar_idle.py` comprobó transparencia binaria, paleta, pies fijos, conectividad y correspondencia de los GIF. Los borradores usan deformación discreta y requieren revisión visual; `scratch/` está ignorado por Git.

**Excepción de secuencia:** el MCP no estaba disponible y no se invocó `animation_workflow_guide` antes de preparar estos borradores. Al disponer del MCP deben revisarse las poses y, si corresponde, rehacerse antes de crear los maestros y ejecutar los Quality Gates y la validación Unity. Ninguno de esos controles se considera aprobado.

## Task T6: Completar archivos de Pachi e importar en Unity

**Discipline:** Art / Aseprite / Unity

**Status:** pending — bloqueada hasta disponer del MCP `aseprite` y la skill `/pixel-art-sprites`

**Dependencies:** actualización de `spec.md` y `tasks.md` aprobada; herramientas anteriores disponibles

**Covers:** FR-001–FR-007, NFR-001–NFR-003

**Base visual:** el usuario aprobó el concepto basado en el retrato de diálogo y su adaptación a `64×64`. El PNG de trabajo está en `scratch/011-sprites-combate-pachi-gachi/pachi/idle-retrato/pachi-idle-retrato-64.png` y su preview en el mismo directorio. La suela izquierda se reconstruyó provisionalmente porque el concepto estaba recortado. `scratch/` está ignorado por Git. Esta aprobación de una pose no acredita los gates de animación, MCP o Unity.

### Work
- [ ] Partir de la referencia aprobada y del maestro existente `Pachi.aseprite`; invocar `animation_workflow_guide` antes de animar.
- [ ] Corregir los cinco frames fuente transparentes y continuar las poses de los cinco tags sin cambiar la identidad ni las habilidades aprobadas.
- [ ] Generar o actualizar los archivos necesarios y realizar la importación directa en Unity, preservando el `.meta`, GUID y referencias existentes.
- [ ] Conectar o verificar los clips, eventos y estados del controller existente; mantener los previews fuera de `Assets/`.
- [ ] Registrar los resultados y defectos por tag en T5. No modificar el arte de Gachi, gameplay, escenas ni prefabs en esta tarea.

### Acceptance Criteria
- [ ] Las cinco animaciones de Pachi cumplen los gates de `spec.md` sección 3.8.1, con evidencia individual y revisión visual a `1x`.
- [ ] Los clips importados usan PPU `16`, `Point`, compresión `None`, mipmaps desactivados y pivote efectivo `Bottom Center`.
- [ ] Los eventos y transiciones de las tres acciones están verificados hasta el retorno a `Idle`/`Walk`; cualquier verificación no ejecutada permanece pendiente.
- [ ] El maestro, su `.meta` y el controller conservan referencias válidas; no se introducen previews en `Assets/`.

### Files
- `Assets/Features/Player/Sprites/Pachi.aseprite` — modificar maestro existente
- `Assets/Features/Player/Sprites/Pachi.aseprite.meta` — conservar y actualizar mediante el importer si corresponde
- `Assets/Features/Player/Animations/Pachi.controller` — verificar y modificar solo si corresponde
- `.ai/sdd/specs/011-sprites-combate-pachi-gachi/tasks.md` — registrar evidencia en T5

### Verification
- [ ] Ejecutar los siete Quality Gates MCP y la revisión visual para cada tag, después de cada pase relevante.
- [ ] Revisar el importer, clips, pivotes, eventos, transiciones y consola de Unity; registrar evidencia y cualquier limitación.
- [ ] Confirmar que las referencias no se rompieron y ejecutar `git diff --check`.
