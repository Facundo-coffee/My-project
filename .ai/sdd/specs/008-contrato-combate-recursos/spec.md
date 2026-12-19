# Feature: Contrato Común de Combate y Recursos

> Plan: @../../PLAN.md
> Status: Approved
> Migrated: 2026-12-18 (requirements.md + design.md)

## Player Experience (WHAT)

### Overview

El MVP debe permitir que Juanchi, Pachi y Gachi compartan una base consistente de movimiento y combate, pero manteniendo recursos y acciones propias. Esta feature define el contrato común de acciones y recursos que deben cumplir los tres personajes, sin decidir la implementación técnica.

### Business Context

El elenco jugable debe sentirse distinto sin romper controles, lectura de acciones ni expectativas de respuesta. El contrato común reduce la curva de aprendizaje: cada personaje conserva movimiento, ataque ligero, ataque pesado y acción defensiva, mientras sus recursos y efectos específicos mantienen identidad propia.

### User Stories

#### US-001: Combatir con un contrato común

**As a** jugador del MVP  
**I want to** usar movimiento, ataque ligero, ataque pesado y acción defensiva con cualquier personaje  
**So that** pueda cambiar de personaje sin tener que aprender un sistema de controles distinto

**Acceptance Criteria:**
- [ ] Los tres personajes pueden moverse en el plano de juego con la misma entrada de movimiento.
- [ ] Cada personaje puede ejecutar ataque ligero, ataque pesado y acción defensiva.
- [ ] El ataque ligero puede encadenarse consigo mismo y con el ataque pesado.
- [ ] La acción defensiva es única y no se encadena con otras acciones.

#### US-002: Entender y administrar el recurso del personaje activo

**As a** jugador del MVP  
**I want to** ver el recurso correspondiente al personaje activo y recibir feedback cuando no tengo suficiente  
**So that** pueda decidir cuándo atacar, defenderme o recuperar recurso

**Acceptance Criteria:**
- [ ] La barra muestra solo el recurso del personaje activo: Ira para Juanchi, Espíritu para Gachi o Estamina para Pachi.
- [ ] El recurso de cada personaje se mantiene separado del recurso de los otros personajes.
- [ ] Al intentar una acción sin recurso suficiente, la acción no se ejecuta, el recurso no se consume y el jugador recibe feedback claro.
- [ ] Llegar al 100% no activa un ataque especial ni cambia el comportamiento de combate.

#### US-003: Diferenciar los recursos por personaje

**As a** jugador del MVP  
**I want to** que cada personaje tenga una regla de recurso coherente con su rol  
**So that** las decisiones de combate reflejen las diferencias entre Juanchi, Pachi y Gachi

**Acceptance Criteria:**
- [ ] Juanchi obtiene Ira al defender y consume Ira al usar sus habilidades pesadas.
- [ ] Gachi consume Espíritu con ataque ligero, ataque pesado y acción defensiva; puede regenerarlo pasivamente o tomando refrescos.
- [ ] Pachi consume Estamina con ataque pesado y acción defensiva; puede recuperarla lentamente o consumiendo comidas.
- [ ] La recuperación de cada personaje sigue su regla propia y no modifica el recurso de otro personaje.

### Functional Requirements

#### FR-001: Movimiento común — Must Have

WHEN el jugador controla a Juanchi, Pachi o Gachi  
IF el personaje está disponible para actuar  
THE SYSTEM SHALL permitir movimiento en el plano de juego usando el mismo contrato de entrada  
SO THAT el cambio de personaje no requiera aprender otro esquema de movimiento.

#### FR-002: Ataque ligero común — Must Have

WHEN el jugador solicita ataque ligero  
IF el personaje puede actuar  
THE SYSTEM SHALL ejecutar la acción ligera propia del personaje  
SO THAT el ataque ligero tenga una respuesta inmediata y consistente.

#### FR-003: Encadenamiento de ataques — Must Have

