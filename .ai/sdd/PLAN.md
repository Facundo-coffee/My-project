# Product Plan: Juancito de Adrogué

> Status: Approved
> Last Updated: 2026-12-16
> Aligned With: TP N°2 — Entrega 2 (Sinopsis actualizada) y Game Concept

## Vision

*Juancito de Adrogué* es un videojuego de acción Beat 'em up y plataformas 2D que recrea escenarios emblemáticos de la ciudad de Adrogué (Buenos Aires, Argentina) transformándolos en una aventura sobrenatural nocturna. Una noche en la **Estación de Adrogué**, Juancito se encuentra con el **Alma Mula** y, asustado por sus gritos, huye buscando refugio en el histórico **Castillo Castelforte**. Lo que comienza como una persecución se convierte en una aventura sobrenatural donde, con controles ágiles y combate cuerpo a cuerpo reactivo, deberá enfrentarse al gaucho espectral **Segundo** —quien lo confunde con un invasor— para descubrir el origen de la maldición y salvar a Adrogué.

## Steering Context

- Product Steering: @.ai/steering/product.md
- Tech Stack Steering: @.ai/steering/tech-stack.md
- Conventions Steering: @.ai/steering/conventions.md
- Principles Steering: @.ai/steering/principles.md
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
- Sistema de diálogos introductorios y de contexto con avance tipográfico (efecto máquina de escribir).

### Won't Have Yet (Post-MVP / Descartado)

- Personajes secundarios jugables (Gachi y Pachi descartados del prototipo por el recorte de equipo a 3 integrantes, enfocando todos los recursos en Juancito; evaluables como DLC o expansión futura).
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
| F06 | Sistema de Diálogos y Textos | `Assets/Features/Dialogue/` | Diálogos tipográficos con TextMeshPro, control de caracteres por segundo, opción de aceleración/salteo y evento de finalización. | F00 |
| F07 | Flujo de Escenas, Cámaras y Menú | `Assets/_Core/SceneManagement/` & `Camera/` | Control de escenas (`MainMenu`, `Nivel_01`), pantalla de carga/fade y cámaras cinemachine/zonas de combate. | F00 |
| F08 | Sistema reutilizable de Proyectiles y Contrato de Daño | `Assets/_Core/Combat/` & `Assets/Features/Projectiles/` | Componente configurable de lanzamiento a dirección fija, punto de salida por `Transform`, daño mediante `IDamageable`, objetivos por tags, modo penetrante o no penetrante, placeholder visual, sonidos y reutilización mediante pool. Se entrega probado de forma independiente y sin integración inmediata en una IA o combate concreto. | F00, F02, F04 |

### Phase 2 — Essentials (Should Have: Encuentros del Prototipo y Progresión Sobrenatural)

| ID | Feature | Módulo / Ubicación Target | Descripción | Dependencias |
|----|---------|---------------------------|-------------|--------------|
| F10 | Encuentro y Persecución con Alma Mula (Estación de Adrogué -> Castelforte) | `Assets/Features/Enemies/AlmaMula/` | Enemigo/mini-jefe combatible en Unity Behavior (Spec 004: alineación, disparo, embestida y reposicionamiento) integrado en el contexto narrativo del encuentro nocturno en la Estación de Adrogué y persecución hacia Castelforte. | F04, F07, F08 |
| F11 | Castillo Castelforte y Jefe Final Segundo | `Assets/Features/Enemies/Segundo/` | Tramo final en exterior e interior de Castelforte y enfrentamiento contra Segundo (antiguo guardián gaucho espectral que confunde a Juancito con un invasor para proteger el sello), con combate por fases de dificultad creciente. | F04, F10 |
| F12 | Interfaz Diegética y Cartelería Local | `Assets/Features/Narrative/` | Noticias integradas de medios locales (Brown On-Line, Diario Sur) que relatan los sucesos paranormales en el entorno. | F06 |

### Phase 3 — Nice to Have / Post-MVP (Could Have: Pulido, Game Feel y Expansión de Adrogué)

