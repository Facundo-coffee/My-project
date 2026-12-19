# Tasks: Luz Mala (asset) y lacayos espectrales

> Spec: @spec.md
> Status: Approved

## Requirement Coverage

| Requirement | Tasks | Notes |
|-------------|-------|-------|
| FR-001 | T6 | Prefabs + muerte limpia |
| FR-002 | T4, T6 | Acción melee + grafo melee |
| FR-003 | T6 | Grafo proyectil (reuso) |
| FR-004 | T1, T2 | Sprites + distinción |
| FR-005 | T5, T6 | Fade-in + fade-out |
| FR-006 | T3, T7 | Luz Mala asset |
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
| T1 | Espectro base `.aseprite` (melee) | Art | none | pending |
| T2 | EspectroProyectil `.aseprite` (recolor + orbe/runa) | Art | T1 | pending |
| T3 | LuzMala `.aseprite` (orbe + aura) | Art | none | pending |
| T4 | `AtacarCuerpoACuerpoAction.cs` | C# | none | pending |
| T5 | `AparicionEspectro.cs` | C# | none | pending |
| T6 | `Espectro.controller` + prefabs + Behavior Graphs | Scene/Prefab | T1, T2, T4, T5 | pending |
| T7 | `LuzMala.prefab` (asset) | Scene/Prefab | T3 | pending |
| T8 | `ValidadorEspectroPlayMode.cs` + `PruebaEspectro.unity` | Scene/Test | T6 | pending |

## Task T1: Espectro base `.aseprite` (melee)

**Discipline:** Art  
**Dependencies:** none  
**Covers:** FR-004, NFR-003

### Work
- [ ] Generar el concepto/arte base del espectro con difusión (Nano Banana / GPT / similar) y someterlo a **gate de aprobación del usuario** (salidas crudas fuera de `Assets/`).
- [ ] Tras la aprobación, adaptar/recortar/cuantizar/limpiar el concepto a pixel art en Aseprite.
- [ ] Crear `Assets/Features/Enemies/Espectros/Sprites/Espectro.aseprite` (lienzo `64x64`, paleta fría ~10 colores).
- [ ] Silueta plana de espíritu flotante (cuerpo inferior ondulado, sin piernas) mirando a `+X`.
- [ ] Sombreado top-left + contorno `1 px`; tags `Idle` (4f), `Walk` (6f), `Attack` (4–6f).
- [ ] Quality Gates Aseprite MCP: `view_sprite`, `get_color_stats`, `lint_sprite`, `audit_animation`.

### Acceptance Criteria
- [ ] Silueta legible a `1x`, sin píxeles sueltos ni colores fuera de paleta.
- [ ] Tags `Idle`, `Walk`, `Attack` con timings del contrato (§3.6).

### Files
- `Assets/Features/Enemies/Espectros/Sprites/Espectro.aseprite` — create
- `Assets/Features/Enemies/Espectros/Sprites/Espectro.aseprite.meta` — create (auto)

### Verification
- [ ] `view_sprite` (MCP) muestra los 3 tags; `get_color_stats` sin colores extraños; `lint_sprite` sin huérfanos; `audit_animation` sin cels rotos.

## Task T2: EspectroProyectil `.aseprite` (recolor + orbe/runa)

**Discipline:** Art  
**Dependencies:** T1  
**Covers:** FR-004

### Work
- [ ] Concepto del detalle distintivo (orbe/runa) por difusión si se desea, con **gate de aprobación del usuario** (salidas crudas fuera de `Assets/`).
- [ ] Derivar de `Espectro.aseprite` (copiar y recolorar a paleta cálida ámbar/verde).
- [ ] Añadir el detalle distintivo (orbe/runa flotante) en la variante de proyectil.
- [ ] Guardar como `EspectroProyectil.aseprite` manteniendo los mismos tags/timings.
- [ ] Quality Gates Aseprite MCP.

### Acceptance Criteria
- [ ] Silueta base idéntica a T1, paleta cálida + detalle distintivo visible a `1x`.
- [ ] Tags `Idle`, `Walk`, `Attack` idénticos en estructura a T1.

### Files
- `Assets/Features/Enemies/Espectros/Sprites/EspectroProyectil.aseprite` — create

### Verification
- [ ] `view_sprite` (MCP) confirma recolor + detalle; `get_color_stats` sin colores extraños.

## Task T3: LuzMala `.aseprite` (orbe + aura)

**Discipline:** Art  
**Dependencies:** none  
**Covers:** FR-006

### Work
- [ ] Generar el concepto/arte base de la Luz Mala con difusión (Nano Banana / GPT / similar) y someterlo a **gate de aprobación del usuario** (salidas crudas fuera de `Assets/`).
- [ ] Tras la aprobación, adaptar/recortar/cuantizar/limpiar el concepto a pixel art en Aseprite.
- [ ] Crear `Assets/Features/Enemies/LuzMala/Sprites/LuzMala.aseprite` (lienzo `64x64`, pivote central).
- [ ] Dibujar orbe (~20–28 px) con núcleo blanco/amarillo y anillos de aura ámbar → violeta.
- [ ] Tag `Idle` (6–8f) con flotación vertical + pulso de aura; Quality Gates MCP.

