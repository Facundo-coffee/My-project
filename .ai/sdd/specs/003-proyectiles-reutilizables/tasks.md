# Tasks: Proyectiles reutilizables y daño común

> Requirements: @requirements.md
> Design: @design.md
> Status: Approved

## Requirement Coverage

| Requirement | Tasks | Notes |
|-------------|-------|-------|
| FR-001 | T2, T3, T4 | Direction, origin, launch API, and scene verification |
| FR-002 | T3, T4 | Inspector configuration and validation |
| FR-003 | T1, T2, T4 | Common contract, damage resolution, and test receivers |
| FR-004 | T2, T4 | Owner exclusion, tags, and `IDamageable` eligibility |
| FR-005 | T2, T4 | Contact modes, once-per-receiver damage, and ignored targets |
| FR-006 | T2, T4 | Lifetime and environment layer mask |
| FR-007 | T3, T4 | Red-circle prefab and visual replacement seam |
| FR-008 | T3, T4 | Optional launch/impact clips and AudioManager integration |
| FR-009 | T2, T3, T4 | Flight reset, per-launcher pool, and reuse validation |
| FR-010 | T4 | Standalone PlayMode validator and validation scene |
| NFR-001 | T1, T2, T3, T4 | Receiver preservation, collision deduplication, lifecycle safety |
| NFR-002 | T3, T4 | Inspector organization and usable validation fixture |

## Implementation Readiness Check

| Check | Status | Notes |
|-------|--------|-------|
| All Must Have requirements have task coverage | Pass | FR-001–FR-010 are mapped above. |
| Requirements are covered by approved design decisions | Pass | `requirements:approved`; all functional requirements map in `design.md` §2. |
| Critical requirement questions are answered | Pass | `requirements.md` has no open questions. |
| Every task has dependencies, acceptance criteria, files, and verification | Pass | Defined for T1–T4. |
| Verification commands are known or explicitly marked manual/N/A | Pass | Unity Editor compile and the validation scene are manual; no project CLI test/build command is configured. |
| Work is within approved scope | Pass | No character AI/combat integration, assembly definitions, or production-scene changes. |

## Implementation Slices

### Slice 1 — Daño desacoplado y vuelo funcional

- **Goal:** Un proyectil configurable puede volar, filtrar objetivos y aplicar daño a través del contrato común.
- **User Stories:** US-001, US-002
- **Tasks:** T1, T2
- **Independent validation:** Compilar en Unity Editor y verificar en una escena temporal que un receptor de prueba compatible recibe daño, mientras un tag no autorizado y el emisor no lo reciben.

### Slice 2 — Prefab reutilizable y validación del feature

- **Goal:** Completar configuración visual/sonora, reutilización segura y validación independiente reproducible.
- **User Stories:** US-001, US-002, US-003
- **Tasks:** T3, T4
- **Independent validation:** Ejecutar `PruebaProyectiles` en PlayMode y verificar los casos automatizados del harness, el placeholder y el feedback de audio.

## Task T1: Introducir `IDamageable` sin cambiar el comportamiento de salud

**Priority:** P0  
**Estimate:** 1h  
**Dependencies:** none  
**Covers:** FR-003, NFR-001, D-001, D-003

### Work

- [x] Crear `IDamageable` en `_Core/Common` con el método `RecibirDano(float cantidad)`.
- [x] Hacer que `SaludJugador` y `SaludEnemigo` implementen la interfaz, conservando el nombre y comportamiento de sus métodos actuales.
- [x] Agregar y conservar los `.meta` de Unity para los archivos nuevos.

### Acceptance Criteria

- [x] Los dos componentes de salud pueden tratarse mediante `IDamageable`.
- [x] Las llamadas existentes a `RecibirDano(float)` siguen compilando.
- [x] `SaludJugador` conserva el cooldown de daño existente y `SaludEnemigo` conserva su política por impacto.
- [x] No se introduce una dependencia desde `_Core/Common` hacia las features de Player o Enemies.

### Files

- `Assets/_Core/Common/IDamageable.cs` — create
- `Assets/_Core/Common/IDamageable.cs.meta` — create
- `Assets/Features/Player/Scripts/SaludJugador.cs` — modify
- `Assets/Features/Enemies/Scripts/SaludEnemigo.cs` — modify

### Verification

- [x] Compilar los scripts del proyecto en `dotnet build Assembly-CSharp.csproj -nologo` incluyendo temporalmente el nuevo archivo en el `.csproj` generado; el cambio temporal se retiró al terminar la verificación.
- [x] Revisar el diff: solo cambian las declaraciones de clase de salud; los métodos públicos y sus cuerpos permanecen iguales.

