# Feature: Luz Mala (asset) y lacayos espectrales

> Plan: @../../PLAN.md
> Status: Approved
> Source Idea: @../../ideas/004-luz-mala-y-lacayos-espectrales.md

## 1. Overview

Este feature agrega dos entregables complementarios del frente sobrenatural:

1. **Luz Mala:** sprite animado **narrativo/visual** —una bola de luz flotante que irradia energía espectral— destinado a escenas y diálogos. No es un enemigo combatible ni tiene lógica de invocación en esta entrega.
2. **Espectro (lacayo espectral):** un enemigo simple reutilizable con **dos variantes de comportamiento** sobre el mismo sprite base: cuerpo a cuerpo (se acerca y golpea) y proyectil (mantiene distancia y dispara proyectiles espirituales). Ambas variantes comparten identidad visual (recolor + detalle distintivo en la de proyectil) y animaciones espectrales de aparición y desvanecimiento.

El alcance reutiliza el ecosistema ya existente de enemigos (`ControladorEnemigo2D`, `SaludEnemigo`/`IDamageable`), proyectiles (`LanzadorProyectiles`, Spec 003) y acciones atómicas de Unity Behavior (Spec 004), agregando **una única acción nueva** (ataque cuerpo a cuerpo) y un helper de aparición espectral.

## 2. Player Experience (WHAT)

### User Stories

#### US-001: Presencia amenazante de la Luz Mala sin combatirla

**Como** jugador  
**Quiero** ver a la Luz Mala como una bola de luz flotante que irradia energía espectral en escenas y diálogos  
**Para** sentir el folclore argentino y anticipar la amenaza sin poder luchar contra ella todavía.

**Criterios de aceptación:**

- [ ] La Luz Mala se muestra como un sprite animado flotante con aura/radiación espectral, sin collider, salud, IA ni capacidad de daño.
- [ ] La animación de la Luz Mala se reproduce en loop (flotación + pulso de aura) sin errores de consola.

#### US-002: Enfrentar espectros cuerpo a cuerpo

**Como** jugador  
**Quiero** que los espectros melee se acerquen y me golpeen con un ataque claro y telegrafiado  
**Para** sentir presión de oleada cercana que puedo leer y castigar.

**Criterios de aceptación:**

- [ ] El espectro melee persigue al jugador (mirando hacia él) y se detiene en rango de ataque sin empujar ni oscilar.
- [ ] Al entrar en rango ejecuta un golpe cuerpo a cuerpo con una telegrafía breve, aplicando daño vía `IDamageable` como máximo una vez por golpe.
- [ ] El simple contacto físico no causa daño (coherente con la regla "sin daño pasivo por colisión" del proyecto).

#### US-003: Enfrentar espectros que lanzan proyectiles

**Como** jugador  
**Quiero** que los espectros de proyectil mantengan distancia y disparen proyectiles espirituales en horizontal  
**Para** poder esquivarlos en el eje vertical y priorizarlos como amenaza a distancia.

**Criterios de aceptación:**

- [ ] El espectro de proyectil busca alinearse verticalmente y mantener una distancia media, girando hacia el jugador.
- [ ] Dispara proyectiles espirituales en horizontal hacia el lado del jugador reutilizando `LanzadorProyectiles` (Spec 003), respetando daño por `IDamageable`, tags autorizados, exclusión del propio emisor y pool.
- [ ] El disparo respeta un cooldown configurable para dejar ventana de respuesta.

#### US-004: Leer la oleada y ver el ciclo espectral

**Como** jugador  
**Quiero** distinguir de un vistazo el espectro melee del de proyectil y verlos aparecer/desvanecer como almas invocadas  
**Para** leer la oleada y sentir coherencia con el lore.

**Criterios de aceptación:**

- [ ] Las dos variantes comparten diseño corporal base pero se distinguen por recolor y por un detalle distintivo (orbe/runa) en la variante de proyectil; sus poses de ataque son diferentes.
- [ ] El espectro aparece con un desvanecimiento de entrada (fade-in) y, al morir, se desvanece (fade-out) y deja de actuar sin daño residual ni errores.

### Functional Requirements

#### FR-001: Espectro base con salud, orientación y muerte limpia — Must Have

THE SYSTEM SHALL entregar al espectro como entidad configurada con `SaludEnemigo` (`IDamageable`) y `ControladorEnemigo2D` (orientación `flipX` + espejado de punto de salida, detección de obstáculos, cooldowns por clave y puente de Animator/SFX).

WHEN la salud del espectro llega a cero  
THE SYSTEM SHALL detener de inmediato su Behavior Graph, movimiento y nuevos ataques, y reproducir el desvanecimiento espectral (fade-out) provisto por `SaludEnemigo`  
SO THAT no dañe al jugador ni genere excepciones durante su muerte (los proyectiles ya lanzados continúan según Spec 003).

