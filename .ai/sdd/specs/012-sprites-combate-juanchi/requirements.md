# Feature: Animaciones de Juanchi

> Status: Approved
> Source: [PLAN.md](../../PLAN.md) (`F26`), [spec anterior](spec.md) y [pipeline de arte](../../../steering/art-pipeline.md)
> Last Updated: 2026-12-19

## Resumen

Completar el arte de animación de Juanchi para que sus estados de reposo, movimiento y combate sean reconocibles y coherentes con su diseño existente. El entregable prepara las animaciones para una integración posterior; no implementa los efectos ni la activación funcional de las acciones pesada y defensiva.

El `F26` del plan también contempla conectar los estados al combate. Esa integración queda pendiente fuera de este alcance: aprobar o completar este entregable de arte por sí solo no acredita el cierre completo de `F26` ni desbloquea automáticamente `F27`.

## Objetivos

- Disponer de las cinco animaciones identificables: `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`.
- Mantener la identidad visual de Juanchi y conservar sus dos golpes ligeros existentes.
- Preparar arte revisable y coherente con el estándar de pixel art del proyecto, sin alterar el combate actual.

## Historias de usuario

### US-001: Reconocer a Juanchi

**Como** jugador  
**Quiero** reconocer a Juanchi en reposo, movimiento y combate  
**Para** mantener la continuidad visual del personaje.

**Criterios de aceptación:**
- [ ] Se conservan su silueta, vestimenta y paleta base: buzo azul con capucha, pantalón gris y zapatillas blancas con detalles rojos.
- [ ] La proporción y la línea de apoyo son coherentes entre las poses, salvo desplazamientos intencionales de la acción.
- [ ] Las dos variantes de golpe ligero mantienen su lectura y respuesta visual existentes.

### US-002: Distinguir los estados

**Como** jugador  
**Quiero** distinguir reposo, caminata y las tres categorías de acción por sus poses  
**Para** reconocer qué hace Juanchi sin depender de texto ni efectos finales.

**Criterios de aceptación:**
- [ ] `Idle` y `Walk` son distinguibles y sus ciclos se reproducen sin saltos accidentales.
- [ ] `Ligero`, `Pesado` y `Defensivo` son visualmente distinguibles; el pesado comunica mayor contundencia y la defensiva una postura de protección.
- [ ] Las acciones se pueden revisar como secuencias completas con inicio, acción y recuperación.

## Requisitos funcionales

### FR-001: Cobertura de animaciones — Must Have

WHEN se revisa el entregable de arte de Juanchi  
THE SYSTEM SHALL incluir `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo` como secuencias identificables en una fuente maestra editable  
SO THAT el personaje disponga de una base visual completa y coherente para su integración posterior.

### FR-002: Identidad visual — Must Have

WHEN se revisa cualquiera de las cinco secuencias  
THE SYSTEM SHALL conservar el diseño y proporciones reconocibles de Juanchi, con poses legibles y línea de apoyo estable salvo desplazamiento intencional  
SO THAT las animaciones nuevas no parezcan otro personaje.

### FR-003: Preservación del ligero — Must Have

WHEN se prepara el arte consolidado  
THE SYSTEM SHALL conservar las dos variantes de golpe ligero existentes y su lectura y ritmo observados, sin alterar los clips ni el comportamiento de combate actuales  
SO THAT el nuevo arte no introduzca regresiones en el ataque existente.

Las fuentes actuales a contrastar son `Player_Golpe_01.anim` y `Player_Golpe_02.anim`. La revisión posterior debe considerar sus eventos de sonido y finalización y la velocidad efectiva de sus estados, no solo la duración nominal de los clips.

### FR-004: Lectura y reproducción — Must Have

WHEN se previsualiza cada secuencia  
THE SYSTEM SHALL permitir distinguir reposo, caminata, golpe ligero, golpe pesado y defensa; reproducir reposo y caminata como ciclos y las acciones como secuencias completas  
SO THAT el equipo pueda evaluar poses y ritmo antes de integrar el arte.

### FR-005: Revisión de calidad — Must Have

WHEN se propone cerrar una animación  
THE SYSTEM SHALL contar con revisión visual y evidencia de los controles aplicables del pipeline de arte para esa secuencia  
SO THAT ninguna animación se considere terminada sin verificar su limpieza, continuidad y coherencia visual.

## Requisitos no funcionales

### NFR-001: Legibilidad y continuidad

- Las siluetas y poses deben poder distinguirse a tamaño de juego (`1x`).
- El personaje debe mantener volumen, paleta y apoyo coherentes entre frames, sin desplazamiento accidental.
- Las acciones deben ser reconocibles sin depender de efectos visuales finales.

### NFR-002: Coherencia visual

- El arte debe respetar la densidad uniforme, proporción, orientación, transparencia, iluminación y limpieza de píxeles del [pipeline de arte](../../../steering/art-pipeline.md).
- La aprobación del arte requiere revisar cada secuencia; un control no ejecutado o sin evidencia no cuenta como aprobado.

### NFR-003: No regresión

- La preparación de estas animaciones no modifica daño, alcance, recursos, cooldowns, input ni las referencias de combate actuales.
- Las fuentes legacy se conservan sin renombrar ni eliminar en esta etapa.

## Fuera de alcance

- Implementar o activar funcionalmente las acciones pesada y defensiva, sus efectos, daño, reglas de recursos o controles.
- Integrar las animaciones nuevas en el Animator o prefab jugable; esa vinculación y su verificación corresponden a trabajo posterior.
- Modificar la implementación de combate o sustituir los clips ligeros activos.
- Rediseñar a Juanchi, crear `Hurt`, `Death`, expresiones adicionales o un ataque especial.
- Modificar a Pachi o Gachi, implementar cambio de personaje o normalizar masivamente assets y prefabs existentes.

## Decisiones

### D-001: Entregable centrado en arte

**Decisión:** Preparar las animaciones sin implementar la activación funcional ni los efectos de pesado y defensivo.  
**Motivo:** El usuario acotó expresamente esta etapa a animaciones.  
**Impacta:** FR-001, FR-004 y Fuera de alcance.

### D-002: Conservar ambos golpes ligeros

**Decisión:** Tomar las dos variantes existentes como referencia de continuidad y mantener intacto el comportamiento actual.  
**Motivo:** Ambas están conectadas al controlador existente y no se autorizó rediseñar el ataque.  
**Impacta:** US-001, FR-003 y NFR-003.

### D-003: Migración por etapas

**Decisión:** Migrar únicamente la feature 012 al flujo SDD genérico, comenzando con requisitos en borrador.  
**Motivo:** El alcance cambió respecto de la spec unificada anterior y debe revisarse antes del diseño.  
**Impacta:** estado de la feature y aprobación de los requisitos.

## Preguntas

### Q-001: ¿Se implementan las acciones pesada y defensiva en esta etapa?

**Estado:** respondida.  
**Respuesta:** No; solo se prepara el arte de las animaciones.  
**Decisión:** D-001.

No quedan preguntas críticas de requisitos abiertas. La selección de fuentes, poses concretas, frames y timings se resolverá durante el diseño y la auditoría visual, sin dar por verificadas las fuentes legacy antes de inspeccionarlas.
