# Tasks: Luz Mala (asset) y lacayos espectrales

> Spec: @spec.md
> Status: Approved

## Requirement Coverage

| Requirement | Tasks | Notes |
|-------------|-------|-------|
| FR-001 | T6 | Prefabs + muerte limpia |
| FR-002 | T4, T6 | Acción melee + grafo melee |
| FR-003 | T6 | Grafo proyectil (reuso) |
| FR-004 | T1, T2, T9 | PNG, maestros + distinción |
| FR-005 | T5, T6 | Fade-in + fade-out |
| FR-006 | T3, T9, T7 | PNG, maestro + Luz Mala asset |
| FR-007 | T4, T5, T6 | Clips opcionales |
| FR-008 | T6 | Flash/tambaleo SaludEnemigo |
| NFR-001 | T4, T6 | Telegrafía y orientación |
| NFR-002 | T8 | PlayMode en oleada |
| NFR-003 | T4 | Acción reutilizable + densidad |

## Implementation Readiness Check

| Check | Status | Notes |
|-------|--------|-------|
| Must Have requirements have tasks | Pass | FR-001…FR-006 cubiertos |
| Requirements are covered by design | Pass | spec.md §3.2 |
| Critical Questions are answered | Pass | Q-001, Q-002 answered |
| Tasks have dependencies, acceptance criteria, files, and verification | Pass | Ver cada tarea |
| Verification commands are known or marked manual/N/A | Pass | Unity Editor + PowerShell (manual/N/A) |

## Task Summary

| Task | Title | Discipline | Dependencies | Status |
|------|-------|------------|--------------|--------|
| T1 | PNG del espectro melee y sus animaciones | Art | none | in-progress |
| T2 | PNG del espectro proyectil y sus animaciones | Art | T1 (base aprobada; cierre tras T1) | in-progress |
| T3 | PNG de Luz Mala y su animación | Art | none | in-progress |
| T4 | `AtacarCuerpoACuerpoAction.cs` | C# | none | done |
| T5 | `AparicionEspectro.cs` | C# | none | done |
| T6 | `Espectro.controller` + prefabs + Behavior Graphs | Scene/Prefab | T4, T5; T9 para arte final | done |
| T7 | `LuzMala.prefab` (asset) | Scene/Prefab | T9 para arte final | done |
| T8 | `ValidadorEspectroPlayMode.cs` + `PruebaEspectro.unity` | Scene/Test | T6 para validación integral | done |
| T9 | Ensamblado `.aseprite` y gate de validación humana | Art | T1, T2, T3 | done |
| T10 | Corregir y validar el fade de `SaludEnemigo` | C# / Test | none | done |

## Task T1: PNG del espectro base (melee)

**Discipline:** Art  
**Dependencies:** none  
**Covers:** FR-004, NFR-003

### Work
- [x] Aprobar el concepto y el PNG base del espectro melee.
- [ ] Crear PNG a densidad nativa, a partir del diseño aprobado: `Idle` (4f), `Walk` (6f) y `Attack` (4–8f); documentar lienzo, anclaje, orden, duraciones y reproducción de cada secuencia.
- [ ] Animar `Attack` con una garra levantada y avance visual hacia el enemigo, permitiendo que la pose exceda el cuadrado de referencia sin escalar al personaje (`D-010`).
- [ ] Mantener espíritu flotante sin piernas mirando a `+X`, paleta fría ~10 colores, sombreado top-left y contorno de `1 px`.
- [ ] Revisar las secuencias a `1x` y ampliadas por vecino más cercano; solicitar aprobación visual humana.

### Acceptance Criteria
- [ ] PNG RGBA con `64x64` como referencia de escala y lienzo ampliado si la pose lo requiere; transparencia binaria, silueta legible a `1x`, sin píxeles sueltos ni colores fuera de paleta.
- [ ] Frames, orden y duraciones de `Idle`, `Walk` y `Attack` conformes al contrato (§3.6), con aprobación visual.

### Files
- `scratch/013-luz-mala-lacayos-espectrales/png/espectro-melee/` — PNG y previews de trabajo, fuera de `Assets/`.

