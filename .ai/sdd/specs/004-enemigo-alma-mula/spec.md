# Feature: Enemigo Alma Mula y comportamientos reutilizables en Unity Behavior

> Plan: @../../PLAN.md
> Status: Approved
> Migrated: 2026-12-18 (requirements.md + design.md)

## Player Experience (WHAT)

### Overview

Este feature entrega al enemigo **Alma Mula** listo para jugar y probar en escena dentro de `Assets/Features/Enemies/AlmaMula/`, gobernado por su Behavior Graph (`AlmaMula.asset`), y establece un conjunto de **4 comportamientos atómicos reutilizables** para enemigos en Unity Behavior: movimiento con rango y prioridad de alineación vertical, reposicionamiento/retirada, disparo de proyectil reutilizando `LanzadorProyectiles` (Spec 003) y embestida direccional telegrafiada.

El alcance cubre el prefab y la IA reactiva de Alma Mula, su integración con salud (`SaludEnemigo` / `IDamageable`), la reutilización del sistema de proyectiles y la conexión con las animaciones existentes (`Iddle`, `Caminando`, `Grito`) y audio opcional. La arena cerrada de Plaza Brown y la narrativa del nivel quedan fuera de esta entrega.

### Business Context

Actualmente el juego solo dispone de un enemigo básico que persigue en línea recta, insuficiente para sostener el ritmo y la identidad de un mini-jefe del folclore argentino como Alma Mula. Además, construir sus comportamientos como acciones atómicas reutilizables en Unity Behavior evita duplicar lógica de IA al desarrollar futuros enemigos (como Segundo u otros rivales de Adrogué).

**Señales de éxito:**

- Alma Mula ofrece en escena un combate legible y dinámico: busca alinearse verticalmente respetando su rango, dispara en horizontal hacia el lado del jugador, embiste tras una telegrafía clara y se reposiciona si el jugador se acerca demasiado.
- Cualquier diseñador o desarrollador puede reutilizar cualquiera de los 4 comportamientos en otro enemigo cambiando únicamente sus parámetros de configuración, sin acoplarse a Alma Mula.
- La integración con `LanzadorProyectiles` mantiene intacto el funcionamiento y la validación independiente de la Spec 003.

### User Stories

#### US-001: Componer enemigos con comportamientos atómicos reutilizables

**Como** diseñador o desarrollador de gameplay  
**Quiero** contar con 4 comportamientos independientes y configurables en Unity Behavior (movimiento con rango/alineación, reposicionamiento, disparo y embestida)  
**Para** armar a Alma Mula y futuros enemigos combinando únicamente las acciones que cada uno necesite, sin reescribir IA desde cero.

**Criterios de aceptación:**

- [ ] Cada uno de los 4 comportamientos puede agregarse y configurarse de forma independiente en un Behavior Graph sin requerir el prefab ni el grafo específico de Alma Mula.
- [ ] El objetivo se selecciona mediante una variable de tag configurable cuyo valor por defecto es `"Player"`.
- [ ] El comportamiento de movimiento permite configurar el rango deseado respecto al objetivo y priorizar la alineación vertical frente al acercamiento horizontal completo.
- [ ] Un comportamiento sin objetivo presente en escena (o si el objetivo es destruido) finaliza o espera de forma segura sin generar errores en consola.

#### US-002: Enfrentar a Alma Mula con movimiento táctico y reposicionamiento

**Como** jugador  
**Quiero** que Alma Mula busque alinearse conmigo manteniendo su distancia y se reposicione si me acerco demasiado  
**Para** sentir un enfrentamiento táctico y dinámico propio de un Beat 'em up 2D en lugar de una persecución lineal.

**Criterios de aceptación:**

- [ ] Cuando el objetivo está fuera de alineación vertical o fuera del rango deseado, Alma Mula se desplaza priorizando alinearse en el eje vertical mientras respeta el rango configurado y gira mirando hacia el objetivo.
- [ ] Cuando el objetivo se acerca por debajo del rango mínimo configurado y el reposicionamiento está disponible, Alma Mula hace una pausa breve y se aleja en dirección opuesta al objetivo.
- [ ] El reposicionamiento termina al recuperar una distancia segura, al vencer su duración máxima o al encontrarse con un obstáculo/límite del escenario, sin quedar trabada ni oscilar de forma repetitiva.

#### US-003: Esquivar y responder a los ataques de Alma Mula

**Como** jugador  
**Quiero** enfrentar ataques a distancia y embestidas claras y telegrafiadas  
**Para** poder leer sus patrones, esquivar en el eje vertical y encontrar ventanas justas para contraatacar.

**Criterios de aceptación:**

- [ ] Cuando Alma Mula está alineada dentro del rango de combate, puede disparar un proyectil en dirección horizontal hacia el lado donde mira (izquierda o derecha según el objetivo), reutilizando `LanzadorProyectiles` de la Spec 003.
- [ ] El proyectil disparado respeta las reglas configuradas en `LanzadorProyectiles` (daño por `IDamageable`, tags autorizados, exclusión del propio emisor, entorno y reutilización por pool).
- [ ] Cuando Alma Mula ejecuta una embestida, realiza una telegrafía breve antes de lanzarse en línea recta horizontal hacia el lado donde estaba el objetivo, aplica daño como máximo una vez por embestida a cada objetivo válido que toque y realiza una pausa breve de recuperación al finalizar.
- [ ] Tanto el disparo como la embestida respetan tiempos de enfriamiento (cooldowns) configurables para evitar ataques continuos sin ventana de respuesta.

#### US-004: Percibir feedback audiovisual y derrotar a Alma Mula limpiamente

**Como** jugador  
**Quiero** reconocer los estados de Alma Mula mediante sus animaciones/sonidos y poder derrotarla sin comportamientos residuales  
**Para** tener una sensación de combate clara y consistente con el resto del juego.

**Criterios de aceptación:**

- [ ] Alma Mula refleja sus estados principales usando las animaciones ya existentes (`Iddle`, `Caminando`, `Grito`) y permite configurar sonidos opcionales para sus acciones sin requerir assets nuevos.
- [ ] Si falta alguna referencia opcional de animación o sonido, Alma Mula sigue ejecutando su IA y combate sin errores.
- [ ] Alma Mula recibe daño y muere mediante `SaludEnemigo` (`IDamageable`); al morir detiene inmediatamente su IA, movimiento, embestida y nuevos disparos, sin aplicar daño posterior ni arrojar errores en consola.