#### FR-002: Variante cuerpo a cuerpo — Must Have

WHEN el espectro melee está activo con un objetivo válido  
THE SYSTEM SHALL perseguirlo hasta el rango de ataque (reutilizando `BuscarYPosicionarObjetivoAction` con `PriorizarAlineacionVertical = false`) y, dentro del rango, ejecutar un ataque cuerpo a cuerpo mediante una acción atómica reutilizable  
SO THAT el enemigo simple presione de cerca sin daño pasivo por contacto.

WHEN el ataque melee se ejecuta  
THE SYSTEM SHALL realizar una telegrafía breve, aplicar el daño configurado a cada objetivo válido (`IDamageable` con el tag autorizado) como máximo una vez por golpe mediante detección de área cercana, y finalizar con una recuperación breve y cooldown  
SO THAT el golpe sea legible y justo.

#### FR-003: Variante de proyectil — Must Have

WHEN el espectro de proyectil está activo con un objetivo válido  
THE SYSTEM SHALL mantener distancia alineándose verticalmente (reutilizando `BuscarYPosicionarObjetivoAction` con `PriorizarAlineacionVertical = true`), retirarse mediante `ReposicionarDeObjetivoAction` cuando el objetivo esté demasiado cerca y disparar en horizontal reutilizando `DispararProyectilAction` sobre `LanzadorProyectiles`
SO THAT el proyectil respete las reglas de daño, tags, exclusión del emisor y pool de la Spec 003 sin duplicar lógica.

#### FR-004: Distinción visual entre variantes — Must Have

THE SYSTEM SHALL representar ambas variantes con el mismo sprite base, distinguiéndolas por **recolor de paleta** y un **detalle distintivo** (orbe/runa flotante) en la variante de proyectil  
SO THAT el jugador las lea de un vistazo en medio de la oleada.

#### FR-005: Animación espectral de aparición y desvanecimiento — Must Have

WHEN el espectro aparece en escena  
THE SYSTEM SHALL reproducir un desvanecimiento de entrada (fade-in de opacidad 0 → 1) mediante un helper de aparición  
SO THAT se perciba como un alma invocada.

WHEN el espectro muere  
THE SYSTEM SHALL reutilizar el desvanecimiento de salida (fade-out) de `SaludEnemigo`  
SO THAT la muerte se lea como una disolución espectral sin arte nuevo ni píxeles semitransparentes en textura.

#### FR-006: Luz Mala como asset animado narrativo/visual — Must Have

THE SYSTEM SHALL entregar a la Luz Mala como un sprite animado flotante (bola de luz con aura espectral) sin componentes de combate (sin `IDamageable`, sin IA, sin `LanzadorProyectiles`)  
SO THAT pueda usarse en escenas y diálogos como presencia narrativa.

#### FR-007: Audio opcional con degradación segura — Should Have

IF se asignan clips de audio (golpe melee, disparo de proyectil, aparición)  
THE SYSTEM SHALL reproducirlos vía `AudioManager`; si faltan referencias de audio o Animator  
THE SYSTEM SHALL continuar ejecutando la IA sin errores que interrumpan la escena.

#### FR-008: Feedback de daño — Should Have

WHEN el espectro recibe daño  
THE SYSTEM SHALL mostrar el flash rojo y tambaleo provistos por `SaludEnemigo` (y, si existe y está cableado, una animación de `Hurt`)

SO THAT el impacto se perciba de inmediato.

### Non-Functional Requirements

#### NFR-001: Legibilidad de combate (Game Feel — `P-003`)

- El golpe melee debe incluir telegrafía perceptible (~0.25–0.35 s) y recuperación, para ventanas justas de esquive.
- La orientación visual y el punto de salida del proyectil deben ser coherentes con el lado al que ataca.

#### NFR-002: Rendimiento en oleada

- Soportar múltiples espectros simultáneos en pantalla sin errores; los proyectiles se gestionan con el pool existente de `LanzadorProyectiles`.
- Sin logs de error por frame; los avisos solo ante configuración inválida.

#### NFR-003: Modularidad y reuso (`P-004`, `P-007`)

- El ataque melee debe quedar como acción atómica de Unity Behavior reutilizable por otros enemigos, sin acoplarse al espectro.
- Todos los sprites nuevos cumplen densidad uniforme (`Filter Mode: Point`, `localScale = (1, 1, 1)`, PPU canónico, volteo por `flipX`).

### Out of Scope

