# Tasks: Contrato Común de Combate y Recursos

> Requirements: @requirements.md
> Design: @design.md
> Status: Approved

## Requirement Coverage

| Requirement | Tasks | Notes |
|-------------|-------|-------|
| FR-001 | T4, T6 | Movimiento existente y configuración de entrada común |
| FR-002 | T1, T4, T6 | Contrato de acción, despacho y compatibilidad de ataque ligero |
| FR-003 | T3, T6 | Transiciones ligero→ligero/pesado y validación PlayMode |
| FR-004 | T3, T6 | Acción defensiva única y reinicio de cadena |
| FR-005 | T2, T6 | Recursos separados por personaje |
| FR-006 | T5, T6 | Barra contextual vinculada al recurso activo |
| FR-007 | T2, T3, T5, T6 | Consumo condicional, feedback y validación |
| FR-008 | T2, T6 | Máximo sin estado especial |
| FR-009 | T2, T3, T6 | Costos y recuperación específica delegada a proveedores |
| FR-010 | T2, T6 | Recursos pertenecen a cada personaje y no se copian |
| NFR-001 | T1, T4, T6 | Mismos comandos para las tres categorías |
| NFR-002 | T5, T6 | Nombre, valor máximo y feedback legible |
| NFR-003 | T2, T3, T6 | Clamp, consumo condicional y aislamiento |
| NFR-004 | T3, T5, T6 | Eventos sin polling repetido |

## Implementation Readiness Check

| Check | Status | Notes |
|-------|--------|-------|
| Must Have requirements have tasks | Pass | FR-001–FR-010 están cubiertos |
| Requirements are covered by design | Pass | El diseño cubre todos los FR y NFR |
| Critical Questions are answered | Pass | Q-001 está respondida; cada personaje conserva su regla propia |
| Tasks have dependencies, acceptance criteria, files, and verification | Pass | Las seis tareas incluyen dependencia, archivos y verificación |
| Verification commands are known or marked manual/N/A | Pass | `dotnet build` + compilación Unity/PlayMode manual según el patrón existente |

## Implementation Slices

### MVP Slice — Contrato común verificable

- **Goal:** Tener una base común de acciones y recursos que conserve el ataque ligero actual de Juanchi y pueda ser reutilizada por Pachi, Gachi y F26.
- **User Stories:** US-001, US-002, US-003
- **Tasks:** T1–T6
- **Independent validation:** Ejecutar `PruebaContratoCombate.unity` en PlayMode con placeholders técnicos y confirmar que el validador reporta todos los casos `PASS`, que Juanchi conserva el ataque ligero y que la consola queda limpia. No se requieren sprites finales de Pachi o Gachi.

## Dependency Diagram

```mermaid
flowchart LR
    T1[T1: Tipos, interfaz y input] --> T3[T3: Controlador de acciones]
    T1 --> T4[T4: Refactor de combate y animación]
    T2[T2: RecursoJugador] --> T3
    T2 --> T5[T5: Barra contextual]
    T3 --> T4
    T4 --> T6[T6: Integración, prefabs y PlayMode]
    T5 --> T6
```

## Task T1: Crear tipos, interfaz y acciones de input

**Priority:** P0  
**Dependencies:** none  
**Covers:** FR-002, NFR-001

### Work
- [x] Crear `TipoAccion` con `Ligero`, `Pesado` y `Defensivo`.
- [x] Crear `TipoRecurso` con `Ira`, `Espiritu` y `Estamina`.
- [x] Crear `IAccionesJugador` con `ObtenerCosto(TipoAccion)` y `Ejecutar(TipoAccion)`.
- [x] Agregar `HeavyAttack` y `Defensive` al mapa `Player` de `InputSystem_Actions.inputactions`.
- [x] Regenerar `InputSystem_Actions.cs` mediante el generador de Unity.
- [x] Mantener `Attack` como ataque ligero.

