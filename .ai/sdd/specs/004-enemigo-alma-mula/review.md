# Review: Enemigo Alma Mula y comportamientos reutilizables en Unity Behavior

> Requirements: @requirements.md
> Design: @design.md
> Tasks: @tasks.md
> Scope / Gate: Revisión parcial (`.status` = `implementation:in-progress`; `.status` no se avanza a `review:done`)
> Date: 2026-12-16

## Coverage Check

| Requirement | Expected Coverage | Status | Evidence / Notes |
|-------------|-------------------|--------|------------------|
| **FR-001** (Selección por tag configurable) | `BuscadorObjetivoPorTag` + acciones/condiciones (`T1, T2, T3, T5`) | Partial | `BuscadorObjetivoPorTag.cs` maneja default `"Player"`, tags vacíos/no registrados y objetos destruidos sin excepciones. Falta revalidar objetivo destruido durante `ActualizarTelegrafia()` en `EmbestirObjetivoAction.cs` (Issue 6) y falta ejecución PlayMode registrada. |
| **FR-002** (Movimiento con rango y alineación vertical) | `BuscarYPosicionarObjetivoAction` (`T2, T5`) | Pass (código) | `BuscarYPosicionarObjetivoAction.cs` prioriza eje Y (`PesoVertical`, factor horizontal `0.35f`), respeta `RangoDeseado`, orienta vía `ControladorEnemigo2D` y limpia estado en `OnEnd()`. Pendiente verificación en Unity PlayMode (`T5`). |
| **FR-003** (Reposicionamiento con pausa, retirada, obstáculos y cooldown) | `ReposicionarDeObjetivoAction` (`T2, T5`) | Partial | La acción `ReposicionarDeObjetivoAction.cs` implementa pausa previa, retirada opuesta (con fallback si superpuestos), corte por distancia/tiempo/obstáculo y cooldown. Sin embargo, el guard de Rama 1 en `AlmaMula.asset` usa `m_RequiresAllConditions: 0` (OR), disparando reposicionamiento fuera de `RangoMinimo` (Issue 1). |
| **FR-004** (Disparo horizontal reutilizando Spec 003) | `LanzadorProyectiles.Lanzar(Vector2)` + `DispararProyectilAction` (`T1, T2, T5`) | Partial | `LanzadorProyectiles.cs` añade `Lanzar(Vector2)` manteniendo `Lanzar()` retrocompatible; `DispararProyectilAction.cs` orienta, espeja `puntoSalida` y dispara horizontalmente con cooldown. Pendiente validar ambos sentidos (el validador solo prueba izquierda) y ejecutar no-regresión de `PruebaProyectiles.unity` (Issue 5). |
| **FR-005** (Embestida telegrafiada con daño único y recuperación) | `EmbestirObjetivoAction` (`T2, T5`) | Pass (código) | `EmbestirObjetivoAction.cs` implementa telegrafía, carga recta horizontal, `OverlapCircleAll` + `HashSet<IDamageable>` (daño único excluyendo al emisor y filtrando por tag), corte por obstáculo, recuperación y cooldown. Verificación PlayMode pendiente (`T5`) y observar Issue 4 y Issue 6. |
| **FR-006** (Ciclo reactivo en `AlmaMula.asset`) | `AlmaMula.asset` + 3 condiciones (`T3, T4, T5`) | Fail | `AlmaMula.asset` está cableado con las 3 ramas y Blackboard (`RangoMinimo=2.2`, `DistanciaSegura=4.5`, `RangoDeseado=5`, `RangoAtaque=7`, `ToleranciaVertical=0.4`), pero ambos `ConditionalGuardModifier` (`rid: 1577608069342036195` y `1577608069342036196`) tienen `m_RequiresAllConditions: 0` (OR en lugar de AND), rompiendo las guardas de reposicionamiento y ataque alineado (Issue 1). |
| **FR-007** (Prefab jugable, `SaludEnemigo` y muerte limpia) | `AlmaMula.prefab`, `ControladorEnemigo2D`, `SaludEnemigo` (`T1, T4, T5`) | Partial | `AlmaMula.prefab` incluye los componentes requeridos (Tag `Enemigo`, Layer 8, `SaludEnemigo`, `LanzadorProyectiles`, `ControladorEnemigo2D`, `BehaviorGraphAgent`, `PuntoSalidaProyectil`). En `SaludEnemigo.Morir()`, `ControladorEnemigo2D` se deshabilita antes de disparar `AlMorir`, dejando inoperante `AlMorirEnemigo` de `TD-004` aunque `SaludEnemigo` igual desactiva `BehaviorGraphAgent` (Issue 3). |
| **FR-008** (Animaciones existentes y audio opcional — *Should Have*) | `AlmaMula.controller`, `ControladorEnemigo2D` (`T1, T4, T5`) | Fail | `ControladorEnemigo2D` degrada sin errores ante Animator/Audio faltantes, pero `AlmaMula.controller` mantiene `m_CanTransitionToSelf: 1` en `AnyState -> AlmamulaCaminando_Clip` y `AnyState -> AlmaMulaGrito_Clip`, y `m_HasExitTime: 1` al salir de caminar (Issue 2). Además se añadió el clip `Telegraf_Embestida.anim` no contemplado en la spec (Issue 4). |
| **FR-009** (Reutilización independiente de comportamientos) | `Assets/Features/Enemies/Behavior/` (`T1, T2, T3, T5`) | Pass (código) | Ninguna de las 4 acciones ni 3 condiciones referencia a Alma Mula ni scripts de `Player/`; todas exponen variables de Blackboard y degradan si falta `ControladorEnemigo2D`. |
| **NFR-001** (Estabilidad, nulos, obstáculos, anti-ping-pong) | Guardas de nulidad, `HayObstaculoEn`, histéresis (`T1–T5`) | Partial | Validaciones de nulidad y chequeo de obstáculos implementados; histéresis correcta en Blackboard (`2.2 < 4.5 <= 5.0`), pero rota en ejecución por `m_RequiresAllConditions: 0` (Issue 1) y falta revalidación durante telegrafía (Issue 6). |
| **NFR-002** (Claridad de combate — `P-003`) | Telegrafía, recuperación, orientación, gizmos (`T2, T4, T5`) | Partial | Telegrafía/recuperación, espejado de `puntoSalidaProyectil` y `OnDrawGizmosSelected()` implementados; `AlmaMula.controller` con `CanTransitionToSelf=1` degrada el feedback visual al caminar (Issue 2). |
| **NFR-003** (Modularidad y configurabilidad — `P-004`) | Blackboard/Inspector y Vertical Slice (`T1–T4`) | Partial | Separación limpia bajo `Features/Enemies/Behavior/` y `Features/Enemies/AlmaMula/` sin `.asmdef`. Sin embargo, `sobrescribirEmbestidaDesdeInspector = 1` en `AlmaMula.prefab` oculta silenciosamente la configuración de embestida del Blackboard (Issue 4). |