### Functional Requirements

#### FR-001: Selección de objetivo por tag configurable — Must Have

WHEN un comportamiento de enemigo busca o actualiza su objetivo  
THE SYSTEM SHALL localizar un objetivo activo usando la variable de tag configurada (con valor por defecto `"Player"`)  
SO THAT los comportamientos puedan reutilizarse contra distintos objetivos sin depender de referencias fijas en escena.

IF no existe un objetivo activo con ese tag o el objetivo es destruido  
THE SYSTEM SHALL detener el desplazamiento/ataque de forma segura sin producir errores de ejecución.

#### FR-002: Comportamiento atómico de movimiento con rango y alineación vertical — Must Have

WHEN el comportamiento de movimiento está activo con un objetivo válido  
THE SYSTEM SHALL desplazar al enemigo hacia el objetivo respetando una variable de rango configurable y orientando su visual hacia el objetivo, permitiendo priorizar la alineación vertical (eje Y) por sobre acercarse por completo en el eje horizontal (eje X)  
SO THAT Alma Mula pueda alinearse para atacar a distancia o embestir y otros enemigos puedan reutilizar el mismo movimiento con distintos rangos o prioridades.

#### FR-003: Comportamiento atómico de reposicionamiento — Must Have

WHEN el objetivo se encuentra por debajo de la distancia mínima configurada y el reposicionamiento no está en cooldown  
THE SYSTEM SHALL ejecutar una pausa breve configurable y luego desplazar al enemigo en dirección opuesta al objetivo  
SO THAT el enemigo recupere espacio de combate cuando el jugador se le acerca demasiado.

WHEN el enemigo alcanza la distancia segura configurada, agota la duración máxima de reposicionamiento o encuentra un obstáculo/límite del escenario  
THE SYSTEM SHALL finalizar el reposicionamiento y aplicar su cooldown configurado  
SO THAT el enemigo no quede trabado ni entre en oscilaciones repetitivas.

#### FR-004: Comportamiento atómico de disparo reutilizando Spec 003 — Must Have

WHEN el comportamiento de disparo se ejecuta con un objetivo válido y fuera de cooldown  
THE SYSTEM SHALL orientar el disparo en dirección horizontal hacia el lado donde mira el enemigo (izquierda o derecha según la posición del objetivo) y solicitar el lanzamiento mediante `LanzadorProyectiles` (Spec `003-proyectiles-reutilizables`)  
SO THAT Alma Mula y futuros enemigos reutilicen el sistema existente de proyectiles, daño por `IDamageable`, filtros de tags y pool sin duplicar lógica ni romper el contrato de la Spec 003.

#### FR-005: Comportamiento atómico de embestida telegrafiada — Must Have

WHEN el comportamiento de embestida se ejecuta con un objetivo válido y fuera de cooldown  
THE SYSTEM SHALL realizar una telegrafía breve configurable, fijar la dirección horizontal hacia el lado del objetivo, desplazarse rápidamente en línea recta hasta completar su distancia/duración configurada o chocar con un obstáculo/límite, y finalizar con una pausa breve de recuperación y cooldown  
SO THAT el jugador pueda anticipar, esquivar y castigar el ataque.

WHEN durante una embestida activa el enemigo hace contacto con una entidad válida distinta de sí misma cuyo tag esté autorizado e implemente `IDamageable`  
THE SYSTEM SHALL aplicar el daño de embestida configurado como máximo una vez por entidad durante esa embestida  
SO THAT una sola carga no produzca múltiples golpes consecutivos sobre el mismo objetivo.

#### FR-006: Ciclo reactivo en el Behavior Graph de Alma Mula — Must Have

WHEN Alma Mula está activa en escena con un objetivo válido  
THE SYSTEM SHALL orquestar en `Assets/Features/Enemies/AlmaMula/AlmaMula.asset` (reutilizándolo si ya existe o creándolo si faltase) los 4 comportamientos atómicos en un ciclo reactivo basado en distancia y alineación vertical:

1. Si el objetivo está por debajo del rango mínimo y el reposicionamiento está disponible, ejecutar reposicionamiento.
2. Si el enemigo está alineado verticalmente dentro del rango de combate, ejecutar disparo o embestida según disponibilidad y cooldowns.
3. En caso contrario, ejecutar el comportamiento de movimiento para alinearse verticalmente y acercarse hasta el rango deseado.

SO THAT Alma Mula mantenga un ritmo de combate variado, coherente y reactivo a la posición del jugador.

#### FR-007: Integración de salud, muerte limpia y prefab jugable — Must Have

THE SYSTEM SHALL entregar a Alma Mula configurada como entidad jugable en `Assets/Features/Enemies/AlmaMula/` integrada con `SaludEnemigo` (`IDamageable`), lista para colocarse y probarse en una escena 2D.

WHEN la salud de Alma Mula llega a cero  
THE SYSTEM SHALL detener de inmediato su Behavior Graph, movimiento, embestida activa y capacidad de emitir nuevos ataques  
SO THAT no pueda dañar al jugador ni generar excepciones durante su secuencia de muerte (los proyectiles ya lanzados continúan su ciclo según la Spec 003).

#### FR-008: Animaciones existentes y audio opcional — Should Have

WHEN Alma Mula cambia entre reposo, movimiento/reposicionamiento y telegrafía/ataque  
THE SYSTEM SHALL activar los estados correspondientes utilizando las animaciones ya existentes (`Iddle`, `Caminando`, `Grito`) y reproducir los sonidos opcionales configurados (si existen)  
SO THAT el jugador reciba feedback visual y sonoro inmediato (`P-003`) sin bloquear la entrega a producción de arte nuevo.

IF no hay clips, Animator o servicio de audio asignado  
THE SYSTEM SHALL continuar ejecutando la IA y el combate sin arrojar errores que interrumpan la escena.

#### FR-009: Reutilización independiente de comportamientos — Must Have

THE SYSTEM SHALL permitir utilizar cada uno de los 4 comportamientos atómicos de forma independiente en otros Behavior Graphs de enemigos cambiando únicamente parámetros configurables (tag objetivo, rangos, tolerancias, velocidades, daño y cooldowns)  
SO THAT futuros enemigos puedan heredar y combinar estas acciones sin acoplarse a Alma Mula.