WHEN el jugador completa un ataque ligero  
IF el personaje puede continuar la cadena  
THE SYSTEM SHALL permitir encadenar otro ataque ligero o pasar a ataque pesado  
SO THAT el jugador pueda construir combos sin cambiar el contrato común.

#### FR-004: Acción defensiva única — Must Have

WHEN el jugador solicita la acción defensiva  
IF el personaje puede actuar  
THE SYSTEM SHALL ejecutar la acción defensiva propia del personaje como una acción única  
SO THAT la defensa no se encadene con ataques ligeros o pesados.

#### FR-005: Recursos independientes — Must Have

WHEN el jugador controla a un personaje  
THE SYSTEM SHALL mantener un recurso propio y separado para ese personaje: Ira para Juanchi, Espíritu para Gachi y Estamina para Pachi  
SO THAT el gasto o la recuperación de un personaje no altere a los demás.

#### FR-006: Barra contextual — Must Have

WHEN cambia el personaje activo  
THE SYSTEM SHALL mostrar la barra del recurso correspondiente al personaje activo  
SO THAT el jugador pueda leer de inmediato qué recurso está administrando.

#### FR-007: Recurso insuficiente — Must Have

WHEN el jugador solicita una acción que consume recurso  
IF el recurso disponible es insuficiente  
THE SYSTEM SHALL impedir la acción, conservar el recurso sin consumirlo y mostrar feedback claro  
SO THAT el jugador pueda reconocer el bloqueo sin perder recursos.

#### FR-008: Recurso al máximo — Must Have

WHEN un recurso alcanza el 100%  
THE SYSTEM SHALL mantenerlo en el máximo sin activar ataque especial ni modificar el comportamiento de combate  
SO THAT la barra funcione como recurso disponible para acciones y no como disparador de poder especial.

#### FR-009: Reglas de recurso por personaje — Must Have

WHEN el jugador usa las acciones de un personaje  
THE SYSTEM SHALL aplicar la regla de recurso aprobada para ese personaje:
- Juanchi obtiene Ira al defender y consume Ira al usar habilidades pesadas.
- Gachi consume Espíritu con ataque ligero, ataque pesado y acción defensiva; puede regenerarlo pasivamente o con refrescos.
- Pachi consume Estamina con ataque pesado y acción defensiva; puede recuperarla lentamente o con comidas.
SO THAT cada personaje conserve su identidad de recursos dentro del contrato común.

#### FR-010: Estado mínimo por personaje — Must Have

WHEN el jugador cambia de personaje durante la partida  
THE SYSTEM SHALL conservar el recurso del personaje que deja de estar activo  
SO THAT el cambio no reinicie ni transfiera recursos entre personajes.

### Non-Functional Requirements

#### NFR-001: Consistencia de controles

- El mismo comando debe representar la misma categoría de acción en Juanchi, Pachi y Gachi.
- Las diferencias deben aparecer en el efecto propio de cada personaje, no en la ubicación de los controles.

#### NFR-002: Legibilidad

- El recurso contextual debe distinguir claramente nombre, valor actual y máximo.
- El feedback de recurso insuficiente debe ser perceptible sin ocultar el combate.

#### NFR-003: Confiabilidad de estado

- El recurso no debe volverse negativo ni superar el máximo.
- Una acción bloqueada por recurso insuficiente no debe consumir parte del recurso.
- El cambio de personaje no debe mezclar recursos entre personajes.

#### NFR-004: Responsividad

- Las solicitudes de movimiento y acciones deben responder sin una demora perceptible en el flujo normal de combate.
- La UI contextual debe actualizarse al cambiar de personaje sin mostrar el recurso anterior.

### Out of Scope

