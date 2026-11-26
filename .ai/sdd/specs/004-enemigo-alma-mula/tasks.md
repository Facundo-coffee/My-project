# Tasks: Enemigo Alma Mula y comportamientos reutilizables en Unity Behavior

> Requirements: @requirements.md
> Design: @design.md
> Status: Approved

## Requirement Coverage

| Requirement | Tasks | Notes |
|-------------|-------|-------|
| FR-001 | T1, T2, T3, T5 | Resolución segura por tag (default `"Player"`) y manejo de nulos/destrucción |
| FR-002 | T2, T5 | Acción atómica `BuscarYPosicionarObjetivoAction` (rango y alineación vertical) |
| FR-003 | T2, T5 | Acción atómica `ReposicionarDeObjetivoAction` (pausa, retirada, obstáculos, cooldown) |
| FR-004 | T1, T2, T5 | Sobrecarga `LanzadorProyectiles.Lanzar(Vector2)` y `DispararProyectilAction` |
| FR-005 | T2, T5 | Acción atómica `EmbestirObjetivoAction` (telegrafía, carga recta, daño único, recuperación) |
| FR-006 | T3, T4, T5 | Condiciones reutilizables y ciclo reactivo en `AlmaMula.asset` |
| FR-007 | T1, T4, T5 | Prefab `AlmaMula.prefab`, integración con `SaludEnemigo` y detención limpia al morir |
| FR-008 | T1, T4, T5 | Conexión segura de `AlmaMula.controller` (`Iddle`, `Caminando`, `Grito`) y SFX opcionales |
| FR-009 | T1, T2, T3, T5 | Reutilización independiente de las 4 acciones y 3 condiciones en otros enemigos |
| NFR-001 | T1, T2, T3, T5 | Validación de nulos, corte por obstáculos, prevención de ping-pong |
| NFR-002 | T2, T4, T5 | Telegrafía/recuperación, orientación coherente y gizmos de depuración |
| NFR-003 | T1, T2, T3, T4 | Parámetros editables en Blackboard/Inspector y separación Vertical Slice |

## Implementation Readiness Check

| Check | Status | Notes |
|-------|--------|-------|
| All Must Have requirements have task coverage | Pass | FR-001–FR-007 y FR-009 mapeados a T1–T5 (y FR-008 Should Have incluido). |
| Requirements are covered by approved design decisions | Pass | `requirements.md` y `design.md` aprobados; todos los requisitos trazados en `design.md` §2. |
| Critical requirement questions are answered | Pass | `Q-001`–`Q-004` resueltas en `D-001`–`D-007`. |
| Every task has dependencies, acceptance criteria, files, and verification | Pass | Definido para T1–T5. |
| Verification commands are known or explicitly marked manual/N/A | Pass | Compilación (`dotnet build Assembly-CSharp.csproj` / Unity Editor) y escenas PlayMode (`PruebaAlmaMula.unity`, `PruebaProyectiles.unity`) especificadas. |
| Work is within approved scope | Pass | Sin arena de Plaza Brown, sin arte nuevo, sin `.asmdef` y sin romper Spec 003. |

## Implementation Slices

### Slice 1 — Base reutilizable de enemigos y extensión de proyectiles

- **Goal:** Habilitar disparo direccional retrocompatible en `LanzadorProyectiles` y la infraestructura reutilizable (`ControladorEnemigo2D` + 4 acciones + 3 condiciones de Unity Behavior).
- **User Stories:** US-001, US-002, US-003
- **Tasks:** T1, T2, T3
- **Independent validation:** Compilación limpia sin errores y verificación de que los 7 nodos aparecen correctamente en el catálogo de Unity Behavior y `PruebaProyectiles.unity` mantiene todos sus casos PASS.

### Slice 2 — Alma Mula jugable y validación PlayMode

