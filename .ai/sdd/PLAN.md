# Product Plan: Juancito de Adrogué

> Status: Approved
> Last Updated: 2026-12-18
> Aligned With: Implementación vigente del Contrato Común de Combate y Recursos (`008-contrato-combate-recursos`)

## Vision

*Juancito de Adrogué* es un videojuego de acción Beat 'em up y plataformas 2D que recrea escenarios emblemáticos de la ciudad de Adrogué (Buenos Aires, Argentina) transformándolos en una aventura sobrenatural nocturna. Una noche en la **Estación de Adrogué**, Juancito se encuentra con el **Alma Mula** y, asustado por sus gritos, huye buscando refugio en el histórico **Castillo Castelforte**. Lo que comienza como una persecución se convierte en una aventura sobrenatural donde, con controles ágiles y combate cuerpo a cuerpo reactivo, deberá enfrentarse al gaucho espectral **Segundo** —quien lo confunde con un invasor— para descubrir el origen de la maldición y salvar a Adrogué.

El plan amplía el MVP para que **Pachi y Gachi sean personajes jugables junto con Juanchi**, con cambio de personaje durante la partida y un contrato común de movimiento, ataque ligero, ataque pesado y acción defensiva. El MVP incorpora sprites/animaciones de estos personajes, sus recursos propios y las acciones definidas por personaje; el ataque especial queda fuera de alcance hasta una fase futura. Juanchi conserva su rol de tanque y se completa según el mismo contrato común.

## Steering Context

- Product Steering: @.ai/steering/product.md
- Tech Stack Steering: @.ai/steering/tech-stack.md
- Conventions Steering: @.ai/steering/conventions.md
- Principles Steering: @.ai/steering/principles.md (`P-001` vigente: Juanchi, Pachi y Gachi forman el elenco jugable aprobado del MVP)
- Art Pipeline Steering: @.ai/steering/art-pipeline.md
- Ideas Capturadas:
  - @.ai/sdd/ideas/001-vertical-slice-folders.md
  - @.ai/sdd/ideas/002-componente-proyectiles.md
  - @.ai/sdd/ideas/003-enemigo-alma-mula.md

## Personas

- **Público Juvenil y Jugador Casual de Beat 'em Up 2D (PC de gama media):** Busca combates fluidos y accesibles, respuestas rápidas de control, impacto claro de golpes y curva de dificultad progresiva.
- **Seguidor de la Cultura Local / Indie Argentino:** Valora la ambientación en lugares reales de Adrogué, el rescate de mitos populares (Alma Mula y gaucho Segundo en el prototipo) y el humor característico presente en elementos cotidianos.

## MVP Boundary

### Must Have (Objetivo del MVP)