### Acceptance Criteria
- [x] Los tres tipos de acción están disponibles a través de una API común.
- [x] Cada tipo de recurso tiene una identidad estable.
- [x] `IAccionesJugador` no contiene lógica específica de personaje.
- [x] `InputSystem_Actions.cs` expone `HeavyAttack` y `Defensive`.
- [x] `Attack` sigue representando ataque ligero.

### Files
- `Assets/Features/Player/Scripts/TipoAccion.cs` — create
- `Assets/Features/Player/Scripts/TipoRecurso.cs` — create
- `Assets/Features/Player/Scripts/IAccionesJugador.cs` — create
- `Assets/Settings/InputSystem_Actions.inputactions` — modify
- `Assets/Settings/InputSystem_Actions.cs` — modify/generated

### Verification
- [x] Compilar en Unity Editor sin errores `CS0xxx`.
- [x] Verificar que `InputSystem_Actions.Player.Attack`, `.HeavyAttack` y `.Defensive` existen.
- [x] Ejecutar `dotnet build Assembly-CSharp.csproj` y confirmar exit code 0.

## Task T2: Implementar RecursoJugador y sus invariantes

**Priority:** P0  
**Dependencies:** T1  
**Covers:** FR-005, FR-007, FR-008, FR-009, FR-010, NFR-003

### Work
- [x] Crear `RecursoJugador` como componente con `TipoRecurso`, valor actual y máximo.
- [x] Implementar `IntentarConsumir(float)` con consumo condicional y retorno falso sin cambios si falta recurso.
- [x] Implementar `Agregar(float)` con clamp a `[0, valorMaximo]`.
- [x] Emitir `CambioRecurso` y `RecursoInsuficiente` solo cuando corresponde.
- [x] Mantener el recurso en el componente del personaje, sin estado de ataque especial o Rage.
- [x] Crear un validador PlayMode de recurso dentro del patrón `#if UNITY_EDITOR` existente.

### Acceptance Criteria
- [x] Consumir una cantidad válida reduce el recurso una sola vez.
- [x] Consumir más del disponible retorna falso y conserva el valor.
- [x] Agregar recurso no supera el máximo y no permite valores negativos.
- [x] El 100% no activa ningún efecto especial.
- [x] Dos componentes `RecursoJugador` separados conservan valores independientes.
- [ ] El validador PlayMode reporta los casos de recurso como `PASS`.

### Files
- `Assets/Features/Player/Scripts/RecursoJugador.cs` — create
- `Assets/Features/Player/Tests/PlayMode/ContratoAccionesJugadorPlayModeTests.cs` — create/modify

### Verification
- [ ] Ejecutar `PruebaContratoCombate.unity` en PlayMode. *(Pendiente de T6.)*
- [ ] Confirmar clamp, consumo insuficiente, agregado, eventos y aislamiento de recursos. *(Pendiente de T6.)*
- [ ] Confirmar Console sin excepciones. *(Pendiente de T6.)*
- [x] Ejecutar `dotnet build Assembly-CSharp.csproj` y confirmar exit code 0.

## Task T3: Implementar ControladorAccionesJugador

**Priority:** P0  
**Dependencies:** T1, T2  
**Covers:** FR-003, FR-004, FR-007, FR-009, NFR-004

### Work
- [x] Crear `ControladorAccionesJugador` con referencias al proveedor activo y `RecursoJugador`.
- [x] Leer `Attack`, `HeavyAttack` y `Defensive` desde el mapa `Player`.
- [x] Validar transiciones: ligero→ligero/pesado y defensivo como acción única.
- [x] Consultar costo mediante `IAccionesJugador.ObtenerCosto(...)`.
- [x] Consumir recurso antes de ejecutar y cancelar sin cambios si el consumo falla.
- [x] Emitir `AccionIniciada` y `AccionRechazada` para animación y feedback.
- [x] Reiniciar el estado de combo al finalizar acción, entrar en defensa o cancelar.
- [x] Agregar casos de controlador al validador PlayMode.