| ID | Feature | Módulo / Ubicación Target | Descripción | Dependencias |
|----|---------|---------------------------|-------------|--------------|
| F09 | Evento Luz Mala frente a Casa de la Cultura | `Assets/Features/Levels/CasaCultura/` | Aparición fugaz de la Luz Mala con alteración de iluminación y tensión narrativa previa al combate (diferido a Post-MVP / expansión de Adrogué junto con UNaB, Plaza Brown y Casa Borges tras el recorte del prototipo). | F06, F07 |
| F13 | Hit-Stop y Sacudida de Pantalla Avanzada | `Assets/Features/CombatJuice/` | Micro-pausa temporal al conectar golpes críticos y retroalimentación mediante Cinemachine Impulse. | F02, F07 |
| F14 | Integración Completa de Spritesheets y Animaciones | `Assets/Features/Player/Animations/` | Vinculación del Animator Controller con los archivos `.ase` de Juancito (idle, walk, punch, hurt) y estados limpios. | F01, F02 |
| F15 | Secuencia Final y Pantalla de Victoria | `Assets/Features/EndGame/` | Pantalla de cierre de la aventura con regreso a casa y créditos del equipo de desarrollo. | F11 |

## Dependencies

```mermaid
flowchart TD
    F00["F00: Reestructuración Feature Folders & Core"] --> F01["F01: Movimiento de Juancito"]
    F00 --> F05["F05: Sistema de Audio Persistente"]
    F00 --> F06["F06: Sistema de Diálogos"]
    F00 --> F07["F07: Flujo de Escenas y Cámaras"]
    
    F01 --> F02["F02: Combate y Salud de Juancito"]
    F02 --> F03["F03: Pickups de Curación"]
    F02 --> F04["F04: IA Enemiga y Salud"]
    F02 --> F08["F08: Sistema de Proyectiles"]
    F04 --> F08
    
    F05 --> F02
    F07 --> F01
    
    F06 --> F09["F09: Evento Luz Mala (Post-MVP)"]
    F04 --> F10["F10: Alma Mula (Estación -> Castelforte)"]
    F08 --> F10
    F04 --> F11["F11: Castillo Castelforte y Segundo"]
    F10 --> F11
    F02 --> F13["F13: Hit-Stop & Game Juice"]
    F01 --> F14["F14: Spritesheets & Animaciones"]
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

## Open Decisions

- **D-01 (Migración de archivos):** ¿Se ejecutará el movimiento de carpetas y metadatos con el editor de Unity abierto (para que Unity regenere/actualice rutas en el Library automáticamente) o mediante script de Powershell asegurando preservar cada `.meta`? (Recomendado: mover pares `.cs` + `.cs.meta` en repositorio y abrir Unity para validar).
- **D-02 (Salto de Juancito):** ¿El salto debe incluir detección de plataformas elevadas o mantenerse como un salto de esquive en el plano 2D? (Recomendado: esquive de golpes bajos/obstáculos).
- **D-03 (Transición Estación de Adrogué - Castelforte):** ¿Será continua por scroll o por cambio de escena clásico? (Actualmente existen escenas separadas en Unity: `Nivel_01`, `Exterior` e `Interiior de CastleForte`).
- **D-04 (Daño penetrante futuro):** El MVP aplica daño una sola vez por objetivo. Debe confirmarse posteriormente si alguna variante permitirá daño periódico.
- **D-05 (Estrategia de pool):** Mantener un pool configurable por tipo de proyectil hasta confirmar si conviene centralizarlo en un pool compartido.
- **D-06 (Encuadre de persecución vs. combate de Alma Mula):** Definir al diseñar el nivel de `F10` cómo se articula la huida desde la Estación de Adrogué hacia Castelforte con el combate completo ya implementado en la Spec `004-enemigo-alma-mula`.
- **D-07 (Ambientación de curaciones como puntos de descanso):** El MVP utiliza pickups directos (`F03`); definir en niveles futuros si se integran visualmente en bancos de plaza, bares, panaderías o puestos callejeros según el Game Concept.

## Next Step

`F00` (Spec `001`), Audio Trigger (Spec `002`) y `F08` (Spec `003`) completados. Actualmente en progreso: Spec `004` (`004-enemigo-alma-mula`, base de `F10`). Próximos pasos: cerrar y revisar la Spec `004` (`/sdd-review`), y luego planificar/especificar `F11` (Castillo Castelforte y Jefe Final Segundo) o la integración de nivel de `F10`.