## Task T2: Implementar el ciclo de vuelo y resolución de colisiones

**Priority:** P0  
**Estimate:** 4h  
**Dependencies:** T1  
**Covers:** FR-001, FR-003, FR-004, FR-005, FR-006, FR-009, NFR-001, D-002, D-003, D-004

### Work

- [x] Crear `Proyectil` con inicialización explícita por lanzamiento: owner, dirección, velocidad, daño, duración, tags permitidos, layer mask de entorno, modo de contacto y callback de finalización.
- [x] Implementar movimiento 2D y expiración por duración, reiniciando la vida al comenzar cada vuelo.
- [x] Resolver receptores desde colliders hijos y validar el tag del GameObject que implementa `IDamageable`.
- [x] Ignorar al emisor y su jerarquía, atravesar criaturas no autorizadas, y clasificar como bloqueante únicamente un collider no dañable dentro de la máscara de entorno.
- [x] Implementar penetración y terminación al primer daño válido; evitar volver a dañar el mismo componente receptor durante un vuelo.
- [x] Al finalizar, detener la física y desactivar colisiones/renderizado antes de notificar al dueño para pool o destrucción.
- [x] Validar que referencias destruidas durante callbacks se ignoren sin excepción.

### Acceptance Criteria

- [x] Un proyectil inicializado se desplaza en la dirección configurada y termina al expirar.
- [x] Solo entidades que cumplan owner/tag/`IDamageable` reciben daño.
- [x] Los colliders múltiples o hijos de un receptor producen como máximo un daño por vuelo.
- [x] Los objetivos no autorizados y el emisor se atraviesan sin daño.
- [x] Un collider no dañable en la máscara de entorno termina el vuelo; un collider no incluido se ignora.
- [x] Modo penetrante continúa tras cada objetivo válido y modo no penetrante finaliza después del primer daño válido.

### Files

- `Assets/Features/Projectiles/Scripts/Proyectil.cs` — create
- `Assets/Features/Projectiles/Scripts/Proyectil.cs.meta` — create
- `Assets/Features/Projectiles/Scripts.meta` — create if needed
- `Assets/Features/Projectiles.meta` — create if needed

### Verification

- [x] Unity Editor compila el componente sin errores.
- [x] En una escena de prueba temporal, verificar owner, target autorizado/no autorizado, penetración, collider de entorno y expiración.

## Task T3: Crear emisor configurable, pool local y prefab placeholder

**Priority:** P0  
**Estimate:** 4h  
**Dependencies:** T1, T2  
**Covers:** FR-001, FR-002, FR-007, FR-008, FR-009, NFR-001, NFR-002, D-002, D-005, D-006

### Work

- [x] Crear `LanzadorProyectiles` con los campos serializados definidos en `design.md` §5 y un método público `Lanzar()`.
- [x] Validar referencias y valores requeridos en el editor; rechazar lanzamientos inválidos con errores explícitos, sin sustituirlos silenciosamente.
- [x] Crear un pool de `UnityEngine.Pool.ObjectPool<Proyectil>` asociado a ese emisor y prefab; crear instancias cuando no haya inactivas disponibles.
- [x] Restablecer el estado de cada instancia al obtener/devolverla; al destruirse el emisor, cerrar el pool y permitir que los vuelos activos concluyan y se destruyan sin callbacks al dueño.
- [x] Crear el prefab de proyectil con Rigidbody2D, collider trigger, renderer y un círculo rojo placeholder, manteniendo visual y comportamiento desacoplados.
- [x] Integrar sonidos opcionales de lanzamiento e impacto con `AudioManager.Instance.PlaySFX`; advertir si hay un clip asignado sin AudioManager disponible.
- [x] Crear los `.meta` requeridos para scripts, carpetas, sprite y prefab.

### Acceptance Criteria

- [x] Una llamada a `Lanzar()` crea o reutiliza un proyectil en el punto y dirección configurados.
- [x] Daño, velocidad, duración, penetración, tags, máscara de entorno, visual y clips se pueden configurar por emisor.
- [x] El sonido de lanzamiento se solicita una vez por lanzamiento y el sonido de impacto una vez por cada objetivo dañado.
- [x] Una instancia reutilizada no conserva duración, velocidad, owner ni receptores dañados del uso anterior.
- [x] Proyectiles ya lanzados sobreviven a la destrucción del emisor y se destruyen al concluir si su pool fue cerrado.
- [x] Una configuración requerida ausente o inválida produce un diagnóstico claro y no crea un lanzamiento inválido.

### Files