### Non-Functional Requirements

#### NFR-001: Estabilidad y prevención de bloqueos u oscilaciones

- Ningún comportamiento debe generar `NullReferenceException` o `MissingReferenceException` si el objetivo no existe, está desactivado o es destruido en mitad de una acción.
- Los umbrales de rango mínimo, rango deseado, tolerancia vertical y cooldowns deben prevenir oscilaciones rápidas ("ping-pong") entre movimiento y reposicionamiento.
- Los desplazamientos de reposicionamiento y embestida deben detenerse limpiamente ante obstáculos/límites del escenario sin quedar bloqueados indefinidamente.

#### NFR-002: Claridad de combate (Game Feel — `P-003`)

- La embestida debe incluir telegrafía perceptible y recuperación posterior para garantizar ventanas justas de esquive y contraataque.
- La orientación visual de Alma Mula y el punto de salida de proyectiles deben ser coherentes con el lado al que ataca.

#### NFR-003: Modularidad y usabilidad de configuración (`P-004`)

- Los parámetros clave de cada comportamiento (tag objetivo, rango, tolerancia vertical, velocidad, distancias, duraciones, daño y cooldowns) deben ser editables desde el flujo normal de edición de Unity (Blackboard / Inspector) sin modificar código.
- Los assets y scripts específicos de Alma Mula deben vivir bajo `Assets/Features/Enemies/AlmaMula/`, mientras que los comportamientos reutilizables deben residir en una ubicación compartida de enemigos dentro de `Assets/Features/Enemies/` respetando Vertical Slice Architecture.

### Out of Scope

- Arena delimitada de Plaza Brown, cámaras de encierro de combate, diálogos de presentación y condición de victoria de nivel.
- Producción de nuevos sprites, animaciones Aseprite adicionales o nuevos archivos de audio.
- Apuntado diagonal en 360° para los proyectiles de Alma Mula o embestidas teledirigidas que corrijan el eje Y durante la carga.
- Patrones por fases según porcentaje de vida (ej. cambio de comportamiento al 50% de salud).
- Alterar la política de daño de `SaludJugador` o romper el contrato, comportamiento y validación existente de `003-proyectiles-reutilizables`.
- Implementar otros enemigos (como Segundo) más allá de entregar los 4 comportamientos listos para reutilizar.

### Decisions

#### D-001: Cuatro comportamientos atómicos independientes

**Decision:** Modelar Movimiento/Alineación, Reposicionamiento, Disparo y Embestida como 4 acciones atómicas independientes en Unity Behavior en lugar de combinar reposicionamiento dentro del movimiento.  
**Reason:** Maximiza la modularidad (`P-004`) y permite que futuros enemigos reutilicen solo las acciones que necesiten.  
**Source:** Selección de Dirección B durante `/sdd-idea` ([003-enemigo-alma-mula.md](../../ideas/003-enemigo-alma-mula.md)).  
**Impacts:** Overview, US-001, FR-002, FR-003, FR-004, FR-005, FR-009.

#### D-002: Alcance de enemigo jugable + acciones reutilizables (sin arena de Plaza Brown)

**Decision:** Incluir el prefab jugable de Alma Mula, su Behavior Graph, la integración con `LanzadorProyectiles` y `SaludEnemigo`, y las 4 acciones reutilizables; excluir la arena delimitada y eventos narrativos de Plaza Brown.  
**Reason:** Entrega valor jugable completo y verificable en escena sin acoplarlo al diseño de nivel.  
**Source:** Exploración de alcance en `/sdd-idea`.  
**Impacts:** Overview, FR-006, FR-007, Out of Scope.

#### D-003: Orquestación reactiva por distancia y alineación

**Decision:** Alma Mula decide sus acciones de forma reactiva según distancia y alineación vertical (alinearse manteniendo rango; disparar o embestir a distancia media/larga; reposicionarse tras una pausa breve si el jugador se acerca demasiado).  
**Reason:** Genera un combate más vivo y adaptable a los movimientos de Juancito que un patrón fijo rígido.  
**Source:** Exploración de dinámica en `/sdd-idea`.  
**Impacts:** US-002, US-003, FR-006, NFR-001.

#### D-004: Disparo horizontal según orientación del enemigo

**Decision:** El comportamiento de disparo lanza proyectiles en dirección horizontal hacia el lado donde mira el enemigo (izquierda o derecha según el objetivo), reutilizando `LanzadorProyectiles` de la Spec 003.  
**Reason:** Da sentido táctico a la alineación vertical previa y ofrece esquive claro en el eje Y típico de un Beat 'em up.  
**Source:** Q-001 (respondida).  
**Impacts:** US-003, FR-004, NFR-002, Out of Scope.

#### D-005: Embestida recta horizontal con telegrafía, daño único y recuperación

**Decision:** La embestida incluye aviso breve (telegrafía), carga recta horizontal de distancia/duración configurable aplicando daño una sola vez por objetivo válido, y pausa de recuperación + cooldown.  
**Reason:** Garantiza legibilidad y justicia en el combate (`P-003`) evitando daño repetido en una misma carga.  
**Source:** Q-002 (respondida).  
**Impacts:** US-003, FR-005, NFR-002, Out of Scope.

#### D-006: Reposicionamiento en dirección opuesta con límites de seguridad

**Decision:** Tras una pausa breve, el enemigo se aleja en dirección opuesta al objetivo hasta alcanzar una distancia segura, agotar su duración máxima o toparse con un obstáculo/límite, aplicando cooldown al terminar.  
**Reason:** Evita quedar acorralado en un solo eje, impide trabarse contra bordes y previene oscilaciones con el movimiento.  
**Source:** Q-003 (respondida).  
**Impacts:** US-002, FR-003, NFR-001.

#### D-007: Reutilización de animaciones existentes y audio opcional

**Decision:** Conectar las animaciones ya presentes (`Iddle`, `Caminando`, `Grito`) y admitir SFX opcionales sin producir arte ni audio nuevos, degradando con gracia si faltan referencias.  
**Reason:** Aporta feedback inmediato (`P-003`) sin bloquear la entrega a producción artística.  
**Source:** Q-004 (respondida).  
**Impacts:** US-004, FR-008, Out of Scope.

### Questions

#### Q-001: Dirección del disparo de Alma Mula
- **Status:** answered
- **Resolution:** Disparo horizontal hacia el lado donde mira el enemigo (`D-004`).