- Luz Mala como enemigo combatible/derrotable y su IA de invocación de lacayos (futuro).
- Lógica de spawn automático de espectros por la Luz Mala en gameplay: los lacayos se colocan por diseño de nivel.
- Embestida en los espectros y retirada del espectro melee. La variante de proyectil sí reutiliza la retirada existente cuando el objetivo está demasiado cerca (`D-013`).
- Proyectiles diagonales o teledirigidos.
- Patrones por fases de salud.
- Producción de audio nuevo (solo cablear clips opcionales si existen).
- Animación de muerte por frames de Aseprite (la muerte usa el fade-out por código de `SaludEnemigo`).

### Decisions

#### D-001: Behavior Graphs compuestos + una acción atómica nueva

**Decision:** Componer cada variante como un Behavior Graph que reutiliza `BuscarYPosicionarObjetivoAction`, `DispararProyectilAction` y `ObjetivoEnRangoCondition`; la variante de proyectil también reutiliza `ReposicionarDeObjetivoAction` para retirarse. Se agrega una única acción nueva `AtacarCuerpoACuerpoAction` para el melee.

**Reason:** Maximiza el reuso del ecosistema existente (Spec 004) y mantiene a los espectros como enemigos simples y consistentes, sin inventar un script monolítico nuevo.  
**Source:** Dirección A confirmada en `/sdd-game-idea`.  
**Impacts:** US-002, US-003, FR-002, FR-003, NFR-003, tasks T4–T6.

#### D-002: Muerte espectral = fade-out de `SaludEnemigo` (sin clip Death nuevo)

**Decision:** El desvanecimiento de muerte reutiliza el `EfectoMuerte` de `SaludEnemigo` (fade-out de opacidad por código), en lugar de dibujar un tag `Death` en Aseprite.  
**Reason:** `SaludEnemigo` ya desactiva el Animator al morir y hace el fade por código; un clip `Death` no se reproduciría. Además evita píxeles semitransparentes en textura (`P-007`).  
**Source:** Q de exploración "spawn y muerte espectral".  
**Impacts:** FR-005, US-004, Out of Scope.

#### D-003: Aparición espectral = fade-in por código (helper `AparicionEspectro`)

**Decision:** El aparecer se resuelve con un helper que hace tween de `SpriteRenderer.color.a` de 0 → 1, en lugar de un tag `Spawn` con frames semitransparentes.  
**Reason:** Consistente con el fade-out de muerte, sin píxeles semitransparentes ni escalas, y no bloquea el inicio de la IA.  
**Source:** Q de exploración "spawn y muerte espectral".  
**Impacts:** FR-005, US-004, task T5.

#### D-004: Melee = golpe con telegrafía breve y daño único, sin daño por contacto

**Decision:** `AtacarCuerpoACuerpoAction` hace telegrafía → detección de área cercana (`OverlapCircleAll`) aplicando `IDamageable.RecibirDano` una vez por objetivo → recuperación + cooldown.  
**Reason:** Cumple la regla del proyecto "sin daño pasivo por colisión" y el principio `P-003`.  
**Source:** conventions.md (daño) + Q de exploración.  
**Impacts:** FR-002, NFR-001, task T4.

#### D-005: Proyectil = `DispararProyectilAction` horizontal reutilizada

**Decision:** La variante de proyectil usa `DispararProyectilAction` (que ya dispara en horizontal hacia el lado del objetivo vía `LanzadorProyectiles.Lanzar(Vector2)`), sin cambios a Spec 003.  
**Reason:** La Spec 004 ya implementó la sobrecarga `Lanzar(Vector2)` y la acción; reutilizarla evita duplicar lógica y riesgo de regresión.  
**Source:** lectura directa de `LanzadorProyectiles.cs` y `DispararProyectilAction.cs`.  
**Impacts:** FR-003, US-003, task T6.

#### D-006: Distinción por recolor + detalle, escala compartida

**Decision:** La referencia de escala es `64x64`, ampliable cuando una pose lo requiera; variante melee con paleta fría (espectral azul/violeta), variante de proyectil con paleta cálida (ámbar/verde) + un orbe/runa flotante detrás del personaje.

**Reason:** Legibilidad inmediata en oleada sin duplicar la silueta ni romper densidad.  
**Source:** Q de exploración "distinción visual".  
**Impacts:** FR-004, US-004, tasks T1–T2.

#### D-007: Luz Mala como asset puro (sin componentes de combate)

**Decision:** La Luz Mala es solo `SpriteRenderer` + `Animator` (loop de flotación/aura), con pivote central por ser un orbe flotante; no lleva collider, salud ni IA.  
**Reason:** Es un asset para escenas/diálogos en esta entrega; el enemigo combatible queda postergado.  
**Source:** Q de exploración "rol de la Luz Mala" (Solo asset narrativo/visual).  
**Impacts:** FR-006, US-001, task T7.

