# Design: Proyectiles reutilizables y daño común

> Requirements: @requirements.md
> Status: Approved

## 1. Summary

El feature se implementará como un emisor configurable y un prefab de proyectil independiente. El emisor atiende una llamada pública `Lanzar()`; el proyectil se mueve con física 2D, determina el daño por tag e interfaz común, y se devuelve a un pool local del emisor al terminar.

`IDamageable` vivirá en `_Core/Common` y será implementada por los componentes de salud existentes, manteniendo sus políticas actuales de daño. Los assets y la lógica del proyectil se ubicarán en su propia feature. La validación combinará una escena de prueba ejecutable en PlayMode con un validador liviano y pruebas visuales/manuales, sin incorporar assemblies de runtime ni modificar la arquitectura general.

## 2. Requirements Mapping

| Requirement | Design Coverage |
|-------------|-----------------|
| FR-001 | §§4, 5, 6, 8 |
| FR-002 | §§4, 5, 6 |
| FR-003 | §§4, 5, 6, 13 |
| FR-004 | §§5, 6, 9 |
| FR-005 | §§5, 6, 9 |
| FR-006 | §§5, 6, 9 |
| FR-007 | §§4, 10 |
| FR-008 | §§4, 6, 10 |
| FR-009 | §§5, 9, 13 |
| FR-010 | §15 |
| NFR-001 | §§5, 9, 14, 15 |
| NFR-002 | §§4, 5, 16 |

## 3. Technical Approach

### Component responsibilities

- **`LanzadorProyectiles`** owns the serialized attack configuration and the pool for its projectile prefab. Its public `Lanzar()` method is the integration point for code, UnityEvents, or the standalone validation scene.
- **`Proyectil`** owns one active flight: movement, maximum lifetime, collision decisions, the set of already damaged receivers, and return/destruction on completion.
- **`IDamageable`** is the shared damage contract. It exposes the existing `RecibirDano(float cantidad)` behavior without coupling the projectile to player- or enemy-specific health classes.
- **`PoolProyectiles`** is a small non-MonoBehaviour owner for a `UnityEngine.Pool.ObjectPool<Proyectil>`. It is scoped to one launcher/prefab and handles shutdown when that launcher is destroyed.

The launcher passes a snapshot of its settings to each projectile on acquisition. Changing launcher configuration does not modify projectiles already in flight.

### Collision and damage resolution

1. The projectile inspects the collider's GameObject and its parent chain to locate the nearest component implementing `IDamageable`. This supports colliders placed on children while keeping health on the entity root.
2. If the receiver belongs to the emitter or one of its child objects, the collision is ignored.
3. If the receiver's GameObject tag is in the launcher's allowed-tag list, apply damage once to that receiver for this launch and play the configured impact sound. In non-penetrating mode, return the projectile immediately; in penetrating mode, continue.
4. If the collider belongs to a damage receiver whose tag is not allowed, ignore it and continue, even if its layer is also present in the environment mask.
5. If there is no damage receiver and the collider's layer is in the configured environment mask, finish the projectile without damage.
6. Other colliders are ignored.

Target tags are compared on the GameObject that implements `IDamageable`, not on an arbitrary child collider. An empty allowed-tag list therefore damages nothing. The emitter is excluded by its entity transform hierarchy, while other entities with the same tag remain eligible for friendly fire.

The existing project currently registers the `Enemigo` tag. The isolated feature does not retag the player or integrate a character; any additional target tag, such as `Player`, must be registered and assigned when that entity is integrated with a projectile attack.

### Physics and lifecycle

- The projectile prefab uses a 2D trigger collider and a `Rigidbody2D` with gravity disabled. Its velocity is set from the normalized fixed direction and configured speed.
- Continuous 2D collision detection is used for the moving projectile to reduce missed contacts at higher speeds.
- The environment is selected with a serialized `LayerMask`, separate from the tag list. Projectiles do not stop on arbitrary unclassified objects.
- Lifetime is measured per activation and reset on every pool acquisition. Completion stops movement, clears receiver history, disables the visual/collider, and returns the instance to its pool.
- A launched projectile is independent of the emitter's transform and continues after the emitter is destroyed. When the emitter is destroyed, its pool is closed: inactive instances are cleared, and in-flight instances destroy themselves rather than calling back into a destroyed launcher when they finish.

### Audio

