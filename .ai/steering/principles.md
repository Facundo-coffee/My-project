# Project Principles: Juancito de Adrogué

> Status: Active
> Last Updated: 2026-12-19

## Purpose

Este documento establece los principios de diseño y desarrollo que gobiernan la toma de decisiones para *Juancito de Adrogué*. Guía las etapas de especificación (PRD, DESIGN), tareas (TASKS), ejecución técnica y revisiones (REVIEW).

## How to Use These Principles

- `MUST`: Regla innegociable obligatoria; cualquier excepción requiere aprobación explícita.
- `SHOULD`: Comportamiento predeterminado recomendado; excepciones deben estar técnicamente justificadas.
- `MAY`: Opción o sugerencia permitida, no obligatoria.
- Si un principio entra en conflicto con un artefacto aprobado, se debe detener la ejecución y consultar al usuario.

## Principles

### P-001: Foco en el Elenco Jugable y Alcance Acotado

**Level:** MUST  
**Rule:** El MVP debe incluir a Juanchi, Pachi y Gachi como personajes jugables, con cambio de personaje durante la partida y sin convertir la experiencia en modo cooperativo. El alcance se mantiene acotado: un contrato común de movimiento y tres acciones por personaje, sprites MVP, recursos independientes y pruebas de cambio; no se incluyen ataque especial ni efectos visuales finales de habilidades.
**Reason:** El elenco jugable aprobado permite construir el combate compartido sin dispersar el alcance en modos adicionales, manteniendo a Juanchi como base existente y entregando Pachi y Gachi con sus acciones propias.
**Applies to:** PRD, SPEC, TASKS, EXEC, REVIEW

### P-002: Identidad Territorial y Cultural Auténtica

**Level:** MUST  
**Rule:** En el prototipo actual, los entornos jugables, la narrativa y los elementos interactivos deben respetar y representar fielmente los hitos seleccionados de Adrogué (**Estación de Adrogué** y **Castillo Castelforte**) y el folclore argentino (**Alma Mula**, **gaucho Segundo**, **Luz Mala como presencia/asset + espectros**, **mate y medialunas**). Los sitios y leyendas del universo expandido (**Casa de la Cultura / evento y combate directo de la Luz Mala**, **UNaB**, **Plaza Brown**, **Casa Borges**) quedan reservados para Post-MVP y futuras expansiones manteniendo coherencia territorial sin caer en clichés descontextualizados.  
**Reason:** Es la propuesta de valor única (USP) del videojuego y lo que lo distingue de otros beat 'em ups comerciales, manteniendo a la vez un alcance realista para el prototipo.  
**Applies to:** PRD, SPEC, TASKS, REVIEW

### P-003: Contundencia y Feedback Jugable ("Game Feel" & Juice)

**Level:** SHOULD  
**Rule:** Toda interacción de combate (dar o recibir golpes, esquivar, derrotar enemigos) debe proporcionar retroalimentación audiovisual inmediata: destellos de color, sacudida de cámara/sprite (screen shake), pausa microscópica al impacto (hit-stop), y efectos de sonido enérgicos.  
**Reason:** El género Beat 'em up depende directamente de la sensación física y el impacto satisfactorio de los ataques.  
**Applies to:** SPEC, TASKS, EXEC, REVIEW

### P-004: Modularidad y Responsabilidad Única en C#

**Level:** SHOULD  
**Rule:** Los scripts de Unity deben mantener una responsabilidad única (separando movimiento, combate, salud, audio e interfaz). No se deben crear scripts monolíticos tipo "PlayerManager" o "GameManager" universales que contengan toda la lógica.  
**Reason:** Facilita la depuración, evita dependencias circulares y permite reutilizar lógica (por ejemplo, el sistema de salud en jugador y enemigos).  
**Applies to:** SPEC, TASKS, EXEC, REVIEW

### P-005: Control de Errores y Nulidad en Ciclo de Escenas

