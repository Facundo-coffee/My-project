# Idea: Componente reutilizable de proyectiles

> Status: idea:captured
> Created: 2026-11-19

## Raw Idea

Necesitamos un componente reutilizable que permita lanzar proyectiles desde enemigos y, potencialmente, desde cualquier otra entidad con ataque a distancia. El proyectil debe aplicar daño únicamente a criaturas cuyo tag figure en una lista configurada por el lanzador. Esto permite controlar friendly fire entre enemigos y evitar crear dependencias directas con scripts específicos de salud.

Cada personaje debe poder configurar un punto de salida mediante un Transform hijo. El proyecto debe incluir un círculo 2D rojo como representación visual inicial, reemplazable en el futuro por un sprite o una animación.

## Problem Space

- Actualmente el daño se encuentra implementado mediante `SaludJugador` y `SaludEnemigo`, sin una interfaz común reutilizable.
- Las entidades con ataques a distancia no cuentan con un mecanismo compuesto y configurable para lanzar, mover y retirar proyectiles.
- Usar directamente componentes de salud concretos desde un proyectil aumentaría el acoplamiento entre características.
- Se requiere distinguir entre objetivos válidos para daño, objetos sin daño y entorno físico.
- Deben poder existir variantes no penetrantes y penetrantes sin duplicar la lógica principal.

## Target Users

- Desarrolladores que crean enemigos o jefes con ataques a distancia.
- Diseñadores que necesitan configurar daño, velocidad, duración, orientación, penetración y objetivos desde el Inspector.
- Mantendedores que incorporarán futuros sprites, animaciones y efectos de proyectiles.

## Current Alternatives

- **Implementación directa en cada enemigo:** rápida al inicio, pero duplica movimiento, colisiones, daño y ciclo de vida.
- **Ataques por detección instantánea:** evitan proyectiles visibles, pero no permiten trayectorias persistentes ni colisiones ambientales.
- **Prefabs separados para cada variante:** pueden personalizarse visualmente, pero hacen crecer la duplicación de configuración.
- **Componente reutilizable con configuración por instancia:** mantiene una base común y permite variantes sin scripts separados.

## Desired Outcome

- Cualquier entidad con ataque a distancia puede lanzar un proyectil configurado.
- El lanzamiento se activa desde un evento generado por la IA, el combate u otro sistema.
- El proyectil sale desde un `Transform` hijo asignado a cada personaje.
- El daño se aplica mediante una interfaz común `IDamageable`.
- Cada lanzador puede asignar los tags permitidos para recibir daño.
- El proyectil puede desaparecer en el primer objetivo dañable o atravesar objetivos, dañando una sola vez a cada uno.
- Duración, velocidad, daño, tamaño, visual y sonido son configurables por instancia.
- El proyectil desaparece al agotar su duración, tocar el entorno o cumplir su regla de objetivo según el modo seleccionado.
- Los proyectiles terminados se desactivan y pueden reutilizarse mediante Object Pool.

## Possible Directions

### Direction A: Componente reutilizable y configurable

- **Description:** Crear una implementación compartida para lanzamiento y comportamiento del proyectil, con configuración por Inspector, tags individuales por lanzador, contrato `IDamageable` y reutilización mediante pool.
- **Pros:**
  - Mayor reutilización entre enemigos y jugador.
  - Permite friendly fire explícito.
  - Evita depender de `SaludJugador` o `SaludEnemigo` dentro del proyectil.
  - Facilita variantes sin duplicar scripts.
- **Cons:**
  - Requiere introducir y adaptar el contrato común de daño.
  - Necesita una configuración inicial más completa.
- **Risks:**
  - Una interfaz mal diseñada puede trasladar acoplamiento a `_Core`.
  - Pooling incorrecto puede conservar estado o referencias entre lanzamientos.
  - Colisiones ambiguas pueden aplicar daño repetido o ignorar objetivos válidos.

### Direction B: Componente especializado para enemigos

- **Description:** Implementar el lanzamiento directamente para enemigos, con comportamiento fijo y configuración mínima.
- **Pros:**
  - Implementación inicial más rápida.
  - Menor superficie de configuración.
- **Cons:**
  - No reutiliza el disparo para el jugador ni otros ataques futuros.
  - Friendly fire requiere lógica propia o ramificaciones adicionales.
- **Risks:**
  - Puede duplicarse en el futuro y generar inconsistencias de comportamiento.

### Direction C: Prefabs autocontenidos

- **Description:** Crear un prefab distinto por tipo de proyectil, con sprite, daño y comportamiento configurados internamente.
- **Pros:**
  - Alta autonomía visual y artística.
  - Resultados inmediatos al crear variantes.
- **Cons:**
  - Mayor duplicación de configuración.
  - Las reglas compartidas pueden divergir entre prefabs.
- **Risks:**
  - Crecimiento desordenado del catálogo de prefabs.
  - Reconfigurar comportamiento general requiere tocar muchas variantes.

## Open Questions Resueltas

- **Alcance:** cualquier entidad con ataque a distancia.
- **Activación:** mediante evento generado por IA, combate u otro sistema.
- **Dirección:** dirección fija configurable.
- **Punto de salida:** `Transform` hijo asignado por personaje.
- **Contacto:** dos modos configurables por instancia: desaparece o penetra.
- **Daño penetrante:** una sola vez por objetivo.
- **Objetivos:** lista de tags asignada individualmente por lanzador.
- **Contrato de daño:** crear una interfaz común `IDamageable`.
- **Variables:** daño, velocidad, duración máxima, penetración, sprite o animación y sonidos.
- **Desaparición:** duración máxima, entorno y reglas de objetivo según el modo.
- **Visual inicial:** círculo 2D rojo estático.
- **Feedback inicial:** daño y sonido.
- **Ciclo de vida:** desactivar y reutilizar mediante Object Pool.

## Constraints

- Unity 6 con física 2D.
- Mantener separación modular por Feature Folders y `_Core`.
- Validar referencias nulas al liberar o reutilizar objetos.
- Los scripts de salud deben implementar el contrato común sin acoplarse a tipos concretos de proyectil.
- Las variantes visuales deben poder sustituir el placeholder rojo sin cambiar la lógica.

## Signals of Value

- Enemigos y otras entidades pueden compartir una única implementación de proyectiles.
- Diseñar un disparo nuevo requiere configuración, no duplicar scripts de movimiento y colisiones.
- El diseñador puede habilitar o deshabilitar friendly fire únicamente mediante tags.
- El modo penetrante daña a cada objetivo válido una sola vez.
- Los proyectiles no generan errores ni referencias obsoletas al terminar o reutilizarse.

## Recommendation

- [ ] Drop
- [ ] Keep exploring
- [ ] Create PLAN
- [x] Create REQUIREMENTS directly

**Reason:** La Dirección A fue seleccionada por su reutilización y control de objetivos. La siguiente fase deberá crear un PLAN de producto para ordenar dependencias y alcance antes de formalizar requisitos técnicos.