#### Q-002: Trayectoria, telegrafía y daño de la embestida
- **Status:** answered
- **Resolution:** Telegrafía breve + carga recta horizontal con daño único por embestida + recuperación y cooldown (`D-005`).

#### Q-003: Dinámica de reposicionamiento y bordes del escenario
- **Status:** answered
- **Resolution:** Retirada en dirección opuesta al objetivo con distancia segura, duración máxima, corte ante obstáculos y cooldown (`D-006`).

#### Q-004: Nivel de integración de animaciones y audio
- **Status:** answered
- **Resolution:** Conectar animaciones existentes (`Iddle`, `Caminando`, `Grito`) y SFX opcionales sin crear arte nuevo (`D-007`).

### Glossary

- **Alineación vertical:** Cercanía entre la coordenada Y del enemigo y la coordenada Y del objetivo dentro de una tolerancia configurable, necesaria para disparar o embestir en horizontal.
- **Rango deseado:** Distancia horizontal aproximada que el enemigo busca mantener respecto al objetivo sin pegarse por completo.
- **Rango mínimo:** Umbral de cercanía por debajo del cual el enemigo considera que el objetivo está demasiado cerca y puede disparar el reposicionamiento.
- **Telegrafía:** Aviso visual/sonoro breve previo a un ataque (como la embestida) que permite al jugador anticiparlo y reaccionar.
- **Comportamiento atómico:** Acción autocontenida de Unity Behavior con una sola responsabilidad configurable por parámetros y reutilizable por múltiples enemigos.


## Technical Design (HOW)

### 1. Summary

El diseño implementa los **4 comportamientos atómicos** de enemigos como nodos `Unity.Behavior.Action` reutilizables y **3 condiciones** `Unity.Behavior.Condition` bajo `Assets/Features/Enemies/Behavior/`, apoyados por un componente coordinador liviano (`ControladorEnemigo2D`) que centraliza orientación horizontal, espejado del punto de salida de proyectiles, movimiento con detección de obstáculos 2D, cooldowns por acción, puente opcional de Animator/SFX y detención limpia al morir.

Para reutilizar `LanzadorProyectiles` (Spec `003-proyectiles-reutilizables`) sin romper su contrato ni sus pruebas existentes, se añade una sobrecarga `Lanzar(Vector2 direccionPersonalizada)` manteniendo `Lanzar()` intacto. **Alma Mula** se ensambla en `Assets/Features/Enemies/AlmaMula/` con su grafo reactivo (`AlmaMula.asset`), su prefab jugable (`AlmaMula.prefab`), la corrección de transiciones del `AlmaMula.controller` existente y una escena/validador PlayMode independiente siguiendo el patrón de la Spec 003.

### 2. Requirements Mapping

| Requirement | Design Coverage |
|-------------|-----------------|
| FR-001 | §§3, 4, 5, 9 |
| FR-002 | §§3, 4, 5, 8, 9 |
| FR-003 | §§3, 4, 5, 8, 9 |
| FR-004 | §§3, 4, 6, 8, 13 (TD-002) |
| FR-005 | §§3, 4, 5, 8, 9 |
| FR-006 | §§3, 4, 8, 13 (TD-003) |
| FR-007 | §§3, 4, 5, 9, 13 (TD-004) |
| FR-008 | §§3, 4, 10, 12 |
| FR-009 | §§3, 4, 6, 13 (TD-001) |
| NFR-001 | §§3, 5, 9, 14, 15 |
| NFR-002 | §§3, 8, 10 |
| NFR-003 | §§4, 5, 10, 13 (TD-001) |

### 3. Technical Approach

#### Separación de responsabilidades

1. **Coordinador reutilizable (`ControladorEnemigo2D`):**
   - Vive en el GameObject raíz de cualquier enemigo 2D que utilice los comportamientos atómicos.
   - **Orientación:** Expone `int DireccionHorizontal` (`+1` derecha, `-1` izquierda). `MirarHacia(Vector2 posicionObjetivo)` actualiza `SpriteRenderer.flipX` (respetando `spriteMiraDerechaPorDefecto`) y espeja la coordenada `localPosition.x` del `puntoSalidaProyectil` (`Mathf.Abs(xBase) * DireccionHorizontal`).
   - **Movimiento y obstáculos 2D:** `IntentarMover(Vector2 desplazamiento)` consulta `HayObstaculoEn(Vector2 direccion, float distancia)` mediante `Physics2D.CircleCast` (o `Raycast` con el radio configurado) contra `capasObstaculos`. Si hay bloqueo, devuelve `false` y detiene el desplazamiento sin atravesar límites ni quedar trabado. Aplica el movimiento vía `Rigidbody2D.MovePosition` (o `Transform.position` como fallback).
   - **Registro de cooldowns:** Mantiene un `Dictionary<string, float>` (`clave -> Time.time` de expiración) con `EstaEnCooldown(string clave)` e `IniciarCooldown(string clave, float duracion)`. Esto permite que las condiciones del Behavior Graph consulten disponibilidad antes de entrar a una acción y que los cooldowns persistan entre ciclos del grafo.
   - **Puente seguro de animación y audio:** Expone `SetCaminando(bool)` y `DispararGrito()` validando que `Animator != null` y que el parámetro exista en el controlador. Expone `ReproducirSFX(AudioClip clip)` vía `AudioManager.Instance` con degradación silenciosa/warning sin lanzar excepciones si falta el clip o el manager.
   - **Limpieza al morir:** Se suscribe a `SaludEnemigo.AlMorir` (si está presente). Al dispararse, deshabilita `BehaviorGraphAgent`, detiene `Rigidbody2D.linearVelocity`, limpia `EstaCaminando` y marca el controlador como inactivo para impedir daños o acciones residuales.

2. **Resolución de objetivo por tag (`BuscadorObjetivoPorTag`):**
   - Utilidad estática liviana en `Assets/Features/Enemies/Behavior/` que resuelve el objetivo activo por `tag` (default `"Player"`) mediante `GameObject.FindGameObjectWithTag(tag)` con validación segura (capturando tags no registrados o vacíos sin lanzar excepciones en runtime y verificando `obj != null && obj.activeInHierarchy`).
   - Las acciones reciben `TagObjetivo` (`BlackboardVariable<string>`, default `"Player"`) y opcionalmente reutilizan una variable de Blackboard `Objetivo` (`GameObject`) revalidándola si es nula o destruida.

