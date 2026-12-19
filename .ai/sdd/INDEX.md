# SDD Index: Juancito de Adrogué

> Flujo: `sdd-game-*` para las features de juegos, con `spec.md` (WHAT+HOW) + `tasks.md` (cola, sin estimaciones). Excepción: la feature 012 migra al flujo SDD genérico; ver [WORKFLOW.md](WORKFLOW.md).

## Upstream Handoffs

- `.ai/strategy/handoff/strategy-brief.md`: No aplicable (iniciado desde GDD High Concept y repositorio local existente).

## Plan

- `.ai/sdd/PLAN.md`: `plan:approved` (Plan actualizado para incluir Pachi y Gachi como jugables en el MVP, completar el contrato común de combate y recursos, y conservar Juanchi como base existente).

## Ideas

| ID | Name | Status | Path |
|----|------|--------|------|
| 001 | Arquitectura Feature Folders (Vertical Slices) | idea:captured | .ai/sdd/ideas/001-vertical-slice-folders.md |
| 002 | Componente reutilizable de proyectiles | idea:captured | .ai/sdd/ideas/002-componente-proyectiles.md |
| 003 | Enemigo Alma Mula y comportamientos reutilizables en Unity Behavior | idea:captured | .ai/sdd/ideas/003-enemigo-alma-mula.md |
| 004 | Luz Mala (asset) y lacayos espectrales | idea:captured | .ai/sdd/ideas/004-luz-mala-y-lacayos-espectrales.md |

## Feature Workspace

> Fuente de numeración: directorios reales en `.ai/sdd/specs/`, no este índice.

| Campo | Valor | Notas |
|-------|-------|-------|
| Próximo Feature ID | 014 | Recalcular desde el sistema de archivos antes de crear una nueva spec |
| Problemas de Numeración | Ninguno | Sin prefijos duplicados ni estados inválidos |

## Specs

| ID | Feature | Status | Spec | Tasks | Review |
|----|---------|--------|------|-------|--------|
| 001 | Reestructuración a Feature Folders | implementation:done | .ai/sdd/specs/001-reestructuracion-feature-folders/spec.md | .ai/sdd/specs/001-reestructuracion-feature-folders/tasks.md | - |
| 002 | Disparador de Audio Multisonido (`AudioSourceTrigger`) | review:done | .ai/sdd/specs/002-audio-trigger-multisonido/spec.md | .ai/sdd/specs/002-audio-trigger-multisonido/tasks.md | .ai/sdd/specs/002-audio-trigger-multisonido/review.md |
| 003 | Proyectiles reutilizables y daño común | implementation:done | .ai/sdd/specs/003-proyectiles-reutilizables/spec.md | .ai/sdd/specs/003-proyectiles-reutilizables/tasks.md | - |
| 004 | Enemigo Alma Mula y comportamientos reutilizables | implementation:in-progress | .ai/sdd/specs/004-enemigo-alma-mula/spec.md | .ai/sdd/specs/004-enemigo-alma-mula/tasks.md | .ai/sdd/specs/004-enemigo-alma-mula/review.md |
| 005 | Estándar Pixel-Perfect Global, Cámara 2D y Normalización de Prefabs (F16) | review:done | .ai/sdd/specs/005-normalizacion-pixel-perfect/spec.md | .ai/sdd/specs/005-normalizacion-pixel-perfect/tasks.md | .ai/sdd/specs/005-normalizacion-pixel-perfect/review.md |
| 006 | Tileset y Props 2.5D (oblicuos) de Estación de Adrogué y Cámara 480×270 (F18) — re-spec | implementation:in-progress | .ai/sdd/specs/006-escenario-estacion-adrogue/spec.md | .ai/sdd/specs/006-escenario-estacion-adrogue/tasks.md | - |
| 007 | Sistema de Diálogo JRPG Orquestable (F06) | review:done | .ai/sdd/specs/007-sistema-dialogo-jrpg/spec.md | .ai/sdd/specs/007-sistema-dialogo-jrpg/tasks.md | .ai/sdd/specs/007-sistema-dialogo-jrpg/review.md |
| 008 | Contrato Común de Combate y Recursos (F23) | implementation:in-progress | .ai/sdd/specs/008-contrato-combate-recursos/spec.md | .ai/sdd/specs/008-contrato-combate-recursos/tasks.md | - |
| 009 | Retratos Close-Up Pixel Art — Juanchi, Gachi y Pachi (F19) | implementation:in-progress | .ai/sdd/specs/009-retratos-closeup-pixel-art/spec.md | .ai/sdd/specs/009-retratos-closeup-pixel-art/tasks.md | - |
| 010 | Atlas y Props del Túnel Peatonal de Adrogué — Subnivel 01-02 (F18, continuación) | implementation:in-progress | .ai/sdd/specs/010-tunel-estacion-adrogue/spec.md | .ai/sdd/specs/010-tunel-estacion-adrogue/tasks.md | - |
| 011 | Sprites y Animaciones MVP de Pachi y Gachi (F22) | implementation:in-progress | .ai/sdd/specs/011-sprites-combate-pachi-gachi/spec.md | .ai/sdd/specs/011-sprites-combate-pachi-gachi/tasks.md | - |
| 012 | Animaciones de Juanchi (F26, solo arte) | requirements:approved | .ai/sdd/specs/012-sprites-combate-juanchi/requirements.md | .ai/sdd/specs/012-sprites-combate-juanchi/tasks.md (histórico) | - |
| 013 | Luz Mala (asset) y lacayos espectrales | implementation:in-progress | .ai/sdd/specs/013-luz-mala-lacayos-espectrales/spec.md | .ai/sdd/specs/013-luz-mala-lacayos-espectrales/tasks.md | - |