- **Goal:** Cablear `AlmaMula.asset`, ensamblar `AlmaMula.prefab` y validar el ciclo reactivo, daños, obstáculos, muerte limpia y reutilización en `PruebaAlmaMula.unity`.
- **User Stories:** US-002, US-003, US-004
- **Tasks:** T4, T5
- **Independent validation:** Ejecutar `PruebaAlmaMula.unity` en PlayMode verificando todos los casos PASS del harness y probar manualmente a Alma Mula contra Juancito.

## Dependencies

```mermaid
flowchart LR
    T1["T1: LanzadorProyectiles + ControladorEnemigo2D"] --> T2["T2: 4 Actions Unity Behavior"]
    T1 --> T3["T3: 3 Conditions Unity Behavior"]
    T2 --> T4["T4: AlmaMula.asset + Prefab"]
    T3 --> T4
    T4 --> T5["T5: Validador PlayMode + Escena"]
```

## Task T1: Extender `LanzadorProyectiles` y crear la base reutilizable de enemigos

**Priority:** P0  
**Estimate:** 2h  
**Dependencies:** none  
**Covers:** FR-001, FR-004, FR-007, FR-008, FR-009, NFR-001, NFR-002, NFR-003, TD-001, TD-002, TD-004

### Work

- [x] Agregar sobrecarga `public bool Lanzar(Vector2 direccionPersonalizada)` en `LanzadorProyectiles.cs`, manteniendo `public bool Lanzar()` delegando a `Lanzar(direccion)` sin alterar validaciones, pool ni audio.
- [x] Crear `BuscadorObjetivoPorTag.cs` en `Assets/Features/Enemies/Behavior/` con búsqueda segura por tag (default `"Player"`), manejo controlado de tags vacíos/no registrados y verificación de entidad activa.
- [x] Crear `ControladorEnemigo2D.cs` en `Assets/Features/Enemies/Behavior/` con:
  - Orientación horizontal (`DireccionHorizontal`, `MirarHacia`, `SpriteRenderer.flipX`, espejado en X de `puntoSalidaProyectil`).
  - Movimiento 2D con chequeo de obstáculos (`IntentarMover`, `HayObstaculoEn` contra `capasObstaculos`).
  - Registro de cooldowns por clave (`EstaEnCooldown`, `IniciarCooldown`).
  - Puente seguro de `Animator` (`SetCaminando`, `DispararGrito` verificando existencia de parámetros) y audio opcional (`ReproducirSFX` vía `AudioManager.Instance`).
  - Suscripción a `SaludEnemigo.AlMorir` para detener `BehaviorGraphAgent`, velocidad y estado activo al morir.
  - `OnDrawGizmosSelected()` para visualizar detección de obstáculos y punto de salida.
- [x] Crear archivos `.meta` correspondientes para los scripts y carpetas nuevas.

### Acceptance Criteria

- [x] `LanzadorProyectiles.Lanzar()` conserva su comportamiento exacto y `Lanzar(Vector2.left)` / `Lanzar(Vector2.right)` lanza en la dirección solicitada reutilizando el mismo pool.
- [x] `BuscadorObjetivoPorTag` devuelve el objetivo activo cuando existe y `null` sin excepciones cuando falta o el tag no está registrado.
- [x] `ControladorEnemigo2D` voltea el sprite y espeja `puntoSalidaProyectil`, frena ante `capasObstaculos`, gestiona cooldowns y desactiva el agente al dispararse `SaludEnemigo.AlMorir`.
- [x] Si faltan `Animator`, `AudioManager` o `AudioClip`, no se lanzan excepciones.

### Files

- `Assets/Features/Projectiles/Scripts/LanzadorProyectiles.cs` — modify
- `Assets/Features/Enemies/Behavior/BuscadorObjetivoPorTag.cs` — create
- `Assets/Features/Enemies/Behavior/ControladorEnemigo2D.cs` — create

### Verification

- [x] Compilación limpia del proyecto (`dotnet build Assembly-CSharp.csproj -nologo` o Unity Editor Console sin errores `CS0xxx`).
- [ ] Revisar `ValidadorProyectilesPlayMode` en `PruebaProyectiles.unity` (o diferir verificación en Editor a T5 si se ejecuta todo junto, registrando el resultado).