- `Assets/Features/Projectiles/Scripts/LanzadorProyectiles.cs` — create
- `Assets/Features/Projectiles/Scripts/LanzadorProyectiles.cs.meta` — create
- `Assets/Features/Projectiles/Scripts/PoolProyectiles.cs` — create
- `Assets/Features/Projectiles/Scripts/PoolProyectiles.cs.meta` — create
- `Assets/Features/Projectiles/Prefabs/ProyectilRojo.prefab` — create
- `Assets/Features/Projectiles/Prefabs/ProyectilRojo.prefab.meta` — create
- `Assets/Features/Projectiles/Sprites/ProyectilPlaceholder.png` — create
- `Assets/Features/Projectiles/Sprites/ProyectilPlaceholder.png.meta` — create
- `Assets/Features/Projectiles/Prefabs.meta` — create if needed
- `Assets/Features/Projectiles/Sprites.meta` — create if needed

### Verification

- [x] Unity Editor compila y el prefab muestra el círculo rojo con física 2D configurada.
- [x] En PlayMode, disparar, esperar expiración y relanzar; confirmar reutilización sin estado residual.
- [x] Verificar reproducción de clips configurados y ausencia de excepción al faltar AudioManager.
- [x] Destruir el emisor con un proyectil activo y verificar que el proyectil concluye sin `MissingReferenceException`.

## Task T4: Añadir escenario y validador PlayMode independiente

**Priority:** P0  
**Estimate:** 4h  
**Dependencies:** T1, T2, T3  
**Covers:** FR-001, FR-002, FR-003, FR-004, FR-005, FR-006, FR-007, FR-008, FR-009, FR-010, NFR-001, NFR-002, D-005

### Work

- [x] Crear un harness liviano editor-only ejecutable al entrar en PlayMode en la escena dedicada; registrar cada caso con nombre, resultado y motivo de fallo.
- [x] Añadir receptores de prueba `IDamageable`, incluyendo un receptor con colliders múltiples, objetivos con tag permitido/no permitido y el emisor.
- [x] Construir `PruebaProyectiles` con lanzador, AudioManager, colliders de escenario en una layer de prueba y configuración reproducible.
- [x] Verificar lanzamiento/origen/dirección, daño e interfaz, filtro de tags, autoinmunidad y friendly fire, penetración, terminación, máscara ambiental, expiración y pool.
- [x] Documentar en la escena cómo comprobar visualmente el placeholder y el audio; mantener la escena fuera de Build Settings de producción.
- [x] Agregar `.meta` de escena, scripts y carpetas nuevos.

### Acceptance Criteria

- [x] La escena funciona sin IA, jugador o enemigo de combate integrados.
- [x] El harness emite un resultado identificable para cada caso requerido y permite reconocer fallos en la consola.
- [x] Los casos pasan repetidamente, incluyendo reutilización, varios colliders por objetivo y destrucción del emisor.
- [x] La escena permite verificar el sprite rojo y los sonidos asignados de forma manual.
- [x] No se añaden asmdefs ni se incluye la escena de prueba en las escenas de producción.

### Files

- `Assets/Features/Projectiles/Tests/PlayMode/ValidadorProyectilesPlayMode.cs` — create
- `Assets/Features/Projectiles/Tests/PlayMode/ValidadorProyectilesPlayMode.cs.meta` — create
- `Assets/Features/Projectiles/Tests/Scenes/PruebaProyectiles.unity` — create
- `Assets/Features/Projectiles/Tests/Scenes/PruebaProyectiles.unity.meta` — create
- `Assets/Features/Projectiles/Tests/PlayMode.meta` — create if needed
- `Assets/Features/Projectiles/Tests/Scenes.meta` — create if needed
- `Assets/Features/Projectiles/Tests.meta` — create if needed

### Verification

- [x] Abrir `PruebaProyectiles` y entrar en PlayMode; confirmar que el harness finaliza con todos los casos en PASS.
- [ ] Confirmar que un fallo intencional de fixture aparece como FAIL con el nombre del caso y detalle esperado/observado; revertir la alteración de prueba antes de cerrar.
- [ ] Inspeccionar manualmente el círculo, el sonido de lanzamiento y el sonido por objetivo dañado.
- [x] Confirmar que la escena no está en Build Settings de producción y que el proyecto compila sin errores.

## Dependency Order

```mermaid
flowchart LR
    T1[Contrato IDamageable y receptores] --> T2[Vuelo y colisiones]
    T1 --> T3[Emisor, pool y prefab]
    T2 --> T3
    T1 --> T4[Escena y validador]
    T2 --> T4
    T3 --> T4
```