#### D-008: Arte base asistido por difusión con gate de aprobación y limpieza Aseprite

**Decision:** Para los sprites de esta feature (Espectro melee, EspectroProyectil y LuzMala), se permite generar el concepto/arte base con difusión (Nano Banana, GPT o similar), seguido de un **gate de aprobación explícita del usuario** sobre el concepto. La adaptación puede producir primero PNG de trabajo a resolución nativa; el acabado final se conserva en Aseprite. Las salidas crudas de difusión se mantienen **fuera de `Assets/`**.

**Reason:** El usuario solicitó incorporar este flujo híbrido al diseño de sprites; agiliza la exploración de conceptos manteniendo el control de calidad final en Aseprite.  
**Source:** Instrucción directa del usuario (cambio solicitado sobre esta spec).  
**Impacts:** FR-004, FR-006, tareas T1–T3, §3.6.  
**Note:** Extiende el alcance de `P-006` (que hoy habilita difusión para retratos close-up e ilustraciones de UI) a sprites de gameplay; se recomienda reflejarlo en `.ai/steering/principles.md` y `.ai/steering/art-pipeline.md` en una actualización de steering aparte.

#### D-009: PNG nativos primero; maestros Aseprite con gate humano

**Decision:** Producir las poses y animaciones como PNG de trabajo a densidad nativa, con lienzo adecuado a cada pose y con orden y duraciones documentados. Tras aprobar cada PNG base, generar sus frames; luego T9 ensamblará los tres maestros `.aseprite` y requerirá validación humana explícita antes de la integración.

**Reason:** El MCP de Aseprite no está disponible de forma fiable y no debe bloquear la preparación del arte.

**Verification:** Conservar los controles de arte y animación; usar MCP cuando esté disponible o registrar comprobaciones manuales/equivalentes cuando no lo esté. La aprobación visual no reemplaza la verificación técnica ni la importación posterior en Unity.

**Source:** Instrucción directa del usuario.

**Impacts:** T1–T3, T6–T7, T9, §§3.6 y 3.9.

#### D-010: Gestos de ataque diferenciados

**Decision:** El melee levanta una garra y avanza visualmente hacia el enemigo durante el rasguño, incluso fuera del cuadrado de referencia, sin escalar el personaje. La variante de proyectil termina su animación con ambos brazos extendidos, siguiendo la imagen de referencia aceptada por el usuario, y con el orbe detrás. El proyectil no se dibuja en los frames: se agrega en Unity. El orbe es un distintivo del personaje, no el proyectil lanzado.

**Reason:** El usuario solicitó ataques más expresivos y diferenciados sin deformar brazos ni manos.

**Impacts:** FR-004, T1–T2 y §3.6. El diseño corporal y las poses `Idle`/`Walk` siguen compartidos; `Attack` usa poses específicas por variante.

#### D-011: Lienzo ampliable sin cambiar la densidad

**Decision:** `64x64` es una referencia para las proporciones del diseño base, no un límite estricto para las poses. Ampliar el lienzo cuando un ataque, brazo o aura lo necesite sin reducir, estirar ni reescalar el personaje; conservar PPU y densidad de píxeles.

**Assembly:** Un archivo `.aseprite` tiene un lienzo común para todos sus frames. Al ensamblar PNG de distintos tamaños, usar un lienzo que contenga todas las poses, completar con transparencia y documentar los offsets para conservar el mismo anclaje corporal y pivote entre frames. Verificar después la alineación en Unity.

**Source:** Aclaración directa del usuario.

**Impacts:** D-006, D-009, T1–T3, T9 y §3.6.

#### D-012: Integración funcional antes del arte final

**Decision:** Preparar scripts, behaviors, prefabs y pruebas sin esperar los maestros `.aseprite`, usando referencias visuales provisionales cuando sean necesarias. La creación de los maestros, su gate humano y la validación de sprites y animaciones en Unity permanecen pendientes.

**Source:** Instrucción directa del usuario.

**Impacts:** T4–T9. El gate de T9 sigue siendo obligatorio antes de dar por finalizada la integración visual.

#### D-013: Retirada del espectro de proyectil

**Decision:** Si el objetivo entra en el rango mínimo, la variante de proyectil reutiliza `ReposicionarDeObjetivoAction` para alejarse cuando sea posible. La retirada está sujeta a obstáculos y cooldown; no se agrega al melee.

**Reason:** El usuario confirmó que el lanzador debe retroceder al acercarse el jugador, resolviendo la discrepancia entre FR-003 y la exclusión anterior.

**Impacts:** FR-003, T6 y T8.

#### D-014: Fade de muerte desde el alpha actual

