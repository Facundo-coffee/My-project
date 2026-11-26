# SDD Handoff Brief: Enemigo Alma Mula y comportamientos reutilizables en Unity Behavior

> Status: Implementation in progress
> Readiness: Ready for implementation
> Updated: 2026-11-24

## Metadata

- **Spec ID:** `004-enemigo-alma-mula`
- **Spec Path:** `.ai/sdd/specs/004-enemigo-alma-mula/`
- **Current .status:** `implementation:in-progress`
- **Source Inputs:** `.ai/sdd/ideas/003-enemigo-alma-mula.md`; `.ai/sdd/PLAN.md` (F10); `.ai/sdd/specs/004-enemigo-alma-mula/requirements.md`; `.ai/sdd/specs/004-enemigo-alma-mula/design.md`; `.ai/sdd/specs/004-enemigo-alma-mula/tasks.md`; `.ai/sdd/specs/004-enemigo-alma-mula/.status`; no strategy brief was used.

## Product / Feature Summary

- **User / Audience:** Jugadores de Beat 'em up 2D y diseñadores/desarrolladores de gameplay que componen enemigos en Unity Behavior.
- **Problem:** El juego solo tiene un enemigo básico de persecución lineal y carece de comportamientos atómicos reutilizables para Alma Mula y futuros enemigos.
- **Outcome:** Alma Mula jugable (`AlmaMula.asset` + `AlmaMula.prefab`) con ciclo reactivo y 4 acciones atómicas + 3 condiciones reutilizables en Unity Behavior integradas con `LanzadorProyectiles` (Spec 003) y `SaludEnemigo`.
- **Scope:** Sobrecarga `LanzadorProyectiles.Lanzar(Vector2)`, `BuscadorObjetivoPorTag`, `ControladorEnemigo2D`, 4 `Unity.Behavior.Action`, 3 `Unity.Behavior.Condition`, `AlmaMula.asset`, `AlmaMula.prefab`, verificación de `AlmaMula.controller`, `ValidadorAlmaMulaPlayMode` y `PruebaAlmaMula.unity`.
- **Out of Scope:** Arena de Plaza Brown, arte/audio nuevo, apuntado diagonal 360°, fases por porcentaje de vida, cambios a `SaludJugador`, `.asmdef`.

## Requirements Summary

- **Key User Stories:** `US-001`, `US-002`, `US-003`, `US-004`
- **Must Have Functional Requirements:** `FR-001`–`FR-007`, `FR-009` (`FR-008` Should Have)
- **Important NFRs:** `NFR-001` estabilidad/anti-ping-pong; `NFR-002` game feel (`P-003`); `NFR-003` modularidad/Vertical Slice (`P-004`).

## Design Summary

- **Approach:** `ControladorEnemigo2D` + 4 Actions atómicas + 3 Conditions en `Assets/Features/Enemies/Behavior/`, extensión retrocompatible `Lanzar(Vector2)` en `LanzadorProyectiles`, y ensamblado de Alma Mula en `Assets/Features/Enemies/AlmaMula/`.
- **Technical Decisions:** `TD-001` coordinador liviano; `TD-002` sobrecarga retrocompatible `Lanzar(Vector2)`; `TD-003` cooldowns por clave + `AccionDisponibleCondition`; `TD-004` detención vía `SaludEnemigo.AlMorir`; `TD-005` validación PlayMode local sin `.asmdef`.

## Implementation Plan

- **Task Source:** `.ai/sdd/specs/004-enemigo-alma-mula/tasks.md`
- **Recommended Order:** `T1 -> T2 & T3 -> T4 -> T5`

## Verification Plan

```text
Command: dotnet build Assembly-CSharp.csproj -nologo (con validación temporal de compilación de los scripts nuevos)
Manual: Compilación en Unity Editor; PlayMode en PruebaAlmaMula.unity y PruebaProyectiles.unity.
Expected: 0 errores de compilación; todos los casos PASS en ambos validadores PlayMode.
```

## Handoff Readiness

- **Ready for Implementation:** yes
- **Ready for QA:** no
- **Ready for Release:** no
- **Blockers:** N/A
- **Recommended Next Action:** Ejecutar T1–T5 con `/sdd-exec`.