3. **4 Acciones atómicas de Unity Behavior (`Unity.Behavior.Action`):**
   - **`BuscarYPosicionarObjetivoAction` (FR-002):**
     - Resuelve objetivo por `TagObjetivo` y orienta al enemigo hacia él.
     - Calcula `deltaY = target.y - self.y` y `distX = Mathf.Abs(target.x - self.x)`.
     - Si `PriorizarAlineacionVertical` es `true`: prioriza cerrar `deltaY` hasta `ToleranciaVertical` (`pesoVertical`); en X solo avanza si `distX > RangoDeseado + ToleranciaRango` (con factor horizontal reducido mientras `|deltaY| > ToleranciaVertical` para que el movimiento se perciba claramente enfocado en alinear altura). Nunca acerca al enemigo por debajo de `RangoDeseado`.
     - Retorna `Status.Success` cuando `|deltaY| <= ToleranciaVertical` y `distX <= RangoDeseado + ToleranciaRango`. Retorna `Status.Failure` si no hay objetivo válido.
   - **`ReposicionarDeObjetivoAction` (FR-003):**
     - Si `EstaEnCooldown("Reposicionamiento")` o no hay objetivo -> `Status.Failure`.
     - **Fase 1 (`PausaPrevia`):** Se detiene (`SetCaminando(false)`) mirando al objetivo durante `PausaPrevia` segundos.
     - **Fase 2 (Retirada):** Calcula dirección opuesta `(self.pos - target.pos).normalized` (si están superpuestos, retrocede en `-DireccionHorizontal`). Se desplaza a `Velocidad` hasta cumplir cualquiera de las 3 salidas: distancia `>= DistanciaSegura`, tiempo `>= DuracionMaxima`, o `IntentarMover(...) == false` (obstáculo/límite).
     - En `OnEnd()`, apaga `SetCaminando(false)` e inicia cooldown `"Reposicionamiento"`.
   - **`DispararProyectilAction` (FR-004):**
     - Verifica `LanzadorProyectiles`, objetivo válido y `!EstaEnCooldown("Disparo")`.
     - Orienta al enemigo hacia el objetivo (espejando `puntoSalidaProyectil`), dispara opcionalmente `Grito` y `SonidoDisparoOpcional`, espera `PausaPrevia` y llama a `lanzador.Lanzar(new Vector2(direccionHorizontal, 0f))`.
     - Inicia cooldown `"Disparo"` y retorna `Status.Success` (o `Status.Failure` si el lanzador rechazó el disparo).
   - **`EmbestirObjetivoAction` (FR-005):**
     - Verifica objetivo válido y `!EstaEnCooldown("Embestida")`.
     - **Fase 1 (Telegrafía):** Se detiene, orienta hacia el objetivo, bloquea `direccionCarga = new Vector2(direccionHorizontal, 0f)`, dispara `Grito` y `SonidoTelegrafia` opcional durante `DuracionTelegrafia`.
     - **Fase 2 (Carga):** Avanza recto en `direccionCarga` a `VelocidadEmbestida` hasta recorrer `DistanciaMaxima`, agotar `DuracionMaxima` o chocar con obstáculo (`IntentarMover == false`). En cada tick revisa `Physics2D.OverlapCircleAll(posicion, RadioImpacto)` resolviendo el `IDamageable` más cercano en la jerarquía padre, excluyendo la propia jerarquía del enemigo, verificando que el `GameObject` del `IDamageable` tenga el `TagObjetivo` permitido y aplicando `RecibirDano(Dano)` como máximo una vez por entidad mediante `HashSet<IDamageable>`.
     - **Fase 3 (Recuperación):** Permanece quieto (`SetCaminando(false)`) durante `DuracionRecuperacion`.
     - En `OnEnd()`, limpia el `HashSet<IDamageable>`, apaga movimiento e inicia cooldown `"Embestida"`.

4. **3 Condiciones reutilizables (`Unity.Behavior.Condition`):**
   - `ObjetivoEnRangoCondition`: Evalúa distancia (horizontal o euclidiana, configurable) entre `Self` y objetivo por `TagObjetivo` con `ConditionOperator` y `Umbral`.
   - `ObjetivoAlineadoVerticalmenteCondition`: Evalúa `Mathf.Abs(self.y - target.y) <= ToleranciaVertical`.
   - `AccionDisponibleCondition`: Evalúa `!controlador.EstaEnCooldown(ClaveAccion)`.

5. **Extensión retrocompatible de `LanzadorProyectiles` (Spec 003):**
   - Se mantiene `public bool Lanzar()` sin cambios de firma ni comportamiento (delega a `Lanzar(direccion)`).
   - Se añade `public bool Lanzar(Vector2 direccionPersonalizada)` reutilizando exactamente la misma validación, adquisición de pool, inicialización de `Proyectil` y reproducción de SFX.

### 4. Component / Module Structure

```text
Assets/Features/Projectiles/
  Scripts/
    LanzadorProyectiles.cs                 # Modificado: sobrecarga retrocompatible Lanzar(Vector2)

Assets/Features/Enemies/
  Behavior/
    ControladorEnemigo2D.cs                # Coordinador 2D reutilizable (orientación, obstáculos, cooldowns, anim/SFX, muerte)
    BuscadorObjetivoPorTag.cs              # Resolución segura de objetivo por Tag (default "Player")
    Actions/
      BuscarYPosicionarObjetivoAction.cs   # Acción atómica 1: movimiento con rango y alineación vertical
      ReposicionarDeObjetivoAction.cs      # Acción atómica 2: pausa breve + retirada segura + cooldown
      DispararProyectilAction.cs           # Acción atómica 3: disparo horizontal vía LanzadorProyectiles
      EmbestirObjetivoAction.cs            # Acción atómica 4: telegrafía + carga recta + daño único + recuperación
    Conditions/
      ObjetivoEnRangoCondition.cs          # Condición reutilizable de distancia (X o 2D)
      ObjetivoAlineadoVerticalmenteCondition.cs # Condición reutilizable de alineación en Y
      AccionDisponibleCondition.cs         # Condición reutilizable de disponibilidad por cooldown

  AlmaMula/
    AlmaMula.asset                         # Behavior Graph existente cableado con el ciclo reactivo
    Animaciones/
      AlmaMula.controller                  # Corregir transiciones AnyState (condición Grito y CanTransitionToSelf=false)
    Prefabs/
      AlmaMula.prefab                      # Prefab jugable completo de Alma Mula
    Tests/
      PlayMode/
        ValidadorAlmaMulaPlayMode.cs       # Harness PlayMode editor-only (sin .asmdef, igual que Spec 003)
      Scenes/
        PruebaAlmaMula.unity               # Escena independiente para prueba automatizada y manual
```