### Acceptance Criteria
- [ ] La bola de luz se lee como presencia sobrenatural a `1x`, con aura irradiante, sin píxeles semitransparentes.

### Files
- `Assets/Features/Enemies/LuzMala/Sprites/LuzMala.aseprite` — create

### Verification
- [ ] `view_sprite` (MCP) muestra el loop `Idle`; `get_color_stats` dentro de la paleta.

## Task T4: `AtacarCuerpoACuerpoAction.cs`

**Discipline:** C#  
**Dependencies:** none  
**Covers:** FR-002, NFR-001, NFR-003, FR-007

### Work
- [ ] Crear `Assets/Features/Enemies/Behavior/Actions/AtacarCuerpoACuerpoAction.cs` (`Unity.Behavior.Action`).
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

## Task T5: `AparicionEspectro.cs`

**Discipline:** C#  
**Dependencies:** none  
**Covers:** FR-005, FR-007

### Work
- [ ] Crear `Assets/Features/Enemies/Espectros/Scripts/AparicionEspectro.cs`.
- [ ] En `OnEnable`, tween de `SpriteRenderer.color.a` de 0 → 1 (duración configurable ~0.4 s) y SFX opcional de aparición.
- [ ] Validar referencias nulas (`SpriteRenderer`, `AudioManager`) con degradación segura.

### Acceptance Criteria
- [ ] El espectro aparece con fade-in sin alterar la IA; sin errores si falta `AudioManager`/clip.

### Files
- `Assets/Features/Enemies/Espectros/Scripts/AparicionEspectro.cs` — create

### Verification
- [ ] Compila sin `CS0xxx`; validado en T8.

## Task T6: `Espectro.controller` + prefabs + Behavior Graphs

**Discipline:** Scene/Prefab  
**Dependencies:** T1, T2, T4, T5  
**Covers:** FR-001, FR-002, FR-003, FR-005, FR-007, FR-008, NFR-001

### Work
- [ ] Crear `Espectro.controller` con params `EstaCaminando` (Bool), `Atacar` (Trigger), `Grito` (Trigger) y transiciones Idle/Walk/Attack.
- [ ] Crear `EspectroMelee.prefab` (sin `LanzadorProyectiles`) y `EspectroProyectil.prefab` (con `LanzadorProyectiles` + `PuntoSalidaProyectil`), ambos con `ControladorEnemigo2D` + `SaludEnemigo` + `AparicionEspectro` + `BehaviorGraphAgent` + `Rigidbody2D`/`Collider2D`.
- [ ] Cablear `EspectroMelee.asset` (Selector: rango→AtacarCuerpoACuerpo / perseguir) y `EspectroProyectil.asset` (Selector: alineado+disponible→Disparar / mantener distancia) en Unity Editor.
- [ ] Configurar `SaludEnemigo` (vida/daño bajos), cooldowns y `tagsPermitidos = ["Player"]` en el lanzador.

### Acceptance Criteria
- [ ] Ambos prefabs aparecen, se mueven, atacan/disparan y mueren limpiamente en PlayMode.
- [ ] `localScale = (1, 1, 1)` y volteo por `flipX`.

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
**Dependencies:** T3  
**Covers:** FR-006

### Work
- [ ] Crear `Assets/Features/Enemies/LuzMala/Prefabs/LuzMala.prefab` con solo `SpriteRenderer` + `Animator` (loop `Idle`).
- [ ] Confirmar ausencia de `Collider2D`, `IDamageable`, IA y `LanzadorProyectiles`.

### Acceptance Criteria
- [ ] La Luz Mala flota con su animación de aura sin interactuar con el combate.

### Files
- `Assets/Features/Enemies/LuzMala/Prefabs/LuzMala.prefab` — create

### Verification
- [ ] Unity Editor: animación en loop, sin errores (manual/N/A).

## Task T8: `ValidadorEspectroPlayMode.cs` + `PruebaEspectro.unity`

**Discipline:** Scene/Test  
**Dependencies:** T6  
**Covers:** NFR-002 (y verificación de FR-001…FR-006)

### Work
- [ ] Crear `Assets/Features/Enemies/Espectros/Tests/PlayMode/ValidadorEspectroPlayMode.cs` (harness editor-only, sin `.asmdef`).
- [ ] Crear `Assets/Features/Enemies/Espectros/Tests/Scenes/PruebaEspectro.unity` (sin incluir en Build).
- [ ] Cubrir: melee (persecución, orientación, golpe único, sin daño por contacto), proyectil (distancia, alineación, disparo, pool, cooldown), fade-in/out y muerte limpia, distinción visual, reuso de la acción en un agente dummy.

### Acceptance Criteria
- [ ] Todos los casos reportan PASS sin errores de consola.

### Files
- `Assets/Features/Enemies/Espectros/Tests/PlayMode/ValidadorEspectroPlayMode.cs` — create
- `Assets/Features/Enemies/Espectros/Tests/Scenes/PruebaEspectro.unity` — create

### Verification
- [ ] PlayMode en `PruebaEspectro.unity`: PASS; re-ejecutar `PruebaProyectiles.unity` (regresión Spec 003) en PASS.
