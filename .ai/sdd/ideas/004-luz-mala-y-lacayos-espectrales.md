# Idea: Luz Mala (asset) y lacayos espectrales

> Status: idea:captured
> Created: 2026-12-19

## Raw Idea

Agregar al juego a la **Luz Mala** como el enemigo más recurrente, cuyo trabajo narrativo es invocar espectros en cantidad para que peleen contra los personajes principales. Se pide:

- Un sprite animado de una **luz flotante**, estilo bola de luz que irradia energía espectral.
- Que la Luz Mala "genere" unos lacayos que aparecen como espectros a pelear.
- La Luz Mala **no hace nada por sí sola**: solo invoca lacayos (y, en esta entrega, ni siquiera eso en gameplay).
- Los **lacayos espectrales** son enemigos simples: espíritus que se acercan a infligir daño cuerpo a cuerpo, y otros que lanzan proyectiles espirituales.
- Se implementan sprites, animaciones y comportamiento para los lacayos; la Luz Mala en sí es **solo un asset para escenas y diálogos**, no un enemigo al que se luche (por ahora).

## Core Fantasy

Una presencia luminosa y malévola del folclore argentino —la **Luz Mala**— flota irradiando energía espectral y, en la ficción, "suelta" almas en pena que asaltan a los héroes en oleadas. El momento a momento es leer el enjambre: distinguir de un vistazo al espectro que se abalanza (melee) del que dispara desde lejos (proyectil), esquivar en el eje vertical, castigar a los que se acercan y limpiar la zona. La Luz Mala queda como amenaza de fondo: presente, inquietante, pero intocable por ahora — prepara el terreno para enfrentarla en una expansión futura.

## Target Players

- **Jugador casual de acción / Beat 'em up 2D:** quiere combate fluido con oleadas legibles y ventanas claras de esquive y contraataque.
- **Entusiasta del folclore argentino:** reconoce la Luz Mala y las "almas en pena" como reinterpretación jugable de la leyenda, coherente con Alma Mula y Segundo.

## Current Alternatives

- **Enemigo básico actual (`Enemigo2D` / `EnemigoBasico`):** persigue en línea recta; no ofrece variedad táctica, ni proyectiles, ni identidad espectral, ni soporte para aparecer en cantidad con lectura clara.
- **Alma Mula (Spec `004`):** mini-jefe con 4 acciones atómicas de Unity Behavior; no es una unidad de oleada masiva ni un "lacayo simple".

## Desired Outcome

- **Luz Mala** como sprite animado (bola de luz flotante con aura/energía espectral) listo para escenas y diálogos, sin lógica de invocación ni de combate.
- **Un único enemigo espectral base** con **dos variantes de comportamiento**: cuerpo a cuerpo (perseguir y golpear) y proyectil (mantener distancia y disparar proyectiles espirituales reutilizando `LanzadorProyectiles`).
- Mismo sprite base con **recolor + detalle distintivo** (orbe/runa flotante en la variante de proyectil) para distinguirlos de un vistazo.
- Animaciones espectrales de **spawn (aparición) y muerte (desvanecimiento)** además de idle, movimiento y ataque.
- Integración con `SaludEnemigo`/`IDamageable` y degradación segura ante referencias faltantes, siguiendo el pipeline de pixel art (`art-pipeline.md`).

## Possible Directions

### Direction A: Espectro base + dos variantes, reaprovechando lo existente (Seleccionada)

- **Description:** Un sprite/lienzo base con su `AnimatorController` (Idle, Walk, Attack, Hurt, Spawn, Death), recolor + detalle para la variante de proyectil, y comportamiento simple: melee = perseguir y golpear; proyectil = mantener distancia y disparar con `LanzadorProyectiles`; salud vía `SaludEnemigo`/`IDamageable`.
- **Pros:** equilibrio entre reuso y simplicidad; entrega un enemigo recurrente usable ya, capitalizando el sistema de proyectiles y salud existentes.
- **Cons:** hay que decidir si el ataque melee se resuelve con una acción atómica nueva de Unity Behavior o con un script liviano.
- **Risks:** performance si la oleada es muy grande (el pool de proyectiles de la Spec 003 ya existe y ayuda).