### Verification
- [ ] Comprobar dimensiones, alpha, paleta, límites, orden y duraciones; revisar poses, secuencias y lectura a `1x`.

**Revisión de ataque:** El usuario aceptó visualmente `Attack-v11-lunge-pulido` el 2026-12-19, reconociendo que el melee conserva aspectos mejorables y sin solicitar más iteraciones. El avance en el sprite no implica mover el `Transform` ni el collider.

**Pendiente técnico:** El ataque aceptado anticipa 180 ms según §3.6, mientras NFR-001 pide ~250–350 ms de telegrafía melee. Conciliar el ritmo visual y el de gameplay al integrar T4/T6; no se ha validado una solución.

## Task T2: PNG del espectro proyectil

**Discipline:** Art  
**Dependencies:** PNG base aprobado de T1; el cierre de T2 depende del cierre de T1

**Covers:** FR-004

### Work
- [x] Aprobar el diseño corporal base y el recolor ámbar/verde del espectro de proyectil.
- [ ] Reubicar el orbe detrás del personaje en el reposo y las secuencias; revisar la continuidad de su posición.
- [ ] Derivar `Idle` y `Walk` de T1 conservando la silueta; crear `Attack` específico cuyo último frame coincida con la pose de brazos extendidos aceptada por el usuario, sin proyectil dibujado (`D-010`). Documentar orden y duraciones.
- [ ] Revisar las secuencias a `1x` y solicitar aprobación visual humana.

### Acceptance Criteria
- [ ] PNG RGBA con `64x64` como referencia de escala y lienzo ampliado si la pose lo requiere; alpha binario, silueta base idéntica a T1 y detalle distintivo visible a `1x`.
- [ ] `Idle` y `Walk` comparten las poses de T1; el último frame de `Attack` muestra la pose de referencia aceptada, con ambos brazos extendidos y sin proyectil dibujado. El orbe permanece detrás y las secuencias cuentan con aprobación visual.

### Files
- `scratch/013-luz-mala-lacayos-espectrales/png/espectro-proyectil/` — PNG y previews de trabajo, fuera de `Assets/`.

### Verification
- [ ] Comprobar dimensiones, alpha y paleta; verificar la silueta compartida en base, `Idle` y `Walk`, y revisar detalle y poses específicas de `Attack`.

**Revisión de ataque:** El usuario aprobó visualmente `Attack-v13-fluido` el 2026-12-19. La pose final se recuperó de su imagen en `png/espectro-proyectil/pose-final-aprobada/`; el orbe permanece detrás. Hay propuestas de `Idle` y `Walk` con orbe posterior en `orbe-atras-secuencias/`.

## Task T3: PNG de Luz Mala (orbe + aura)

**Discipline:** Art  
**Dependencies:** none  
**Covers:** FR-006

### Work
- [x] Aprobar el concepto de Luz Mala.
- [x] Adaptar el concepto a un PNG base con `64x64` como referencia y solicitar aprobación humana antes de animarlo.
- [ ] Crear 6–8 PNG `Idle` con flotación y pulso de aura; documentar orden y duraciones (~150 ms).
- [ ] Revisar la secuencia a `1x` y solicitar aprobación visual humana.

### Acceptance Criteria
- [ ] PNG RGBA con `64x64` como referencia y lienzo ampliable si el aura lo requiere; alpha binario, orbe de ~20–28 px, núcleo blanco/amarillo y aura ámbar → violeta legibles a `1x`.
- [ ] Secuencia `Idle` con flotación y pulso de aura, orden y duraciones documentados, con aprobación visual.

### Files
- `scratch/013-luz-mala-lacayos-espectrales/png/luz-mala/` — PNG y previews de trabajo, fuera de `Assets/`.

### Verification
- [ ] Comprobar dimensiones, alpha, paleta, límites y duraciones; revisar el loop y su lectura visual.

## Task T4: `AtacarCuerpoACuerpoAction.cs`

**Discipline:** C#  
**Dependencies:** none  
**Covers:** FR-002, NFR-001, NFR-003, FR-007