**Decision:** Corregir `SaludEnemigo` para que el flash conserve el alpha vigente y el fade-out comience desde ese valor, sin restaurar una opacidad obsoleta al terminar el flash.

**Reason:** El usuario autorizó modificar el componente compartido y probar regresiones; morir durante el fade-in no debe producir un salto a opaco.

**Impacts:** FR-005 y T10; probar también enemigos existentes.

### Questions

#### Q-001: ¿Ataque melee como acción atómica o script liviano?
- **Status:** answered
- **Resolution:** Acción atómica reutilizable `AtacarCuerpoACuerpoAction` (`D-001`, `D-004`).

#### Q-002: ¿Cómo se anima el aparecer/morir sin píxeles semitransparentes?
- **Status:** answered
- **Resolution:** Fade por código (`D-002`, `D-003`); sin tags `Spawn`/`Death` en Aseprite.

### Glossary

- **Espectro / lacayo espectral:** enemigo simple con forma de espíritu invocado, en dos variantes (melee y proyectil).
- **Luz Mala:** manifestación luminosa del folclore argentino; aquí, asset narrativo/visual flotante.
- **Fade-in / fade-out espectral:** transición de opacidad por código que simula aparición/desvanecimiento de un alma.
- **Alineación vertical:** cercanía en Y entre enemigo y objetivo, necesaria para disparar en horizontal.
- **Acción atómica:** acción autocontenida de Unity Behavior, reutilizable por parámetros.

## 3. Technical Design (HOW)

### 3.1 Summary

Los espectros se ensamblan como prefabs de composición (`ControladorEnemigo2D` + `SaludEnemigo` + `Rigidbody2D`/`Collider2D` + `BehaviorGraphAgent` + `Animator`; la variante de proyectil añade `LanzadorProyectiles`). Cada variante usa su propio Behavior Graph:

- **Melee:** `Selector[ ObjetivoEnRangoCondition → AtacarCuerpoACuerpoAction ; BuscarYPosicionarObjetivoAction ]` (persigue con `PriorizarAlineacionVertical = false` y `RangoDeseado` corto).
- **Proyectil:** selector con reevaluación de prioridades: si el objetivo está dentro del rango mínimo y la retirada está disponible → `ReposicionarDeObjetivoAction`; si está alineado, en rango y el disparo está disponible → `DispararProyectilAction`; en otro caso → `BuscarYPosicionarObjetivoAction` con `PriorizarAlineacionVertical = true`. Las guardas compuestas deben exigir todas sus condiciones.

Se agrega **una** acción atómica nueva (`AtacarCuerpoACuerpoAction`) en la carpeta compartida de enemigos y un helper `AparicionEspectro` (fade-in). No se modifica ningún archivo de Spec 003 ni el `ControladorEnemigo2D` existente.

### 3.2 Requirements Mapping

| Requirement | Design Coverage |
|-------------|-----------------|
| FR-001 | §§3.1, 3.3, 3.4, 3.7, TD-001 |
| FR-002 | §§3.1, 3.3, 3.6, TD-002, TD-004 |
| FR-003 | §§3.1, 3.3, 3.6, TD-005 |
| FR-004 | §§3.4, 3.6, D-006 |
| FR-005 | §§3.1, 3.3, 3.6, TD-002, TD-003 |
| FR-006 | §§3.4, 3.6, TD-006 |
| FR-007 | §§3.3, 3.5, 3.6 |
| FR-008 | §§3.3, 3.6 |
| NFR-001 | §§3.3, 3.6, TD-004 |
| NFR-002 | §§3.1, 3.7, Risks |
| NFR-003 | §§3.3, 3.6, TD-002 |

### 3.3 Component / Scene Structure

```text
Assets/Features/Enemies/
  Behavior/Actions/
    AtacarCuerpoACuerpoAction.cs          # NUEVO — acción atómica reutilizable (melee)
  Espectros/
    Sprites/
      Espectro.aseprite                   # NUEVO — base melee (paleta fría)
      EspectroProyectil.aseprite          # NUEVO — recolor + orbe/runa (paleta cálida)
    Animaciones/
      Espectro.controller                 # NUEVO — AnimatorController compartido
    Scripts/
      AparicionEspectro.cs                # NUEVO — fade-in espectral
    Behavior/
      EspectroMelee.asset                 # NUEVO — grafo variante melee
      EspectroProyectil.asset             # NUEVO — grafo variante proyectil
    Prefabs/
      EspectroMelee.prefab                # NUEVO
      EspectroProyectil.prefab            # NUEVO
    Tests/
      PlayMode/ValidadorEspectroPlayMode.cs  # NUEVO
      Scenes/PruebaEspectro.unity            # NUEVO
  LuzMala/
    Sprites/LuzMala.aseprite              # NUEVO — orbe flotante + aura
    Prefabs/LuzMala.prefab                # NUEVO — asset narrativo (solo render)
```

