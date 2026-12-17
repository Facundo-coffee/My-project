# SDD Workflow: Juancito de Adrogué

Guía práctica del flujo Spec-Driven Development (SDD) para el desarrollo asistido por IA en el proyecto *Juancito de Adrogué*.

## Pipeline Central

```text
IDEA -> PLAN -> REQUIREMENTS -> DESIGN -> TASKS -> IMPLEMENTATION -> REVIEW
```

1. **IDEA (`/sdd-idea`):** Exploración y lluvia de ideas sin compromiso técnico vinculante.
2. **PLAN (`/sdd-plan`):** Mapa de ruta (roadmap), definición de fases (MVP vs Essentials) y límites de las características.
3. **REQUIREMENTS (`/sdd-prd`):** Contrato funcional (QUÉ y POR QUÉ). Historias de usuario, criterios de aceptación, requerimientos funcionales EARS y no funcionales (NFRs).
4. **DESIGN (`/sdd-spec`):** Contrato técnico (CÓMO). Arquitectura, diagramas de flujo, componentes Unity, estado, física y decisiones técnicas (ADRs).
5. **TASKS (`/sdd-tasks`):** Desglose en tareas atómicas con estimaciones, criterios de aceptación, archivos involucrados y verificación.
6. **IMPLEMENTATION (`/sdd-exec`):** Escritura y modificación de código C#, assets, prefabs y escenas según las tareas aprobadas.
7. **REVIEW (`/sdd-review`):** Auditoría y verificación contra requerimientos, diseño y tareas.

## Reglas de Compuertas (Gate Rules)

- **No escribir código antes de que las tareas estén aprobadas (`tasks:approved`).**
- **No redactar diseño vinculante antes de que los requisitos estén aprobados (`requirements:approved`).**
- **No redactar tareas vinculantes antes de que el diseño esté aprobado (`design:approved`).**
- Cada directorio de feature en `.ai/sdd/specs/NNN-feature-name/` debe contener su archivo `.status`.

## Sub-flujo de Arte y Animación (Aseprite MCP + `/pixel-art-sprites`)

Cuando una feature incluya sprites, tilesets o animaciones pixel art, el pipeline SDD incorpora las siguientes prácticas siguiendo `@.ai/steering/art-pipeline.md` (sin agregar compuertas adicionales):

1. **REQUIREMENTS:** Especificar estados visuales, telegrafías de ataque, feedback de daño/muerte y legibilidad requerida.
2. **DESIGN:** Incluir la sección *Asset & Animation Contract* (plantilla en `art-pipeline.md`) definiendo archivo `.aseprite` destino, lienzo y proporción 1:1 respecto a Juancito (`64x64`), PPU/escala (`localScale = (1, 1, 1)`), paleta, `tags`, frames, duraciones, pivote `Bottom Center` y parámetros de `Animator`.
3. **TASKS:** Separar explícitamente las tareas de diseño/animación en Aseprite de las tareas de código C#, prefabs y escenas.
4. **IMPLEMENTATION:** Ejecutar el skill `/pixel-art-sprites` junto con el servidor MCP `aseprite` (llamando a `animation_workflow_guide` antes de animar) y pasar los Quality Gates (`view_sprite`, `get_color_stats`, `lint_sprite`, `audit_animation`) antes de integrar en Unity mediante `com.unity.2d.aseprite`.
5. **REVIEW:** Verificar el checklist de arte en `art-pipeline.md` y correr la auditoría de densidad de píxeles (`.meta` con `Filter Mode = Point`, PPU consistente y `localScale = (1, 1, 1)` en prefabs).

## Estados Válidos de `.status`

- `idea:exploring` / `idea:captured`
- `plan:draft` / `plan:approved`
- `requirements:draft` / `requirements:approved`
- `design:draft` / `design:approved`
- `tasks:draft` / `tasks:approved`
- `implementation:in-progress` / `implementation:done`
- `review:done`

## Estructura Canónica de Directorios

```text
.ai/
  steering/
    product.md       # Visión, público, límites y glosario
    tech-stack.md    # Unity 6, URP, Input System, C#
    conventions.md   # Estilo C#, arquitectura, tags, capas
    principles.md    # Reglas MUST/SHOULD de gobernanza
    art-pipeline.md  # Flujo pixel art, MCP aseprite y densidad uniforme
  sdd/
    INDEX.md         # Tablero general
    WORKFLOW.md      # Esta guía
    PLAN.md          # Plan y mapa de features del juego
    handoff/         # Handoffs consolidados para downstream
    specs/           # Especificaciones detalladas por feature
      001-feature-slug/
        .status
        requirements.md
        design.md
        tasks.md
        review.md
```