Todos los scripts permanecen en el assembly predefinido del proyecto (sin agregar `.asmdef`), conservando las reglas de `.meta` y Vertical Slice Architecture.

### 5. Data Model / State

#### Estado del Blackboard de `AlmaMula.asset` (valores sugeridos iniciales)

| Variable | Tipo | Default sugerido | Propósito |
|----------|------|------------------|-----------|
| `Self` | `GameObject` | Auto | Entidad que ejecuta el grafo |
| `TagObjetivo` | `string` | `"Player"` | Tag del objetivo a perseguir/atacar |
| `RangoMinimo` | `float` | `2.2f` | Umbral que habilita reposicionamiento |
| `RangoDeseado` | `float` | `5.0f` | Distancia horizontal objetivo al alinearse |
| `RangoAtaque` | `float` | `7.0f` | Distancia máxima para disparar o embestir |
| `ToleranciaRango` | `float` | `0.6f` | Margen para evitar oscilaciones en X |
| `ToleranciaVertical` | `float` | `0.4f` | Margen de alineación vertical en Y |
| `DistanciaSeguraReposicion` | `float` | `4.5f` | Distancia objetivo al finalizar retirada |

#### Estado en `ControladorEnemigo2D`

- Configuración serializada: `spriteRenderer`, `animator`, `rb2D`, `lanzadorProyectiles`, `puntoSalidaProyectil`, `saludEnemigo`, `spriteMiraDerechaPorDefecto` (`true`), `capasObstaculos` (`LayerMask`), `radioDeteccionObstaculo` (`0.35f`), `margenObstaculo` (`0.1f`).
- Estado de ejecución: `direccionHorizontal` (`+1` o `-1`), `offsetBasePuntoSalidaX`, `cooldownsPorClave` (`Dictionary<string, float>`), `estaActivo` (`bool`).

#### Estado transitorio por acción (en memoria del nodo, limpiado en `OnStart`/`OnEnd`)

- `ReposicionarDeObjetivoAction`: fase actual (`Pausa` / `Retirada`), temporizador, dirección de retirada.
- `DispararProyectilAction`: temporizador de pausa previa, flag de disparo emitido.
- `EmbestirObjetivoAction`: fase actual (`Telegrafia` / `Carga` / `Recuperacion`), temporizador, distancia recorrida, `direccionCarga` bloqueada, `HashSet<IDamageable> receptoresDanados`.

### 6. API / Integration Contract

```csharp
// Extensión retrocompatible en LanzadorProyectiles (Spec 003)
public bool Lanzar();                                // Sin cambios
public bool Lanzar(Vector2 direccionPersonalizada);  // Nueva sobrecarga

// Contrato interno de ControladorEnemigo2D (dentro de Assets/Features/Enemies/Behavior/)
public int DireccionHorizontal { get; }
public bool EstaActivo { get; }
public void MirarHacia(Vector2 posicionObjetivo);
public bool IntentarMover(Vector2 desplazamiento);
public bool HayObstaculoEn(Vector2 direccion, float distancia);
public bool EstaEnCooldown(string clave);
public void IniciarCooldown(string clave, float duracion);
public void SetCaminando(bool caminando);
public void DispararGrito();
public void ReproducirSFX(AudioClip clip);
```

- **Contrato de daño:** Tanto `Proyectil` como `EmbestirObjetivoAction` invocan exclusivamente `IDamageable.RecibirDano(float)` de `Assets/_Core/Common/IDamageable.cs`. No hay dependencia directa hacia `SaludJugador` ni hacia scripts de `Assets/Features/Player/`.
- **Independencia de acciones:** Si un enemigo futuro usa cualquiera de las 4 acciones sin `ControladorEnemigo2D`, cada acción degrada de forma segura (moviendo por `Transform` y manteniendo cooldown local en la instancia del nodo) o avisa con `Debug.LogWarning` si falta un componente requerido como `LanzadorProyectiles`.

### 7. Security / Permissions / Privacy

No aplicable. Feature local single-player de gameplay 2D.

### 8. User Flows

#### Ciclo reactivo en `AlmaMula.asset`

```mermaid
flowchart TD
    Start[On Start - Repeat] --> Root[Selector Reactivo]
    Root --> B1{Rama 1: Reposicionamiento}
    B1 -->|Dist < RangoMinimo AND !Cooldown| R1[ReposicionarDeObjetivoAction]
    B1 -->|No cumple| B2{Rama 2: Ataque alineado}
    B2 -->|Alineado Y AND Dist <= RangoAtaque| AtkSel[Selector de Ataque]
    AtkSel -->|Embestida disponible| A1[EmbestirObjetivoAction]
    AtkSel -->|Disparo disponible| A2[DispararProyectilAction]
    B2 -->|No alineado o ataques en cooldown| B3[Rama 3: BuscarYPosicionarObjetivoAction]
```

*(Para alternar entre disparo y embestida sin que siempre gane el mismo ataque cuando ambos están disponibles, la Rama 2 usa un nodo `Random` / prioridades con fallback entre los ataques cuyo `AccionDisponibleCondition` sea verdadero; si uno está en cooldown, ejecuta el otro, y si ambos están en cooldown, cae limpiamente a Rama 3 para mantener alineación y distancia.)*

#### Flujo interno de `EmbestirObjetivoAction`

```mermaid
flowchart LR
    T[Telegrafía: pausa + Grito + SFX + fijar dir X] --> C[Carga recta en dir X]
    C -->|OverlapCircle IDamageable válido| D[Daño único en HashSet]
    D --> C
    C -->|DistanciaMax / DuracionMax / Obstáculo| Rec[Recuperación breve]
    Rec --> End[Iniciar Cooldown + Success]
```

### 9. Edge Cases