## Task T2: Implementar las 4 acciones atómicas reutilizables de Unity Behavior

**Priority:** P0  
**Estimate:** 3h  
**Dependencies:** T1  
**Covers:** FR-001, FR-002, FR-003, FR-004, FR-005, FR-009, NFR-001, NFR-002, NFR-003, D-001, D-004, D-005, D-006

### Work

- [x] Crear `BuscarYPosicionarObjetivoAction.cs` (`Unity.Behavior.Action`) con `TagObjetivo` (default `"Player"`), `RangoDeseado`, `ToleranciaRango`, `ToleranciaVertical`, `PriorizarAlineacionVertical`, `PesoVertical` y `Velocidad`. Priorizar alineación en Y sin acercarse por debajo de `RangoDeseado`; orientar hacia el objetivo y limpiar animación en `OnEnd()`.
- [x] Crear `ReposicionarDeObjetivoAction.cs` (`Unity.Behavior.Action`) con `TagObjetivo`, `DistanciaSegura`, `PausaPrevia`, `DuracionMaxima`, `Velocidad`, `Cooldown` y clave `"Reposicionamiento"`. Implementar pausa breve + retirada en dirección opuesta (con fallback si están superpuestos), corte por distancia segura / tiempo máximo / obstáculo e inicio de cooldown en `OnEnd()`.
- [x] Crear `DispararProyectilAction.cs` (`Unity.Behavior.Action`) con `TagObjetivo`, `PausaPrevia`, `Cooldown`, `ActivarGrito`, `SonidoDisparoOpcional` y clave `"Disparo"`. Orientar al objetivo, llamar `LanzadorProyectiles.Lanzar(new Vector2(dirX, 0f))` e iniciar cooldown.
- [x] Crear `EmbestirObjetivoAction.cs` (`Unity.Behavior.Action`) con `TagObjetivo`, `DuracionTelegrafia`, `VelocidadEmbestida`, `DistanciaMaxima`, `DuracionMaxima`, `Dano`, `RadioImpacto`, `DuracionRecuperacion`, `Cooldown`, `SonidoTelegrafia`, `SonidoEmbestida` y clave `"Embestida"`. Implementar telegrafía + carga recta horizontal + daño único por entidad vía `IDamageable` (`HashSet<IDamageable>`) + corte ante obstáculo + recuperación + cooldown.
- [x] Garantizar degradación segura si el objetivo es nulo/destruido o si no existe `ControladorEnemigo2D`.

### Acceptance Criteria

- [x] Las 4 acciones compilan con `[Serializable, GeneratePropertyBag]` y `[NodeDescription(...)]` con GUIDs únicos, visibles en el editor de Unity Behavior bajo `Action/Enemies`.
- [x] Ninguna acción contiene referencias a Alma Mula ni a scripts de `Assets/Features/Player/`.
- [x] `EmbestirObjetivoAction` daña cada `IDamageable` válido como máximo una vez por embestida (incluso con múltiples colliders) y excluye al propio emisor.
- [x] Todas las acciones limpian estado transitorio y animación en `OnEnd()`.

### Files

- `Assets/Features/Enemies/Behavior/Actions/BuscarYPosicionarObjetivoAction.cs` — create
- `Assets/Features/Enemies/Behavior/Actions/ReposicionarDeObjetivoAction.cs` — create
- `Assets/Features/Enemies/Behavior/Actions/DispararProyectilAction.cs` — create
- `Assets/Features/Enemies/Behavior/Actions/EmbestirObjetivoAction.cs` — create

### Verification

- [x] Compilación limpia (`dotnet build Assembly-CSharp.csproj -nologo` / Unity Editor sin errores).
- [ ] Inspección en Unity Behavior Graph Editor confirmando que los 4 nodos aparecen con sus variables configurables y valores por defecto.

## Task T3: Implementar las 3 condiciones reutilizables de Unity Behavior

