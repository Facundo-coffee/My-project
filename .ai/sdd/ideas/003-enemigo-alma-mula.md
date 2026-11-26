# Idea: Enemigo Alma Mula y comportamientos reutilizables en Unity Behavior

> Status: idea:captured
> Created: 2026-11-24

## Raw Idea

Armar el enemigo **Alma Mula** dentro de `Assets/Features/Enemies/AlmaMula/` aprovechando el Behavior Graph existente (`AlmaMula.asset`, sobre `com.unity.behavior`) para dotarlo de una IA reactiva y reutilizable por futuros enemigos del juego.

Inicialmente se plantearon comportamientos de movimiento hacia un objetivo por tag (default `"Player"`) con variable de rango y prioridad de alineación vertical, más disparo de proyectil reutilizando el componente creado en la spec `003-proyectiles-reutilizables` (`LanzadorProyectiles`). Durante la exploración se incorporaron además la **embestida** y el **reposicionamiento**, optando por modelarlos como **4 acciones atómicas independientes** para maximizar su reutilización en otros enemigos (como Segundo u otros rivales).

## Problem Space

- Hoy el proyecto solo cuenta con un enemigo básico (`Enemigo2D` en `Assets/Features/Enemies/Scripts/EnemigoBasico.cs`) que persigue en línea recta al jugador sin variedad táctica ni arquitectura reutilizable de IA.
- Alma Mula figura como enfrentamiento especial / mini-jefe en `PLAN.md` (`F10`) y ya posee assets base (`AlmaMula.asset` vacío y animaciones `Iddle`, `Caminando` y `Grito`), pero carece de comportamiento jugable.
- En un Beat 'em up 2D con profundidad (eje X + eje Y), acercarse en línea recta no genera buena lectura espacial: para ataques a distancia o embestidas horizontales resulta clave **alinearse verticalmente** respetando un rango deseado.
- El sistema de proyectiles (`003-proyectiles-reutilizables`) ya existe y está probado de forma aislada, pero aún no está integrado con ningún enemigo ni resuelto para entidades que cambian de orientación horizontal.
- Escribir una IA monolítica para Alma Mula dificultaría reutilizar bloques de movimiento, retirada, disparo o embestida en futuros enemigos.

## Target Users

- **Jugador de Beat 'em up 2D:** Necesita un enfrentamiento más dinámico, legible y justo que el enemigo básico, con ventanas claras para esquivar disparos, anticipar embestidas y castigar al rival.
- **Desarrollador / Diseñador del proyecto:** Necesita nodos/acciones atómicas de Unity Behavior configurables desde el Blackboard/Inspector (tag objetivo, rangos, velocidades, prioridades) para ensamblar a Alma Mula y a futuros enemigos sin duplicar lógica de IA.

## Current Alternatives

- **Script monolítico por enemigo (estilo `Enemigo2D`):** Rápido para un único rival, pero acopla movimiento, ataques y transiciones en un solo script y dificulta reusar comportamientos en Segundo u otros enemigos.
- **3 comportamientos con reposicionamiento embebido en el movimiento:** Simplifica el grafo de Alma Mula, pero acopla "acercarse/alinearse" con "retroceder", restando flexibilidad para futuros enemigos que solo necesiten uno de los dos.
- **4 acciones atómicas independientes en Unity Behavior (seleccionada):** Separa Movimiento/Alineación, Reposicionamiento, Disparo y Embestida como bloques composables gobernados por el Behavior Graph.

## Desired Outcome

- Entregar a **Alma Mula jugable en escena**: prefab configurado con su Behavior Graph (`AlmaMula.asset`), salud (`SaludEnemigo` / `IDamageable`), integración con `LanzadorProyectiles` y animaciones/feedback base.
- Contar con **4 comportamientos atómicos reutilizables** en Unity Behavior, configurables por parámetros (tag objetivo con default `"Player"`, rango deseado/mínimo, prioridad de alineación vertical, parámetros de embestida y disparo):
  1. **Movimiento y alineación hacia objetivo por Tag:** Busca alinearse verticalmente y respetar el rango configurado respecto al objetivo.
  2. **Reposicionamiento / retirada:** Se aleja o cambia de posición cuando el objetivo se acerca demasiado, dando dinamismo y evitando combate estático pegado.
  3. **Disparo de proyectil:** Reutiliza `LanzadorProyectiles` (Spec `003-proyectiles-reutilizables`) orientando el disparo según el lado al que mira el enemigo.
  4. **Embestida:** Carga rápida hacia el objetivo alineado con telegrafía breve y recuperación posterior.
- Orquestación en `AlmaMula.asset` mediante un **ciclo reactivo por distancia y alineación**: busca alinearse verticalmente manteniendo su rango; a distancia media/larga alterna disparo o embestida; si Juancito se acerca demasiado, tras una pausa breve ejecuta reposicionamiento.
- Dejar explícitamente fuera de este alcance la arena delimitada completa de Plaza Brown y la secuencia narrativa de presentación/victoria del nivel.

## Possible Directions

### Direction A: Kit de 3 comportamientos reutilizables + reposicionamiento integrado en el movimiento