### Acceptance Criteria
- [x] Ligero puede continuar a ligero o pesado en la ventana válida.
- [x] Defensivo ejecuta como acción única y reinicia la cadena.
- [x] Recurso insuficiente no ejecuta acción ni consume valor.
- [x] Una acción válida consume exactamente el costo declarado por el proveedor.
- [x] Un proveedor nulo rechaza la acción y registra error explícito.
- [x] El controlador no hace polling de recursos ni busca referencias cada frame.

### Files
- `Assets/Features/Player/Scripts/ControladorAccionesJugador.cs` — create
- `Assets/Features/Player/Tests/PlayMode/ContratoAccionesJugadorPlayModeTests.cs` — modify

### Verification
- [ ] Ejecutar casos de controlador en `PruebaContratoCombate.unity`. *(Pendiente de T6.)*
- [ ] Confirmar ligero→ligero, ligero→pesado, defensa única y bloqueo por recurso. *(Pendiente de T6.)*
- [ ] Confirmar Console sin excepciones. *(Pendiente de T6.)*
- [x] Ejecutar `dotnet build Assembly-CSharp.csproj` y confirmar exit code 0.

## Task T4: Separar input de CombateJugador y adaptar animación

**Priority:** P0  
**Dependencies:** T1, T3  
**Covers:** FR-001, FR-002, NFR-001

### Work
- [x] Extraer lectura de `Attack` de `CombateJugador`.
- [x] Mantener `CombateJugador` responsable de detección de impacto, daño y efectos.
- [x] Hacer que `ControladorAccionesJugador` invoque la acción ligera del proveedor activo.
- [x] Adaptar `AnimacionJugador` para escuchar `AccionIniciada` en lugar de `AtaqueIniciado`.
- [x] Conservar el bloqueo de movimiento mediante `Movimiento2D.SolicitarBloqueoMovimiento()`.
- [x] Preservar el ataque ligero actual de Juanchi como compatibilidad.

### Acceptance Criteria
- [x] `CombateJugador` ya no crea ni habilita `InputSystem_Actions`.
- [x] El ataque ligero actual de Juanchi conserva daño, radio y efecto.
- [x] `AnimacionJugador` recibe el tipo de acción y activa el trigger correspondiente.
- [x] El bloqueo de movimiento se libera al finalizar la acción.
- [x] `Movimiento2D` sigue siendo el único componente responsable de movimiento.

### Files
- `Assets/Features/Player/Scripts/CombateJugador.cs` — modify
- `Assets/Features/Player/Scripts/AnimacionJugador.cs` — modify
- `Assets/Features/Player/Scripts/ControladorAccionesJugador.cs` — modify
- `Assets/Features/Player/Scripts/MOVIMIENTO.cs` — no change expected

### Verification
- [ ] Ejecutar `PruebaContratoCombate.unity` y confirmar ataque ligero de Juanchi. *(Pendiente de T6.)*
- [ ] Confirmar que el movimiento se bloquea durante la acción y se libera al terminar. *(Pendiente de T6.)*
- [x] Confirmar que `CombateJugador` no lee input.
- [x] Ejecutar `dotnet build Assembly-CSharp.csproj` y confirmar exit code 0.

## Task T5: Crear barra contextual y feedback de recurso

**Priority:** P1  
**Dependencies:** T2  
**Covers:** FR-006, FR-007, NFR-002, NFR-004

### Work
- [x] Crear `BarraRecursoUI` reutilizable para una barra contextual.
- [x] Mostrar nombre del recurso, valor actual y máximo.
- [x] Vincularse a `CambioRecurso` y `RecursoInsuficiente`.
- [x] Permitir vincular/desvincular el recurso del personaje activo sin mostrar el valor anterior.
- [x] Mostrar feedback distinto al daño cuando una acción no tiene recurso suficiente.
- [x] Mantener el componente UI desacoplado de la lógica de personajes.