- Arquitectura de carpetas modular por Feature Folders (Vertical Slices) con `_Core/` compartido para desacoplar dependencias y aislar cambios.
- Control completo de Juancito (desplazamiento en plano 2D, orientación, ataque melee con cooldown y radio de impacto).
- Sistema de salud y daño reactivo (sacudida visual, flash de daño, barra de salud UI y secuencia de Game Over).
- Elementos curativos interactivos (recogida de Mate y Medialunas con restitución de salud).
- Enemigo básico funcional con IA de seguimiento, detección de distancia, recepción de daño y animación de muerte gradual.
- Sistema reutilizable de proyectiles para ataques a distancia, con `IDamageable`, objetivos por tags, modos penetrante/no penetrante y pruebas independientes del componente.
- Transición de escenas entre Menú Principal y nivel jugable.
- Audio global persistente para música y efectos (`AudioManager`).
- Sistema de diálogo estilo JRPG orquestable (`F06`, Spec `007`): cuadro de diálogo amplio en la zona inferior, soporte para N dialogadores, múltiples retratos simultáneos (2, 3 o más) con entrada progresiva, resaltado del hablante y atenuación de oyentes, nombre del hablante, avance tipográfico JRPG en 2 tiempos con indicador de continuación, configuración de retrato close-up en lado izquierdo o derecho **o** asignación de un `GameObject` que se enciende y apaga en el turno de cada dialogador, modo narrador y evento de finalización.
- Estándar Pixel-Perfect global y normalización de prefabs (`F16`) para integrar sprites nuevos con `PPU = 16`, `localScale = (1, 1, 1)` y pivote `Bottom Center`.
- Contrato común de combate para Juanchi, Pachi y Gachi (`F23`): movimiento, ataque ligero, ataque pesado y acción defensiva; el ligero puede encadenarse consigo mismo y con el pesado, y la defensiva es una acción única.
- Sprites y animaciones MVP de Pachi y Gachi (`F22`): un archivo maestro `.aseprite` por personaje, lienzo `64×64`, arte mirando a `+X`, y estados `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`, alineados con los tipos de acción y triggers de la implementación vigente de combate.
- Gameplay de Pachi (`F24`): combo de patadas ligero, deslizamiento bajo pesado y dash/carrera defensiva; Estamina consumida por pesado y defensiva, con recuperación lenta o mediante comidas.
- Gameplay de Gachi (`F25`): cartas de tarot ligeras, gato espectral pesado y limpieza energética defensiva que cura aliados; Espíritu consumido por las tres acciones y regenerado pasivamente o con refrescos.
- Completar Juanchi según el contrato común (`F26`): producir los sprites y animaciones faltantes de `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`, conservar el ataque ligero existente y alinear los estados nuevos con los tipos de acción, eventos y triggers del combate vigente.
- Cambio de personaje durante la partida (`F27`) para alternar entre Juanchi, Pachi y Gachi sin convertir el MVP en modo cooperativo.
- Recursos independientes por personaje (`F23`): Ira para Juanchi, Espíritu para Gachi y Estamina para Pachi; solo se incluye la barra/estado de recurso, no el ataque especial.
- Documentación de lore y relaciones (`F28`) para Juanchi, Pachi y Gachi, separada de las reglas de gameplay.

### Won't Have Yet (Post-MVP / Descartado)

- Ataque especial activable al llenar la barra de recurso; la barra/estado queda en MVP, pero el ataque especial se implementa en una fase futura.
- Efectos visuales finales de cartas, gato espectral, saumerios, deslizamiento y dash; el MVP entrega sprites de personaje y placeholders técnicos si son necesarios.
- Diálogos ramificados con árboles de decisiones u opciones múltiples.
- Escenarios y eventos expandidos de Adrogué diferidos del prototipo: Casa Municipal de la Cultura (evento Luz Mala), Universidad Nacional Guillermo Brown (UNaB), Plaza Almirante Brown completa y Casa Borges.
- Modos cooperativos o multijugador local/online.
- Mecánicas de inventario complejo o progresión con puntos de experiencia (RPG).

## Feature Map

### Phase 1 — MVP (Must Have: Núcleo Jugable y Base Arquitectónica)