| Caso | Comportamiento esperado |
|------|-------------------------|
| No existe ningún GameObject con `TagObjetivo` (`"Player"`) en escena | `BuscadorObjetivoPorTag` devuelve `null`; la acción retorna `Failure` o espera sin lanzar excepciones ni mover al enemigo. |
| `TagObjetivo` está vacío o no está registrado en Unity | Se captura la excepción de Unity (`UnityException`), se emite un warning controlado una sola vez y devuelve `null` sin crashear. |
| El jugador es destruido durante telegrafía, carga o reposicionamiento | Al inicio de cada tick se valida la referencia; si se destruyó durante telegrafía/reposicionamiento termina de forma segura; si ya está en carga recta puede terminar limpiamente al completar distancia o detenerse sin errores. |
| El jugador está exactamente sobre la misma posición que Alma Mula al reposicionarse | El vector `(self - target)` es cero; se usa `-DireccionHorizontal` en X como dirección de retirada por defecto. |
| Obstáculo o límite de escenario bloquea la retirada o la embestida | `IntentarMover` detecta la colisión contra `capasObstaculos`, detiene el desplazamiento y finaliza la fase inmediatamente (iniciando cooldown/recuperación) sin quedar trabada. |
| Oscilación ("ping-pong") entre Movimiento y Reposicionamiento | Histéresis explícita: `RangoMinimo` (`2.2`) < `DistanciaSeguraReposicion` (`4.5`) <= `RangoDeseado` (`5.0`), sumado al cooldown de `"Reposicionamiento"` (`2.5s`). |
| Un objetivo con múltiples colliders es alcanzado durante la embestida | Se resuelve el `IDamageable` padre más cercano y se registra en `HashSet<IDamageable>`, aplicando daño exactamente una vez por embestida. |
| Alma Mula muere en medio de una embestida o telegrafía | `SaludEnemigo.AlMorir` desactiva `BehaviorGraphAgent`, detiene `Rigidbody2D` y marca `ControladorEnemigo2D.EstaActivo = false`, cortando daño y acciones de inmediato; proyectiles ya en vuelo siguen las reglas de Spec 003. |
| Falta `Animator`, `AudioManager` o `AudioClip` opcional | Se omiten llamadas visuales/sonoras de forma segura sin interrumpir la ejecución del Behavior Graph. |
| `AlmaMula.controller` con transición `AnyState -> Grito` sin condición (bug detectado) | Se corrige el controlador para exigir el trigger `Grito` y desactivar `CanTransitionToSelf`, evitando que `Grito` se reinicie en cada frame. |

### 10. Accessibility / UX Notes

- La telegrafía de embestida (`DuracionTelegrafia` ~0.45s) acompañada de `AlmaMulaGrito_Clip` y sonido opcional da una señal visual y sonora inequívoca antes de la carga (`P-003`).
- La recuperación post-embestida (`DuracionRecuperacion` ~0.5s) ofrece una ventana justa para que Juancito contraataque.
- En el Editor, `ControladorEnemigo2D` implementará `OnDrawGizmosSelected()` (según `conventions.md`) para visualizar radios de detección de obstáculos y referencia del punto de salida.

### 11. Observability / Operations

Sin telemetría de runtime. Se emplean logs `Debug.LogWarning` / `Debug.LogError` únicamente ante configuraciones inválidas (ej. `LanzadorProyectiles` faltante en `DispararProyectilAction` o tag no registrado) y nunca por frame en `OnUpdate`.

### 12. Migration / Rollout

- **Corrección de `AlmaMula.controller`:** Arreglar las transiciones `AnyState -> AlmaMulaGrito_Clip` (agregar condición `Grito`, `m_CanTransitionToSelf: 0`) y `AnyState -> AlmamulaCaminando_Clip` (`m_CanTransitionToSelf: 0`), y quitar `HasExitTime` en la salida de `AlmamulaCaminando_Clip` para respuesta instantánea al frenar.
- **Extensión de `LanzadorProyectiles.cs`:** Cambio aditivo y retrocompatible; volver a correr `ValidadorProyectilesPlayMode` para confirmar 0 regresiones en Spec 003.
- **Cableado de `AlmaMula.asset`:** Como los archivos `.asset` de `Unity.Behavior.Authoring` serializan grafos con IDs internos de authoring y runtime, el cableado final del grafo `AlmaMula.asset` y la verificación visual del prefab se completan/validan en Unity Editor (dejando documentada la topología exacta en las tareas) y se validan en PlayMode con `PruebaAlmaMula.unity`.
- Excluir `PruebaAlmaMula.unity` de Build Settings de producción.

### 13. Technical Decisions

#### TD-001: Coordinador liviano `ControladorEnemigo2D` + 4 Actions atómicas
- **Decision:** Centralizar orientación, espejado de punto de salida, chequeo de obstáculos 2D, cooldowns y puente de Animator/SFX en `ControladorEnemigo2D`, mientras las 4 acciones de Unity Behavior mantienen su lógica específica y parámetros en Blackboard.
- **Why:** Evita duplicar código de física 2D, raycasts de obstáculos y manejo de cooldowns entre 4 acciones distintas, cumpliendo `P-004` y `NFR-003`.
- **Trade-off:** Añade un componente pequeño estándar para enemigos 2D que usen estas acciones (aunque las acciones degradan con seguridad si se usan sin él).
- **Alternatives considered:** Meter toda la física, orientación y cooldowns en cada Action + variables sueltas de Blackboard (rechazada por duplicación y fragilidad de estado entre nodos).

#### TD-002: Sobrecarga retrocompatible `Lanzar(Vector2)` en `LanzadorProyectiles`
- **Decision:** Agregar `Lanzar(Vector2 direccionPersonalizada)` en `LanzadorProyectiles` delegando desde `Lanzar()` existente.
- **Why:** Reutiliza un único pool, configuración y prefab por enemigo para disparar tanto a izquierda como a derecha sin romper el contrato `Lanzar()` ni las pruebas de Spec 003.
- **Trade-off:** Modifica un archivo de `Features/Projectiles` de forma mínima y aditiva.
- **Alternatives considered:** Colocar dos `LanzadorProyectiles` en el enemigo (uno izquierda y otro derecha — rechazado por duplicar configuración y pools); mutar la dirección privada por reflexión (rechazado por frágil).