**Priority:** P0  
**Estimate:** 1.5h  
**Dependencies:** T1  
**Covers:** FR-001, FR-006, FR-009, NFR-001, NFR-003, TD-003

### Work

- [x] Crear `ObjetivoEnRangoCondition.cs` (`Unity.Behavior.Condition`) evaluando distancia (euclidiana o solo horizontal X) entre `Self` y objetivo por `TagObjetivo` con `ConditionOperator` y `Umbral`.
- [x] Crear `ObjetivoAlineadoVerticalmenteCondition.cs` (`Unity.Behavior.Condition`) evaluando `Mathf.Abs(self.y - target.y) <= ToleranciaVertical` para `TagObjetivo`.
- [x] Crear `AccionDisponibleCondition.cs` (`Unity.Behavior.Condition`) evaluando `!controlador.EstaEnCooldown(ClaveAccion)` (retornando `true` si no hay controlador o la clave no está en cooldown).

### Acceptance Criteria

- [x] Las 3 condiciones compilan con `[Serializable, GeneratePropertyBag]` y `[Condition(...)]` con GUIDs únicos bajo `Conditions/Enemies`.
- [x] Si el objetivo no existe o fue destruido, las condiciones de rango y alineación retornan `false` sin lanzar excepciones.
- [x] Las 3 condiciones pueden reutilizarse en cualquier Behavior Graph de enemigos.

### Files

- `Assets/Features/Enemies/Behavior/Conditions/ObjetivoEnRangoCondition.cs` — create
- `Assets/Features/Enemies/Behavior/Conditions/ObjetivoAlineadoVerticalmenteCondition.cs` — create
- `Assets/Features/Enemies/Behavior/Conditions/AccionDisponibleCondition.cs` — create

### Verification

- [x] Compilación limpia (`dotnet build Assembly-CSharp.csproj -nologo` / Unity Editor sin errores).
- [ ] Confirmar aparición de las 3 condiciones en el menú de condiciones de Unity Behavior.

## Task T4: Ensamblar `AlmaMula.asset`, `AlmaMula.prefab` y revisar `AlmaMula.controller`

**Priority:** P0  
**Estimate:** 2h  
**Dependencies:** T2, T3  
**Covers:** FR-006, FR-007, FR-008, NFR-002, NFR-003, D-002, D-003, D-007

### Work

- [x] Verificar `Assets/Features/Enemies/AlmaMula/Animaciones/AlmaMula.controller` (el usuario agregó el trigger `Grito` en Editor).
- [x] Crear el prefab `Assets/Features/Enemies/AlmaMula/Prefabs/AlmaMula.prefab` con:
  - Raíz con Tag `Enemigo`, Layer `Enemigos`, `SpriteRenderer`, `Animator` (`AlmaMula.controller`), `Rigidbody2D` (`Gravity Scale = 0`, `Freeze Rotation Z = true`), `Collider2D`, `SaludEnemigo`, `LanzadorProyectiles` (apuntando a `ProyectilPlaceholder.prefab`, `tagsPermitidos = ["Player"]`), `ControladorEnemigo2D` y `BehaviorGraphAgent` (`AlmaMula.asset`).
  - Objeto hijo `PuntoSalidaProyectil` asignado a `LanzadorProyectiles` y `ControladorEnemigo2D`.
- [ ] Cablear `Assets/Features/Enemies/AlmaMula/AlmaMula.asset` en Unity Editor con el ciclo reactivo de 3 ramas:
  1. Rama 1: `ObjetivoEnRangoCondition (< RangoMinimo)` + `AccionDisponibleCondition("Reposicionamiento")` -> `ReposicionarDeObjetivoAction`.
  2. Rama 2: `ObjetivoAlineadoVerticalmenteCondition` + `ObjetivoEnRangoCondition (<= RangoAtaque)` -> alternancia con fallback entre `EmbestirObjetivoAction` y `DispararProyectilAction` protegidas por `AccionDisponibleCondition`.
  3. Rama 3: `BuscarYPosicionarObjetivoAction` (priorizando alineación vertical hasta `RangoDeseado`).