### Direction B: Kit atómico completo en Unity Behavior (estilo Alma Mula)

- **Description:** Modelar ambas variantes como Behavior Graphs reutilizando las 4 acciones de la Spec 004 + una acción de ataque melee nueva.
- **Pros:** máxima consistencia y reuso arquitectónico.
- **Cons:** más complejo de lo que un enemigo "simple" de oleada necesita; mayor superficie de prueba.
- **Risks:** oscilaciones/ramas bloqueadas (ya mitigadas en Spec 004, pero vuelven a aparecer).

### Direction C: Mínimo viable orientado a oleada (swarm-first)

- **Description:** Controlador liviano único con enum `Melee`/`Ranged`, animaciones mínimas (quizá sin Hurt, spawn simplificado) y perfil débil/barato pensado para aparecer en cantidad.
- **Pros:** más rápido de entregar; mejor enfocado al "recurrente en cantidad".
- **Cons:** menos expresivo; no capitaliza la inversión en acciones atómicas; puede requerir revisitar arte después.
- **Risks:** pérdida de legibilidad/feedback si se recorta demasiado animación.

## Open Questions

- **Q-001 (abierta → SPEC):** ¿El ataque melee del espectro se implementa como una acción atómica nueva de Unity Behavior (reutilizable) o como un script liviano dedicado? Afecta `FR` de comportamiento y la estructura de `tasks.md`.
- **Q-002 (abierta → SPEC):** Paleta/rampas exactas del espectro y del detalle distintivo (orbe/runa), y si la variante de proyectil comparte lienzo `64x64` con el melee o usa un lienzo levemente mayor para el orbe.
- **Q-003 (abierta → SPEC):** Límite de espectros simultáneos y perfil de dificultad (salud/daño) pensando en el rol de "unidad de oleada recurrente".

## Constraints

- **Motor / Plataforma:** Unity 6 (`6000.5.9f1`), URP 2D, `com.unity.2d.aseprite` `5.0.3`, `com.unity.behavior` `1.0.17`; PC Windows x64.
- **Pipeline de arte:** lienzo `64x64` (proporción 1:1 respecto a Juancito), paleta 8–12 colores, contorno `1 px`, luz top-left, animación pose-a-pose; importación `Filter Mode: Point`, `Compression: None`, `MipMaps: Off`, pivote `Bottom Center`, `localScale = (1, 1, 1)`, volteo por `flipX`.
- **Reuso obligatorio:** `LanzadorProyectiles` e `IDamageable`/`SaludEnemigo` sin romper la Spec 003 ni sus validaciones.
- **Arquitectura:** Vertical Slice — assets y scripts específicos bajo `Assets/Features/Enemies/<Feature>/`; comportamientos reutilizables en una ubicación compartida de enemigos.

## Signals of Value

- Los lacayos espectrales son jugables en escena: la variante melee persigue y golpea, la variante de proyectil mantiene distancia y dispara, ambas se distinguen de un vistazo (recolor + detalle) y aparecen/mueren con efecto espectral, sin errores en consola.
- La reutilización de `LanzadorProyectiles` y `IDamageable` mantiene intacta la validación de la Spec 003.
- La Luz Mala se lee a `1x` como una bola de luz sobrenatural con aura/energía, lista para escenas y diálogos.

## Recommendation

- [ ] Drop
- [ ] Keep exploring
- [ ] Create PLAN
- [x] Create SPEC directly

**Reason:** La Dirección A fue confirmada por su equilibrio entre reuso y simplicidad. Es una feature chica y clara; `PLAN.md` ya está aprobado e incluye el lore de la Luz Mala, por lo que el siguiente paso es formalizar `spec.md` + `tasks.md` con `/sdd-game-spec`.