The launcher owns optional launch and impact clips. It uses the existing `AudioManager.Instance.PlaySFX` path; the standalone validation scene includes the project's AudioManager. A missing manager must not throw: when an assigned clip cannot be played because the service is absent, emit a warning rather than silently pretending playback succeeded.

## 4. Component / Module Structure

```text
Assets/_Core/Common/
  IDamageable.cs
  IDamageable.cs.meta

Assets/Features/Projectiles/
  Scripts/
    LanzadorProyectiles.cs
    Proyectil.cs
    PoolProyectiles.cs
  Prefabs/
    ProyectilRojo.prefab
  Sprites/
    ProyectilPlaceholder.png
  Tests/
    PlayMode/
      ValidadorProyectilesPlayMode.cs
      ValidadorProyectilesPlayMode.cs.meta
    Scenes/
      PruebaProyectiles.unity
      PruebaProyectiles.unity.meta
```

All new Unity assets and folders receive their corresponding `.meta` files. Scripts remain in the project's existing predefined runtime assembly; no assembly definition is added.

`SaludJugador` and `SaludEnemigo` implement `IDamageable` in place. Their public `RecibirDano(float)` methods and current health/death behavior remain unchanged.

## 5. Data Model / State

### Launcher-owned configuration

Serialized on `LanzadorProyectiles`:

- Projectile prefab.
- Child `Transform` used as the world-space spawn point.
- Fixed world-space direction (`Vector2`), normalized at launch.
- Damage amount, speed, and maximum lifetime.
- Penetrating/non-penetrating mode.
- Allowed Unity tags.
- Environment `LayerMask`.
- Optional launch and impact `AudioClip`s.

Configuration is local to each launcher. The launcher transform itself is the owner identity; when the health component is on the launcher or one of its parents, the nearest `IDamageable` component defines the entity root used for self-hit filtering.

### Per-flight state

Owned by one active `Proyectil` instance:

- Damage and movement settings copied at acquisition.
- Owner/entity transform reference.
- Allowed tags and environment mask for this flight.
- Time elapsed.
- Set of `IDamageable` component identities already damaged during this flight.
- Pool return callback/context.

The set is cleared on every acquisition and return. Receiver identity is the implementing component, so multiple colliders under the same health component produce one damage application.

## 6. API / Integration Contract

The minimal external contract is:

```text
IDamageable.RecibirDano(float cantidad)
LanzadorProyectiles.Lanzar()
```

`Lanzar()` takes no required arguments, so it can be called from an existing attack event or a UnityEvent. Direction, origin, damage and target rules come from launcher configuration. No IA, player input, cooldown, or enemy attack policy is added here.

The projectile prefab owns its `Rigidbody2D`, trigger collider, renderer, and `Proyectil` component. It is activated at the configured spawn position but is not parented to the emitter, preventing it from inheriting emitter translation or scale.

## 7. Security / Permissions / Privacy

Not applicable. This is a local single-player gameplay feature. Target eligibility is a gameplay rule, not a security boundary.

## 8. User Flows

```mermaid
flowchart TD
    A[IA, event, or test requests Lanzar] --> B{Launcher configuration valid?}
    B -- No --> C[Report configuration error and do not spawn]
    B -- Yes --> D[Acquire projectile from this launcher's pool]
    D --> E[Reset state and initialize at spawn point]
    E --> F[Move in fixed direction until lifetime or contact]
    F --> G{Collider classification}
    G -- Self or unauthorized damageable --> H[Ignore and continue]
    G -- Authorized IDamageable --> I[Damage once and play impact SFX]
    I --> J{Penetrating?}
    J -- Yes --> F
    J -- No --> L[Return projectile]
    G -- Environment layer --> L
    G -- Other collider --> F
    F --> K[Maximum lifetime reached]
    K --> L
    L --> M[Reset and pool, or destroy if pool is closed]
```

## 9. Edge Cases