## Task Completion Check

| Task | Status | Evidence / Notes |
|------|--------|------------------|
| **T1** (`LanzadorProyectiles` + base reutilizable) | Partial | Código compilado sin errores (`LanzadorProyectiles.cs`, `BuscadorObjetivoPorTag.cs`, `ControladorEnemigo2D.cs` + `.meta`). Queda abierto el bug de orden de `AlMorir` (`TD-004`, Issue 3) y la verificación PlayMode de `PruebaProyectiles.unity`. |
| **T2** (4 acciones atómicas Unity Behavior) | Partial | Las 4 acciones compilan con `[Serializable, GeneratePropertyBag]`, `[NodeDescription]` y GUIDs únicos bajo `Action/Enemies`. Falta confirmar verificación en Unity Editor y corregir Issue 4 / Issue 6. |
| **T3** (3 condiciones reutilizables Unity Behavior) | Pass (código) | Las 3 condiciones compilan con `[Condition]` y GUIDs únicos bajo `Conditions/Enemies`, retornando `false` de forma segura si falta el objetivo. Pendiente confirmación explícita en Unity Editor. |
| **T4** (`AlmaMula.asset`, `AlmaMula.prefab`, `AlmaMula.controller`) | Fail | `AlmaMula.prefab` y `AlmaMula.asset` existen, pero `tasks.md` mantiene pendiente el cableado/criterios de `AlmaMula.asset` y hay 2 defectos de severidad alta: `m_RequiresAllConditions: 0` en `AlmaMula.asset` (Issue 1) y transiciones sin corregir en `AlmaMula.controller` (Issue 2), además de overrides no documentados (Issue 4). |
| **T5** (Validación PlayMode y no-regresión Spec 003) | Partial | `ValidadorAlmaMulaPlayMode.cs` y `PruebaAlmaMula.unity` creados (excluida de `EditorBuildSettings.asset`), pero no hay evidencia de ejecución en PlayMode (`PruebaAlmaMula.unity` ni `PruebaProyectiles.unity`), la escena conserva overrides extremos en `AlmaMula` (Issue 4) y el validador no cubre disparo a derecha ni el grafo runtime `AlmaMula.asset` (Issue 5). |