| ID | Feature | Módulo / Ubicación Target | Descripción | Dependencias |
|----|---------|---------------------------|-------------|--------------|
| F00 | Reestructuración a Feature Folders y Shared Core | Arquitectura / `Assets/` | Migración de la estructura actual a `Assets/Features/` y `Assets/_Core/` preservando `.meta` y GUIDs. Establece las bases limpias para no generar dependencias acopladas. | Ninguna |
| F01 | Control y Movimiento de Juancito | `Assets/Features/Player/` | Movimiento en 2D con Rigidbody2D, lectura con Input System (WASD/flechas), normalización y volteo de orientación. | F00 |
| F02 | Sistema de Combate Melee y Salud de Juancito | `Assets/Features/Player/` | Ataque melee (tecla E) con `OverlapCircleAll`, efecto visual de golpe, barra de salud UI, daño reactivo únicamente ante ataques enemigos y proyectiles (vía `IDamageable`, sin daño pasivo por colisión) y Game Over. | F00, F01 |
| F03 | Pickups Curativos (Mate y Medialuna) | `Assets/Features/Pickups/` | Detección de contacto con tag `Player`, restauración de puntos de salud en `SaludJugador` y autodestrucción del pickup. | F00, F02 |
| F04 | IA de Enemigo Básico y Sistema de Salud/Muerte | `Assets/Features/Enemies/` | Detección y persecución hacia Juancito (`Vector2.MoveTowards`), recepción de daño, efecto tambaleo/flash rojo y desvanecimiento alfa al morir. | F00, F02 |
| F05 | Sistema de Audio Persistente | `Assets/_Core/Audio/` | `AudioManager` Singleton persistente con `AudioMixer` (`Master`, `Musica`, `SFX`), persistencia entre escenas y disparadores de audio. | F00 |
| F06 | Sistema de Diálogo JRPG Orquestable | `Assets/Features/Dialogue/` | Evolución hacia un sistema de diálogo estilo JRPG reutilizable (Spec `007`) con cuadro inferior amplio, soporte para N dialogadores, múltiples retratos simultáneos (2, 3 o más) a izquierda o derecha con entrada progresiva, resaltado del hablante y atenuación de oyentes, **o** encendido/apagado estricto de un `GameObject` por turno, modo narrador, nombre del hablante, texto tipográfico TextMeshPro con avance JRPG en 2 tiempos e indicador de continuación, y evento de finalización. Probado inicialmente con placeholders/retratos base. | F00 |
| F07 | Flujo de Escenas, Cámaras y Menú | `Assets/_Core/SceneManagement/` & `Camera/` | Control de escenas (`MainMenu`, `Nivel_01`), pantalla de carga/fade y cámaras Cinemachine/zonas de combate. | F00 |
| F08 | Sistema reutilizable de Proyectiles y Contrato de Daño | `Assets/_Core/Combat/` & `Assets/Features/Projectiles/` | Componente configurable de lanzamiento a dirección fija, punto de salida por `Transform`, daño mediante `IDamageable`, objetivos por tags, modo penetrante o no penetrante, placeholder visual, sonidos y reutilización mediante pool. | F00, F02, F04 |
| F16 | Estándar Pixel-Perfect Global, Cámara 2D y Normalización de Prefabs | `Assets/_Core/Camera/`, `Assets/Features/*/Prefabs/`, `.meta` | Unificar `PPU = 16`, configurar `Pixel Perfect Camera` en `480×270`, llevar los prefabs jugables a `localScale = (1, 1, 1)` y recalibrar colliders/hitboxes/rangos. | F00, F07 |
| F22 | Sprites y Animaciones MVP de Pachi y Gachi | `Assets/Features/Player/Sprites/` | Un `.aseprite` multi-tag por personaje a `64×64`, con `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`, paleta controlada, pivote `Bottom Center`, arte base mirando a `+X`, Quality Gates de Aseprite MCP y mapeo compatible con `TipoAccion`, `AccionIniciada` y los triggers del Animator. | F16, F23 |
| F23 | Contrato Común de Combate y Recursos | `Assets/Features/Player/` | Movimiento, cadena de ataque ligero consigo mismo y con pesado, acción defensiva única y recursos independientes: Ira, Espíritu y Estamina. No incluye ataque especial. | F02, F16 |
| F24 | Gameplay de Pachi | `Assets/Features/Player/Pachi/` | Combo de patadas ligero, deslizamiento bajo pesado y dash/carrera defensiva. Consumir Estamina en pesado y defensiva; recuperar lentamente o con comidas. | F22, F23 |
| F25 | Gameplay de Gachi | `Assets/Features/Player/Gachi/` | Cartas de tarot ligeras, gato espectral pesado y limpieza energética defensiva que cura aliados. Consumir Espíritu en las tres acciones; regenerar pasivamente o con refrescos. | F22, F23 |
| F26 | Completar Sprites y Contrato de Juanchi | `Assets/Features/Player/Juanchi/` | Completar `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo` en un archivo maestro `.aseprite` multi-tag compatible con el contrato vigente, conservar el ataque ligero existente y conectar los triggers de Animator sin alterar el diseño visual base. | F02, F23 |
| F27 | Cambio de Personaje durante la Partida | `Assets/Features/Player/` | Alternar entre Juanchi, Pachi y Gachi durante una partida, preservando el estado mínimo de cada personaje y sin añadir cooperativo. | F24, F25, F26 |
| F28 | Lore y Relaciones del Elenco Jugable | `.ai/sdd/` o documentación del proyecto | Fichas breves de Juanchi, Pachi y Gachi con lore, personalidad, relaciones y rol narrativo, separadas de las reglas de gameplay. | Ninguna |