- Ataque especial activable al llenar una barra.
- Estado de Rage automático al llegar al 100%.
- Efectos visuales finales de cartas, gato espectral, saumerios, deslizamiento y dash.
- Implementación técnica de componentes, estados, eventos o arquitectura.
- UX concreta de selección/cambio de personaje; se define en `F27`.
- Animaciones y sprites específicos; se definen en `F22`.
- Detalles de daño, alcance, duración y cooldown de acciones específicas; se definen en `F24`, `F25` y `F26`.

### Decisions

#### D-001: Barra contextual por personaje

**Decision:** La UI mostrará una barra contextual que cambia al personaje activo.  
**Reason:** Reduce ruido visual y hace explícito qué recurso está administrando el jugador.  
**Source:** Respuesta del usuario a la decisión de presentación de recursos.  
**Impacts:** US-002, FR-006, NFR-002.

#### D-002: El máximo no activa poder especial

**Decision:** Llegar al 100% conserva el recurso en el máximo sin activar ataque especial ni efecto de combate adicional.  
**Reason:** El MVP incluye el recurso, pero el ataque especial queda fuera de alcance.  
**Source:** Respuesta del usuario a la conducta al llegar al 100%.  
**Impacts:** US-002, FR-008, Out of Scope.

#### D-003: Feedback por recurso insuficiente

**Decision:** Una acción bloqueada por recurso insuficiente mostrará feedback, no consumirá recurso y conservará el valor actual.  
**Reason:** Evita penalización invisible y permite al jugador entender por qué no se ejecutó la acción.  
**Source:** Respuesta del usuario a la conducta con recurso insuficiente.  
**Impacts:** US-002, FR-007, NFR-003.

#### D-004: Recuperación propia por personaje

**Decision:** Cada personaje mantiene su regla de recuperación: Juanchi obtiene Ira defendiendo, Gachi regenera Espíritu pasivamente o con refrescos y Pachi recupera Estamina lentamente o con comidas.  
**Reason:** Las reglas de recurso forman parte de la identidad de cada personaje y no deben convertirse en una única mecánica genérica.  
**Source:** Respuesta del usuario sobre regeneración inactiva y decisiones del PLAN.  
**Impacts:** US-003, FR-009.

#### D-005: Mapeo aprobado de personajes

**Decision:** Pachi usa combo de patadas/capoeira y Gachi usa tarot/cartas.  
**Reason:** Respeta el mapeo aprobado por el usuario después de resolver la contradicción entre la descripción inicial y la lista de acciones.  
**Source:** Respuesta explícita del usuario al mapeo de acciones.  
**Impacts:** US-003, FR-009, Out of Scope.

### Questions

#### Q-001: Alcance de la recuperación inactiva

**Status:** answered  
**Why it matters:** Define cuándo se recupera el recurso sin cambiar el personaje activo.  
**Recommended:** Cada personaje sigue su regla propia.  
**Answer:** Cada personaje sigue una regla propia; las reglas específicas quedan en FR-009 y en las requirements de `F24`, `F25` y `F26`.

### Glossary

- **Ira:** Recurso de Juanchi; se obtiene defendiendo y se consume en habilidades pesadas.
- **Espíritu:** Recurso de Gachi; se consume con ataque ligero, ataque pesado y acción defensiva.
- **Estamina:** Recurso de Pachi; se consume con ataque pesado y acción defensiva.
- **Ataque ligero:** Acción rápida y combinable.
- **Ataque pesado:** Acción más lenta y de mayor impacto según la acción específica del personaje.
- **Acción defensiva:** Acción única que no se encadena con ataques.


## Technical Design (HOW)

### 1. Summary

Esta feature establece una base técnica común para movimiento, acciones y recursos de Juanchi, Pachi y Gachi. La solución reutiliza `Movimiento2D`, mantiene `CombateJugador` como responsable de impacto y daño, agrega un controlador de acciones para entrada y encadenamiento, y agrega un componente de recurso independiente por personaje. Las acciones específicas quedan desacopladas mediante una interfaz para que `F24`, `F25` y `F26` puedan implementar sus comportamientos sin duplicar el contrato común.

