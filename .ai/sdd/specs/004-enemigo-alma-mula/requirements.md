# Feature: Enemigo Alma Mula y comportamientos reutilizables en Unity Behavior

> Status: Approved
> Source: [Idea: enemigo Alma Mula](../../ideas/003-enemigo-alma-mula.md); [Plan de producto, F10](../../PLAN.md); [Spec 003: Proyectiles reutilizables](../003-proyectiles-reutilizables/requirements.md)

## Overview

Este feature entrega al enemigo **Alma Mula** listo para jugar y probar en escena dentro de `Assets/Features/Enemies/AlmaMula/`, gobernado por su Behavior Graph (`AlmaMula.asset`), y establece un conjunto de **4 comportamientos atómicos reutilizables** para enemigos en Unity Behavior: movimiento con rango y prioridad de alineación vertical, reposicionamiento/retirada, disparo de proyectil reutilizando `LanzadorProyectiles` (Spec 003) y embestida direccional telegrafiada.

El alcance cubre el prefab y la IA reactiva de Alma Mula, su integración con salud (`SaludEnemigo` / `IDamageable`), la reutilización del sistema de proyectiles y la conexión con las animaciones existentes (`Iddle`, `Caminando`, `Grito`) y audio opcional. La arena cerrada de Plaza Brown y la narrativa del nivel quedan fuera de esta entrega.

## Business Context

Actualmente el juego solo dispone de un enemigo básico que persigue en línea recta, insuficiente para sostener el ritmo y la identidad de un mini-jefe del folclore argentino como Alma Mula. Además, construir sus comportamientos como acciones atómicas reutilizables en Unity Behavior evita duplicar lógica de IA al desarrollar futuros enemigos (como Segundo u otros rivales de Adrogué).

**Señales de éxito:**

- Alma Mula ofrece en escena un combate legible y dinámico: busca alinearse verticalmente respetando su rango, dispara en horizontal hacia el lado del jugador, embiste tras una telegrafía clara y se reposiciona si el jugador se acerca demasiado.
- Cualquier diseñador o desarrollador puede reutilizar cualquiera de los 4 comportamientos en otro enemigo cambiando únicamente sus parámetros de configuración, sin acoplarse a Alma Mula.
- La integración con `LanzadorProyectiles` mantiene intacto el funcionamiento y la validación independiente de la Spec 003.

## User Stories

### US-001: Componer enemigos con comportamientos atómicos reutilizables

**Como** diseñador o desarrollador de gameplay  
**Quiero** contar con 4 comportamientos independientes y configurables en Unity Behavior (movimiento con rango/alineación, reposicionamiento, disparo y embestida)  
**Para** armar a Alma Mula y futuros enemigos combinando únicamente las acciones que cada uno necesite, sin reescribir IA desde cero.

**Criterios de aceptación:**

- [ ] Cada uno de los 4 comportamientos puede agregarse y configurarse de forma independiente en un Behavior Graph sin requerir el prefab ni el grafo específico de Alma Mula.
- [ ] El objetivo se selecciona mediante una variable de tag configurable cuyo valor por defecto es `"Player"`.
- [ ] El comportamiento de movimiento permite configurar el rango deseado respecto al objetivo y priorizar la alineación vertical frente al acercamiento horizontal completo.
- [ ] Un comportamiento sin objetivo presente en escena (o si el objetivo es destruido) finaliza o espera de forma segura sin generar errores en consola.

### US-002: Enfrentar a Alma Mula con movimiento táctico y reposicionamiento

**Como** jugador  
**Quiero** que Alma Mula busque alinearse conmigo manteniendo su distancia y se reposicione si me acerco demasiado  
**Para** sentir un enfrentamiento táctico y dinámico propio de un Beat 'em up 2D en lugar de una persecución lineal.

**Criterios de aceptación:**

- [ ] Cuando el objetivo está fuera de alineación vertical o fuera del rango deseado, Alma Mula se desplaza priorizando alinearse en el eje vertical mientras respeta el rango configurado y gira mirando hacia el objetivo.
- [ ] Cuando el objetivo se acerca por debajo del rango mínimo configurado y el reposicionamiento está disponible, Alma Mula hace una pausa breve y se aleja en dirección opuesta al objetivo.
- [ ] El reposicionamiento termina al recuperar una distancia segura, al vencer su duración máxima o al encontrarse con un obstáculo/límite del escenario, sin quedar trabada ni oscilar de forma repetitiva.