**Level:** MUST  
**Rule:** Toda búsqueda o manipulación de referencias entre GameObjects debe contar con validaciones de existencia (`if (obj != null)`) para evitar excepciones (`NullReferenceException`) al transicionar entre escenas o al destruir entidades.  
**Reason:** Garantiza estabilidad durante la ejecución continua del juego en PC.  
**Applies to:** EXEC, REVIEW

### P-006: Creación Original y Propiedad Intelectual Limpia

**Level:** MUST  
**Rule:** Todos los personajes, escenarios, mecánicas, assets visuales/sonoros y piezas promocionales deben ser de producción propia o dirigida por el equipo y no incluir assets comerciales ni contenido de terceros protegido por derechos de autor. La creación y edición mediante el servidor MCP `aseprite` y `/pixel-art-sprites` bajo dirección artística, paleta y aprobación explícita del equipo forma parte de la producción del proyecto. Para **retratos close-up, ilustraciones narrativas de UI y sprites de gameplay** (personajes, enemigos, criaturas, props y VFX), queda explícitamente habilitado por el equipo el uso de generación asistida por difusión (p. ej. Nano Banana, GPT o similares) como arte/concepto base, sujeto a un **gate de aprobación explícita del usuario/equipo**, y siempre que los archivos finales incorporados a `Assets/` sean adaptados, recortados, cuantizados/limpiados al lenguaje pixel art e importados como `.aseprite` limpios (manteniendo las salidas crudas de difusión fuera de `Assets/`).  
**Reason:** Resguarda la originalidad del proyecto y evita incorporar assets de terceros, habilitando a la vez tanto el flujo pixel art en Aseprite como el flujo híbrido (difusión → aprobación → limpieza Aseprite) para retratos, ilustraciones de UI y sprites de gameplay.  
**Applies to:** PRD, SPEC, TASKS, EXEC, REVIEW

### P-007: Densidad de Píxeles Uniforme (Cero Mixels)

**Level:** MUST  
**Rule:** Todos los sprites del juego (personajes, enemigos, pickups, proyectiles, props, tiles y fondos) deben compartir la misma densidad de píxeles en pantalla (`Transform.lossyScale / PPU` uniforme), lograda mediante PPU canónico compartido, `Transform.localScale = (1, 1, 1)` y dimensionamiento proporcional directo en el lienzo de Aseprite (unidad de referencia: Juancito `64x64`), con `Filter Mode: Point` y `Compression: None`, conforme a `.ai/steering/art-pipeline.md`.  
**Reason:** Mezclar escalas arbitrarias o resoluciones distintas rompe la cohesión visual del pixel art (mixels) y produce distorsiones al animar y desplazar la cámara.  
**Applies to:** SPEC, TASKS, EXEC, REVIEW

## Decision Rules

1. La estabilidad y jugabilidad del combate tienen prioridad sobre el añadido de contenido cosmético.
2. Los requisitos aprobados de producto tienen prioridad sobre preferencias técnicas personales.
3. Si existe una duda sobre el alcance de un enemigo o escenario, elegir la opción más compacta y pulida.
4. Ante cualquier discrepancia no resuelta en diseño, consultar explícitamente al equipo/usuario.

## Review Expectations

- [ ] Los requisitos respetan el elenco jugable aprobado (Juanchi, Pachi y Gachi), el cambio de personaje y el alcance acotado sin cooperativo (`P-001`).
- [ ] Los escenarios y amenazas mantienen coherencia con Adrogué (Estación de Adrogué y Castillo Castelforte en el prototipo) y el folclore argentino (Alma Mula, Segundo, mate/medialunas) (`P-002`).
- [ ] Las tareas de combate incluyen tareas de feedback visual y sonoro (`P-003`).
- [ ] El código mantiene componentes modulares e independientes (`P-004`).
- [ ] Las pruebas en editor y PlayMode no arrojan errores de consola (`P-005`).
- [ ] Los assets, diseños y piezas visuales respetan creación original sin contenido protegido de terceros (`P-006`).
- [ ] En features con sprites/animaciones, se cumple la densidad de píxeles uniforme (`Filter Mode: Point`, `localScale = (1, 1, 1)`, PPU consistente) y los Quality Gates de MCP `aseprite` (`P-007`).