### 2. Requirements Mapping

| Requirement | Design Coverage |
|-------------|-----------------|
| FR-001 | `Movimiento2D` sigue siendo el único responsable de movimiento; `ControladorAccionesJugador` no modifica movimiento directamente. |
| FR-002 | `ControladorAccionesJugador` solicita la acción ligera al proveedor activo; `CombateJugador` conserva el impacto y daño. |
| FR-003 | `ControladorAccionesJugador` mantiene el estado mínimo de combo: ligero puede continuar a ligero o pesado. |
| FR-004 | La acción defensiva se procesa como estado único y reinicia la cadena. |
| FR-005 | `RecursoJugador` mantiene `TipoRecurso`, valor actual y máximo por personaje. |
| FR-006 | `BarraRecursoUI` se vincula al recurso del personaje activo y recibe eventos de cambio. |
| FR-007 | `RecursoJugador.IntentarConsumir(...)` retorna falso sin modificar el valor; el controlador emite feedback. |
| FR-008 | `RecursoJugador` solo almacena valor máximo y no contiene estado de ataque especial. |
| FR-009 | `IAccionesJugador.ObtenerCosto(...)` permite que cada personaje declare costos propios; los proveedores específicos aplican recuperación. |
| FR-010 | El recurso se almacena en el componente del personaje, no en el controlador activo; `F27` conserva el componente al cambiar. |
| NFR-001 | Los tres personajes usan `TipoAccion.Ligero`, `TipoAccion.Pesado` y `TipoAccion.Defensivo`. |
| NFR-002 | `CambioRecurso` y `RecursoInsuficiente` alimentan una única barra contextual y feedback de UI. |
| NFR-003 | `RecursoJugador` aplica clamp y consumo condicional; el controlador no ejecuta la acción si falla el consumo. |
| NFR-004 | Entrada y UI se procesan por eventos, sin búsquedas repetidas ni polling de recursos. |

### 3. Technical Approach

Se separa el contrato común de las acciones específicas:

1. `ControladorAccionesJugador` lee las acciones de Input System y traduce cada solicitud a `TipoAccion`.
2. Valida si la solicitud puede continuar el estado de combo actual.
3. Consulta el costo al proveedor activo (`IAccionesJugador`) y solicita el consumo a `RecursoJugador`.
4. Si el recurso alcanza el costo, ejecuta la acción específica del personaje.
5. Emite eventos para animación, bloqueo de movimiento y feedback.

`CombateJugador` deja de leer Input System. Conserva el cálculo de impacto, detección de enemigos y aplicación de daño, pero se invoca desde la acción específica de cada personaje. `Movimiento2D` conserva su responsabilidad actual y se bloquea mediante el mecanismo existente `SolicitarBloqueoMovimiento()`.

El recurso se guarda en `RecursoJugador`, un componente genérico configurado por personaje. Cada proveedor específico decide cuándo agregar o consumir recurso. El componente no conoce ataques especiales ni estados de Rage.

### 4. Component / Module Structure

```text
Assets/Features/Player/
  Scripts/
    ControladorAccionesJugador.cs       # input, estado de combo y despacho
    CombateJugador.cs                   # impacto, daño y efectos comunes
    RecursoJugador.cs                   # estado de Ira/Espíritu/Estamina
    BarraRecursoUI.cs                   # vinculación y actualización de una barra contextual
    IAccionesJugador.cs                 # contrato de acciones específicas por personaje
    TipoAccion.cs                       # Ligero, Pesado, Defensivo
    MOVIMIENTO.cs                       # existente; clase Movimiento2D
    AnimacionJugador.cs                 # existente; eventos a Animator
    SaludJugador.cs                     # existente; salud y daño recibido
  Prefabs/
    Juancito.prefab                     # se configura con proveedor Juanchi
  Tests/
    EditMode/
      RecursoJugadorTests.cs
      ControladorAccionesJugadorTests.cs
    PlayMode/
      ContratoAccionesJugadorPlayModeTests.cs
```