### US-003: Esquivar y responder a los ataques de Alma Mula

**Como** jugador  
**Quiero** enfrentar ataques a distancia y embestidas claras y telegrafiadas  
**Para** poder leer sus patrones, esquivar en el eje vertical y encontrar ventanas justas para contraatacar.

**Criterios de aceptación:**

- [ ] Cuando Alma Mula está alineada dentro del rango de combate, puede disparar un proyectil en dirección horizontal hacia el lado donde mira (izquierda o derecha según el objetivo), reutilizando `LanzadorProyectiles` de la Spec 003.
- [ ] El proyectil disparado respeta las reglas configuradas en `LanzadorProyectiles` (daño por `IDamageable`, tags autorizados, exclusión del propio emisor, entorno y reutilización por pool).
- [ ] Cuando Alma Mula ejecuta una embestida, realiza una telegrafía breve antes de lanzarse en línea recta horizontal hacia el lado donde estaba el objetivo, aplica daño como máximo una vez por embestida a cada objetivo válido que toque y realiza una pausa breve de recuperación al finalizar.
- [ ] Tanto el disparo como la embestida respetan tiempos de enfriamiento (cooldowns) configurables para evitar ataques continuos sin ventana de respuesta.

### US-004: Percibir feedback audiovisual y derrotar a Alma Mula limpiamente

**Como** jugador  
**Quiero** reconocer los estados de Alma Mula mediante sus animaciones/sonidos y poder derrotarla sin comportamientos residuales  
**Para** tener una sensación de combate clara y consistente con el resto del juego.

**Criterios de aceptación:**

- [ ] Alma Mula refleja sus estados principales usando las animaciones ya existentes (`Iddle`, `Caminando`, `Grito`) y permite configurar sonidos opcionales para sus acciones sin requerir assets nuevos.
- [ ] Si falta alguna referencia opcional de animación o sonido, Alma Mula sigue ejecutando su IA y combate sin errores.
- [ ] Alma Mula recibe daño y muere mediante `SaludEnemigo` (`IDamageable`); al morir detiene inmediatamente su IA, movimiento, embestida y nuevos disparos, sin aplicar daño posterior ni arrojar errores en consola.

## Functional Requirements

### FR-001: Selección de objetivo por tag configurable — Must Have

WHEN un comportamiento de enemigo busca o actualiza su objetivo  
THE SYSTEM SHALL localizar un objetivo activo usando la variable de tag configurada (con valor por defecto `"Player"`)  
SO THAT los comportamientos puedan reutilizarse contra distintos objetivos sin depender de referencias fijas en escena.

IF no existe un objetivo activo con ese tag o el objetivo es destruido  
THE SYSTEM SHALL detener el desplazamiento/ataque de forma segura sin producir errores de ejecución.

### FR-002: Comportamiento atómico de movimiento con rango y alineación vertical — Must Have

WHEN el comportamiento de movimiento está activo con un objetivo válido  
THE SYSTEM SHALL desplazar al enemigo hacia el objetivo respetando una variable de rango configurable y orientando su visual hacia el objetivo, permitiendo priorizar la alineación vertical (eje Y) por sobre acercarse por completo en el eje horizontal (eje X)  
SO THAT Alma Mula pueda alinearse para atacar a distancia o embestir y otros enemigos puedan reutilizar el mismo movimiento con distintos rangos o prioridades.

### FR-003: Comportamiento atómico de reposicionamiento — Must Have

WHEN el objetivo se encuentra por debajo de la distancia mínima configurada y el reposicionamiento no está en cooldown  
THE SYSTEM SHALL ejecutar una pausa breve configurable y luego desplazar al enemigo en dirección opuesta al objetivo  
SO THAT el enemigo recupere espacio de combate cuando el jugador se le acerca demasiado.