- **Description:** Unificar acercamiento, alineación vertical y retirada en un único comportamiento de posicionamiento por banda de rango, junto con disparo y embestida.
- **Pros:**
  - Grafo más simple y con menos transiciones entre nodos.
  - Menor riesgo de ciclos entre avanzar y retroceder.
- **Cons:**
  - Acopla la lógica de persecución/alineación con la de retirada, dificultando reutilizarlas por separado en otros enemigos.
- **Risks:**
  - El nodo de posicionamiento puede crecer demasiado en responsabilidades si futuros enemigos piden variantes de retirada.

### Direction B (Seleccionada): 4 acciones atómicas independientes (Movimiento, Reposicionamiento, Disparo, Embestida)

- **Description:** Construir 4 comportamientos atómicos y reutilizables en Unity Behavior (movimiento con rango/alineación vertical, reposicionamiento independiente, disparo integrado con `LanzadorProyectiles` y embestida), coordinados de forma reactiva desde `AlmaMula.asset`.
- **Pros:**
  - Máxima modularidad y reutilización para futuros enemigos (cada enemigo compone solo las acciones que necesita).
  - Responsabilidad única clara en cada acción (`P-004`).
  - Permite ajustar prioridades, enfriamientos y condiciones de cada comportamiento visualmente en el Behavior Graph.
- **Cons:**
  - Mayor cantidad de nodos, condiciones y transiciones que diseñar y validar en el grafo.
  - Implementación y ajuste inicial algo más lento que la Dirección A.
- **Risks:**
  - Oscilación ("ping-pong") o loops entre Movimiento y Reposicionamiento si no se definen márgenes de histéresis y cooldowns claros.
  - Mayor superficie de prueba para garantizar que ninguna rama quede bloqueada o sin salida.

### Direction C: Alma Mula mínima (Alineación + Disparo + Embestida, sin reposicionamiento aún)

- **Description:** Entregar primero 3 comportamientos básicos sin retirada/reposicionamiento y agregarlo luego de probar en PlayMode.
- **Pros:**
  - Validación más rápida del pipeline de Unity Behavior + Spec 003.
  - Menor complejidad inicial.
- **Cons:**
  - Alma Mula pierde dinamismo si el jugador se queda pegado cuerpo a cuerpo.
- **Risks:**
  - Reabrir el grafo y los requisitos poco después para sumar el reposicionamiento.

## Decisiones de Exploración

- **Comportamientos:** 4 acciones atómicas independientes (Movimiento con rango y prioridad vertical, Reposicionamiento, Disparo con `LanzadorProyectiles`, Embestida).
- **Alcance:** Enemigo Alma Mula jugable (prefab, Behavior Graph, salud, integración con proyectiles) + acciones reutilizables de Unity Behavior. Queda fuera por ahora la arena cerrada de Plaza Brown.
- **Dinámica de combate:** Ciclo reactivo según distancia y alineación vertical, con pausa breve antes de reposicionarse si el jugador se acerca demasiado.
- **Tag por defecto:** `"Player"` configurable por variable para admitir distintos objetivos en el futuro.

## Constraints

- Unity 6 (`6000.5.9f1`) con física 2D y paquete oficial `com.unity.behavior` (`1.0.17`).
- Respetar la arquitectura Vertical Slice (`Assets/Features/Enemies/AlmaMula/` para el grafo y assets propios de Alma Mula; ubicación compartida dentro de `Assets/Features/Enemies/` para las acciones reutilizables de enemigos, sin acoplar features entre sí).
- Reutilizar `LanzadorProyectiles` e `IDamageable` de la spec `003-proyectiles-reutilizables` sin romper su contrato ni sus pruebas existentes; resolver de forma limpia la orientación izquierda/derecha del disparo.
- Cumplir principios del proyecto: feedback audiovisual y telegrafía clara (`P-003`), responsabilidad única (`P-004`) y validación de referencias nulas (`P-005`).
- Contemplar límites de escenario/obstáculos para que el reposicionamiento y la embestida no traben a Alma Mula.

## Signals of Value

- Alma Mula puede probarse en escena y ofrece una pelea legible donde se alinea en Y, mantiene su rango, alterna disparos y embestidas, se reposiciona si Juancito se pega demasiado, recibe daño y muere sin errores en consola.
- Los 4 comportamientos funcionan como acciones atómicas de Unity Behavior que pueden reutilizarse en un segundo enemigo cambiando únicamente parámetros (tag, rango, prioridad de eje, velocidad, cooldowns).
- La integración con `LanzadorProyectiles` mantiene intacto el funcionamiento y la validación de la spec `003-proyectiles-reutilizables`.
- No se producen oscilaciones visuales ni bucles infinitos entre las ramas del Behavior Graph.

## Recommendation

- [ ] Drop
- [ ] Keep exploring
- [ ] Create PLAN
- [x] Create REQUIREMENTS directly

**Reason:** La Dirección B fue confirmada por el usuario por su modularidad atómica y reutilización para futuros enemigos. Como `.ai/sdd/PLAN.md` ya está aprobado e incluye a Alma Mula (`F10`), el siguiente paso recomendado es pasar directamente a `/sdd-prd` para formalizar requisitos, criterios de aceptación y límites exactos de cada comportamiento (y opcionalmente refinar el alcance de `F10` en `PLAN.md` si se desea separar el enemigo de la arena de Plaza Brown).