#### Responsibilities

- **`ControladorAccionesJugador`:** input, estado de combo, costo, consumo y despacho.
- **`IAccionesJugador`:** contrato que implementan los componentes específicos de Juanchi, Pachi y Gachi.
- **`RecursoJugador`:** estado, clamp, consumo, agregado y eventos.
- **`CombateJugador`:** detección de impacto y daño; no lee input.
- **`Movimiento2D`:** movimiento, orientación y bloqueos existentes.
- **`AnimacionJugador`:** escucha eventos de acción y activa triggers/animación.
- **`BarraRecursoUI`:** muestra el recurso del personaje activo.

### 5. Data Model / State

#### `TipoAccion`

```text
Ligero
Pesado
Defensivo
```

#### `TipoRecurso`

```text
Ira
Espiritu
Estamina
```

#### `RecursoJugador`

- `tipoRecurso`
- `valorActual`
- `valorMaximo`
- `ValorActual`, `ValorMaximo`, `EstaCompleto`
- `IntentarConsumir(float cantidad)`
- `Agregar(float cantidad)`
- `CambioRecurso`
- `RecursoInsuficiente`

La recuperación no se ejecuta automáticamente dentro de `RecursoJugador`. Los proveedores específicos llaman `Agregar(...)` según su regla propia.

#### `EstadoCombo`

El controlador conserva solo la transición mínima:

```text
SinAccion -> Ligero -> Ligero | Pesado
Ligero -> Pesado -> SinAccion
Defensivo -> SinAccion
```

El proveedor específico decide la cantidad de golpes ligeros y la duración de la ventana. El contrato común solo garantiza que ligero puede continuar a ligero o pesado y que defensivo es único.

### 6. API / Integration Contract

#### `IAccionesJugador`

```text
float ObtenerCosto(TipoAccion accion)
void Ejecutar(TipoAccion accion)
```

El costo se consulta antes de ejecutar. `F24`, `F25` y `F26` implementan el proveedor de su personaje.

#### `RecursoJugador`

```text
bool IntentarConsumir(float cantidad)
void Agregar(float cantidad)
event CambioRecurso(tipo, actual, maximo)
event RecursoInsuficiente(tipo, requerido, actual)
```

`IntentarConsumir` debe retornar `false` sin cambiar `valorActual` si el valor es insuficiente.

#### `ControladorAccionesJugador`

```text
event AccionIniciada(tipo)
event AccionRechazada(tipo, motivo)
```

El evento `AccionIniciada` alimenta `AnimacionJugador`. `AccionRechazada` alimenta feedback de UI.

#### Input System

Se agrega al mapa `Player`:

- `Attack` — ataque ligero.
- `HeavyAttack` — ataque pesado.
- `Defensive` — acción defensiva.

La clase generada `InputSystem_Actions.cs` debe actualizarse mediante el generador de Unity.

### 7. Security / Permissions / Privacy

No aplica. No hay datos externos, persistencia de usuario ni permisos.

### 8. User Flows

#### Flujo de acción válida

```mermaid
flowchart TD
    A[Jugador pulsa acción] --> B[ControladorAccionesJugador recibe input]
    B --> C{¿La transición es válida?}
    C -->|No| D[Rechazar sin consumir]
    C -->|Sí| E[Consultar costo al proveedor]
    E --> F{¿Recurso suficiente?}
    F -->|No| G[Emitir RecursoInsuficiente]
    F -->|Sí| H[Consumir recurso]
    H --> I[Ejecutar acción específica]
    I --> J[Emitir evento de animación]
    J --> K[Actualizar combo y bloqueo de movimiento]
```

#### Flujo de recurso insuficiente