WHEN el enemigo alcanza la distancia segura configurada, agota la duración máxima de reposicionamiento o encuentra un obstáculo/límite del escenario  
THE SYSTEM SHALL finalizar el reposicionamiento y aplicar su cooldown configurado  
SO THAT el enemigo no quede trabado ni entre en oscilaciones repetitivas.

### FR-004: Comportamiento atómico de disparo reutilizando Spec 003 — Must Have

WHEN el comportamiento de disparo se ejecuta con un objetivo válido y fuera de cooldown  
THE SYSTEM SHALL orientar el disparo en dirección horizontal hacia el lado donde mira el enemigo (izquierda o derecha según la posición del objetivo) y solicitar el lanzamiento mediante `LanzadorProyectiles` (Spec `003-proyectiles-reutilizables`)  
SO THAT Alma Mula y futuros enemigos reutilicen el sistema existente de proyectiles, daño por `IDamageable`, filtros de tags y pool sin duplicar lógica ni romper el contrato de la Spec 003.

### FR-005: Comportamiento atómico de embestida telegrafiada — Must Have

WHEN el comportamiento de embestida se ejecuta con un objetivo válido y fuera de cooldown  
THE SYSTEM SHALL realizar una telegrafía breve configurable, fijar la dirección horizontal hacia el lado del objetivo, desplazarse rápidamente en línea recta hasta completar su distancia/duración configurada o chocar con un obstáculo/límite, y finalizar con una pausa breve de recuperación y cooldown  
SO THAT el jugador pueda anticipar, esquivar y castigar el ataque.

WHEN durante una embestida activa el enemigo hace contacto con una entidad válida distinta de sí misma cuyo tag esté autorizado e implemente `IDamageable`  
THE SYSTEM SHALL aplicar el daño de embestida configurado como máximo una vez por entidad durante esa embestida  
SO THAT una sola carga no produzca múltiples golpes consecutivos sobre el mismo objetivo.

### FR-006: Ciclo reactivo en el Behavior Graph de Alma Mula — Must Have

WHEN Alma Mula está activa en escena con un objetivo válido  
THE SYSTEM SHALL orquestar en `Assets/Features/Enemies/AlmaMula/AlmaMula.asset` (reutilizándolo si ya existe o creándolo si faltase) los 4 comportamientos atómicos en un ciclo reactivo basado en distancia y alineación vertical:

1. Si el objetivo está por debajo del rango mínimo y el reposicionamiento está disponible, ejecutar reposicionamiento.
2. Si el enemigo está alineado verticalmente dentro del rango de combate, ejecutar disparo o embestida según disponibilidad y cooldowns.
3. En caso contrario, ejecutar el comportamiento de movimiento para alinearse verticalmente y acercarse hasta el rango deseado.

SO THAT Alma Mula mantenga un ritmo de combate variado, coherente y reactivo a la posición del jugador.

### FR-007: Integración de salud, muerte limpia y prefab jugable — Must Have

THE SYSTEM SHALL entregar a Alma Mula configurada como entidad jugable en `Assets/Features/Enemies/AlmaMula/` integrada con `SaludEnemigo` (`IDamageable`), lista para colocarse y probarse en una escena 2D.

WHEN la salud de Alma Mula llega a cero  
THE SYSTEM SHALL detener de inmediato su Behavior Graph, movimiento, embestida activa y capacidad de emitir nuevos ataques  
SO THAT no pueda dañar al jugador ni generar excepciones durante su secuencia de muerte (los proyectiles ya lanzados continúan su ciclo según la Spec 003).

### FR-008: Animaciones existentes y audio opcional — Should Have

WHEN Alma Mula cambia entre reposo, movimiento/reposicionamiento y telegrafía/ataque  
THE SYSTEM SHALL activar los estados correspondientes utilizando las animaciones ya existentes (`Iddle`, `Caminando`, `Grito`) y reproducir los sonidos opcionales configurados (si existen)  
SO THAT el jugador reciba feedback visual y sonoro inmediato (`P-003`) sin bloquear la entrega a producción de arte nuevo.

IF no hay clips, Animator o servicio de audio asignado  
THE SYSTEM SHALL continuar ejecutando la IA y el combate sin arrojar errores que interrumpan la escena.

### FR-009: Reutilización independiente de comportamientos — Must Have

