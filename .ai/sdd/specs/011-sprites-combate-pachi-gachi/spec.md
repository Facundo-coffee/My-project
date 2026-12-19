# Feature: Sprites y Animaciones MVP de Pachi y Gachi

> Plan: @../../PLAN.md
> Status: Approved
> Actualización de gates y tarea posterior: aprobada explícitamente junto con `tasks.md`.

## 1. Overview

Esta feature entrega los sprites y animaciones in-game MVP de Pachi y Gachi. El arte debe conservar la identidad visual aprobada de cada personaje y representar de forma inequívoca los cinco estados comunes del contrato de combate vigente: `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`.

### Referencias visuales

- **Estructura y escala:** [Juancito anim.ase](../../../../Assets/Features/Player/Sprites/Juancito%20anim.ase) — referencia principal de proporción, altura, pies, silueta y pose idle de un personaje jugable.
- **Identidad de Gachi:** [Retrato_Gachi.aseprite](../../../../Assets/Features/Dialogue/Portraits/Retrato_Gachi.aseprite) — referencia de rostro, peinado, expresión, vestimenta y paleta morada.
- **Idle de Gachi:** [gachi_idle_reference.png](references/gachi_idle_reference.png) — referencia visual de la pose idle, proporción y lectura in-game aprobada para Gachi.
- **Identidad de Pachi:** [Retrato_Pachi.aseprite](../../../../Assets/Features/Dialogue/Portraits/Retrato_Pachi.aseprite) — referencia de rostro, piel, peinado y expresión.
- **Idle de Pachi:** `references/pachi_idle_reference.png` — referencia histórica; para el nuevo diseño, el usuario priorizó el retrato de diálogo y aprobó una base `64×64` de trabajo, registrada en `tasks.md`.

Las referencias adjuntas deben tratarse como guía visual, no como arte final. El entregable final sigue siendo el archivo maestro `.aseprite` a `64×64`, con el estándar de densidad y Quality Gates definidos en esta spec.

El arte de combate generado de Gachi fue descartado por indicación del usuario. Se conserva `gachi_idle_reference.png` como referencia visual; el maestro y el controller de Gachi que figuran más abajo son entregables pendientes. Los retratos y datos de diálogo pertenecen a otra feature y no forman parte de este descarte.

## 2. Player Experience (WHAT)

### User Stories

#### US-001: Reconocer a Pachi y Gachi durante el combate

**As a** jugador del MVP  
**I want to** distinguir inmediatamente a Pachi y Gachi por silueta, paleta y pose  
**So that** pueda identificar al personaje activo sin depender solo del nombre o la barra de recurso.

**Acceptance Criteria:**
- [ ] Pachi se lee como personaje masculino de capoeira, dinámico y con amarillo como color predominante.
- [ ] Gachi se lee como personaje femenino de tarot/esotérico, con morado como color predominante.
- [ ] Ambos personajes mantienen proporción y densidad visual coherentes con Juanchi.

#### US-002: Leer los estados comunes del combate

**As a** jugador  
**I want to** ver una animación distinta al caminar, atacar ligero, atacar pesado o defenderme  
**So that** pueda anticipar qué acción está ocurriendo y cuándo termina.

**Acceptance Criteria:**
- [ ] `Idle` y `Walk` muestran estados de reposo y desplazamiento claramente distintos.
- [ ] `Ligero`, `Pesado` y `Defensivo` tienen poses de acción inequívocas y una duración observable.
- [ ] Cada animación termina o vuelve a `Idle`/`Walk` sin quedarse trabada.

#### US-003: Reconocer las habilidades propias por lore

**As a** jugador del MVP  
**I want to** reconocer qué habilidad está usando Pachi o Gachi por su pose y accesorios  
**So that** cada personaje conserve su identidad de capoeira o tarot durante el combate.

**Acceptance Criteria:**
- [ ] Pachi comunica combo de patadas en `Ligero`, deslizamiento bajo en `Pesado` y dash/carrera en `Defensivo`.
- [ ] Gachi comunica cartas de tarot en `Ligero`, gato espectral en `Pesado` y limpieza energética en `Defensivo`.
- [ ] Las poses diferencian las habilidades sin depender de efectos finales, texto ni HUD.

### Functional Requirements

#### FR-001: Archivo maestro por personaje — Must Have

WHEN se produce el arte MVP de Pachi o Gachi  
THE SYSTEM SHALL entregar un único archivo `.aseprite` multi-tag por personaje  
SO THAT cada personaje tenga una fuente maestra consolidada y trazable.

#### FR-002: Estados comunes — Must Have