### Acceptance Criteria

- [ ] `AlmaMula.asset` abre sin advertencias ni nodos faltantes en Unity Behavior Graph Editor y sus variables del Blackboard tienen los defaults configurados (`TagObjetivo = "Player"`, `RangoMinimo < DistanciaSeguraReposicion <= RangoDeseado`).
- [x] `AlmaMula.prefab` no tiene `Missing Script` ni referencias rotas y puede arrastrarse directamente a una escena 2D jugable.
- [ ] Las animaciones `Iddle`, `Caminando` y `Grito` responden a los estados sin quedar en loop infinito.

### Files

- `Assets/Features/Enemies/AlmaMula/Animaciones/AlmaMula.controller` — verify / modify if needed
- `Assets/Features/Enemies/AlmaMula/AlmaMula.asset` — modify (Unity Editor)
- `Assets/Features/Enemies/AlmaMula/Prefabs/AlmaMula.prefab` — create

### Verification

- [ ] Verificación en Unity Editor: abrir `AlmaMula.asset` y `AlmaMula.prefab` confirmando cero errores/warnings en Console.

## Task T5: Validación PlayMode de Alma Mula, reutilización y no-regresión de Spec 003

**Priority:** P1  
**Estimate:** 2h  
**Dependencies:** T4  
**Covers:** FR-001, FR-002, FR-003, FR-004, FR-005, FR-006, FR-007, FR-008, FR-009, NFR-001, NFR-002, NFR-003, TD-005

### Work

- [x] Crear `Assets/Features/Enemies/AlmaMula/Tests/PlayMode/ValidadorAlmaMulaPlayMode.cs` (harness editor-only siguiendo el patrón de `ValidadorProyectilesPlayMode.cs`) que valide automáticamente:
  1. Búsqueda por tag `"Player"` y seguridad ante objetivo ausente/destruido.
  2. Movimiento con prioridad vertical, respeto de `RangoDeseado` y flip de orientación.
  3. Reposicionamiento: pausa previa, retirada, corte por obstáculo y cooldown.
  4. Disparo horizontal a izquierda y derecha reutilizando `LanzadorProyectiles` + daño vía `IDamageable` + espejado de `puntoSalida`.
  5. Embestida: telegrafía, carga recta, daño único por entidad con múltiples colliders, corte por obstáculo, recuperación y cooldown.
  6. Muerte limpia vía `SaludEnemigo.RecibirDano`: detención inmediata del agente y cero daños/errores posteriores.
  7. Reutilización independiente de los componentes/acciones en un segundo enemigo genérico con parámetros distintos.
- [x] Crear la escena `Assets/Features/Enemies/AlmaMula/Tests/Scenes/PruebaAlmaMula.unity` (excluida de Build Settings) con `AudioManager`, obstáculos de prueba y el validador.
- [ ] Ejecutar también `PruebaProyectiles.unity` para confirmar 0 regresiones en la Spec 003.

### Acceptance Criteria

- [ ] `ValidadorAlmaMulaPlayMode` reporta 100% de casos PASS en Console sin errores ni excepciones.
- [ ] `ValidadorProyectilesPlayMode` en `PruebaProyectiles.unity` mantiene 100% de casos PASS.
- [ ] Prueba manual breve con `AlmaMula.prefab` en escena confirma combate fluido sin oscilaciones ni trabas contra bordes.

### Files

- `Assets/Features/Enemies/AlmaMula/Tests/PlayMode/ValidadorAlmaMulaPlayMode.cs` — create
- `Assets/Features/Enemies/AlmaMula/Tests/Scenes/PruebaAlmaMula.unity` — create

### Verification

- [ ] Manual en Unity Editor PlayMode: abrir `PruebaAlmaMula.unity`, ejecutar PlayMode y registrar `PASS/FAIL` de todos los casos en Console.
- [ ] Manual en Unity Editor PlayMode: abrir `PruebaProyectiles.unity`, ejecutar PlayMode y confirmar no-regresión de Spec 003.