## Design Check

| Design Area / Decision | Status | Notes |
|------------------------|--------|-------|
| **TD-001** (`ControladorEnemigo2D` + 4 Actions atómicas) | Partial | Arquitectura seguida, pero `ControladorEnemigo2D` incorporó `sobrescribirEmbestidaDesdeInspector` con 10 campos específicos de embestida no previstos en el diseño (Issue 4). |
| **TD-002** (Sobrecarga retrocompatible `Lanzar(Vector2)`) | Pass | Implementado limpiamente en `LanzadorProyectiles.cs` delegando `Lanzar()` a `Lanzar(direccion)` (pendiente confirmar no-regresión en `PruebaProyectiles.unity`). |
| **TD-003** (Cooldowns por clave + `AccionDisponibleCondition`) | Pass | Implementado con claves por defecto consistentes (`"Disparo"`, `"Embestida"`, `"Reposicionamiento"`). |
| **TD-004** (Detención por `SaludEnemigo.AlMorir`) | Fail | La suscripción en `ControladorEnemigo2D` se desuscribe en `OnDisable()` cuando `SaludEnemigo.Morir()` deshabilita todos los `Behaviour` antes de invocar `AlMorir` (Issue 3). |
| **TD-005** (Validación PlayMode local sin `.asmdef`) | Partial | Patrón replicado en `ValidadorAlmaMulaPlayMode.cs` sin `.asmdef`; falta ejecución en Unity PlayMode y cobertura de disparo a derecha + grafo runtime (Issue 5). |
| **Despliegue / Build Settings (`design.md` §12)** | Pass | Verificado en `ProjectSettings/EditorBuildSettings.asset`: `PruebaAlmaMula.unity` no está incluida en Build Settings. |

## Code Quality Check

- [x] Follows project conventions (`conventions.md`, `P-003`, `P-004`, `P-005`, nombres en español, `[Header]`/`[Tooltip]`, gizmos en `ControladorEnemigo2D`)
- [x] No obvious duplication
- [ ] Error/loading/empty states handled *(falla revalidación de objetivo destruido durante telegrafía en `EmbestirObjetivoAction.cs` y orden de `AlMorir` en `SaludEnemigo.cs`)*
- [x] Types are appropriate (`BlackboardVariable<T>`, `IDamageable`, `LayerMask`, `HashSet<IDamageable>`)
- [x] Security/privacy considerations are handled (N/A cliente single-player local)
- [x] Accessibility / UX considerations are handled where relevant (telegrafía + recuperación, gizmos de depuración; pendiente corregir loop de animación en `AlmaMula.controller`)
- [ ] No unnecessary complexity *(duplicación de fuente de verdad entre Blackboard y `sobrescribirEmbestidaDesdeInspector` en `ControladorEnemigo2D.cs`)*

## Verification

```text
Command: dotnet build Assembly-CSharp.csproj -nologo
Exit code: 0
Summary: Build succeeded — 0 Error(s), 1 Warning preexistente fuera de alcance (CS0618 en Assets/_Core/SceneManagement/AdministradorEscenas.cs:36).
Verdict: PASS (compilación C#)

Command: Unity Editor PlayMode (PruebaAlmaMula.unity y PruebaProyectiles.unity)
Exit code: N/A (entorno CLI sin sesión interactiva de Unity Editor)
Summary: Pendiente de ejecución manual en Unity Editor PlayMode y registro de PASS/FAIL en Console. Inspección estática de YAML reveló defectos bloqueantes en AlmaMula.asset y AlmaMula.controller.
Verdict: FAIL (verificación PlayMode pendiente + defectos estáticos en assets)
```

## Issues Found

### Issue 1: `m_RequiresAllConditions: 0` (OR en lugar de AND) en guardas de `AlmaMula.asset`