THE SYSTEM SHALL permitir utilizar cada uno de los 4 comportamientos atómicos de forma independiente en otros Behavior Graphs de enemigos cambiando únicamente parámetros configurables (tag objetivo, rangos, tolerancias, velocidades, daño y cooldowns)  
SO THAT futuros enemigos puedan heredar y combinar estas acciones sin acoplarse a Alma Mula.

## Non-Functional Requirements

### NFR-001: Estabilidad y prevención de bloqueos u oscilaciones

- Ningún comportamiento debe generar `NullReferenceException` o `MissingReferenceException` si el objetivo no existe, está desactivado o es destruido en mitad de una acción.
- Los umbrales de rango mínimo, rango deseado, tolerancia vertical y cooldowns deben prevenir oscilaciones rápidas ("ping-pong") entre movimiento y reposicionamiento.
- Los desplazamientos de reposicionamiento y embestida deben detenerse limpiamente ante obstáculos/límites del escenario sin quedar bloqueados indefinidamente.

### NFR-002: Claridad de combate (Game Feel — `P-003`)

- La embestida debe incluir telegrafía perceptible y recuperación posterior para garantizar ventanas justas de esquive y contraataque.
- La orientación visual de Alma Mula y el punto de salida de proyectiles deben ser coherentes con el lado al que ataca.

### NFR-003: Modularidad y usabilidad de configuración (`P-004`)

- Los parámetros clave de cada comportamiento (tag objetivo, rango, tolerancia vertical, velocidad, distancias, duraciones, daño y cooldowns) deben ser editables desde el flujo normal de edición de Unity (Blackboard / Inspector) sin modificar código.
- Los assets y scripts específicos de Alma Mula deben vivir bajo `Assets/Features/Enemies/AlmaMula/`, mientras que los comportamientos reutilizables deben residir en una ubicación compartida de enemigos dentro de `Assets/Features/Enemies/` respetando Vertical Slice Architecture.

## Out of Scope

- Arena delimitada de Plaza Brown, cámaras de encierro de combate, diálogos de presentación y condición de victoria de nivel.
- Producción de nuevos sprites, animaciones Aseprite adicionales o nuevos archivos de audio.
- Apuntado diagonal en 360° para los proyectiles de Alma Mula o embestidas teledirigidas que corrijan el eje Y durante la carga.
- Patrones por fases según porcentaje de vida (ej. cambio de comportamiento al 50% de salud).
- Alterar la política de daño de `SaludJugador` o romper el contrato, comportamiento y validación existente de `003-proyectiles-reutilizables`.
- Implementar otros enemigos (como Segundo) más allá de entregar los 4 comportamientos listos para reutilizar.

## Decisions

### D-001: Cuatro comportamientos atómicos independientes

**Decision:** Modelar Movimiento/Alineación, Reposicionamiento, Disparo y Embestida como 4 acciones atómicas independientes en Unity Behavior en lugar de combinar reposicionamiento dentro del movimiento.  
**Reason:** Maximiza la modularidad (`P-004`) y permite que futuros enemigos reutilicen solo las acciones que necesiten.  
**Source:** Selección de Dirección B durante `/sdd-idea` ([003-enemigo-alma-mula.md](../../ideas/003-enemigo-alma-mula.md)).  
**Impacts:** Overview, US-001, FR-002, FR-003, FR-004, FR-005, FR-009.

### D-002: Alcance de enemigo jugable + acciones reutilizables (sin arena de Plaza Brown)

**Decision:** Incluir el prefab jugable de Alma Mula, su Behavior Graph, la integración con `LanzadorProyectiles` y `SaludEnemigo`, y las 4 acciones reutilizables; excluir la arena delimitada y eventos narrativos de Plaza Brown.  
**Reason:** Entrega valor jugable completo y verificable en escena sin acoplarlo al diseño de nivel.  
**Source:** Exploración de alcance en `/sdd-idea`.  
**Impacts:** Overview, FR-006, FR-007, Out of Scope.

### D-003: Orquestación reactiva por distancia y alineación