La feature 012 cubre ahora solo el arte de `F26`; la integración de combate descrita en `PLAN.md` queda pendiente y el arte por sí solo no desbloquea `F27`.

## Handoff

- Opcional y a demanda (`/sdd-game-handoff`): se genera `.ai/sdd/handoff/sdd-brief.md` solo si hay un consumidor externo (contratista, otro equipo/paquete, retoma asíncrona). No es parte del flujo por defecto.

## Próximas Acciones

> Histórico: los items marcados `[x]` registran aprobaciones anteriores. El flujo vigente es `/sdd-game-*`, salvo la excepción de la feature 012.

- [x] Ejecutar la reestructuración completa a Feature Folders y Shared Core.
- [x] Alinear steering y `PLAN.md` con la documentación vigente (Entrega 2 y Game Concept).
- [x] Ejecutar `F16` (Spec `005-normalizacion-pixel-perfect`) y revisar (`review:done`).
- [x] Especificar, diseñar y descomponer `007-sistema-dialogo-jrpg` (F06).
- [x] Crear y aprobar `008-contrato-combate-recursos` (spec).
- [x] Crear y aprobar `009-retratos-closeup-pixel-art` (spec).
- [x] Revisar y aprobar `011-sprites-combate-pachi-gachi` (F22) y `012-sprites-combate-juanchi` (F26).
- [x] Aprobar los requisitos de arte de `012-sprites-combate-juanchi` en el flujo SDD genérico.
- [ ] Diseñar las animaciones de `012-sprites-combate-juanchi`; la spec y las tareas históricas no habilitan la ejecución del nuevo alcance.
- [ ] Ejecutar `008-contrato-combate-recursos` con `/sdd-game-exec`.
- [ ] Ejecutar `009-retratos-closeup-pixel-art` con `/sdd-game-exec` (`T1`–`T5`, validación visual tras `T2.1`), y continuar el frente narrativo con `F20` (sprites de escena y cinemáticas).
- [ ] Completar el rearmado visual de escenas y especificar/ejecutar `F17` (sprites 1:1 con Aseprite MCP) y `F18` (escenarios 480×270) con `/sdd-game-spec` + `/sdd-game-exec`.
- [ ] `006-escenario-estacion-adrogue` (andenes): `T1`–`T5` completadas (`implementation:in-progress`); pendiente `T6` en Unity Editor (Tile Palette + Sprite Atlas + re-vincular `Cartel_Estacion.prefab` + Inspector/Console).
- [ ] Completar y revisar `004-enemigo-alma-mula` con `/sdd-game-review`.
- [ ] `010-tunel-estacion-adrogue`: T1, T2, T4 completados y T3 creado/auditado por `.meta`; pendiente únicamente abrir Unity Editor para confirmar importación en Inspector y Consola sin errores.
- [ ] Especificar el siguiente hito del prototipo: `F11` (Castillo Castelforte y Jefe Final Segundo) o integración de nivel de `F10`.