- **Severity:** High
- **File:** `Assets/Features/Enemies/AlmaMula/AlmaMula.asset` (`rid: 1577608069342036195` y `rid: 1577608069342036196`, líneas 2426–2460)
- **Problem:** Ambos `ConditionalGuardModifier` tienen `m_RequiresAllConditions: 0`, lo que según `ConditionUtils.CheckConditions` evalúa las condiciones con lógica `OR` en lugar de `AND`. Esto hace que Rama 1 (`Reposicionar`) se dispare siempre que `"Reposicionamiento"` no esté en cooldown sin importar `RangoMinimo`, y que Rama 2 (`Ataque`) entre apenas esté alineada en Y o dentro de `RangoAtaque` sin exigir ambas condiciones.
- **Requirement/Task Impact:** `FR-003`, `FR-006`, `NFR-001`, `T4`
- **Suggested Fix:** Configurar `RequiresAllConditions = true` (`m_RequiresAllConditions: 1`) en ambos `ConditionalGuardModifier` desde el Behavior Graph Editor de Unity.

### Issue 2: Transiciones sin corregir en `AlmaMula.controller`

- **Severity:** High
- **File:** `Assets/Features/Enemies/AlmaMula/Animaciones/AlmaMula.controller` (líneas 27, 189 y 290)
- **Problem:** Las transiciones `AnyState -> AlmaMulaGrito_Clip` (línea 27) y `AnyState -> AlmamulaCaminando_Clip` (línea 189) conservan `m_CanTransitionToSelf: 1`, y la transición de salida `AlmamulaCaminando_Clip -> Exit` (línea 290) conserva `m_HasExitTime: 1`, en contra de lo especificado en `design.md` §9 y §12 (reemplazando también el patrón previsto con `Telegraf_Embestida`).
- **Requirement/Task Impact:** `FR-008`, `NFR-002`, `T4`
- **Suggested Fix:** Establecer `m_CanTransitionToSelf: 0` en `AnyState -> AlmaMulaGrito_Clip` y `AnyState -> AlmamulaCaminando_Clip`, y `m_HasExitTime: 0` en `AlmamulaCaminando_Clip -> Exit` dentro de Animator Controller en Unity Editor.

### Issue 3: `SaludEnemigo.Morir()` deshabilita `ControladorEnemigo2D` antes de emitir `AlMorir`

- **Severity:** Medium
- **File:** `Assets/Features/Enemies/Scripts/SaludEnemigo.cs` (líneas 80–96) y `Assets/Features/Enemies/Behavior/ControladorEnemigo2D.cs` (líneas 96–102, 333–342)
- **Problem:** `SaludEnemigo.Morir()` deshabilita todos los `Behaviour` del GameObject (`b.enabled = false`) antes de invocar `AlMorir?.Invoke(this)`. Eso dispara `ControladorEnemigo2D.OnDisable()`, que se desuscribe de `saludEnemigo.AlMorir -= AlMorirEnemigo` antes de que el evento se dispare, dejando sin efecto `AlMorirEnemigo` (`TD-004`). Aunque `SaludEnemigo` igual desactiva `BehaviorGraphAgent`, la limpieza explícita de `ControladorEnemigo2D` (`estaActivo = false`, `DetenerMovimiento()`) no llega a ejecutarse vía el evento.
- **Requirement/Task Impact:** `FR-007`, `TD-004`, `T1`
- **Suggested Fix:** Invocar `AlMorir?.Invoke(this)` antes del bucle que deshabilita los `Behaviour` en `SaludEnemigo.Morir()`, o desacoplar la limpieza en `ControladorEnemigo2D.OnDisable()` validando `saludEnemigo.EstaMuerto`.

### Issue 4: Desviación no documentada (`sobrescribirEmbestidaDesdeInspector`, `Telegraf_Embestida.anim`) y overrides extremos en `PruebaAlmaMula.unity`