**Decision:** Alma Mula decide sus acciones de forma reactiva según distancia y alineación vertical (alinearse manteniendo rango; disparar o embestir a distancia media/larga; reposicionarse tras una pausa breve si el jugador se acerca demasiado).  
**Reason:** Genera un combate más vivo y adaptable a los movimientos de Juancito que un patrón fijo rígido.  
**Source:** Exploración de dinámica en `/sdd-idea`.  
**Impacts:** US-002, US-003, FR-006, NFR-001.

### D-004: Disparo horizontal según orientación del enemigo

**Decision:** El comportamiento de disparo lanza proyectiles en dirección horizontal hacia el lado donde mira el enemigo (izquierda o derecha según el objetivo), reutilizando `LanzadorProyectiles` de la Spec 003.  
**Reason:** Da sentido táctico a la alineación vertical previa y ofrece esquive claro en el eje Y típico de un Beat 'em up.  
**Source:** Q-001 (respondida).  
**Impacts:** US-003, FR-004, NFR-002, Out of Scope.

### D-005: Embestida recta horizontal con telegrafía, daño único y recuperación

**Decision:** La embestida incluye aviso breve (telegrafía), carga recta horizontal de distancia/duración configurable aplicando daño una sola vez por objetivo válido, y pausa de recuperación + cooldown.  
**Reason:** Garantiza legibilidad y justicia en el combate (`P-003`) evitando daño repetido en una misma carga.  
**Source:** Q-002 (respondida).  
**Impacts:** US-003, FR-005, NFR-002, Out of Scope.

### D-006: Reposicionamiento en dirección opuesta con límites de seguridad

**Decision:** Tras una pausa breve, el enemigo se aleja en dirección opuesta al objetivo hasta alcanzar una distancia segura, agotar su duración máxima o toparse con un obstáculo/límite, aplicando cooldown al terminar.  
**Reason:** Evita quedar acorralado en un solo eje, impide trabarse contra bordes y previene oscilaciones con el movimiento.  
**Source:** Q-003 (respondida).  
**Impacts:** US-002, FR-003, NFR-001.

### D-007: Reutilización de animaciones existentes y audio opcional

**Decision:** Conectar las animaciones ya presentes (`Iddle`, `Caminando`, `Grito`) y admitir SFX opcionales sin producir arte ni audio nuevos, degradando con gracia si faltan referencias.  
**Reason:** Aporta feedback inmediato (`P-003`) sin bloquear la entrega a producción artística.  
**Source:** Q-004 (respondida).  
**Impacts:** US-004, FR-008, Out of Scope.

## Questions

### Q-001: Dirección del disparo de Alma Mula
- **Status:** answered
- **Resolution:** Disparo horizontal hacia el lado donde mira el enemigo (`D-004`).

### Q-002: Trayectoria, telegrafía y daño de la embestida
- **Status:** answered
- **Resolution:** Telegrafía breve + carga recta horizontal con daño único por embestida + recuperación y cooldown (`D-005`).

### Q-003: Dinámica de reposicionamiento y bordes del escenario
- **Status:** answered
- **Resolution:** Retirada en dirección opuesta al objetivo con distancia segura, duración máxima, corte ante obstáculos y cooldown (`D-006`).

### Q-004: Nivel de integración de animaciones y audio
- **Status:** answered
- **Resolution:** Conectar animaciones existentes (`Iddle`, `Caminando`, `Grito`) y SFX opcionales sin crear arte nuevo (`D-007`).

## Glossary

- **Alineación vertical:** Cercanía entre la coordenada Y del enemigo y la coordenada Y del objetivo dentro de una tolerancia configurable, necesaria para disparar o embestir en horizontal.
- **Rango deseado:** Distancia horizontal aproximada que el enemigo busca mantener respecto al objetivo sin pegarse por completo.
- **Rango mínimo:** Umbral de cercanía por debajo del cual el enemigo considera que el objetivo está demasiado cerca y puede disparar el reposicionamiento.
- **Telegrafía:** Aviso visual/sonoro breve previo a un ataque (como la embestida) que permite al jugador anticiparlo y reaccionar.
- **Comportamiento atómico:** Acción autocontenida de Unity Behavior con una sola responsabilidad configurable por parámetros y reutilizable por múltiples enemigos.