### Phase 2 — Essentials (Should Have: Encuentros del Prototipo, Normalización y Elenco Narrativo)

| ID | Feature | Módulo / Ubicación Target | Descripción | Dependencias |
|----|---------|---------------------------|-------------|--------------|
| F10 | Encuentro y Persecución con Alma Mula (Estación de Adrogué -> Castelforte) | `Assets/Features/Enemies/AlmaMula/` | Enemigo/mini-jefe combatible en Unity Behavior (Spec 004: alineación, disparo, embestida y reposicionamiento) integrado en el contexto narrativo del encuentro nocturno en la Estación de Adrogué y persecución hacia Castelforte. | F04, F07, F08 |
| F11 | Castillo Castelforte y Jefe Final Segundo | `Assets/Features/Enemies/Segundo/` | Tramo final en exterior e interior de Castelforte y enfrentamiento contra Segundo (antiguo guardián gaucho espectral que confunde a Juancito con un invasor para proteger el sello), con combate por fases de dificultad creciente. | F04, F10 |
| F12 | Interfaz Diegética y Cartelería Local | `Assets/Features/Narrative/` | Noticias integradas de medios locales (Brown On-Line, Diario Sur) que relatan los sucesos paranormales en el entorno. | F06 |
| F17 | Normalización de Sprites de Entidades y Pickups (Aseprite MCP) | `Assets/Features/Player/`, `Enemies/`, `Pickups/`, `Projectiles/` | Ajustar `Mate` a `16×16` (coherente con `Media luna`), consolidar sprites y animaciones de `Juancito`, `AlmaMula` (limpieza de paleta y mixels) y `Segundo` en archivos `.aseprite` multi-tag a proporción 1:1 real (`64×64` referencia Juancito) cumpliendo Quality Gates de `art-pipeline.md`. | F16 |
| F18 | Normalización de Escenarios del Prototipo (Estación de Adrogué y Castelforte) | `Assets/Environment/`, `Assets/Scenes/Nivel_01/`, `Exterior`, `Interiior de CastleForte` | Reconstruir modularmente con tilesets `16×16` + props `1:1` (Spec `006`: Estación de Adrogué; luego Castelforte) las piezas actuales a resolución pixel art nativa coherente con cámara `480×270` y Juancito `64×64`, eliminando escalados arbitrarios en escenas. | F16 |
| F19 | Retratos Close-Up Pixel Art (Juanchi, Gachi, Pachi y Elenco) | `Assets/Features/Dialogue/Portraits/` | Producción en Aseprite de sprites close-up pixel art más detallados que los sprites in-game para **Juanchi**, **Gachi**, **Pachi** y personajes narrativos/jefes del prototipo, integrados con el sistema de diálogo `F06`. | F06, F16 |
| F20 | Sprites de Escena y Cinemáticas del Elenco Narrativo | `Assets/Features/Narrative/Cast/` | Producción en Aseprite de sprites `1:1` en mundo (`64×64`, `PPU = 16`, `localScale = (1, 1, 1)`) de **Gachi**, **Pachi** y personajes no jugables para aparecer en escenas, diálogos in-game y cinemáticas. | F06, F16, F17 |