| Case | Expected Behavior |
|------|-------------------|
| Missing projectile prefab or spawn point | `OnValidate` reports the missing setup; a runtime launch reports an error and does not spawn. |
| Zero fixed direction, non-positive speed, or non-positive lifetime | Configuration is reported as invalid; launch is rejected rather than silently substituting values. |
| No allowed tags configured | Projectile can fly and terminate normally but damages no entities. |
| Allowed tag is not registered in Unity | It matches no receiver; editor validation reports the invalid entry where Unity editor tag metadata is available. |
| Collider is on a child of a damageable entity | Resolve the nearest parent `IDamageable`, use its GameObject tag, and count that receiver once. |
| One entity has multiple colliders | Penetrating projectile damages its receiver component once per flight. |
| Same tag as emitter | Ignore the emitter and its descendants; other entities with that tag remain eligible. |
| Non-allowed `IDamageable` collider also has an environment layer | Treat it as a creature and ignore it; it does not stop the projectile. |
| Non-damageable collider on an environment layer | End the flight without applying damage. |
| Non-damageable collider outside the environment mask | Ignore it and continue. |
| A receiver is destroyed between collision callbacks | Skip it safely; do not throw or count it as a successful hit. |
| Pool has no inactive projectile | Create another instance from the configured prefab; pool capacity limits retained inactive instances, not active gameplay shots. |
| Emitter is disabled | Existing projectiles continue; no new launches occur while the launcher is disabled. |
| Emitter is destroyed with shots in flight | Existing shots continue to collision or expiry, then destroy themselves; inactive pooled objects are cleared. |
| AudioManager is absent while a clip is assigned | Do not throw; report a warning. The test scene must include AudioManager for audio verification. |

## 10. Accessibility / UX Notes

- The prefab uses a visible red circular placeholder with a `SpriteRenderer`; replacing the sprite or adding an Animator must not change collision or damage behavior.
- Inspector fields are grouped into origin/direction, damage/flight, target filtering, environment, and audio sections with tooltips and safe validation.
- The visual and sound are optional overrides where specified; invalid required launch configuration is surfaced rather than silently defaulted.

## 11. Observability / Operations

No analytics or runtime telemetry is needed. Use editor validation and explicit error/warning logs for invalid launcher configuration and missing audio service. Collision callbacks must not log per ignored collider to avoid noisy gameplay logs.

## 12. Migration / Rollout

- Add `IDamageable` in `_Core/Common` and implement it on `SaludJugador` and `SaludEnemigo` without renaming or removing their existing public methods.
- Add the projectile feature, prefab, placeholder sprite, PlayMode validator, and standalone test scene.
- Do not alter character prefabs, enemy AI, combat triggers, or production scenes as part of this feature.
- Preserve existing `.meta`/GUID conventions for all new assets. Only the validation scene is excluded from production Build Settings.

## 13. Technical Decisions

### TD-001: Common damage contract in `_Core/Common`

- **Decision:** Define `IDamageable` with the existing `RecibirDano(float cantidad)` method and have both health scripts implement it in place.
- **Why:** Reuses current behavior and creates a stable cross-feature boundary without making projectile code depend on health classes.
- **Trade-off:** The contract communicates damage but does not expose health state or whether a receiver accepted the hit.
- **Alternatives considered:** `GetComponent<SaludJugador/SaludEnemigo>` (rejected: couples projectile to features); redesigning all health behavior (rejected: unnecessary behavior change).

### TD-002: Per-launcher pool using Unity's built-in pool

- **Decision:** Use `UnityEngine.Pool.ObjectPool<Proyectil>` owned by each launcher and configured for its projectile prefab. The pool creates on demand and retains inactive instances up to its configured capacity.
- **Why:** It isolates projectile variants and avoids a global manager while reusing Unity 6's built-in pooling support.
- **Trade-off:** Several launchers using the same prefab maintain separate pools and may retain duplicate inactive instances.
- **Alternatives considered:** One global pool (centralizes reuse but adds shared lifecycle/configuration); instantiate/destroy per shot (simpler but violates the approved reuse decision).

### TD-003: Preserve receiver damage policies

- **Decision:** `SaludJugador` retains its existing 0.5-second cooldown and `SaludEnemigo` retains its current per-hit behavior.
- **Why:** A shared contract should not silently change existing melee/contact combat behavior.
- **Trade-off:** Rapid projectile impacts on the player may be ignored during the existing cooldown, unlike impacts on enemies.
- **Alternatives considered:** Remove the player's cooldown or make all damage policies configurable (both expand the feature and alter existing gameplay).

### TD-004: Tags for targets, layer mask for environment

- **Decision:** Use the launcher tag list only for damageable target eligibility and a separate `LayerMask` to identify blocking environment.
- **Why:** Non-authorized creatures can pass through without damage, while solid scenery can stop the projectile without treating every unrelated collider as a wall.
- **Trade-off:** Level/environment objects must be assigned to layers included by each launcher.
- **Alternatives considered:** Stop on all non-damageable colliders (would block on pickups and props); infer blocking from tags (mixes target and scenery classification).

