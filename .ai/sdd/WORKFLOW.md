# SDD Workflow (Game): Juancito de Adrogué

Guía práctica del flujo Spec-Driven Development para juegos (`sdd-game-*`) en el proyecto *Juancito de Adrogué*.

> Excepción: la feature `012-sprites-combate-juanchi` usa el flujo SDD genérico descrito más abajo. El flujo de juegos permanece vigente para las demás features.

## Pipeline Central

```text
(IDEA) → PLAN → SPEC → EXEC → (REVIEW)
```

1. **IDEA (`/sdd-game-idea`, opcional):** Exploración y lluvia de ideas sin compromiso técnico. Salteable si la dirección ya está clara.
2. **PLAN (`/sdd-game-plan`):** Visión, pilares de diseño, core gameplay loop, feature map y MVP del juego.
3. **SPEC (`/sdd-game-spec`):** Contrato unificado (QUÉ + CÓMO + arte) y cola de trabajo (sin estimaciones). Emite `spec.md` y `tasks.md` con un único gate `spec:approved`.
4. **EXEC (`/sdd-game-exec`):** Implementación de tareas aprobadas — código C#, assets, prefabs y escenas.
5. **REVIEW (`/sdd-game-review`, opcional):** Auditoría contra `spec.md` y `tasks.md`, manual o por agente.

## Reglas de Compuertas (Gate Rules)

- **No escribir código antes de `spec:approved`.**
- **`spec.md` (contrato) y `tasks.md` (cola) se aprueban juntos** en un único gate `spec:approved`.
- Cada feature en `.ai/sdd/specs/NNN-feature-name/` debe contener su archivo `.status`.
- Los drafts no desbloquean implementación; solo la aprobación humana explícita promueve a `spec:approved`.

### Excepción: feature 012 en flujo SDD genérico

- Su contrato vigente comienza en `012-sprites-combate-juanchi/requirements.md`; `spec.md` y `tasks.md` son antecedentes históricos y no autorizan ejecución.
- Las compuertas de esta feature son `requirements:draft` → `requirements:approved` → `design:draft` → `design:approved` → `tasks:draft` → `tasks:approved` → `implementation:in-progress` → `implementation:done` → `review:done`.
- Cada aprobación requiere confirmación humana explícita. No se inicia el diseño vinculante antes de aprobar requisitos, ni se implementa antes de `tasks:approved`.
- El diseño posterior debe incorporar el *Asset & Animation Contract* y los controles de `.ai/steering/art-pipeline.md`. Esta excepción no cambia los estados ni las aprobaciones de las demás features.

## Verificación (definida en steering, no en los skills)

Los comandos de verificación viven en `.ai/steering/tech-stack.md` (§ Testing / Verificación). Los skills `spec`/`exec`/`review` los leen de ahí y nunca inventan comandos. Si un comando no existe, se marca `manual/N/A`.

## Sub-flujo de Arte y Animación (Aseprite MCP + `/pixel-art-sprites`)

Cuando una feature incluya sprites, tilesets o animaciones pixel art, el pipeline incorpora las prácticas de `@.ai/steering/art-pipeline.md` (sin compuertas adicionales):

1. **SPEC:** Incluir en `spec.md` la sección *Asset & Animation Contract* (plantilla en `art-pipeline.md`) definiendo archivo `.aseprite` destino, lienzo y proporción 1:1, PPU/escala (`localScale = (1, 1, 1)`), paleta, `tags`, frames, duraciones, pivote `Bottom Center` y parámetros de `Animator`.
2. **EXEC:** Ejecutar `/pixel-art-sprites` + MCP `aseprite` (invocando `animation_workflow_guide` antes de animar) y pasar los Quality Gates (`view_sprite`, `get_color_stats`, `lint_sprite`, `audit_animation`) antes de integrar en Unity mediante `com.unity.2d.aseprite`.
3. **REVIEW:** Verificar el checklist de arte de `art-pipeline.md` y la auditoría de densidad de píxeles (`.meta` con `Filter Mode = Point`, PPU consistente y `localScale = (1, 1, 1)` en prefabs).

## Estados Válidos de `.status` para el flujo de juegos

```text
spec:draft → spec:approved → implementation:in-progress → implementation:done → review:done
```

Estados de nivel idea/plan (en header + INDEX, no en `.status` por feature):

```text
idea:exploring / idea:captured
plan:draft / plan:approved
```

## Estructura Canónica de Directorios

```text
.ai/
  steering/
    product.md       # Visión, público, límites y glosario
    tech-stack.md    # Unity 6, URP, Input System, C# + verificación
    conventions.md   # Estilo C#, arquitectura, tags, capas
    principles.md    # Reglas MUST/SHOULD de gobernanza
    art-pipeline.md  # Flujo pixel art, MCP aseprite y densidad uniforme
  sdd/
    INDEX.md         # Tablero general
    WORKFLOW.md      # Esta guía
    PLAN.md          # Plan y mapa de features del juego
    ideas/           # Ideas (opcional)
    specs/           # Especificaciones detalladas por feature
      NNN-feature-slug/
        .status
        spec.md      # Contrato WHAT+HOW+arte
        tasks.md     # Cola de trabajo (sin estimaciones)
        review.md    # Opcional
```
