# Feature: Proyectiles reutilizables y daño común

> Status: Approved
> Source: [Idea: componente reutilizable de proyectiles](../../ideas/002-componente-proyectiles.md); [Plan de producto, F08](../../PLAN.md)

## Overview

Este feature ofrece a diseñadores y desarrolladores una capacidad reutilizable para lanzar proyectiles desde entidades con ataques a distancia. Los ataques deben poder configurar su origen, dirección, daño, velocidad, duración, objetivos autorizados, modo de contacto, visual y sonidos, sin depender de un enemigo o personaje específico.

El alcance de esta entrega es el componente configurable y su validación independiente. No requiere conectar el lanzamiento a una IA o combate concreto.

## Business Context

Los ataques a distancia permiten ampliar los encuentros del beat 'em up sin duplicar comportamiento entre personajes. Un contrato compartido de daño reduce el acoplamiento con los scripts actuales de salud. La selección por tags habilita friendly fire de forma explícita, mientras que los modos de impacto permiten variar los ataques sin cambiar su propósito.

**Señales de éxito:**

- Se puede configurar y validar un ataque de proyectil sin integrar un personaje concreto.
- Solo los objetivos autorizados reciben daño; el modo penetrante puede alcanzar a varios objetivos sin repetir daño al mismo.
- El placeholder y los sonidos proporcionan feedback reconocible, y los proyectiles terminados no quedan activos ni conservan estado de lanzamientos previos.

## User Stories

### US-001: Configurar y lanzar un proyectil

**Como** diseñador o desarrollador de gameplay  
**Quiero** configurar un proyectil para un emisor y solicitar su lanzamiento desde un evento  
**Para** reutilizar ataques a distancia en distintas entidades sin implementar un proyectil por personaje.

**Criterios de aceptación:**

- [ ] El emisor puede configurar un punto de salida independiente de su centro.
- [ ] Al solicitar un lanzamiento, el proyectil aparece en el punto configurado y se desplaza en la dirección fija asignada a ese emisor.
- [ ] El proyectil permite configurar daño, velocidad y duración máxima.
- [ ] El feature puede validarse sin vincularlo a una IA, jugador o enemigo específico.

### US-002: Controlar quién recibe daño y cómo responde el proyectil

**Como** diseñador de gameplay  
**Quiero** elegir qué tags pueden recibir daño y si el proyectil atraviesa o se detiene  
**Para** controlar el friendly fire y crear variantes de ataque con reglas claras.

**Criterios de aceptación:**

- [ ] Un objetivo recibe daño solo si su tag está autorizado y puede recibir daño mediante el contrato común `IDamageable`.
- [ ] El emisor queda excluido de su propio proyectil, pero otros objetivos con tags autorizados pueden recibir daño.
- [ ] Los objetivos no autorizados se atraviesan sin daño y sin terminar el proyectil.
- [ ] En modo no penetrante, el proyectil termina al dañar al primer objetivo válido.
- [ ] En modo penetrante, el proyectil atraviesa objetivos válidos y daña cada entidad como máximo una vez por lanzamiento, aunque tenga varios colliders.
- [ ] Los colliders del entorno detienen el proyectil sin aplicar daño a criaturas.

### US-003: Proporcionar feedback y terminar el proyectil correctamente

**Como** jugador  
**Quiero** reconocer visual y auditivamente el lanzamiento y el impacto  
**Para** entender cuándo el ataque ocurre y cuándo afecta a un objetivo.

**Criterios de aceptación:**

- [ ] Un círculo 2D rojo estático está disponible como visual inicial.
- [ ] El visual puede sustituirse por otro sprite o una animación sin cambiar las reglas de daño.
- [ ] Se puede asignar un sonido de lanzamiento y un sonido de impacto.
- [ ] El sonido de impacto se reproduce por cada objetivo al que se aplica daño, y no por criaturas ignoradas o colisiones con el entorno.
- [ ] Al alcanzar su duración máxima o terminar por contacto, el proyectil deja de participar en el juego y no reaparece con estado del lanzamiento anterior.

## Functional Requirements

### FR-001: Lanzamiento desde un origen y dirección configurables — Must Have

WHEN un emisor solicita un lanzamiento  
THE SYSTEM SHALL iniciar el proyectil en el punto de salida asignado y moverlo en la dirección fija configurada para ese emisor  
SO THAT distintos personajes puedan lanzar desde posiciones y direcciones propias.

### FR-002: Parámetros del ataque — Must Have

THE SYSTEM SHALL permitir configurar el daño, la velocidad y la duración máxima del proyectil, así como seleccionar su modo penetrante o no penetrante.

### FR-003: Receptor común de daño — Must Have

WHEN una criatura válida recibe el impacto  
THE SYSTEM SHALL comunicar el daño mediante el contrato común `IDamageable`, compatible con las entidades de salud existentes  
SO THAT el proyectil no dependa de scripts de salud específicos.

### FR-004: Elegibilidad del objetivo — Must Have

WHEN el proyectil colisiona con una entidad  
IF la entidad es distinta del emisor, su tag está permitido y puede recibir daño mediante `IDamageable`  
THE SYSTEM SHALL aplicar el daño configurado.

IF la entidad no cumple esas condiciones  
THE SYSTEM SHALL NOT aplicarle daño.

### FR-005: Reglas de contacto — Must Have

WHEN un proyectil no penetrante daña a su primer objetivo válido  
THE SYSTEM SHALL terminar el proyectil.

WHEN un proyectil penetrante atraviesa objetivos válidos  
THE SYSTEM SHALL aplicar daño una sola vez por entidad durante ese lanzamiento y continuar su recorrido.

WHEN el proyectil colisiona con una criatura no autorizada  
THE SYSTEM SHALL atravesarla sin daño y continuar su recorrido.