Se reutilizan sin modificar: `ControladorEnemigo2D`, `SaludEnemigo`, `LanzadorProyectiles`, `Proyectil`, `BuscarYPosicionarObjetivoAction`, `DispararProyectilAction`, `ObjetivoEnRangoCondition`, `ObjetivoAlineadoVerticalmenteCondition`, `AccionDisponibleCondition`, `IDamageable`, `AudioManager`.

### 3.4 Prefabs / Assets

| Asset | Tipo | Notas |
|-------|------|-------|
| `EspectroMelee.prefab` | prefab | `SpriteRenderer` + `Animator` + `Rigidbody2D` (kinemático) + `Collider2D` + `SaludEnemigo` + `ControladorEnemigo2D` + `AparicionEspectro` + `BehaviorGraphAgent` (grafo `EspectroMelee.asset`) |
| `EspectroProyectil.prefab` | prefab | igual al melee + `LanzadorProyectiles` (proyectil espiritual) + `PuntoSalidaProyectil` hijo |
| `LuzMala.prefab` | prefab | solo `SpriteRenderer` + `Animator` (sin collider/salud/IA) |
| `Espectro.controller` | animator | params: `EstaCaminando` (Bool), `Atacar` (Trigger), `Grito` (Trigger) |

### 3.5 Input / Physics / Audio / UI

- **Input:** No aplicable (IA enemiga; el jugador no tiene input en este feature).
- **Physics:** `Rigidbody2D` kinemático + `MovePosition` (patrón de `ControladorEnemigo2D`); detección de obstáculos `CircleCastAll`; golpe melee por `Physics2D.OverlapCircleAll`.
- **Audio:** `AudioManager.Instance.PlaySFX` con clips opcionales (golpe melee, aparición); el disparo reutiliza `sonidoLanzamiento`/`sonidoImpacto` de `LanzadorProyectiles`.
- **UI:** `SaludEnemigo.barraDeVida` opcional (apagada por defecto para unidades de oleada).

### 3.6 Asset & Animation Contract

**Flujo de arte (ver `D-008`, `D-009` y `D-012`):** concepto aprobado → PNG base a resolución nativa y aprobación visual → PNG por frame con orden y duraciones → ensamblado en `.aseprite` → controles de calidad y **gate humano** → integración visual definitiva en Unity. La integración funcional puede prepararse antes del arte final. Las salidas crudas de difusión, PNG y previews de trabajo quedan fuera de `Assets/` (no se commitean).

#### Espectro (melee y proyectil)

- **Archivo destino:** `Assets/Features/Enemies/Espectros/Sprites/Espectro.aseprite` y `EspectroProyectil.aseprite`
- **Lienzo y proporción:** `64x64` px como referencia del diseño base (Juancito ~52 px; densidad 1:1, mirando a `+X`). Las poses pueden requerir lienzos mayores; conservar la escala y el anclaje del personaje (`D-011`).
- **PPU / Escala en Prefab:** PPU canónico (16) | `Transform.localScale = (1, 1, 1)` | volteo por `SpriteRenderer.flipX`
- **Pivote:** `Bottom Center`
- **Silueta:** espíritu flotante con cuerpo inferior ondulado (cola de espectro, sin piernas definidas)
- **Paleta (máx. ~10 colores):**
  - Melee (fría): contorno violeta oscuro + cuerpo azul/violeta + luz cian
  - Proyectil (cálida): recolor a ámbar/verde + orbe/runa flotante destacado detrás del personaje
- **Tags y Timings:**
  - `Idle`: 4 frames (~220 ms, loop/pingpong)
  - `Walk`: 6 frames (~120 ms, loop)
  - `Attack`: 4–8 frames, once. Melee: anticipación 120–180 ms, strike 50–80 ms y recuperación 100–150 ms; cast: anticipación y extensión hacia la pose final aprobada. Conciliar el ritmo melee con NFR-001 antes de aprobarlo.
- **Gestos de `Attack`:** melee levanta una garra y avanza visualmente para rasgar hacia el enemigo; proyectil termina con ambos brazos extendidos hacia `+X` como en la referencia aprobada, sin dibujar el proyectil en la animación (`D-010`).
- **Parámetros de Animator:** `EstaCaminando` (Bool), `Atacar` (Trigger, melee), `Grito` (Trigger, cast de proyectil)
- **Aparición/muerte:** por código (fade-in `AparicionEspectro`; fade-out `SaludEnemigo`), sin tags `Spawn`/`Death`

#### Luz Mala (asset)