- **Severity:** Medium
- **File:** `Assets/Features/Enemies/Behavior/ControladorEnemigo2D.cs` (líneas 29–45), `Assets/Features/Enemies/Behavior/Actions/EmbestirObjetivoAction.cs` (líneas 306–346), `Assets/Features/Enemies/AlmaMula/Prefabs/AlmaMula.prefab` (líneas 318–326), `Assets/Features/Enemies/AlmaMula/Tests/Scenes/PruebaAlmaMula.unity` (líneas 407–430) y `Assets/Features/Enemies/AlmaMula/Animaciones/Telegraf_Embestida.anim`
- **Problem:** Se añadieron campos `sobrescribirEmbestidaDesdeInspector` en `ControladorEnemigo2D` y el nuevo clip `Telegraf_Embestida.anim` sin actualizar `requirements.md`/`design.md` (que excluían clips nuevos y fijaban el Blackboard como fuente de parámetros). En `AlmaMula.prefab`, `sobrescribirEmbestidaDesdeInspector: 1` pisa el `RadioImpacto` (`0.6` en Blackboard vs `0.3` en prefab), y `PruebaAlmaMula.unity` aplica overrides extremos (`embestidaVelocidad: 20`, `embestidaDistanciaMaxima: 30`, `embestidaDuracionTelegrafia: 2`, `embestidaDano: 30`) que pueden invalidar pruebas manuales del prefab.
- **Requirement/Task Impact:** `FR-005`, `FR-008`, `NFR-003`, `TD-001`, `T2`, `T4`, `T5`
- **Suggested Fix:** Decidir si se conserva `sobrescribirEmbestidaDesdeInspector` y `Telegraf_Embestida.anim` (documentándolo explícitamente en `design.md` / `requirements.md`) o se revierte para respetar `NFR-003` (Blackboard como fuente única), y limpiar los overrides de escena en `PruebaAlmaMula.unity`.

### Issue 5: Verificación PlayMode pendiente y huecos de cobertura en `ValidadorAlmaMulaPlayMode.cs`

- **Severity:** Medium
- **File:** `Assets/Features/Enemies/AlmaMula/Tests/PlayMode/ValidadorAlmaMulaPlayMode.cs` (líneas 252–305) y `Assets/Features/Projectiles/Tests/Scenes/PruebaProyectiles.unity`
- **Problem:** No existe registro de ejecución en PlayMode para `PruebaAlmaMula.unity` ni de no-regresión para `PruebaProyectiles.unity` (`T5`). Adicionalmente, `ValidarDisparoHorizontalSpec003` solo prueba disparo hacia la izquierda (`(-3, 0)`), sin validar el disparo hacia la derecha ni el ciclo reactivo completo del grafo `AlmaMula.asset` en escena.
- **Requirement/Task Impact:** `FR-004`, `FR-006`, `TD-005`, `T1`, `T5`
- **Suggested Fix:** Ampliar `ValidarDisparoHorizontalSpec003` para probar también el lado derecho (y opcionalmente un smoke test sobre `AlmaMula.asset`), ejecutar ambas escenas en Unity PlayMode y registrar los resultados `PASS/FAIL`.

### Issue 6: `EmbestirObjetivoAction.ActualizarTelegrafia()` no revalida destrucción del objetivo antes de iniciar la carga

- **Severity:** Low
- **File:** `Assets/Features/Enemies/Behavior/Actions/EmbestirObjetivoAction.cs` (líneas 131–155)
- **Problem:** Durante `FaseEmbestida.Telegrafia`, `ActualizarTelegrafia()` no verifica si `objetivoActual` fue destruido o desactivado antes de transicionar a `FaseEmbestida.Carga`, como sí contempla `design.md` §9.
- **Requirement/Task Impact:** `FR-001`, `NFR-001`, `T2`
- **Suggested Fix:** Revalidar `BuscadorObjetivoPorTag.ResolverObjetivo(objetivoActual, tag)` al concluir la telegrafía (o por tick durante telegrafía) y finalizar de forma segura si el objetivo ya no existe.

### Notas fuera de alcance

- En el árbol de trabajo existen cambios previos en `Assets/Features/Player/Scripts/SaludJugador.cs` (eliminación de `OnTriggerStay2D` / `danoPorSegundo`) y `.ai/steering/conventions.md` para alinear la política global sin daño pasivo por colisión; quedan fuera del alcance de `004-enemigo-alma-mula`.

## Verdict

- [ ] Approved
- [ ] Approved with follow-ups
- [x] Needs fixes

**Motivo:** Revisión parcial (`.status` = `implementation:in-progress`). Existen 2 defectos de severidad alta en assets (`AlmaMula.asset` con `m_RequiresAllConditions: 0` y `AlmaMula.controller` con `m_CanTransitionToSelf: 1` / `m_HasExitTime: 1`), 3 hallazgos medios (`TD-004` muerto en runtime, overrides de embestida/escena no documentados y verificación PlayMode pendiente incluyendo no-regresión de Spec 003) y 1 hallazgo bajo. No se avanza `.status` a `review:done` hasta corregir los hallazgos, completar `T4`–`T5` y ejecutar las pruebas en Unity PlayMode.