### TD-005: Local validation scene and harness

- **Decision:** Add an editor-only PlayMode validation harness in the feature's existing assembly, plus a manually inspectable scene. Do not introduce assembly definitions.
- **Why:** Provides repeatable behavior checks and visual/audio validation without a project-wide assembly-boundary change.
- **Trade-off:** Checks are invoked by entering PlayMode with the validation scene; they are not reported as NUnit cases in Unity Test Runner.
- **Alternatives considered:** Dedicated test/runtime assemblies (better Test Runner integration but adds assembly configuration and dependency work); manual-only scene checks (less repeatable).

### TD-006: Continue flights after emitter destruction

- **Decision:** Flights continue after their emitter is destroyed. Pool closure clears inactive instances and active projectiles destroy themselves on completion instead of returning to a dead owner.
- **Why:** Preserves the already-launched attack while avoiding a callback into a destroyed component.
- **Trade-off:** In-flight projectiles may remain until their configured lifetime expires.
- **Alternatives considered:** Cancel all active projectiles when the emitter is destroyed (simpler cleanup but changes expected attack continuity).

## 14. Risks

| Risk | Impact | Mitigation |
|------|--------|------------|
| Incorrect target root/tag resolution for child colliders | High | Resolve the nearest parent `IDamageable`; use its tag and component identity. Include nested and multi-collider fixtures. |
| Fast projectile skips thin colliders | High | Use Rigidbody2D continuous collision detection and test a thin environment collider at representative speed. |
| Environment layers are incomplete | Medium | Validate the configured mask in the test scene and document that scenery layers must be included per launcher. |
| Pool state leaks between launches | High | Reset velocity, elapsed lifetime, owner, copied settings, receiver set, collider and renderer on release/acquisition; test reuse explicitly. |
| Player cooldown changes perceived projectile damage | Medium | Preserve the current cooldown and document it; test the contract call separately from the receiver's existing cooldown policy. |
| Test harness accidentally ships | Low | Keep it editor-only and keep the validation scene out of production Build Settings. |
| Project tags are incomplete for future entities | Medium | Use only registered tags for the isolated fixture; register and assign new target tags when integrating those entities. |

## 15. Verification Strategy

- **Component/PlayMode:** Use test receivers implementing `IDamageable` and verify launch position/direction, allowed and rejected tags, self-immunity, child/multiple colliders, penetration once per receiver, non-penetrating termination, environment mask, lifetime, and pool reuse without stale state.
- **Lifecycle:** Destroy an emitter after launch and verify the shot continues, then expires or impacts without errors and is not returned to a closed pool.
- **Manual scene:** Open `PruebaProyectiles`, enter PlayMode, trigger launch/penetration modes, inspect the red sprite, verify impact sounds through AudioManager, and confirm the scenario can be run repeatedly.
- **Validation output:** The lightweight harness reports pass/fail to the Console and exits after completion; failures include the case name and expected/observed behavior.
- **Build/Editor:** Confirm Unity Editor compiles without errors or missing-reference warnings. No dedicated command-line build/test runner is currently established for this project.

## 16. Implementation FAQ

**Q:** Should the projectile be parented to the character after firing?  
**A:** No. Only the spawn point is a child `Transform`; the projectile moves independently in world space.

**Q:** Which GameObject's tag should be checked when a child collider is hit?  
**A:** The GameObject containing the nearest `IDamageable` component.

**Q:** Does a non-penetrating projectile stop on an unauthorized creature?  
**A:** No. Unauthorized damage receivers are ignored in either mode. Non-penetrating mode ends only after successfully damaging the first eligible receiver.

**Q:** What stops a projectile that does not hit a creature?  
**A:** Its maximum lifetime or a collider on a layer selected in that launcher's environment mask.

**Q:** Does this feature make an enemy fire automatically?  
**A:** No. Call `Lanzar()` from an existing event or future attack system; integrating AI or combat behavior is out of scope.

**Q:** Does `IDamageable` bypass the player's existing damage cooldown?  
**A:** No. It calls the existing `RecibirDano` method, so the player cooldown remains in effect.

**Q:** Are PlayMode checks visible in Unity Test Runner?  
**A:** No. The lightweight editor-only harness runs in the standalone validation scene to avoid adding test/runtime assembly definitions.