```mermaid
flowchart TD
    A[Solicitud de acción con costo] --> B[IntentarConsumir]
    B --> C{¿Suficiente?}
    C -->|Sí| D[Consumir y ejecutar]
    C -->|No| E[Conservar valor]
    E --> F[Emitir feedback]
    F --> G[No ejecutar acción]
```

#### Cambio de personaje

`F27` debe indicar al `ControladorAccionesJugador` qué proveedor y recurso están activos. El componente `RecursoJugador` permanece en el personaje que deja de estar activo. El controlador no debe mover ni copiar valores.

### 9. Edge Cases

| Case | Expected Behavior |
|------|-------------------|
| Recurso insuficiente | Bloquear acción, conservar valor y emitir feedback. |
| Recurso en 0 | Permitir acciones sin costo; bloquear acciones con costo. |
| Recurso en 100% | Mantener máximo sin activar poder especial. |
| Input repetido | Ignorar mientras la acción está bloqueada o fuera de la ventana válida. |
| Ligero después de ligero | Permitir si el proveedor indica que la cadena sigue disponible. |
| Pesado después de ligero | Permitir en la ventana de combo. |
| Defensivo durante cadena | Ejecutar como acción única y reiniciar cadena. |
| Cambio de personaje durante acción | `F27` debe esperar a que la acción termine o cancelar de forma explícita; no mezclar recursos. |
| Referencia de proveedor nula | Rechazar acción y registrar error explícito; no ejecutar fallback silencioso. |
| UI sin recurso vinculado | Mostrar estado vacío/disabled y registrar error de configuración. |

### 10. Accessibility / UX Notes

- La barra contextual debe mostrar nombre del recurso, valor actual y máximo.
- El feedback de recurso insuficiente debe ser visible y distinto del daño recibido.
- Los controles de ligero, pesado y defensivo deben conservar la misma posición lógica en todos los personajes.
- La acción defensiva no debe compartir el mismo feedback que una acción de ataque.

### 11. Observability / Operations

- `RecursoJugador` registra errores de configuración solo cuando falta `tipoRecurso`, valor máximo inválido o referencia de UI nula.
- `ControladorAccionesJugador` no debe registrar cada input; solo errores de proveedor nulo o acción inválida.
- Las pruebas EditMode deben cubrir clamp, consumo condicional y eventos.

### 12. Migration / Rollout

La migración se realiza dentro de `Assets/Features/Player/`:

1. Extender `InputSystem_Actions.inputactions` con `HeavyAttack` y `Defensive`.
2. Extraer input de `CombateJugador` hacia `ControladorAccionesJugador`.
3. Agregar `RecursoJugador` y `IAccionesJugador` al prefab de Juancito.
4. Mantener `Movimiento2D`, `SaludJugador` y el daño existente.
5. Validar que el ataque ligero actual siga funcionando antes de integrar Pachi y Gachi.

No se deben modificar prefabs de escenas fuera de `F23` salvo la configuración necesaria del prefab de Juancito.

### 13. Technical Decisions

#### TD-001: Controlador de acciones separado de daño

- **Decision:** Crear `ControladorAccionesJugador` para input y combo; dejar `CombateJugador` para impacto y daño.
- **Why:** Evita que `CombateJugador` controle input, combo, recursos y daño al mismo tiempo.
- **Trade-off:** Introduce un componente nuevo y requiere actualizar suscripciones de animación.
- **Alternatives considered:** Mantener todo en `CombateJugador` (más corto, pero monolítico) o crear una máquina de estados completa (más compleja que el MVP).

#### TD-002: Recurso genérico por personaje

- **Decision:** Usar `RecursoJugador` con `TipoRecurso` y valores configurables.
- **Why:** Ira, Espíritu y Estamina comparten estado y reglas de clamp/consumo; solo cambia la regla de recuperación.
- **Trade-off:** Cada proveedor debe llamar `Agregar(...)` correctamente.
- **Alternatives considered:** Tres componentes separados (más duplicación) o un único recurso global (violaría recursos independientes).