### Phase 3 — Nice to Have / Post-MVP (Could Have: Pulido, Game Feel y Expansión de Adrogué)

| ID | Feature | Módulo / Ubicación Target | Descripción | Dependencias |
|----|---------|---------------------------|-------------|--------------|
| F09 | Evento Luz Mala frente a Casa de la Cultura | `Assets/Features/Levels/CasaCultura/` | Aparición fugaz de la Luz Mala con alteración de iluminación y tensión narrativa previa al combate (diferido a Post-MVP / expansión de Adrogué junto con UNaB, Plaza Brown y Casa Borges tras el recorte del prototipo). | F06, F07 |
| F13 | Hit-Stop y Sacudida de Pantalla Avanzada | `Assets/Features/CombatJuice/` | Micro-pausa temporal al conectar golpes críticos y retroalimentación mediante Cinemachine Impulse. | F02, F07 |
| F14 | Pulido Extendido de Animaciones y Estados Avanzados | `Assets/Features/Player/Animations/` | Pulido extendido de animaciones secundarias y estados avanzados del Animator Controller sobre la base normalizada de `F17`. | F01, F02, F17 |
| F15 | Secuencia Final y Pantalla de Victoria | `Assets/Features/EndGame/` | Pantalla de cierre de la aventura con regreso a casa y créditos del equipo de desarrollo. | F11 |
| F21 | Pulido de Diálogos JRPG y Orquestación en Mundo | `Assets/Features/Dialogue/` | Extensiones opcionales sobre `F06`: blips de voz diferenciados por dialogador vía `AudioManager`, animaciones de retrato/expresiones faciales al hablar, y triggers de mundo que pausan el control de Juancito durante cinemáticas o diálogos. | F05, F06, F19, F20 |

## Dependencies

```mermaid
flowchart TD
    F00["F00: Reestructuración Feature Folders & Core"] --> F01["F01: Movimiento de Juancito"]
    F00 --> F05["F05: Sistema de Audio Persistente"]
    F00 --> F06["F06: Sistema de Diálogo JRPG Orquestable"]
    F00 --> F07["F07: Flujo de Escenas y Cámaras"]

    F01 --> F02["F02: Combate y Salud de Juancito"]
    F02 --> F03["F03: Pickups de Curación"]
    F02 --> F04["F04: IA Enemiga y Salud"]
    F02 --> F08["F08: Sistema de Proyectiles"]
    F04 --> F08

    F05 --> F02
    F07 --> F01
    F07 --> F16["F16: Estándar Pixel-Perfect & Cámara 480x270"]
    F16 --> F22["F22: Sprites MVP Pachi y Gachi"]
    F02 --> F23["F23: Contrato común de combate"]
    F16 --> F23
    F23 --> F22
    F22 --> F24["F24: Gameplay Pachi"]
    F23 --> F24
    F22 --> F25["F25: Gameplay Gachi"]
    F23 --> F25
    F02 --> F26["F26: Contrato Juanchi"]
    F23 --> F26
    F24 --> F27["F27: Cambio de personaje"]
    F25 --> F27
    F26 --> F27
    F16 --> F17["F17: Normalización de Sprites 1:1"]
    F16 --> F18["F18: Normalización de Escenarios 1:1"]

    F06 --> F09["F09: Evento Luz Mala (Post-MVP)"]
    F06 --> F12["F12: Interfaz Diegética y Cartelería"]
    F06 --> F19["F19: Retratos Close-Up Pixel Art"]
    F16 --> F19
    F06 --> F20["F20: Sprites de Escena/Cinemáticas (Gachi, Pachi)"]
    F16 --> F20
    F17 --> F20

    F05 --> F21["F21: Pulido de Diálogos y Triggers en Mundo"]
    F06 --> F21
    F19 --> F21
    F20 --> F21

    F04 --> F10["F10: Alma Mula (Estación -> Castelforte)"]
    F08 --> F10
    F17 --> F10
    F18 --> F10
    F04 --> F11["F11: Castillo Castelforte y Segundo"]
    F10 --> F11
    F17 --> F11
    F18 --> F11
    F02 --> F13["F13: Hit-Stop & Game Juice"]
    F01 --> F14["F14: Pulido Extendido de Animaciones"]
    F17 --> F14
    F11 --> F15["F15: Victoria y Créditos"]
```