WHEN se revisa el archivo maestro de Pachi o Gachi  
THE SYSTEM SHALL incluir los tags `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`  
SO THAT el contrato común tenga cobertura visual completa.

#### FR-003: Dirección y proporción — Must Have

WHEN se importa el arte de Pachi o Gachi  
THE SYSTEM SHALL usar lienzo `64×64`, arte base mirando a `+X`, pivote `Bottom Center` y proporción 1:1 respecto a Juanchi  
SO THAT ambos personajes compartan densidad y lectura visual.

#### FR-004: Mapeo al contrato de combate — Must Have

WHEN `ControladorAccionesJugador` inicia una acción  
THE SYSTEM SHALL activar el trigger correspondiente al tipo `Ligero`, `Pesado` o `Defensivo`  
SO THAT el arte se conecte al flujo vigente sin introducir otro contrato de input.

#### FR-005: Integración en Unity — Must Have

WHEN el arte final se importa  
THE SYSTEM SHALL generar clips y vincularlos a un `AnimatorController` de personaje  
SO THAT las animaciones puedan reproducirse en el prefab correspondiente.

#### FR-006: Calidad visual — Must Have

WHEN se revisa cada animación antes de cerrar el arte o su integración

THE SYSTEM SHALL superar los Quality Gates de Aseprite MCP por personaje y tag, con evidencia y revisión visual, y mantener paleta limitada, contorno limpio y cero mixels

SO THAT el resultado sea coherente con el estándar del proyecto.

#### FR-007: Habilidades propias por personaje — Must Have

WHEN se revisa una acción de Pachi o Gachi  
THE SYSTEM SHALL representar la habilidad aprobada para ese personaje y categoría:
- Pachi — `Ligero`: combo de patadas/capoeira; `Pesado`: deslizamiento bajo; `Defensivo`: dash/carrera defensiva.
- Gachi — `Ligero`: cartas de tarot; `Pesado`: gato espectral; `Defensivo`: limpieza energética.
SO THAT el arte respete el lore y haga legible la identidad de cada acción.

### Non-Functional Requirements

#### NFR-001: Legibilidad
- Las siluetas deben leer a zoom `1x`.
- Las poses de `Ligero`, `Pesado` y `Defensivo` deben diferenciarse sin depender del nombre del tag.

#### NFR-002: Consistencia de densidad
- `PPU`, `Filter Mode`, compresión, mipmaps y pivote deben seguir `.ai/steering/art-pipeline.md`.
- No se permite ajustar tamaño mediante `Transform.localScale`.

#### NFR-003: Integración segura
- El arte nuevo no debe modificar escenas ni prefabs existentes fuera de la tarea de integración prevista.
- Los archivos `.aseprite` y `.meta` deben permanecer sincronizados.

### Out of Scope

- Implementación de las acciones específicas de Pachi o Gachi.
- Daño, alcance, cooldowns, recursos y efectos finales de habilidades.
- Ataque especial.
- Sprites de escena/cinemáticas (`F20`) y retratos close-up (`F19`).
- Hurt, Death o expresiones adicionales.

### Decisions

#### D-001: Cinco estados MVP

**Decision:** Pachi y Gachi tendrán exactamente `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`.  
**Reason:** Es el alcance aprobado por el PLAN y cubre el contrato común vigente sin ampliar el volumen de arte.  
**Source:** Instrucción explícita del usuario.  
**Impacts:** FR-002, Out of Scope.

#### D-002: Tags alineados con el contrato

**Decision:** Los tags de Aseprite usarán nombres canónicos `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`.  
**Reason:** Evita traducciones o aliases que dificulten la integración de clips y Animator.  
**Source:** Contrato vigente `008-contrato-combate-recursos`.  
**Impacts:** FR-002, FR-004.

#### D-003: Mapeo visual de habilidades por lore

**Decision:** Pachi usa capoeira/patadas en `Ligero`, deslizamiento bajo en `Pesado` y dash/carrera defensiva en `Defensivo`; Gachi usa cartas de tarot en `Ligero`, gato espectral en `Pesado` y limpieza energética en `Defensivo`.  
**Reason:** Respeta el lore aprobado del elenco jugable y evita que las tres acciones compartan una pose genérica.  
**Source:** `.ai/steering/product.md` y `PLAN.md` (`F24`/`F25`).  
**Impacts:** US-003, FR-007, NFR-001, Out of Scope.

### Questions

No quedan preguntas críticas abiertas.

## 3. Technical Design (HOW)

### 3.1 Summary