#### TD-003: Cooldowns administrados por clave en `ControladorEnemigo2D` + `AccionDisponibleCondition`
- **Decision:** Evaluar disponibilidad de disparo, embestida y reposicionamiento mediante `AccionDisponibleCondition` contra el reloj de cooldowns del controlador.
- **Why:** Permite que el Behavior Graph tome decisiones reactivas limpias sin entrar y fallar innecesariamente en acciones en enfriamiento, y facilita reutilizar las mismas acciones con distintos tiempos en futuros enemigos.
- **Trade-off:** Requiere mantener nombres de clave consistentes (`"Disparo"`, `"Embestida"`, `"Reposicionamiento"`), expuestos con valores por defecto en cada nodo.
- **Alternatives considered:** Nodos `Cooldown` integrados del grafo exclusivamente (menos portables si la misma acción aparece en múltiples ramas).

#### TD-004: Detención inmediata por evento `SaludEnemigo.AlMorir`
- **Decision:** `ControladorEnemigo2D` se suscribe a `SaludEnemigo.AlMorir` para deshabilitar `BehaviorGraphAgent`, frenar el cuerpo y bloquear nuevas acciones al morir.
- **Why:** `SaludEnemigo` ya expone `event Action<SaludEnemigo> AlMorir` y desactiva `Behaviour`s locales; suscribirse asegura además limpieza de velocidad, animación y estado de acciones activas sin acoplar `SaludEnemigo` a `Unity.Behavior`.
- **Trade-off:** Ninguno significativo; usa un evento ya existente en el proyecto.

#### TD-005: Validación PlayMode local sin `.asmdef` (alineado con Spec 003)
- **Decision:** Crear `ValidadorAlmaMulaPlayMode.cs` + escena `PruebaAlmaMula.unity` dentro del assembly actual, ejecutando pruebas automatizadas de los 4 comportamientos, orientación, disparo, daño único de embestida, obstáculos, muerte limpia y reutilización en un segundo agente dummy.
- **Why:** Consistencia con la arquitectura establecida en Spec 003 sin introducir cambios globales de assemblies.
- **Trade-off:** Se ejecuta entrando a PlayMode en `PruebaAlmaMula.unity` en lugar de Unity Test Runner NUnit.

### 14. Risks

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| Corrupción de YAML al editar `AlmaMula.asset` manualmente fuera de Unity | Alto | No sintetizar a mano referencias complejas de `BehaviorAuthoringGraph`; construir/verificar el grafo con las acciones C# compiladas en Unity Editor o validar integridad al abrir el grafo. |
| Transiciones rotas en `AlmaMula.controller` reproduciendo `Grito` en loop | Medio | Corregir explícitamente `AlmaMula.controller` (condición `Grito`, `CanTransitionToSelf = false`) y verificar en PlayMode. |
| Regresión en `003-proyectiles-reutilizables` al añadir `Lanzar(Vector2)` | Alto | Mantener `Lanzar()` intacto delegando a la sobrecarga y re-ejecutar `ValidadorProyectilesPlayMode`. |
| Ping-pong entre `BuscarYPosicionarObjetivoAction` y `ReposicionarDeObjetivoAction` | Medio | Asegurar separación de umbrales (`RangoMinimo < DistanciaSeguraReposicion <= RangoDeseado`) + cooldown obligatorio al finalizar reposicionamiento. |
| Tag `"Player"` no asignado en escena de prueba o entidad de Juancito | Medio | Documentar y verificar tag `"Player"` en `PruebaAlmaMula.unity` y validar manejo seguro cuando el tag no está presente. |

### 15. Verification Strategy

- **Regresión Spec 003:** Abrir `PruebaProyectiles.unity` y verificar que `ValidadorProyectilesPlayMode` sigue reportando todos los casos PASS tras agregar `Lanzar(Vector2)`.
- **Validación automatizada en PlayMode (`PruebaAlmaMula.unity` + `ValidadorAlmaMulaPlayMode.cs`):**
  1. Búsqueda por tag `"Player"` y comportamiento seguro si el objetivo no existe o es destruido.
  2. Movimiento con prioridad de alineación vertical y respeto de `RangoDeseado` + orientación visual.
  3. Reposicionamiento: pausa previa, retirada en dirección opuesta, corte por distancia segura, corte por obstáculo y respeto de cooldown.
  4. Disparo horizontal a izquierda y derecha reutilizando `LanzadorProyectiles`, verificando daño vía `IDamageable` y espejado de `puntoSalida`.
  5. Embestida: telegrafía, carga recta, daño único por entidad (incluso con múltiples colliders), corte ante obstáculo, recuperación y cooldown.
  6. Muerte limpia vía `SaludEnemigo.RecibirDano`: detención inmediata del agente y cero errores/daños posteriores.
  7. Reutilización: instanciar un segundo GameObject genérico (no Alma Mula) ejecutando las acciones configuradas con otro tag/parámetros.
- **Verificación en Editor / Manual:** Compilación limpia sin errores `CS0xxx`, inspección del grafo `AlmaMula.asset` sin nodos/referencias rotas, y prueba jugable de `AlmaMula.prefab` contra Juancito.

### 16. Implementation FAQ

**Q:** ¿Se puede usar cualquiera de las 4 acciones en otro enemigo sin `AlmaMula.asset`?  
**A:** Sí. Las 4 acciones y 3 condiciones viven en `Assets/Features/Enemies/Behavior/` y no tienen ninguna referencia a Alma Mula ni a su prefab.

**Q:** ¿Qué pasa si un enemigo futuro quiere usar `BuscarYPosicionarObjetivoAction` para acercarse cuerpo a cuerpo sin priorizar el eje Y?  
**A:** Solo configura `PriorizarAlineacionVertical = false` y un `RangoDeseado` pequeño (ej. `1.2f`) en el nodo del Behavior Graph.

**Q:** ¿Cómo se evita que `LanzadorProyectiles` rompa las pruebas de la Spec 003?  
**A:** `Lanzar()` conserva su firma y sigue lanzando con la `direccion` serializada en el Inspector; `DispararProyectilAction` usa la nueva sobrecarga `Lanzar(Vector2)` sin modificar el campo serializado del lanzador.

**Q:** ¿La embestida usa colisiones físicas `OnCollisionEnter2D` o detección activa `OverlapCircleAll`?  
**A:** Usa `Physics2D.OverlapCircleAll` durante la fase activa de carga (coherente con `CombateJugador`) y un `HashSet<IDamageable>` por embestida, evitando depender de callbacks físicos que podrían dispararse fuera de la embestida o repetirse en múltiples colliders.