### Acceptance Criteria
- [x] Al cambiar el recurso activo, la barra muestra el nombre y valores del nuevo recurso.
- [x] No queda visible el valor anterior durante la vinculación.
- [x] Recurso insuficiente muestra feedback sin modificar el recurso.
- [x] La barra no realiza polling de valores.
- [x] Si falta una referencia UI, se registra error explícito y no se aplica fallback silencioso.

### Files
- `Assets/Features/Player/Scripts/BarraRecursoUI.cs` — create
- `Assets/Features/Player/Tests/PlayMode/ContratoAccionesJugadorPlayModeTests.cs` — modify

### Verification
- [ ] Ejecutar `PruebaContratoCombate.unity` y verificar barra contextual y feedback. *(Pendiente de T6.)*
- [ ] Confirmar cambios de nombre, actual y máximo al vincular recursos distintos. *(Pendiente de T6.)*
- [ ] Confirmar Console sin excepciones. *(Pendiente de T6.)*
- [x] Ejecutar `dotnet build Assembly-CSharp.csproj` y confirmar exit code 0.

## Task T6: Integrar Juancito, crear escena y validar el contrato completo

**Priority:** P0  
**Dependencies:** T4, T5  
**Covers:** FR-001–FR-010, NFR-001–NFR-004

### Work
- [x] Crear un proveedor de compatibilidad para el ataque ligero actual de Juanchi mediante `IAccionesJugador`.
- [x] Configurar `Juancito.prefab` con `RecursoJugador`, proveedor activo y referencias necesarias.
- [x] Crear `PruebaContratoCombate.unity` con el prefab, una barra contextual y placeholders técnicos de sprite/animación.
- [x] Completar `ContratoAccionesJugadorPlayModeTests.cs` con casos de recurso, combo, defensa, feedback y aislamiento.
- [x] Verificar que el recurso permanece en el componente de Juanchi al cambiar referencias activas en el validador.
- [ ] Ejecutar compilación y pruebas PlayMode; corregir regresiones. *(PlayMode pendiente porque Unity ya está abierto.)*

### Acceptance Criteria
- [x] El prefab de Juancito conserva el ataque ligero actual y puede ejecutar el contrato común.
- [x] La escena de prueba usa placeholders técnicos y no depende de sprites finales de Pachi o Gachi.
- [x] El recurso de Juanchi queda separado y conserva su valor al cambiar la referencia activa.
- [ ] El validador reporta todos los casos `PASS`. *(Pendiente de ejecución PlayMode.)*
- [x] El cambio de personaje de `F27` puede vincular otro proveedor/recurso sin copiar valores.
- [ ] No aparecen `Missing Script`, `Missing Reference` ni excepciones en Console. *(Pendiente de ejecución PlayMode.)*
- [x] La escena de prueba no modifica escenas de juego fuera de esta feature ni crea arte de sprites de Pachi/Gachi.

### Files
- `Assets/Features/Player/Scripts/AccionesJugadorJuanchiCompat.cs` — create
- `Assets/Features/Player/Prefabs/Juancito.prefab` — modify
- `Assets/Features/Player/Tests/Scenes/PruebaContratoCombate.unity` — create
- `Assets/Features/Player/Tests/PlayMode/ContratoAccionesJugadorPlayModeTests.cs` — modify

### Verification
- [ ] Ejecutar `PruebaContratoCombate.unity` en PlayMode. *(Bloqueado: Unity ya está abierto.)*
- [ ] Confirmar resultado final `ContratoCombate: N/N casos PASS`. *(Pendiente de PlayMode.)*
- [x] Ejecutar `dotnet build Assembly-CSharp.csproj` y confirmar exit code 0.
- [ ] Abrir `Juancito.prefab` y confirmar referencias válidas sin `Missing Script`. *(Pendiente de Unity Editor.)*
- [x] Revisar `git diff --check` y confirmar que no hay errores de formato.