Crear un `.aseprite` multi-tag por personaje, importar directamente con `com.unity.2d.aseprite`, generar clips y enlazarlos a un `AnimatorController` propio. La integración debe usar los parámetros existentes `EstaCaminando`, `Ataque`, `AtaquePesado` y `Defensivo` definidos por `AnimacionJugador`.

### 3.2 Requirements Mapping

| Requirement | Design Coverage |
|-------------|-----------------|
| FR-001 | Archivo maestro por entidad |
| FR-002 | Asset & Animation Contract |
| FR-003 | Contrato de densidad y pivote |
| FR-004 | Parámetros de Animator |
| FR-005 | Importación e integración de clips |
| FR-006 | Quality Gates |
| FR-007 | Contrato de habilidades por personaje |
| NFR-001 | Revisión visual y silueta |
| NFR-002 | Importer y densidad |
| NFR-003 | Archivos y alcance de integración |

### 3.3 Component / Scene Structure

```text
Assets/Features/Player/
  Sprites/
    Pachi.aseprite
    Gachi.aseprite
  Animations/
    Pachi.controller
    Gachi.controller
  Prefabs/
    Pachi.prefab
    Gachi.prefab
```

### 3.4 Asset & Animation Contract

#### Pachi

- **Archivo destino:** `Assets/Features/Player/Sprites/Pachi.aseprite`
- **Referencias:** `Assets/Features/Dialogue/Portraits/Retrato_Pachi.aseprite` y la base `64×64` aprobada registrada en `tasks.md`; `references/pachi_idle_reference.png` queda como referencia histórica.
- **Lienzo:** `64×64`, arte útil ~48–56 px, mirando a `+X`
- **Pivote:** `Bottom Center`
- **Paleta:** 8–12 colores; amarillo predominante, negro y tonos de piel coherentes
- **Tags:** `Idle`, `Walk`, `Ligero`, `Pesado`, `Defensivo`
- **Animator:** `EstaCaminando`, `Ataque`, `AtaquePesado`, `Defensivo`
- **Habilidades visuales:** `Ligero` = combo de patadas/capoeira; `Pesado` = deslizamiento bajo; `Defensivo` = dash/carrera defensiva
- **Lore:** Movimiento atlético, piernas claras, peso dinámico y actitud de capoeira; sin armas ni magia

#### Gachi

- **Archivo destino:** `Assets/Features/Player/Sprites/Gachi.aseprite`
- **Referencias:** `references/gachi_idle_reference.png` y `Assets/Features/Dialogue/Portraits/Retrato_Gachi.aseprite`
- **Lienzo:** `64×64`, arte útil ~48–56 px, mirando a `+X`
- **Pivote:** `Bottom Center`
- **Paleta:** 8–12 colores; morado predominante, negro y tonos de piel coherentes
- **Tags:** `Idle`, `Walk`, `Ligero`, `Pesado`, `Defensivo`
- **Animator:** `EstaCaminando`, `Ataque`, `AtaquePesado`, `Defensivo`
- **Habilidades visuales:** `Ligero` = cartas de tarot; `Pesado` = gato espectral; `Defensivo` = limpieza energética
- **Lore:** Gestos esotéricos, carta pequeña en `Ligero`, silueta/sugerencia de gato en `Pesado` y energía de limpieza en `Defensivo`; sin efectos finales

#### Timing de referencia

- `Idle`: 4 frames, 220 ms, loop/pingpong
- `Walk`: 6 frames, 120 ms, loop
- `Ligero`: 4–6 frames, once
- `Pesado`: 4–6 frames, once
- `Defensivo`: 4–6 frames, once

### 3.5 Input / Physics / Audio / UI

- **Input:** No se modifica; `ControladorAccionesJugador` sigue enviando `TipoAccion`.
- **Physics:** No se modifica.
- **Audio:** No se añade audio específico en esta feature.
- **UI:** No se modifica.

### 3.6 Edge Cases

| Case | Expected Behavior |
|------|-------------------|
| Animación de acción sin evento de finalización | El clip debe incluir un evento que invoque `FinalizarAccion(...)` o la integración debe dejarse incompleta |
| Cambio rápido entre acciones | El contrato rechaza acciones mientras `accionEnCurso` es verdadero |
| Dirección izquierda | Se usa `SpriteRenderer.flipX`, nunca escala negativa |
| Pachi/Gachi sin prefab | La feature entrega arte y controllers, pero no desbloquea gameplay |

### 3.7 Technical Decisions

#### TD-001: Controladores separados por personaje

- **Decision:** Crear `Pachi.controller` y `Gachi.controller`.
- **Why:** Evita mezclar clips de personajes con identidad y timings distintos.
- **Trade-off:** Repite configuración básica de Animator.
- **Alternatives considered:** Un controller compartido; descartado porque la integración futura puede requerir clips y estados distintos.