- **Archivo destino:** `Assets/Features/Enemies/LuzMala/Sprites/LuzMala.aseprite`
- **Lienzo y proporción:** `64x64` px como referencia (orbe ~20–28 px + aura irradiante); ampliable sin cambiar la densidad si el aura lo requiere (`D-011`).
- **Pivote:** `Center` (orbe flotante)
- **Paleta (máx. ~10 colores):** núcleo blanco/amarillo + anillos de aura ámbar → violeta
- **Tags y Timings:** `Idle`: 6–8 frames (~150 ms, loop/pingpong) con flotación vertical + pulso de aura

### 3.7 Edge Cases

| Caso | Comportamiento esperado |
|------|-------------------------|
| No hay `GameObject` con tag `Player` en escena | `BuscarYPosicionarObjetivoAction` / `DispararProyectilAction` retornan `Failure` sin lanzar excepciones; el espectro queda quieto. |
| El objetivo es destruido durante el ataque melee o el disparo | Las acciones revalidan la referencia y finalizan de forma segura. |
| El jugador está exactamente sobre el espectro | El melee sigue funcionando por detección de área cercana; el proyectil usa la dirección horizontal vigente sin división por cero. |
| Obstáculo/límite bloquea la persecución | `ControladorEnemigo2D.IntentarMover` detecta el bloqueo y detiene el movimiento sin atravesar límites. |
| Falta `Animator`, `AudioManager` o clip opcional | Se omiten llamadas visuales/sonoras de forma segura sin interrumpir la IA. |
| El espectro muere en mitad de un golpe o disparo | `SaludEnemigo.AlMorir` → `ControladorEnemigo2D` desactiva el `BehaviorGraphAgent` y detiene el cuerpo; los proyectiles en vuelo siguen Spec 003. |
| Muchos espectros disparando a la vez | El pool de `LanzadorProyectiles` gestiona los proyectiles activos; sin logs por frame. |
| `Hurt` no está cableado en el Animator | El flash rojo + tambaleo de `SaludEnemigo` cubre el feedback de daño. |

### 3.8 Technical Decisions

#### TD-001: Reuso de `ControladorEnemigo2D` sin modificarlo

- **Decision:** Los espectros usan el `ControladorEnemigo2D` existente tal cual (orientación, obstáculos, cooldowns, anim/SFX, muerte limpia).
- **Why:** Evita tocar un archivo compartido ya probado y reduce riesgo de regresión.
- **Trade-off:** El melee debe setear su trigger de Animator directamente (no vía un método nuevo del controlador).
- **Alternatives considered:** Añadir `DispararAtaqueMelee()` a `ControladorEnemigo2D` (rechazado por modificar el controlador compartido sin necesidad).

#### TD-002: Nueva acción atómica `AtacarCuerpoACuerpoAction`

- **Decision:** Implementar el golpe melee como `Unity.Behavior.Action` reutilizable en `Assets/Features/Enemies/Behavior/Actions/`, con fases telegrafía → golpe (daño único por `HashSet<IDamageable>`) → recuperación, y cooldown por clave (default `"Melee"`).
- **Why:** Consistente con el kit atómico de Spec 004 y reutilizable por futuros enemigos melee.
- **Trade-off:** Requiere un nodo nuevo en el grafo y su validación PlayMode.
- **Alternatives considered:** Script monolítico por espectro (rechazado por `P-004` y por duplicar lógica).

#### TD-003: `AparicionEspectro` (fade-in) como helper liviano

- **Decision:** Componente que hace tween de `SpriteRenderer.color.a` de 0 → 1 en `OnEnable` (duración configurable, ~0.4 s), sin desactivar la IA.
- **Why:** Consistente con el fade-out de `SaludEnemigo` y sin píxeles semitransparentes en textura (`P-007`).
- **Trade-off:** La IA puede empezar durante el fade-in (aceptable para una unidad de oleada).
- **Alternatives considered:** Tag `Spawn` en Aseprite con frames semitransparentes (rechazado por la regla de cero halos).

#### TD-004: Golpe melee por `OverlapCircleAll` + `HashSet<IDamageable>`

- **Decision:** En la fase de golpe se consulta `Physics2D.OverlapCircleAll` en un radio corto frente al espectro, se resuelve el `IDamageable` más cercano en la jerarquía padre (excluyendo la propia), se valida el tag autorizado y se aplica `RecibirDano` una sola vez por objetivo.
- **Why:** Coherente con `EmbestirObjetivoAction` (Spec 004) y `CombateJugador`; evita daño repetido por múltiples colliders.
- **Trade-off:** Detección activa por tick (no callbacks de colisión).

#### TD-005: Proyectil espiritual = `LanzadorProyectiles` con prefab de proyectil propio