### Work
- [x] Crear `Assets/Features/Enemies/Behavior/Actions/AtacarCuerpoACuerpoAction.cs` (`Unity.Behavior.Action`).
- [ ] Fases: telegrafía (pausa + trigger de animación + SFX opcional) → golpe (`OverlapCircleAll`, `HashSet<IDamageable>`, tag autorizado, daño único) → recuperación → cooldown por clave (default `"Melee"`).
- [ ] Parámetros configurables: `Self`, `TagObjetivo`, `Dano`, `RadioGolpe`, `OffsetGolpe`, `PausaPrevia`, `DuracionRecuperacion`, `Cooldown`, `ParametroAnimacion`, `SonidoGolpe`.
- [ ] Degradar con seguridad si falta `ControladorEnemigo2D` o `Animator`.

### Acceptance Criteria
- [ ] El golpe aplica `IDamageable.RecibirDano` una sola vez por objetivo válido por golpe.
- [ ] Respeta cooldown y no daña por contacto pasivo.

### Files
- `Assets/Features/Enemies/Behavior/Actions/AtacarCuerpoACuerpoAction.cs` — create

### Verification
- [ ] Compila sin `CS0xxx`; validado en T8.

**Progreso (2026-12-19):** Validado en Unity 6000.5.9f1 (`PruebaEspectro.unity`: `ValidadorAtaqueMeleePlayMode` **9/9 PASS**, 0 errores) y en prefab vivo `EspectroMelee.prefab` (persecución + golpe único `IDamageable` + `PausaPrevia = 0.30s`).

## Task T5: `AparicionEspectro.cs`

**Discipline:** C#  
**Dependencies:** none  
**Covers:** FR-005, FR-007

### Work
- [x] Crear `Assets/Features/Enemies/Espectros/Scripts/AparicionEspectro.cs`.
- [ ] En `OnEnable`, tween de `SpriteRenderer.color.a` de 0 → 1 (duración configurable ~0.4 s) y SFX opcional de aparición.
- [ ] Validar referencias nulas (`SpriteRenderer`, `AudioManager`) con degradación segura.

### Acceptance Criteria
- [ ] El espectro aparece con fade-in sin alterar la IA; sin errores si falta `AudioManager`/clip.

### Files
- `Assets/Features/Enemies/Espectros/Scripts/AparicionEspectro.cs` — create

### Verification
- [ ] Compila sin `CS0xxx`; validado en T8.

**Progreso (2026-12-19):** Validado en Unity 6000.5.9f1 (`ValidadorAparicionEspectroPlayMode` **12/12 PASS**, 1 SKIP por `AudioManager` existente, 0 errores) y en prefab vivo `EspectroMelee.prefab` (fade-in `0.00 → 1.00`).

## Task T6: `Espectro.controller` + prefabs + Behavior Graphs

**Discipline:** Scene/Prefab  
**Dependencies:** T4 y T5 para integración funcional; T9 para finalizar el arte visual.

**Covers:** FR-001, FR-002, FR-003, FR-005, FR-007, FR-008, NFR-001

### Work
- [x] Preparar componentes, grafo y referencias finales con los maestros `.aseprite` aprobados en T9.
- [x] Crear `Espectro.controller` (`EstaCaminando`, `Atacar`, `Grito`, transiciones Idle/Walk/Attack) y `EspectroProyectil.overrideController` (clips propios de `EspectroProyectil.aseprite`).
- [x] Verificar en Unity el pivote `Bottom Center`, `16 PPU` y filtros `Point` / `Compression: None` / `MipMaps: Off` de ambos espectros.
- [x] Crear `EspectroMelee.prefab` (sin `LanzadorProyectiles`) y `EspectroProyectil.prefab` (con `LanzadorProyectiles` + `PuntoSalidaProyectil`), ambos con `ControladorEnemigo2D` + `SaludEnemigo` + `AparicionEspectro` + `BehaviorGraphAgent` + `Rigidbody2D` cinemático + `BoxCollider2D` (sólido + trigger).
- [x] Cablear `EspectroMelee.asset` (guarda AND: en rango + `"Melee"` disponible → `AtacarCuerpoACuerpoAction` con `PausaPrevia = 0.30s`; fallback persecución) y `EspectroProyectil.asset` (guarda AND: rango mínimo + `"Reposicionamiento"` disponible → `ReposicionarDeObjetivoAction`; guarda AND: alineado + rango horizontal + `"Disparo"` disponible → `DispararProyectilAction`; fallback alinear).
- [x] Configurar `SaludEnemigo` (melee 40 HP, proyectil 30 HP), cooldowns y `tagsPermitidos = ["Player"]` en el lanzador.

