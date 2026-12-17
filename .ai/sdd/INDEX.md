# SDD Index: Juancito de Adrogué

## Upstream Handoffs

- `.ai/strategy/handoff/strategy-brief.md`: No aplicable (iniciado desde GDD High Concept y repositorio local existente).

## Plan

- `.ai/sdd/PLAN.md`: `plan:approved` (Plan de Producto y Mapeo de Features de Juancito de Adrogué, alineado con `TP N°2 (Entrega 2)` y `Game Concept`; alcance de prototipo: Estación de Adrogué → Alma Mula → Castelforte → Segundo).

## Ideas

| ID | Name | Status | Path |
|----|------|--------|------|
| 001 | Arquitectura Feature Folders (Vertical Slices) | idea:captured | .ai/sdd/ideas/001-vertical-slice-folders.md |
| 002 | Componente reutilizable de proyectiles | idea:captured | .ai/sdd/ideas/002-componente-proyectiles.md |
| 003 | Enemigo Alma Mula y comportamientos reutilizables en Unity Behavior | idea:captured | .ai/sdd/ideas/003-enemigo-alma-mula.md |

## Feature Workspace

> Fuente de numeración: directorios reales en `.ai/sdd/specs/`, no este índice.

| Campo | Valor | Notas |
|-------|-------|-------|
| Próximo Feature ID | 005 | Recalcular desde el sistema de archivos antes de crear una nueva spec |
| Problemas de Numeración | Ninguno | Sin prefijos duplicados ni estados inválidos |

## Specs

| ID | Feature | Status | Requirements | Design | Tasks | Review |
|----|---------|--------|--------------|--------|-------|--------|
| 001 | Reestructuración a Feature Folders | implementation:done | .ai/sdd/specs/001-reestructuracion-feature-folders/requirements.md | .ai/sdd/specs/001-reestructuracion-feature-folders/design.md | .ai/sdd/specs/001-reestructuracion-feature-folders/tasks.md | - |
| 002 | Disparador de Audio Multisonido (`AudioSourceTrigger`) | implementation:done | .ai/sdd/specs/002-audio-trigger-multisonido/requirements.md | .ai/sdd/specs/002-audio-trigger-multisonido/design.md | .ai/sdd/specs/002-audio-trigger-multisonido/tasks.md | - |
| 003 | Proyectiles reutilizables y daño común | implementation:done | .ai/sdd/specs/003-proyectiles-reutilizables/requirements.md | .ai/sdd/specs/003-proyectiles-reutilizables/design.md | .ai/sdd/specs/003-proyectiles-reutilizables/tasks.md | - |
| 004 | Enemigo Alma Mula y comportamientos reutilizables | implementation:in-progress | .ai/sdd/specs/004-enemigo-alma-mula/requirements.md | .ai/sdd/specs/004-enemigo-alma-mula/design.md | .ai/sdd/specs/004-enemigo-alma-mula/tasks.md | .ai/sdd/specs/004-enemigo-alma-mula/review.md |

## Handoff

- `.ai/sdd/handoff/sdd-brief.md`: Handoff vigente para `004-enemigo-alma-mula` (`implementation:in-progress`).

## Próximas Acciones

- [x] Ejecutar la reestructuración completa a Feature Folders y Shared Core (`/sdd-exec`).
- [x] Alinear steering y `PLAN.md` con la documentación vigente (Entrega 2 y Game Concept).
- [ ] Completar y revisar `004-enemigo-alma-mula` (`/sdd-review`).
- [ ] Especificar el siguiente hito del prototipo: `F11` (Castillo Castelforte y Jefe Final Segundo) o integración de nivel de `F10`.