### FR-006: Duración y entorno — Must Have

WHEN el proyectil alcanza su duración máxima o colisiona con el entorno  
THE SYSTEM SHALL retirarlo del juego sin aplicar daño a una criatura por la colisión ambiental.

### FR-007: Visual configurable — Must Have

THE SYSTEM SHALL proporcionar un círculo 2D rojo como visual inicial y permitir sustituirlo por un sprite o una animación sin alterar el comportamiento de daño.

### FR-008: Sonidos — Must Have

WHEN se lanza un proyectil  
THE SYSTEM SHALL reproducir el sonido de lanzamiento configurado, si existe.

WHEN el proyectil aplica daño a un objetivo válido  
THE SYSTEM SHALL reproducir el sonido de impacto configurado, si existe.

### FR-009: Reutilización segura — Must Have

WHEN un proyectil termina y vuelve a estar disponible para otro lanzamiento  
THE SYSTEM SHALL iniciar el siguiente lanzamiento sin conservar la posición, duración transcurrida, objetivos ya dañados u otro estado del uso anterior.

### FR-010: Prueba independiente — Must Have

THE SYSTEM SHALL permitir validar las reglas de lanzamiento, colisión, daño y finalización sin requerir la integración con una IA o un personaje de combate específico.

## Non-Functional Requirements

### NFR-001: Confiabilidad

- Las colisiones repetidas con distintos colliders de una misma entidad no deben producir daño duplicado dentro de un mismo lanzamiento.
- Un proyectil terminado no debe seguir visible ni aplicar daño.
- Las referencias ausentes o destruidas no deben causar errores de ejecución que interrumpan la escena.

### NFR-002: Usabilidad de configuración

- Un diseñador debe poder distinguir y configurar los valores del ataque, los tags permitidos, el modo de contacto, el visual y los sonidos desde el flujo de edición normal del proyecto.

## Out of Scope

- Conectar el lanzamiento a la IA de un enemigo, a un patrón de jefe o al control del jugador en esta entrega.
- Apuntado automático o selección de dirección por cada lanzamiento.
- Daño periódico o repetido a una misma entidad durante un solo lanzamiento.
- Explosiones, daño en área, estados alterados, empuje o daño ambiental.
- Crear sprites finales, animaciones, sonidos originales o efectos visuales de impacto.
- Diseñar patrones de disparo, cooldowns o decisiones tácticas de IA.

## Decisions

### D-001: Alcance reutilizable y validación independiente

**Decision:** El feature debe servir a cualquier emisor de ataques a distancia, pero su primera entrega se valida de forma independiente y no exige integrarlo a una entidad concreta.  
**Reason:** Permite asegurar la capacidad compartida sin ampliar el alcance a lógica de IA o combate.  
**Source:** Plan aprobado, F08; respuesta del usuario durante `/sdd-plan`.  
**Impacts:** Overview, US-001, FR-001, FR-010, Out of Scope.

### D-002: Dirección fija por emisor

**Decision:** Cada emisor define una dirección fija para sus lanzamientos.  
**Reason:** Coincide con el comportamiento solicitado y evita añadir apuntado o decisiones por disparo.  
**Source:** Respuesta del usuario a la aclaración de dirección.  
**Impacts:** US-001, FR-001, Out of Scope.

### D-003: Selección de objetivos y friendly fire

**Decision:** Un objetivo debe tener un tag autorizado y aceptar daño mediante `IDamageable`. El emisor no puede dañarse a sí mismo, pero otros objetivos con tags permitidos sí pueden recibir daño.  
**Reason:** Conserva el filtro explícito por tags, desacopla el receptor y permite friendly fire entre entidades distintas.  
**Source:** Respuestas del usuario a las aclaraciones de objetivos y autodaño.  
**Impacts:** US-002, FR-003, FR-004.

### D-004: Contacto con entidades ignoradas

**Decision:** El proyectil atraviesa sin daño las criaturas que no estén autorizadas.  
**Reason:** Solo los tags permitidos deben bloquear ataques válidos; el entorno sólido sigue terminando el proyectil.  
**Source:** Respuesta del usuario a la aclaración de objetivos no autorizados.  
**Impacts:** US-002, FR-005, FR-006.

### D-005: Impacto por entidad y feedback

**Decision:** Un proyectil penetrante daña cada entidad como máximo una vez por lanzamiento. El sonido de impacto ocurre por cada entidad dañada.  
**Reason:** Evita daño repetido al atravesar colliders y mantiene feedback para cada impacto válido.  
**Source:** Idea capturada y respuestas del usuario a las aclaraciones de penetración y audio.  
**Impacts:** US-002, US-003, FR-005, FR-008, NFR-001.

### D-006: Placeholder y ciclo de vida

**Decision:** El visual inicial es un círculo 2D rojo estático, sustituible por sprite o animación. Los proyectiles terminados se desactivan y reutilizan sin estado residual.  
**Reason:** Permite probar la mecánica antes de producir arte final y conservar la decisión de reutilización aprobada en IDEA.  
**Source:** Idea capturada; plan aprobado, F08.  
**Impacts:** US-003, FR-007, FR-009.

## Questions

No quedan preguntas abiertas de alcance para esta especificación.

## Glossary

- **Emisor:** Entidad que solicita el lanzamiento del proyectil.
- **Objetivo válido:** Entidad distinta del emisor cuyo tag está permitido y que puede aceptar daño mediante `IDamageable`.
- **Modo penetrante:** El proyectil continúa su recorrido después de dañar objetivos válidos, con un único daño por entidad durante el lanzamiento.
- **Entorno:** Superficies u objetos de escenario que bloquean y terminan el recorrido del proyectil.