- **Decision:** La variante de proyectil reutiliza `LanzadorProyectiles` apuntando a un prefab de proyectil espiritual (o al `ProyectilPlaceholder` como base), con `tagsPermitidos = ["Player"]` y daño bajo.
- **Why:** Reutiliza pool, daño `IDamageable`, filtros y SFX existentes sin cambios.
- **Trade-off:** El proyectil espiritual es visualmente igual al placeholder hasta que se dibuje uno propio (Could Have).

#### TD-006: Luz Mala sin componentes de combate

- **Decision:** `LuzMala.prefab` contiene solo `SpriteRenderer` + `Animator` (loop `Idle`), sin `Collider2D`, `IDamageable`, IA ni `LanzadorProyectiles`.
- **Why:** Es un asset narrativo en esta entrega (`D-007`).
- **Trade-off:** No puede invocar ni recibir daño todavía (fuera de alcance).

### 3.9 Verification Strategy

- **Proyecto (tech-stack.md):** Compilación limpia en Unity Editor sin errores `CS0xxx`; PlayMode en `PruebaEspectro.unity` sin errores de consola.
- **Validación PlayMode (`ValidadorEspectroPlayMode.cs` + `PruebaEspectro.unity`):**
  1. Melee persigue, se orienta y golpea una sola vez por golpe con daño vía `IDamageable`; sin daño por contacto pasivo.
  2. Proyectil mantiene distancia, se alinea verticalmente y dispara proyectiles que dañan vía `IDamageable` respetando pool y cooldown.
  3. Aparición: opacidad sube de 0 a 1; muerte: fade-out y detención de IA sin daño residual ni errores.
  4. Distinción visual: recolor + detalle presentes en la variante de proyectil.
  5. Reuso: un segundo GameObject genérico ejecuta `AtacarCuerpoACuerpoAction` con otros parámetros.
- **Auditoría de arte (art-pipeline.md, PowerShell solo-lectura):** verificar `spritePixelsToUnits`/`filterMode` de los nuevos `.aseprite.meta` y `localScale = (1, 1, 1)` en los prefabs nuevos.
- **Quality Gates de arte:** verificar cada PNG y cada `.aseprite` nuevo; usar `view_sprite`, `get_color_stats`, `lint_sprite`, `audit_animation`, `get_bounds`/`compare_frames` con MCP cuando esté disponible o registrar controles manuales/equivalentes cuando no lo esté. El gate humano de T9 sigue pendiente hasta revisar explícitamente los maestros.
- **Regresión Spec 003:** abrir `PruebaProyectiles.unity` y confirmar que `ValidadorProyectilesPlayMode` sigue en PASS (no se modifican archivos de Spec 003).

### 3.10 Risks

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| Cablear los Behavior Graphs `.asset` a mano fuera de Unity | Alto | Construir/verificar los grafos en Unity Editor tras compilar la acción C# (igual que Spec 004). |
| `AtacarCuerpoACuerpoAction` dispara el Animator con un parámetro inexistente | Medio | Cachear la existencia del trigger y degradar con warning, como hace `ControladorEnemigo2D`. |
| El melee oscila entre "en rango" y "fuera de rango" | Medio | `RangoDeseado` corto + tolerancia + cooldown del golpe para evitar golpes en bucle. |
| Proyectil espiritual reutiliza el placeholder sin identidad visual | Bajo | Marcar el proyectil espiritual propio como Could Have. |
| Regresión en Spec 003 | Bajo | No se modifica `LanzadorProyectiles` ni `Proyectil`; re-ejecutar `ValidadorProyectilesPlayMode`. |

### 3.11 Implementation FAQ

**Q:** ¿Por qué no se dibuja una animación `Death` para el espectro?  
**A:** `SaludEnemigo` desactiva el Animator al morir y hace un fade-out por código; un clip `Death` no se reproduciría. El fade-out ya cubre la "muerte espectral".

**Q:** ¿Se puede usar la variante melee como enemigo genérico en otro proyecto/feature?  
**A:** Sí. `AtacarCuerpoACuerpoAction` vive en `Assets/Features/Enemies/Behavior/Actions/` y solo depende de `ControladorEnemigo2D` y `IDamageable`; si se usa sin controlador, degrada moviendo por `Transform`.

**Q:** ¿La variante de proyectil necesita código nuevo de disparo?  
**A:** No. Reutiliza `DispararProyectilAction` sobre `LanzadorProyectiles` (que ya soporta `Lanzar(Vector2)`), cableando `tagsPermitidos = ["Player"]`.

**Q:** ¿Cómo se distingue la variante de proyectil?  
**A:** Recolor de paleta (cálida) + un orbe/runa flotante dibujado en su `.aseprite`, sobre la misma silueta base.
