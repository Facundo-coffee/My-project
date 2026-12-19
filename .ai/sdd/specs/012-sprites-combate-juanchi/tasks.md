# Tasks: Completar Sprites y Contrato de Juanchi

> Spec: @spec.md
> Status: Histórico — no vigente para ejecución
> Esta cola pertenecía a la spec unificada aprobada anteriormente. No autoriza implementación: la feature 012 está migrando al flujo SDD genérico y su alcance vigente está en [requirements.md](requirements.md). Las tareas se redefinirán después de aprobar el diseño.

## Requirement Coverage

| Requirement | Tasks | Notes |
|-------------|-------|-------|
| FR-001, FR-005, NFR-002 | T1, T2 | Consolidación y Quality Gates |
| FR-002, NFR-001 | T1, T3 | Compatibilidad del ligero |
| FR-003, FR-004 | T3, T4 | Animator y prefab |
| NFR-003 | T4 | Validación Unity |

## Implementation Readiness Check

| Check | Status | Notes |
|-------|--------|-------|
| Must Have requirements have tasks | Pass | FR-001–FR-004 tienen tareas |
| Requirements are covered by design | Pass | El diseño limita el alcance a arte e integración |
| Critical Questions are answered | Pass | No quedan preguntas críticas abiertas |
| Tasks have dependencies, acceptance criteria, files, and verification | Pass | Todas las tareas incluyen dependencia, criterios, archivos y verificación |
| Verification commands are known or marked manual/N/A | Pass | Unity Editor y Quality Gates MCP quedan como checks manuales |

## Task Summary

| Task | Title | Discipline | Dependencies | Status |
|------|-------|------------|--------------|--------|
| T1 | Auditar y consolidar arte de Juanchi | Art / Aseprite | none | pending |
| T2 | Crear maestro multi-tag | Art / Aseprite | T1 | pending |
| T3 | Importar clips y actualizar Animator | Art / Unity | T2 | pending |
| T4 | Integrar prefab y validar contrato | Scene / QA | T3 | pending |

## Task T1: Auditar y consolidar arte de Juanchi

**Discipline:** Art / Aseprite  
**Dependencies:** none  
**Covers:** FR-001, FR-002, FR-005, NFR-001

### Work
- [ ] Auditar los `.ase`/`.aseprite` actuales de Juanchi.
- [ ] Identificar el clip ligero existente y el timing que debe conservarse.
- [ ] Definir qué frames faltan para `Idle`, `Walk`, `Pesado` y `Defensivo`.
- [ ] Mantener el diseño visual base sin rediseño.

### Acceptance Criteria
- [ ] El ataque ligero existente queda identificado y preservable.
- [ ] Los estados faltantes quedan enumerados.
- [ ] Los archivos legacy no se renombran ni eliminan.

### Files
- `Assets/Features/Player/Sprites/` — inspect
- `Assets/Features/Player/Animations/Player_Golpe_01.anim` — inspect
- `Assets/Features/Player/Animations/Player_Golpe_02.anim` — inspect

### Verification
- [ ] Comparar timing y poses de los clips ligeros existentes.
- [ ] Registrar el resultado de la auditoría antes de crear el maestro.

## Task T2: Crear maestro multi-tag

**Discipline:** Art / Aseprite  
**Dependencies:** T1  
**Covers:** FR-001, FR-005, NFR-002

### Work
- [ ] Crear `Juanchi.aseprite` a `64×64`, mirando a `+X`.
- [ ] Crear tags `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`.
- [ ] Conservar el ataque ligero existente o una versión equivalente validada.
- [ ] Aplicar pivote `Bottom Center` y timings consistentes.

### Acceptance Criteria
- [ ] Los cinco tags existen en el archivo maestro.
- [ ] Juanchi conserva identidad, proporción y línea de piso.
- [ ] No hay drift, halos ni píxeles huérfanos.

### Files
- `Assets/Features/Player/Sprites/Juanchi.aseprite` — create
- `Assets/Features/Player/Sprites/Juanchi.aseprite.meta` — create/generated

### Verification
- [ ] Ejecutar los Quality Gates MCP completos.
- [ ] Confirmar revisión manual a zoom `1x`.

## Task T3: Importar clips y actualizar Animator

**Discipline:** Art / Unity  
**Dependencies:** T2  
**Covers:** FR-002, FR-003, NFR-001

### Work
- [ ] Importar `Juanchi.aseprite` con clips generados.
- [ ] Configurar importer con `Point`, `None`, mipmaps off y pivote correcto.
- [ ] Actualizar `Player.controller` con `Ataque`, `AtaquePesado` y `Defensivo`.
- [ ] Conectar eventos de finalización a `AnimacionJugador`.

### Acceptance Criteria
- [ ] Los cinco clips existen y se reproducen desde el controller.
- [ ] `Ataque` sigue representando el ligero existente.
- [ ] Las acciones terminan y vuelven a un estado base válido.

### Files
- `Assets/Features/Player/Sprites/Juanchi.aseprite.meta` — modify/generated
- `Assets/Features/Player/Animations/Player.controller` — modify
- `Assets/Features/Player/Animations/Player.controller.meta` — modify

### Verification
- [ ] Abrir `Player.controller` y revisar parámetros/transiciones.
- [ ] Compilar en Unity Editor sin errores `CS0xxx`.

## Task T4: Integrar prefab y validar contrato

**Discipline:** Scene / QA  
**Dependencies:** T3  
**Covers:** FR-004, NFR-001, NFR-003

### Work
- [ ] Vincular el controller actualizado a `Juancito.prefab`.
- [ ] Verificar referencias de `AnimacionJugador`, `ControladorAccionesJugador` y `Animator`.
- [ ] Ejecutar `PruebaContratoCombate.unity`.
- [ ] Confirmar que el ataque ligero y los nuevos triggers conservan el contrato.

### Acceptance Criteria
- [ ] `Juancito.prefab` no tiene `Missing Script` ni referencias rotas.
- [ ] `PruebaContratoCombate.unity` reporta todos los casos `PASS`.
- [ ] Console queda limpia.
- [ ] No se modifican reglas de daño, recurso o input.

### Files
- `Assets/Features/Player/Prefabs/Juancito.prefab` — modify
- `Assets/Features/Player/Tests/Scenes/PruebaContratoCombate.unity` — validate

### Verification
- [ ] Ejecutar `PruebaContratoCombate.unity` en PlayMode.
- [ ] Compilar en Unity Editor.
- [ ] Revisar `git diff --check`.