## Risks

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| Pérdida de GUIDs y metadatos `.meta` al mover carpetas | Crítico | Realizar las reubicaciones de archivos manteniendo sincronizados los pares de `.meta` y verificar en Unity Editor que ningún Prefab o Escena presente `Missing Script` o enlaces rotos. |
| Acoplamiento no intencional entre features | Medio | Definir reglas claras en `conventions.md`: las features pueden consumir `_Core/`, pero no deben depender directamente de scripts internos de otra feature sin pasar por interfaces o eventos. |
| Dispersión visual antes de consolidar el combate | Alto | Priorizar el MVP (Fase 1) asegurando que el combate cuerpo a cuerpo se sienta responsivo y divertido antes de detallar múltiples niveles. |
| Daño aplicado repetidamente por proyectiles penetrantes | Alto | Aplicar daño una sola vez por objetivo mientras el proyectil atraviesa una trayectoria. |
| Reutilización de objetos conservando estado obsoleto | Medio | Reiniciar las variables relevantes al obtener y devolver cada proyectil al pool, y validar referencias antes de usar el objeto. |
| Descalibración de físicas y rangos al migrar a `PPU = 16` + `localScale = (1, 1, 1)` | Alto | Ejecutar recalibración controlada de colliders, `ControladorAtaque` y variables del Blackboard dentro de `F16` con verificación en `PruebaProyectiles` y `PruebaAlmaMula`. |
| Tres personajes con acciones distintas pueden fragmentar el contrato de combate | Alto | Centralizar movimiento, cadenas de ataque y recursos en `F23`; mantener solo las acciones específicas en `F24`, `F25` y `F26`. |
| Las animaciones nuevas pueden quedar desalineadas con el estándar de Juanchi | Alto | Usar `64×64`, pivote `Bottom Center`, arte base mirando a `+X`, `PPU = 16` y Quality Gates de Aseprite MCP antes de integrar. |
| El cambio de personaje puede introducir estados inconsistentes o pérdida de recursos | Medio | Definir el estado mínimo persistente por personaje y validar transiciones en `F27` con pruebas manuales de cambio rápido y recuperación. |
| Sobrecosto de tiempo al reconstruir escenarios completos en `F18` | Alto | Acotar `F18` exclusivamente a Estación de Adrogué y Castelforte del prototipo, reutilizando bloques modulares de `16×16`/`32×32`. |
| Inconsistencia visual entre retratos close-up detallados y el estándar Pixel-Perfect (`480×270`) | Medio | Acordar en `F06`/`F19` el lienzo de retrato y escalado entero en Canvas UI (`Filter Mode: Point`, sin distorsión ni mezcla de estilos). |
| Rotura de `Nivel_00_Intro` al evolucionar `Dialogo.cs` | Medio | Preservar compatibilidad o contemplar explícitamente la migración de `Nivel_00_Intro` dentro de la spec de `F06`, verificando en PlayMode que no queden `Missing Script` ni eventos desconectados. |

## Open Decisions