### Acceptance Criteria
- [x] Ambos prefabs aparecen, se mueven, atacan/disparan y mueren limpiamente en PlayMode (15/15 PASS en prueba viva).
- [x] `localScale = (1, 1, 1)` y volteo por `flipX`.

### Files
- `Assets/Features/Enemies/Espectros/Animaciones/Espectro.controller` — create
- `Assets/Features/Enemies/Espectros/Prefabs/EspectroMelee.prefab` — create
- `Assets/Features/Enemies/Espectros/Prefabs/EspectroProyectil.prefab` — create
- `Assets/Features/Enemies/Espectros/Behavior/EspectroMelee.asset` — create
- `Assets/Features/Enemies/Espectros/Behavior/EspectroProyectil.asset` — create

### Verification
- [ ] Unity Editor: sin errores de consola; grafo sin nodos rotos (manual/N/A).

## Task T7: `LuzMala.prefab` (asset)

**Discipline:** Scene/Prefab  
**Dependencies:** T9 para finalizar el arte visual; la preparación funcional puede adelantarse (`D-012`).

**Covers:** FR-006

### Work
- [x] Crear `Assets/Features/Enemies/LuzMala/Prefabs/LuzMala.prefab` con solo `SpriteRenderer` + `Animator` (`LuzMala.controller`, loop `Idle`).
- [x] Verificar en Unity el pivote `Center` (corregido de `BottomCenter` a `Center`), `16 PPU` y filtros de importación de Luz Mala.
- [x] Confirmar ausencia de `Collider2D`, `IDamageable`, IA y `LanzadorProyectiles`.

### Acceptance Criteria
- [x] La Luz Mala flota con su animación de aura sin interactuar con el combate (verificado en Play Mode).

### Files
- `Assets/Features/Enemies/LuzMala/Prefabs/LuzMala.prefab` — create

### Verification
- [ ] Unity Editor: animación en loop, sin errores (manual/N/A).

## Task T8: `ValidadorEspectroPlayMode.cs` + `PruebaEspectro.unity`

**Discipline:** Scene/Test  
**Dependencies:** T6  
**Covers:** NFR-002 (y verificación de FR-001…FR-006)

### Work
- [x] Crear `Assets/Features/Enemies/Espectros/Tests/PlayMode/ValidadorEspectroPlayMode.cs` (harness editor-only, sin `.asmdef`).
- [x] Crear `Assets/Features/Enemies/Espectros/Tests/Scenes/PruebaEspectro.unity` (sin incluir en Build).
- [x] Cubrir: melee (persecución, orientación, golpe único, sin daño por contacto), proyectil (retirada ante proximidad, distancia, alineación, disparo, pool, cooldown), fade-in/out y muerte limpia, distinción visual, reuso de la acción en un agente dummy.

### Acceptance Criteria
- [x] Todos los casos reportan PASS sin errores de consola.

### Files
- `Assets/Features/Enemies/Espectros/Tests/PlayMode/ValidadorEspectroPlayMode.cs` — create
- `Assets/Features/Enemies/Espectros/Tests/Scenes/PruebaEspectro.unity` — create

### Verification
- [x] PlayMode en `PruebaEspectro.unity`: PASS; re-ejecutar `PruebaProyectiles.unity` (regresión Spec 003) en PASS.