#### TD-003: Interfaz de acciones específicas

- **Decision:** Usar `IAccionesJugador` para que Juanchi, Pachi y Gachi implementen acciones propias.
- **Why:** Mantiene el contrato común y evita ramas por nombre de personaje.
- **Trade-off:** La interfaz debe ser estable para `F24`, `F25` y `F26`.
- **Alternatives considered:** `switch` por personaje (acoplamiento) o herencia de `JugadorBase` (más rígida).

#### TD-004: Barra contextual única

- **Decision:** Usar una barra UI reutilizable y vincularla al recurso del personaje activo.
- **Why:** Cumple la decisión aprobada y evita tres barras permanentes.
- **Trade-off:** `F27` debe informar la vinculación al cambiar personaje.
- **Alternatives considered:** Tres barras persistentes (más carga visual) o una barra sin nombre de recurso (menor legibilidad).

#### TD-005: Sin estado especial al 100%

- **Decision:** `RecursoJugador` no contiene estado de ataque especial, Rage ni activación automática.
- **Why:** El MVP solo requiere barra/estado de recurso; el ataque especial queda fuera de alcance.
- **Trade-off:** El 100% solo representa máximo disponible y no produce feedback especial.
- **Alternatives considered:** Activar Rage al 100% (contradice el alcance aprobado).

### 14. Risks

| Risk | Impact | Mitigation |
|------|--------|------------|
| Input duplicado entre `CombateJugador` y el nuevo controlador | Alto | Extraer input de `CombateJugador` y verificar que solo `ControladorAccionesJugador` lea acciones de Player. |
| Costos divergentes entre requisitos y proveedores | Alto | `IAccionesJugador.ObtenerCosto(...)` es la fuente única y se valida con tests. |
| UI muestra recurso anterior al cambiar personaje | Medio | `F27` debe desvincular y vincular el recurso antes de habilitar el nuevo personaje. |
| Estado de combo no se reinicia | Medio | Reiniciar al finalizar acción, al entrar en defensa y al cancelar por recurso. |
| Recursos se mezclan al cambiar personaje | Alto | El recurso pertenece al componente de cada personaje y el controlador solo referencia el activo. |

### 15. Verification Strategy

- **EditMode:** Tests de `RecursoJugador` para clamp, consumo, insuficiencia, agregado y eventos.
- **EditMode:** Tests del controlador con proveedor falso para validar ligero→ligero, ligero→pesado, defensa única y bloqueo por recurso.
- **PlayMode:** Verificar que el input actual de ataque ligero conserva el comportamiento de Juancito.
- **PlayMode:** Verificar barra contextual y feedback de recurso insuficiente.
- **Manual:** Cambiar entre personajes en `F27` y confirmar que cada recurso conserva su valor.
- **Build/lint:** Compilar en Unity Editor sin errores `CS0xxx`; ejecutar PlayMode en una escena de prueba del jugador.

### 16. Implementation FAQ

**Q:** ¿Por qué `RecursoJugador` no recupera automáticamente?  
**A:** Porque cada personaje tiene una regla distinta; el proveedor específico decide cuándo llamar `Agregar(...)`.

**Q:** ¿Cómo se agregan Pachi y Gachi?  
**A:** Cada uno implementa `IAccionesJugador`, configura su `RecursoJugador` y se integra al controlador activo.

**Q:** ¿Qué ocurre al llegar al 100%?  
**A:** El recurso permanece en máximo. No se activa ataque especial, Rage ni cambio de combate.

**Q:** ¿Dónde vive el estado de combo?  
**A:** En `ControladorAccionesJugador`, porque es parte del contrato común. Los detalles de cada combo viven en el proveedor específico.

**Q:** ¿Qué pasa si el recurso es insuficiente?  
**A:** La acción no se ejecuta, el recurso no cambia y se emite feedback.