#### TD-002: Tags canónicos

- **Decision:** Mantener los nombres de tags en español canónico del PLAN.
- **Why:** Los tags forman parte del contrato visual aprobado.
- **Trade-off:** Requiere mapeo explícito a nombres de clips/Animator.
- **Alternatives considered:** Tags en inglés; descartado por inconsistencia con el PLAN vigente.

### 3.8 Verification Strategy

- Compilación en Unity Editor sin errores `CS0xxx`.
- Validación manual de clips y parámetros en `Pachi.controller` y `Gachi.controller`.
- Aplicar y registrar los gates de la sección 3.8.1 por separado para cada tag de cada personaje.
- Revisión manual de `Filter Mode`, `Compression`, `MipMaps`, pivote y PPU.
- Ejecutar `PruebaContratoCombate.unity` solo si se integra un prefab de prueba; no se requiere para arte aislado.

#### 3.8.1 Gates por animación

Cada combinación de personaje (`Pachi`, `Gachi`) y tag (`Idle`, `Walk`, `Ligero`, `Pesado`, `Defensivo`) debe superar estos controles después de cada pase y antes de cerrar el arte o dar por validada la integración:

1. **Lectura y oficio:** inspeccionar el tag completo y sus frames con `view_sprite`, incluido zoom `1x`. Confirmar silueta, identidad, pose, paleta de 8–12 colores, iluminación y contorno coherentes, sin halos ni píxeles semitransparentes con color. Las acciones deben comunicar sus habilidades sin depender de efectos finales.
2. **Paleta y limpieza:** ejecutar `get_color_stats` y `lint_sprite`; comprobar que los colores pertenezcan a la paleta acordada y no haya deriva accidental, píxeles huérfanos ni partes desconectadas no intencionales.
3. **Movimiento y estructura:** usar `render_onion_skin`, `get_bounds`, `compare_frames` y `audit_animation`. Verificar poses y volumen coherentes, línea de piso y pivote estables, sin drift accidental, cels faltantes, rotos o completamente transparentes. Permitir el desplazamiento deliberado de una acción cuando conserve su anclaje y lectura visual.
4. **Ritmo:** comprobar cantidad de frames, duraciones y reproducción según 3.4: `Idle` y `Walk` cierran su loop sin salto accidental; `Ligero`, `Pesado` y `Defensivo` se reproducen una vez y son legibles en anticipación, acción y recuperación.
5. **Unity:** comprobar el clip generado, su asociación al estado y el comportamiento del Animator. Las tres acciones deben activar su clip, incluir el evento `FinalizarAccion(...)` correspondiente y regresar a `Idle`/`Walk`. Verificar importador `Animated Sprite`, `Merge Frame`, clips generados, PPU `16`, `Point`, compresión `None`, mipmaps desactivados y pivote efectivo `Bottom Center`, además de ausencia de referencias rotas. Verificar escala `(1,1,1)` cuando exista un prefab dentro del alcance; si no existe, registrar N/A.

Registrar en `tasks.md`, para cada combinación, estado (`pendiente`, `aprobado` o `bloqueado`), fecha, responsable y evidencia verificable de cada control y de la revisión visual. Anotar defectos y su resolución; repetir los controles afectados después de corregir. Un check histórico sin evidencia no acredita la revalidación. Si faltan herramientas o no se ejecuta un control, permanece pendiente y bloquea el cierre correspondiente.

Los GIFs y demás previews se conservan fuera de `Assets/`. Si se usa difusión para un concepto nuevo, respetar la aprobación explícita previa a su adaptación y animación exigida por `art-pipeline.md`; esa aprobación no reemplaza los gates por animación.

### 3.9 Risks

| Risk | Impact | Mitigation |
|------|--------|------------|
| Estados visualmente ambiguos | Alto | Revisar siluetas y poses a `1x` antes de integrar |
| Drift de línea de piso | Medio | Usar `get_bounds`, `compare_frames` y `render_onion_skin` |
| Desalineación con triggers | Alto | Verificar nombres de parámetros y eventos de finalización |
| Escala inconsistente | Alto | Mantener canvas 64×64 y reglas de PPU/pivote |

### 3.10 Implementation FAQ

**Q:** ¿Se deben crear los prefabs de Pachi y Gachi?  
**A:** Solo si la spec de integración los requiere; esta feature entrega el arte y controllers, no gameplay específico.

**Q:** ¿Se deben incluir efectos visuales de cartas, gato o dash?  
**A:** No. El MVP entrega el sprite de personaje y placeholders técnicos si son necesarios.