**Progreso (2026-12-19, Unity 6000.5.9f1 vía `com.unity.pipeline`):**
- Edit Mode structural check: **42/42 PASS** (`16 PPU`, `Point`, `MipMaps Off`, pivotes, `localScale=(1,1,1)`, componentes).
- Live prefabs Play Mode (`EspectroMelee`, `EspectroProyectil`, `LuzMala`): **15/15 PASS**, 0 errores.
- `PruebaEspectro.unity`: `ValidadorAtaqueMeleePlayMode` **9/9 PASS**, `ValidadorAparicionEspectroPlayMode` **12/12 PASS** (1 SKIP `AudioManager`), `ValidadorDistanciaEspectroPlayMode` **7/7 PASS**, 0 errores.
- Regresiones: `PruebaProyectiles.unity` **7/7 PASS**, `PruebaAlmaMula.unity` **7/7 PASS**, 0 errores.

## Task T9: Ensamblado Aseprite y gate de validación humana

**Discipline:** Art

**Dependencies:** T1, T2, T3

**Covers:** FR-004, FR-006, NFR-003

### Work
- [x] Ensamblar los PNG aprobados en `Espectro.aseprite`, `EspectroProyectil.aseprite` y `LuzMala.aseprite`. Usar un lienzo común suficientemente grande por maestro; si los PNG difieren de tamaño, agregar transparencia y registrar offsets sin reescalar, conservando densidad y anclaje.
- [x] Configurar los tags, orden, duraciones y modos de reproducción de §3.6; documentar los pivotes previstos (`Bottom Center` para espectros y `Center` para Luz Mala) para verificar en Unity.
- [x] Ejecutar los controles de arte y animación con Aseprite MCP si está disponible, o registrar comprobaciones manuales/equivalentes de colores, píxeles huérfanos, límites, continuidad y cels.
- [x] Presentar los tres maestros y sus animaciones para **aprobación humana explícita** antes de finalizar la integración visual de T6 y T7; registrar resultado y correcciones.

### Acceptance Criteria
- [x] Los tres maestros y sus tags coinciden con los PNG aprobados y el contrato de §3.6.
- [x] Controles técnicos documentados y gate humano aprobado; el gate no sustituye las verificaciones técnicas.

### Files
- `Assets/Features/Enemies/Espectros/Sprites/Espectro.aseprite` y `EspectroProyectil.aseprite` — create.
- `Assets/Features/Enemies/LuzMala/Sprites/LuzMala.aseprite` — create.
- Archivos `.meta` correspondientes — conservar y verificar al integrar en Unity.

### Verification
- [x] Revisar cada maestro, sus tags, frames, timings, paleta y límites; inspeccionar las animaciones a `1x`.
- [x] Registrar la evidencia de controles técnicos y la aprobación humana antes de finalizar la integración visual de T6 y T7.

**Progreso (2026-12-19, Aseprite MCP):**
- `Espectro.aseprite` (`112×80`, RGB, 18 frames, capa `Espectro`, paleta de 10 colores fríos, pivote `Bottom Center` `(56, 80)` / `(0.5, 0)`):
  - `Idle` (f1–f4, `forward`, `220 ms`): desde `Idle-v2/frame_01..04.png` (`64×64` con offset `(24, 16)`).
  - `Walk` (f5–f10, `forward`, `120 ms`): desde `Walk-v2/walk_01..06.png` (`64×64` con offset `(24, 16)`).
  - `Attack` (f11–f18, `forward`, `[50, 40, 30, 30, 30, 60, 50, 50] ms`, total `340 ms`): desde `Attack-v11-lunge-pulido/01..08.png` (`112×80` en `(0, 0)`). Diferencia `Idle-v2 f1@(24,16)` vs `Attack f11`: `0 px`.
  - QA MCP: `audit_animation` 18/18 cels, 0 overlaps, 0 out-of-range; `alpha` binario (`nonbin=0` en los 18 frames), `10` colores exactos en todos los frames; base `y=78` constante (`2 px` de margen); `lint_sprite` f1: 1 pieza, 0 detached, 0 lone pixels (57 huérfanos de sombreado heredados del arte aprobado).