- **D-01 (Migración de archivos):** ¿Se ejecutará el movimiento de carpetas y metadatos con el editor de Unity abierto (para que Unity regenere/actualice rutas en el Library automáticamente) o mediante script de Powershell asegurando preservar cada `.meta`? (Recomendado: mover pares `.cs` + `.cs.meta` en repositorio y abrir Unity para validar).
- **D-02 (Salto de Juancito):** ¿El salto debe incluir detección de plataformas elevadas o mantenerse como un salto de esquive en el plano 2D? (Recomendado: esquive de golpes bajos/obstáculos).
- **D-03 (Transición Estación de Adrogué - Castelforte):** ¿Será continua por scroll o por cambio de escena clásico? (Actualmente existen escenas separadas en Unity: `Nivel_01`, `Exterior` e `Interiior de CastleForte`).
- **D-04 (Daño penetrante futuro):** El MVP aplica daño una sola vez por objetivo. Debe confirmarse posteriormente si alguna variante permitirá daño periódico.
- **D-05 (Estrategia de pool):** Mantener un pool configurable por tipo de proyectil hasta confirmar si conviene centralizarlo en un pool compartido.
- **D-06 (Encuadre de persecución vs. combate de Alma Mula):** Definir al diseñar el nivel de `F10` cómo se articula la huida desde la Estación de Adrogué hacia Castelforte con el combate completo ya implementado en la Spec `004-enemigo-alma-mula`.
- **D-07 (Ambientación de curaciones como puntos de descanso):** El MVP utiliza pickups directos (`F03`); definir en niveles futuros si se integran visualmente en bancos de plaza, bares, panaderías o puestos callejeros según el Game Concept.
- **D-08 (Resolución virtual Pixel-Perfect — Resuelta):** Actualizada tras prueba en `Nivel_01` a **`480×270`** (`16:9`, **`PPU = 16`**, `orthographicSize = 8.4375`, escala entera `×4` en 1080p / `×8` en 4K; ofrece mayor aire horizontal para Beat 'em up con `Juancito 64×64` manteniendo píxeles 100% uniformes).
- **D-09 (Estrategia de reconstrucción de fondos `750×563` en `F18` — Resuelta para Estación):** Se reutiliza la arquitectura, composición y paleta de `EstacionTren.ase` (y se adapta `adrogué.ase`) reconstruyendo un **tileset modular `16×16`** + **4 props independientes `1:1`** proporcionados a Juancito en `272 px` (`17 tiles`) de altura total.
- **D-10 (Resolución y densidad de retratos close-up en UI):** Definir al especificar `F06`/`F19` el tamaño de lienzo de los close-up (ej. `64×64`, `96×96` o `128×128`) y la resolución de referencia del Canvas UI para que luzcan más detallados que los sprites in-game manteniendo estética pixel art nítida (`Filter Mode: Point`).
- **D-11 (Compatibilidad o reemplazo de `Dialogo.cs` en `Nivel_00_Intro` — Resuelta en Spec 007 / D-004):** El sistema de diálogo JRPG (`F06`) es autocontenido y reutilizable sin modificar ni migrar `Dialogo.cs` ni `Nivel_00_Intro` en esta iteración.
- **D-12 (Set inicial de expresiones en `F19`):** Definir al especificar `F19` si Juanchi, Gachi y Pachi arrancan con 1 retrato base por personaje o un set acotado de expresiones (ej. neutral, serio/enojado, sorprendido).
- **D-14 (UX de cambio de personaje):** Confirmar si el cambio se realiza mediante selección directa, rueda de personajes o una tecla de ciclo; esta decisión afecta controles, HUD y pruebas de `F27`.
- **D-15 (Presentación de recursos — Resuelta en Spec 008):** La implementación vigente usa una barra única contextual al personaje activo (`D-001` de `008-contrato-combate-recursos`).

## Next Step

El siguiente paso recomendado es crear la spec de **`F22` — Sprites y Animaciones MVP de Pachi y Gachi** y actualizar la spec de **`F26` — Completar Sprites y Contrato de Juanchi**, usando `008-contrato-combate-recursos` como contrato de acciones y triggers. Después se deben especificar **`F24`** (Pachi), **`F25`** (Gachi) y **`F27`** (cambio de personaje), manteniendo **`F28`** (lore) fuera de la secuencia de combate.