- `EspectroProyectil.aseprite` (`96×80`, RGB, 18 frames, capa `EspectroProyectil`, paleta de 10 colores cálidos, pivote `Bottom Center` `(48, 80)` / `(0.5, 0)`):
  - `Idle` (f1–f4, `forward`, `220 ms`): desde `orbe-atras-secuencias/Idle/01..04.png` (`96×80` en `(0, 0)`).
  - `Walk` (f5–f10, `forward`, `120 ms`): desde `orbe-atras-secuencias/Walk/01..06.png` (`96×80` en `(0, 0)`).
  - `Attack` (f11–f18, `forward`, `[50, 40, 40, 30, 30, 40, 40, 40] ms`, total `310 ms`): desde `Attack-v13-fluido/01..08.png` (`96×80` en `(0, 0)`). Diferencia `Idle f1` vs `Attack f11`: `0 px`.
  - QA MCP: `audit_animation` 18/18 cels, 0 overlaps, 0 out-of-range; `alpha` binario (`nonbin=0`), `10` colores exactos en todos los frames; base `y=78` constante; `lint_sprite` f1: 2 piezas (`1310` cuerpo + orbe posterior de `53 px` en `(32, 21)` `9×9`), 0 lone pixels (57 huérfanos heredados del recolor).
- `LuzMala.aseprite` (`64×64`, RGB, 8 frames, capa `LuzMala`, paleta de 11 colores, pivote `Center` `(32, 32)` / `(0.5, 0.5)`):
  - `Idle` (f1–f8, `forward`, `150 ms`, total `1200 ms`): desde `luz-mala/Idle/idle_01..08.png` (`64×64` en `(0, 0)`).
  - QA MCP: `audit_animation` 8/8 cels, 0 overlaps, 0 out-of-range; `alpha` binario (`nonbin=0`), `11` colores exactos en todos los frames (1 más que la guía `~10` de §3.6, heredado de los PNG aprobados); `lint_sprite` f1: 1 pieza, 0 detached, 0 lone pixels (43 huérfanos de aura heredados).
- **Previews (fuera de `Assets/`):** `scratch/013-luz-mala-lacayos-espectrales/aseprite-previews/` (contact sheets `view_sprite` y 7 GIFs `4x` sobre `#232030`).
- **Gate humano (2026-12-19):** **Aprobado explícitamente por el usuario** sobre los tres maestros `.aseprite` y sus previews (sin correcciones pendientes en el arte).
- **Pendiente en Unity (T6/T7/T8/T10):** generación/verificación de `.aseprite.meta` en Unity (`Filter Mode: Point`, `Compression: None`, `MipMaps: Off`, PPU canónico, pivotes `Bottom Center` / `Center`), creación de `Espectro.controller`, prefabs y Behavior Graphs, y conciliación de telegrafía melee (180 ms visual vs 250–350 ms NFR-001).

**Nota:** `scratch/` está ignorado por Git. Conservar los PNG y manifiestos hasta aprobar el gate de T9; no considerar esos archivos temporales como maestros versionados.

## Task T10: Corregir y validar el fade de `SaludEnemigo`

**Discipline:** C# / Test

**Dependencies:** none

**Covers:** FR-005

### Work
- [x] Corregir el flash y el fade de muerte para conservar el alpha vigente (`D-014`).
- [x] Añadir casos de regresión para daño, flash y muerte durante y después de la aparición.
- [x] Ejecutar las pruebas en Unity y comprobar la regresión de los enemigos existentes.

### Acceptance Criteria
- [x] El alpha no salta a opaco al morir durante la aparición ni se restaura al terminar un flash.
- [x] Los enemigos existentes conservan daño, flash, muerte y destrucción sin errores.

### Files
- `Assets/Features/Enemies/Scripts/SaludEnemigo.cs` — modificar.
- `Assets/Features/Enemies/Espectros/Tests/PlayMode/ValidadorAparicionEspectroPlayMode.cs` — ampliar pruebas.

### Verification
- [x] Ejecutar el validador en `PruebaEspectro.unity` y las regresiones de enemigos en Unity.

**Progreso (2026-12-19, Unity 6000.5.9f1):** `ValidadorAparicionEspectroPlayMode` **12/12 PASS** (incluyendo daño/flash/muerte durante fade) y `PruebaAlmaMula.unity` **7/7 PASS**, 0 errores.
