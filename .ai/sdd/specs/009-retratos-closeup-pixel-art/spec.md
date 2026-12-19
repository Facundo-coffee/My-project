# Feature: Retratos Close-Up Pixel Art — Juanchi, Gachi y Pachi (F19)

> Plan: @../../PLAN.md
> Status: Approved
> Migrated: 2026-12-18 (requirements.md + design.md)

## Player Experience (WHAT)

### Overview

Esta feature define el conjunto de retratos pixel art *close-up* definitivos para el trío protagonista jugable de *Juancito de Adrogué* (**Juanchi**, **Gachi** y **Pachi**), junto con su integración en el sistema de diálogo JRPG ya implementado (`F06`, Spec `007`).

El objetivo es reemplazar los retratos placeholder actuales por bustos pixel art de alta definición, expresivos y coherentes con el póster oficial del proyecto y la identidad cromática de cada personaje, habilitando conversaciones grupales claras y con variedad emocional en el prototipo.

### Referencias visuales

Imágenes base aportadas por el equipo para el arte de los retratos (fondo croma verde, `1600×900`, salvo Gachi neutral `1600×1600`). Se mantienen fuera de `Assets/` como material de referencia (`P-006`); el entregable final sigue siendo los `.aseprite` limpios en `Assets/Features/Dialogue/Portraits/`.

- **Juanchi — Neutral:** [juanchi_retrato_neutral_reference.png](references/juanchi_retrato_neutral_reference.png)
- **Juanchi — Expresiones (`Serio` + `Sorprendido`):** [juanchi_retrato_expresiones_reference.png](references/juanchi_retrato_expresiones_reference.png)
- **Gachi — Neutral:** [gachi_retrato_neutral_reference.png](references/gachi_retrato_neutral_reference.png)
- **Gachi — Expresiones (`Serio` + `Sorprendido`):** [gachi_retrato_expresiones_reference.png](references/gachi_retrato_expresiones_reference.png)
- **Pachi — Neutral:** [pachi_retrato_neutral_reference.png](references/pachi_retrato_neutral_reference.png)
- **Pachi — Expresiones (`Serio` + `Sorprendido`):** [pachi_retrato_expresiones_reference.png](references/pachi_retrato_expresiones_reference.png)

Las láminas de expresiones muestran `Serio` a la izquierda y `Sorprendido` a la derecha. Las imágenes son guía visual, no arte final.

### Business Context

- **Valor de producto:** Eleva de inmediato la identidad visual y narrativa del trío protagonista en escenas de diálogo, haciendo reconocibles al instante su personalidad, su rol y su color firma (alineado con las barras de recurso definidas en `F23`).
- **Señales de éxito:**
  - Un jugador identifica sin leer el nombre quién es Juanchi, quién es Gachi y quién es Pachi, y distingue claramente cuál de las 3 emociones está expresando cada personaje en pantalla.
  - Los 3 retratos conviven sobre el cuadro de diálogo de `F06` con nitidez pixel art, sin artefactos, cortes ni pérdida de lectura al atenuarse los oyentes.
  - Los perfiles reutilizables de `F06` y la escena de prueba `PruebaDialogoJRPG` reflejan los retratos y sus 3 expresiones sin romper flujos ni escenas existentes.
- **Restricciones relevantes:**
  - Flujo híbrido aprobado para retratos close-up: arte base generado con Nano Banana bajo dirección artística y prompts controlados del equipo, seguido de recorte transparente sin halos, normalización `384×384` Full RGB (`1×` exacto en UI) y ensamblado en archivos `.aseprite` finales; las imágenes crudas de difusión y assets de terceros quedan fuera de `Assets/` (`P-006`, `D-006`).
  - Estética pixel art nítida sin desenfoque bilinear ni suavizado, manteniendo densidad de píxeles uniforme entre los 9 retratos (`P-007` adaptado a retratos close-up de UI, resolviendo `D-10` de `PLAN.md`).
  - Alcance acotado al trío protagonista sin dispersarse en enemigos/NPCs ni migrar escenas legacy (`P-001`, `P-005`).

### User Stories

#### US-001: Reconocer al instante a Juanchi, Gachi y Pachi por su identidad visual y color firma

**As a** jugador de *Juancito de Adrogué*  
**I want to** ver retratos pixel art close-up bien definidos de Juanchi, Gachi y Pachi que reflejen su apariencia del póster y su color predominante  
**So that** identifique a cada protagonista de un vistazo y conecte visualmente su diálogo con su identidad en combate.

**Acceptance Criteria:**
- [ ] **Juanchi** se representa como joven masculino (tanque/boxeo) con pelo negro en puntas, piel trigueña, cejas marcadas y **azul** como color predominante (buzo azul oscuro con capucha y cordones).
- [ ] **Gachi** se representa como joven femenina (tarot/esotérico) con melena negra desmechada hasta los hombros con flequillo abierto, ojos claros intensos, estética ligeramente *dark/emo* sin exagerar y **morado** como color predominante (mismo color que su barra de Espíritu).
- [ ] **Pachi** se representa como joven masculino afrodescendiente (capoeira) con cabello afro corto y *fade* lateral, actitud dinámica/confiada y **amarillo** como color predominante (mismo color que su barra de Estamina).
- [ ] Los 3 personajes comparten el mismo estilo pixel art definido y de alta legibilidad (referencia de nitidez y personalidad tipo *River City Girls*, manteniéndose estrictamente en pixel art).

#### US-002: Percibir las emociones de cada personaje durante el diálogo

**As a** jugador  
**I want to** ver cambiar la expresión facial de Juanchi, Gachi y Pachi según el tono de cada intervención  
**So that** las conversaciones nocturnas transmitan humor cotidiano, tensión paranormal y determinación sin resultar estáticas.

**Acceptance Criteria:**
- [ ] Cada uno de los 3 personajes cuenta con exactamente **3 expresiones** diferenciadas: `Neutral`, `Serio/Determinado` y `Sorprendido/Asustado` (9 retratos en total).
- [ ] Al alternar entre las 3 expresiones de un mismo personaje en una conversación, el rostro, el peinado, la vestimenta y la proporción permanecen estables mientras el cambio emocional en ojos, cejas y boca resulta inequívoco.
- [ ] Ninguna expresión de un personaje puede confundirse visualmente con otra expresión del mismo personaje a distancia normal de lectura en pantalla 16:9.

#### US-003: Ver los 3 retratos simultáneos con nitidez pixel art sobre el cuadro JRPG

**As a** jugador  
**I want to** que los bustos close-up se vean nítidos, recortados limpiamente y con buen contraste tanto al hablar como al escuchar  
**So that** las charlas grupales de 3 personajes se lean cómodamente sin ruido visual ni bordes sucios.

**Acceptance Criteria:**
- [ ] Todos los retratos presentan un encuadre consistente de **busto recortado (cabeza y hombros en 3/4)** sobre fondo completamente transparente y con contorno limpio, sin halos ni marcos fijos.
- [ ] Los 9 retratos se ven con bordes duros propios del pixel art (sin borrosidad ni escalado deformado) y mantienen una densidad de píxeles uniforme entre sí.
- [ ] Al mostrarse Juanchi, Gachi y Pachi simultáneamente en `F06`, se distingue sin esfuerzo al hablante activo (brillo pleno) frente a los oyentes atenuados, sin solapar ni obstruir el texto del cuadro inferior.

#### US-004: Integrar y verificar los retratos definitivos en el sistema de diálogo sin regresiones

**As a** diseñador/desarrollador del equipo  
**I want to** que los perfiles reutilizables de `F06` usen los nuevos retratos por defecto y que `PruebaDialogoJRPG` demuestre las 9 expresiones funcionando en conjunto  
**So that** cualquier escena futura herede el arte definitivo automáticamente y podamos validar la entrega completa sin afectar `Nivel_00_Intro`.

**Acceptance Criteria:**
- [ ] Los perfiles de diálogo existentes de **Juanchi**, **Gachi** y **Pachi** reemplazan los retratos placeholder por sus respectivos retratos definitivos `Neutral`.
- [ ] La escena de prueba `PruebaDialogoJRPG` reproduce una conversación donde participan Juanchi, Gachi y Pachi en pantalla y se exhiben las 3 expresiones de cada uno (`Neutral`, `Serio/Determinado`, `Sorprendido/Asustado`).
- [ ] La orientación base de los retratos permite que, al ubicarse en lado izquierdo o derecho en `F06`, los personajes miren naturalmente hacia el centro de la conversación.
- [ ] `Nivel_00_Intro` y el componente legacy `Dialogo.cs` permanecen sin cambios y sin errores de consola.

### Functional Requirements

#### FR-001: Catálogo completo de 9 retratos close-up del trío protagonista — Must Have

THE SYSTEM SHALL proveer un conjunto definitivo de **9 retratos close-up pixel art** distribuidos en **3 expresiones** (`Neutral`, `Serio/Determinado` y `Sorprendido/Asustado`) para cada uno de los **3 personajes jugables** (**Juanchi**, **Gachi** y **Pachi**)  
SO THAT el elenco principal cuente con cobertura visual y emocional completa para los diálogos del prototipo (`D-001`, `D-002`).

#### FR-002: Identidad visual fiel al póster y color predominante por personaje — Must Have

THE SYSTEM SHALL respetar para cada personaje su diseño de referencia y su color predominante alineado con su barra de recurso (`F23`):
- **Juanchi (masculino, tanque/boxeo):** **azul** predominante (buzo azul oscuro con capucha y cordones, cabello negro en puntas, piel trigueña, cejas marcadas).
- **Gachi (femenino, tarot/esotérico):** **morado** predominante (esotérico/paranormal, coincidente con su barra de Espíritu), estética ligeramente *dark/emo* sin exagerar, melena negra desmechada hasta los hombros con flequillo abierto y ojos claros intensos.
- **Pachi (masculino, capoeira):** **amarillo** predominante (enérgico/dinámico, coincidente con su barra de Estamina), joven afrodescendiente de piel morena oscura, cabello afro corto con *fade* lateral y vestimenta deportiva donde destaque el amarillo junto al negro  
SO THAT cada integrante del trío tenga lectura inmediata, diferenciación cromática clara y coherencia transversal con la UI de combate (`D-004`).

#### FR-003: Encuadre uniforme de busto recortado en 3/4 con fondo transparente — Must Have

THE SYSTEM SHALL presentar todos los retratos con encuadre uniforme de **busto recortado (cabeza y hombros en vista 3/4)** sobre fondo 100% transparente y contorno limpio, sin marcos ni viñetas cerradas  
SO THAT los retratos se integren limpiamente sobre el cuadro JRPG de `F06` incluso cuando convivan 2 o 3 personajes simultáneamente (`D-003`).

#### FR-004: Consistencia anatómica y diferenciación clara entre expresiones — Must Have

WHEN un diálogo cambia entre las expresiones `Neutral`, `Serio/Determinado` y `Sorprendido/Asustado` de un mismo personaje  
THE SYSTEM SHALL mantener constantes la posición base de la cabeza, las proporciones, el peinado, la vestimenta y la paleta principal, variando con claridad los rasgos expresivos (ojos, cejas, boca e inclinación/tensión sutil)  
SO THAT el cambio de expresión en una misma conversación se perciba natural, sin saltos bruscos ni pérdida de identidad (`D-002`).

#### FR-005: Integración en los perfiles reutilizables del sistema de diálogo (`F06`) — Must Have

THE SYSTEM SHALL reemplazar los sprites placeholder por los retratos definitivos `Neutral` en los tres perfiles existentes de `F06` (**Juanchi**, **Gachi** y **Pachi**) y exponer de forma clara las variantes `Serio/Determinado` y `Sorprendido/Asustado` para su asignación por intervención  
SO THAT cualquier escena o cinemática que utilice esos perfiles herede los retratos definitivos sin configuraciones adicionales (`D-005`).

#### FR-006: Escena de verificación con el trío simultáneo y las 9 expresiones — Must Have

WHEN se ejecuta la escena de prueba `PruebaDialogoJRPG`  
THE SYSTEM SHALL mostrar una secuencia de diálogo en la que aparezcan Juanchi, Gachi y Pachi simultáneamente y se recorran las 3 expresiones de cada personaje (`Neutral`, `Serio/Determinado`, `Sorprendido/Asustado`), permitiendo comprobar visualmente el foco activo, la atenuación de oyentes y la convivencia izquierda/derecha  
SO THAT el equipo disponga de una validación observable y repetible de los 9 retratos dentro del flujo real de `F06` (`D-005`).

#### FR-007: Cero regresiones sobre `F06`, `Dialogo.cs` y `Nivel_00_Intro` — Must Have

THE SYSTEM SHALL incorporar los retratos definitivos y la actualización de `PruebaDialogoJRPG` sin modificar `Nivel_00_Intro` ni el componente legacy `Dialogo.cs`, preservando intactas las validaciones existentes del sistema de diálogo `F06`  
SO THAT la entrega de arte no introduzca regresiones en escenas previas ni en el comportamiento verificado de `F06` (`D-005`).

#### FR-008: Dirección base consistente para posicionamiento izquierdo y derecho — Should Have

THE SYSTEM SHALL dibujar todos los retratos base mirando en una dirección horizontal consistente (3/4 hacia la derecha)  
SO THAT los personajes ubicados a la izquierda miren hacia el centro por defecto y los ubicados a la derecha puedan orientarse hacia el centro mediante la opción de volteo existente en `F06` sin inconsistencias de encuadre.

### Non-Functional Requirements

#### NFR-001: Calidad y Nitidez Pixel Art de Alta Definición
- Los 9 retratos deben ofrecer un nivel de definición y detalle facial claramente superior al de los sprites in-game (`64×64`), inspirado en la nitidez y expresividad de *River City Girls* pero estrictamente dentro del lenguaje **pixel art** (píxeles definidos, sombreado por clústeres limpios, bordes duros sin anti-aliasing hacia el fondo y cero desenfoque bilinear en UI).
- Todos los retratos del set deben compartir la misma densidad visual y escala coherente dentro del Canvas 16:9 de `F06` (`D-10` de `PLAN.md`).

#### NFR-002: Legibilidad en Diálogo Grupal (Foco Activo y Atenuado)
- Al mostrarse 3 retratos simultáneos en pantalla 16:9, cada personaje debe seguir distinguiéndose por silueta y color predominante (azul, morado, amarillo) tanto en foco activo como en estado atenuado, sin recortes accidentales ni invasión del área de texto.

#### NFR-003: Propiedad Intelectual y Flujo Híbrido Controlado (`P-006`, `D-006`)
- Los 9 retratos finales incorporados en `Assets/Features/Dialogue/Portraits/` pueden partir de una base generada con Nano Banana bajo dirección y prompts del equipo, siempre que pasen por limpieza transparente sin halos (`0`/`255` estricto), normalización de encuadre (`384×384` Full RGB, escala `1×` en UI) y ensamblado únicamente como archivos `.aseprite` en Unity.
- Queda prohibido guardar dentro de `Assets/` las imágenes crudas de difusión sin procesar, previews temporales o assets de terceros.
- Los bocetos exploratorios generados durante la definición de este PRD se mantienen exclusivamente como referencia externa y nunca forman parte de los entregables del proyecto.

#### NFR-004: Confiabilidad y Estabilidad (`P-005`)
- Al ejecutar `PruebaDialogoJRPG` y abrir `Nivel_00_Intro`, no deben producirse errores de consola, advertencias críticas ni referencias faltantes (`Missing Sprite` / `Missing Reference`).

### Out of Scope

- Retratos close-up de **Segundo**, **Alma Mula** o cualquier otro jefe, enemigo o NPC secundario (decisión `D-001`; quedan para una iteración futura).
- Expresiones adicionales fuera del set de 3 (`Neutral`, `Serio/Determinado`, `Sorprendido/Asustado`), como `Alegre/Broma` o `Herido` (decisión `D-002`).
- Marcos, fondos o viñetas decorativas cerradas alrededor de los retratos y rediseño visual del cuadro de diálogo inferior de `F06` (decisión `D-003`).
- Animaciones de retrato al hablar (*lip-sync*, parpadeo animado), blips de voz diferenciados o triggers de mundo (pertenecen a **`F21`**).
- Sprites `64×64` in-game de combate o de escena/cinemáticas para Pachi y Gachi (pertenecen a **`F22`** y **`F20`**).
- Modificación o migración de `Nivel_00_Intro` y del componente legacy `Dialogo.cs` (decisión `D-005`).
- Incorporación de imágenes crudas de difusión sin procesar, previews temporales o assets de terceros dentro de `Assets/` (`P-006`).

### Decisions

#### D-001: Alcance acotado al trío protagonista (Juanchi, Gachi y Pachi)

**Decision:** `F19` incluye exclusivamente a **Juanchi**, **Gachi** y **Pachi** (3 personajes). Segundo, Alma Mula y otros NPCs quedan fuera de alcance en esta entrega.  
**Reason:** Concentra el esfuerzo artístico en el elenco principal jugable del MVP y desbloquea rápido el arte definitivo del sistema de diálogo grupal.  
**Source:** Q-001  
**Impacts:** US-001, FR-001, FR-005, Out of Scope.

#### D-002: Set de 3 expresiones por personaje (9 retratos totales)

**Decision:** Cada personaje contará con 3 expresiones: `Neutral`, `Serio/Determinado` y `Sorprendido/Asustado` (9 retratos en total), resolviendo `D-12` de `PLAN.md`.  
**Reason:** Cubre los registros emocionales centrales del prototipo (calma, tensión/combate y susto paranormal) aprovechando la capacidad de cambio de retrato por intervención que ya ofrece `F06`, sin inflar el volumen de arte.  
**Source:** Q-002  
**Impacts:** US-002, FR-001, FR-004, FR-006, Out of Scope.

#### D-003: Busto recortado en 3/4 con fondo transparente

**Decision:** Todos los retratos se compondrán como bustos recortados (cabeza y hombros en vista 3/4) con fondo transparente y contorno limpio, sin marcos ni viñetas cerradas.  
**Reason:** Maximiza la legibilidad facial de las expresiones y se integra limpiamente cuando conviven 2 o 3 personajes simultáneamente sobre el cuadro JRPG de `F06`.  
**Source:** Q-003  
**Impacts:** US-003, FR-003, FR-008, NFR-002, Out of Scope.

#### D-004: Dirección visual pixel art de alta definición, corrección de género e identidad cromática alineada con `F23`

**Decision:** Adoptar un estilo pixel art nítido y bien definido en la línea del Ejemplo 1 exploratorio (referencia de claridad y personalidad tipo *River City Girls*, sin abandonar el pixel art), tomando el póster oficial como referencia principal y corrigiendo la inversión de género previa (**Gachi** es femenina, **Pachi** es masculino). Cada personaje mantiene un color predominante alineado con su barra de recurso (`F23`): **Juanchi = azul**, **Gachi = morado** (estética ligeramente *dark/emo* sin exagerar, acorde a su perfil esotérico/tarot), **Pachi = amarillo** (enérgico/dinámico).  
**Reason:** Unifica la identidad visual del póster, los retratos y el HUD de combate (`F23`), asegura diferenciación instantánea entre los tres personajes en pantalla y corrige la discrepancia detectada en `product.md`.  
**Source:** Q-004 e instrucción directa del usuario con póster de referencia  
**Impacts:** US-001, FR-002, NFR-001, NFR-002 (y corrección aprobada en `.ai/steering/product.md`).

#### D-005: Integración en perfiles de `F06` y demostración de 9 expresiones en `PruebaDialogoJRPG` sin tocar `Nivel_00_Intro`

**Decision:** Reemplazar los placeholders en los 3 perfiles existentes de `F06`, actualizar `PruebaDialogoJRPG` para validar al trío simultáneo con sus 3 expresiones cada uno, dejar `Nivel_00_Intro` y `Dialogo.cs` intactos y corregir el género de Gachi/Pachi en `.ai/steering/product.md`.  
**Reason:** Permite verificar la calidad y cohesión de los 9 retratos en condiciones reales de juego sin introducir riesgo de regresión en la intro existente.  
**Source:** Q-005  
**Impacts:** US-004, FR-005, FR-006, FR-007, NFR-004, Out of Scope.

#### D-006: Flujo híbrido aprobado para retratos (base en Nano Banana + limpieza pixel art en Aseprite)

**Decision:** Autorizar explícitamente el uso de difusión (Nano Banana) como arte base para los retratos close-up de `F19`, seguido de recorte sin fondo croma, escalado/alineación limpia a `384×384` Full RGB (validado en vivo en Unity frente a `128×128` y `192×192` cuantizados para conservar micro-detalles como encaje, aritos, piercing y pliegues) y ensamblado en `.aseprite` mediante Aseprite MCP, manteniendo las imágenes crudas fuera de `Assets/`.  
**Reason:** Garantiza un acabado facial y de vestuario de alta definición fiel al Ejemplo 1 aprobado por el usuario (`1×` exacto dentro de `384×384` sin mixels), evita pérdidas por cuantización agresiva y mantiene limpios los `.aseprite` integrados en Unity.  
**Source:** Instrucción explícita del usuario tras revisión visual (actualización de `P-006` en `.ai/steering/principles.md`)  
**Impacts:** Business Context, NFR-003, Out of Scope, `design.md` y `tasks.md`.

### Questions

#### Q-001: ¿Qué personajes entran en el alcance de retratos close-up de `F19`?

**Status:** answered  
**Why it matters:** Define el volumen de arte, los perfiles de `F06` cubiertos y los criterios de aceptación del prototipo.  
**Recommended:** Opción A (Trío protagonista + Segundo) — el usuario eligió **Opción B** (`D-001`).

| Option | Answer | Choose this if... | Impact |
|--------|--------|-------------------|--------|
| A | Juanchi, Gachi, Pachi y Segundo (4 personajes) | Querés cubrir elenco jugable y jefe hablante | Agrega perfil y expresiones de Segundo |
| B (Elegida) | Solo Juanchi, Gachi y Pachi (3 personajes) | Querés focalizar en el trío protagonista | Acota `F19` a 3 personajes; Segundo pasa a Out of Scope (`D-001`) |
| C | Juanchi, Gachi, Pachi, Segundo y Alma Mula (5 personajes) | Querés retrato de criatura para Alma Mula | Suma retrato no humano y perfil adicional |

#### Q-002: ¿Qué set de expresiones debe incluir cada personaje en `F19`? (`D-12` de `PLAN.md`)

**Status:** answered  
**Why it matters:** Define el total de retratos a producir y el rango emocional disponible en diálogos.  
**Recommended:** Opción A — elegida por el usuario (`D-002`).

| Option | Answer | Choose this if... | Impact |
|--------|--------|-------------------|--------|
| A (Elegida) | 3 expresiones: `Neutral`, `Serio/Determinado`, `Sorprendido/Asustado` (9 retratos) | Querés escenas expresivas listas aprovechando `F06` | Define `FR-001`, `FR-004` y `FR-006` (`D-002`) |
| B | 1 retrato base (`Neutral`) por personaje (3 retratos) | Querés validación mínima rápida | Deja variantes expresivas fuera de alcance |
| C | 4 expresiones (`Neutral`, `Alegre/Broma`, `Serio/Enojado`, `Sorprendido/Asustado`, 12 retratos) | Querés tono cómico y sobrenatural completo desde el inicio | Aumenta volumen de producción y revisión |

#### Q-003: ¿Qué tipo de encuadre y presentación visual deben tener los retratos close-up?

**Status:** answered  
**Why it matters:** Determina la convivencia de 3 retratos simultáneos sobre el cuadro de `F06` y el espacio disponible para las expresiones faciales.  
**Recommended:** Opción A — elegida por el usuario (`D-003`).

| Option | Answer | Choose this if... | Impact |
|--------|--------|-------------------|--------|
| A (Elegida) | Busto recortado (cabeza y hombros en 3/4) con fondo transparente | Buscás máxima lectura facial y siluetas limpias sobre el cuadro JRPG | Define `FR-003` y exige bordes limpios sin halos (`D-003`) |
| B | Retrato enmarcado en viñeta cuadrada con fondo propio | Preferís estética de caja fija 16-bit | Suma diseño de marco/fondo compartido |
| C | Medio cuerpo con manos y accesorios visibles | Querés gestos corporales además del rostro | Reduce tamaño facial en el mismo slot |

#### Q-004: ¿Qué dirección visual y rasgos clave adopta el trío?

**Status:** answered  
**Why it matters:** Fija estilo pixel art, referencia artística, géneros correctos y paleta predominante coherente con `F23` y futuras specs (`F20`, `F22`).  
**Recommended:** Dirección definida en comparativa exploratoria — el usuario eligió **Ejemplo 1 (pixel art de alta definición estilo *River City Girls*)** con ajustes explícitos de identidad cromática y tono de Gachi (`D-004`).

| Option | Answer | Choose this if... | Impact |
|--------|--------|-------------------|--------|
| Ejemplo 1 + Ajustes (Elegida) | Pixel art de alta definición (estilo *River City Girls* sin salir del pixel art), basado en el póster oficial, con **Juanchi = azul**, **Gachi = morado (femenino, ligeramente dark/emo)** y **Pachi = amarillo (masculino, dinámico)** | Querés alta definición facial, identidad cromática alineada con las barras de `F23` y fidelidad al póster | Define `FR-002`, `NFR-001`, `NFR-002` y corrige género en `product.md` (`D-004`) |
| Ejemplo 2 | Pixel art 16-bit más compacto/chunky (`64×64–96×96`) | Priorizás estética retro más sintética | Menor nivel de detalle facial |
| Ejemplo 3 | Nocturno sobrenatural con *rim-light* marcado y contornos selectivos | Querés iluminación lunar fija en todos los diálogos | Mayor complejidad de consistencia al atenuarse |

#### Q-005: ¿Cuál es el alcance de integración en Unity dentro de `F19`?

**Status:** answered  
**Why it matters:** Fija los criterios de aceptación verificables y el límite frente a escenas legacy.  
**Recommended:** Opción A — elegida por el usuario (`D-005`).

| Option | Answer | Choose this if... | Impact |
|--------|--------|-------------------|--------|
| A (Elegida) | Reemplazar placeholders en los 3 perfiles de `F06`, validar las 9 expresiones en `PruebaDialogoJRPG`, mantener `Nivel_00_Intro` intacta y corregir género en `product.md` | Querés verificación real en diálogo grupal sin riesgo sobre la intro legacy | Define `FR-005`, `FR-006`, `FR-007` y actualiza `product.md` (`D-005`) |
| B | Solo entregar los 9 sprites y conectar los `Neutral` en perfiles | Preferís probar expresiones en otra tarea | Reduce validación visual integrada |
| C | Igual a A + actualizar `Nivel_00_Intro` | Querés migrar la intro en esta misma entrega | Suma alcance y pruebas sobre `Nivel_00_Intro` |

### Glossary

- **Retrato Close-Up:** Busto pixel art de primer plano (cabeza y hombros) más detallado que los sprites in-game `64×64`, utilizado en el sistema de diálogo JRPG (`F06`).
- **Expresión:** Variante facial de un mismo personaje (`Neutral`, `Serio/Determinado` o `Sorprendido/Asustado`) que conserva su identidad y paleta base mientras cambia la emoción comunicada.
- **Color firma / predominante:** Tono principal que identifica visualmente a cada protagonista y lo vincula con su barra de recurso de `F23`: azul (Juanchi), morado (Gachi / Espíritu) y amarillo (Pachi / Estamina).
- **Foco activo / Estado atenuado:** Presentación visual de `F06` donde el retrato del hablante actual se muestra a brillo pleno y los retratos visibles de quienes escuchan se oscurecen para marcar el turno.


## Technical Design (HOW)

### 1. Summary

Esta especificación técnica define cómo producir, importar, calibrar e integrar los **9 retratos close-up pixel art** del trío protagonista (**Juanchi**, **Gachi** y **Pachi**; 3 expresiones cada uno) sobre el sistema de diálogo JRPG ya aprobado (`F06`, Spec `007`), **sin modificar la lógica de runtime en C# de `F06`** ni alterar `Nivel_00_Intro.unity` ni `Dialogo.cs`.

Se adopta un lienzo maestro de **`384×384 px` (Full RGB, sin cuantización destructiva)** por personaje en Aseprite (1 archivo `.aseprite` de 3 frames/tags por personaje bajo `Assets/Features/Dialogue/Portraits/`), importado nativamente con `com.unity.2d.aseprite` en modo `Animated Sprite` (`fileImportMode: 1`, `Layer Import Mode: Merge Frame`, `generateAnimationClips: 0`, `generateModelPrefab: 0`, `Filter Mode: Point`, `Compression: None`, `MipMaps: Off`, `PPU: 16`, sin PNGs intermedios). Para garantizar **escala entera `1×` exacta sin mixels** en el Canvas `1920×1080` de `F06` (`D-10` de `PLAN.md`) y conservar todos los micro-detalles aprobados en la prueba en vivo de Gachi, se ajusta `SlotRetratoDialogo.prefab` de `288×288` a **`384×384`** y la altura de los contenedores de retratos en `SistemaDialogoJRPG.prefab` de `320` a **`400`**. Los tres `PerfilDialogador` (`Juanchi`, `Gachi`, `Pachi`) se conectan al frame `Neutral` con `voltearEnDerecha = true`, y se amplían `PruebaDialogoJRPG.unity` y `ValidadorDialogoJRPGPlayMode.cs` para verificar los 9 retratos en contexto real.

### 2. Requirements Mapping

| Requirement | Design Coverage |
|-------------|-----------------|
| FR-001 | §§3, 4, 5 (3 archivos `.aseprite` × 3 frames/tags = 9 retratos definitivos en `Assets/Features/Dialogue/Portraits/`) |
| FR-002 | §§3, 5 (Asset Briefs individuales con rasgos del póster y paletas dominantes: Juanchi azul, Gachi morado dark/emo, Pachi amarillo dinámico; `TD-005`) |
| FR-003 | §§3, 5, 10 (busto recortado cabeza y hombros en 3/4, fondo alpha 0%, contorno limpio 1 px, pivote `Bottom Center`) |
| FR-004 | §§3, 5, 13 (`TD-003`: alineación consistente de busto y cabeza entre frames + auditoría `compare_frames`/`get_bounds`) |
| FR-005 | §§3, 4, 6 (`Perfil_Juanchi`, `Perfil_Gachi`, `Perfil_Pachi` vinculados al sub-sprite `Neutral` + sub-sprites `Serio`/`Sorprendido` listos para `retratoOverride`; `TD-004`) |
| FR-006 | §§4, 8, 15 (actualización de `DemoSecuenciaPrincipal` en `PruebaDialogoJRPG.unity` con los 3 personajes simultáneos y las 9 expresiones) |
| FR-007 | §§4, 12, 15 (`Dialogo.cs` y `Nivel_00_Intro.unity` sin cambios; los 7 casos existentes de `ValidadorDialogoJRPGPlayMode` intactos) |
| FR-008 | §§3, 5, 6 (arte base mirando a `+X` 3/4 derecha + `voltearEnDerecha = true` en los 3 `Perfil_*.asset`; `TD-004`) |
| NFR-001 | §§3, 5, 10, 13 (`TD-001`, `TD-002`: lienzo `384×384` -> `384×384` escala entera `1×`, Full RGB, `Point`, `Compression: None`, Quality Gates MCP Aseprite) |
| NFR-002 | §§3, 5, 10, 13 (`TD-001`, `TD-005`: contraste calibrado para `Color(0.45f, 0.45f, 0.45f)` y geometría verificada para 2+1 retratos en `1920×1080`) |
| NFR-003 | §§3, 7, 15, 16 (`P-006` / `D-006`: flujo híbrido Nano Banana como base externa + adaptación `384×384` Full RGB en `.aseprite`, prohibido guardar salidas crudas o previews en `Assets/`) |
| NFR-004 | §§9, 15 (8.° caso automatizado en `ValidadorDialogoJRPGPlayMode.cs` + auditoría `.meta` + PlayMode sin errores) |

### 3. Technical Approach

#### 3.1 Estrategia de producción híbrida (Nano Banana + adaptación pixel art en Aseprite MCP)

1. **Arte base generado por el usuario en Nano Banana (fuera de `Assets/`):**
   - El usuario genera las imágenes base a partir de los prompts controlados usando el póster oficial y el Ejemplo 1 (`juanchi_gachi_pachi_pixel_moodboard_1797563788547.jpg`) como referencias, respetando la compuerta de validación de **Gachi `Neutral`** antes de generar sus expresiones restantes (`Serio` y `Sorprendido`).
   - Cada generación solicita: estilo pixel art de alta definición tipo *River City Girls*, busto 3/4 mirando hacia la derecha (`+X`), corte recto horizontal inferior, fondo verde croma plano uniforme (`#00FF00`) sin sombras ni halos, y colores predominantes alineados con `F23` (**Juanchi = azul**, **Gachi = morado ligeramente dark/emo**, **Pachi = amarillo enérgico**).
2. **Extracción limpia y normalización a grilla `384×384 px` (Full RGB):**
   - Recorte de cada expresión individual fuera de `Assets/` y eliminación limpia del fondo croma `#00FF00` (3 pasadas de descontaminación de bordes para cero halos verdes y alpha binario estricto `0`/`255`).
   - Escalado/re-muestreo limpio a grilla exacta de **`384×384 px`** Full RGB (conservando pliegues oscuros, encaje, aritos y textura sin cuantización destructiva), registrando/alineando los 3 frames del mismo personaje entre sí (busto ocupando toda la altura `y = 0..383`, `Bottom Center`).
3. **Ensamblado y validación en Aseprite MCP (`Retrato_{Juanchi,Gachi,Pachi}.aseprite`):**
   - Creación de 1 archivo maestro `.aseprite` (`384×384 px`, RGBA, fondo 100% transparente) por personaje con exactamente 3 frames etiquetados (`Neutral`, `Serio`, `Sorprendido`).
4. **Quality Gates obligatorios de Aseprite MCP por cada archivo:**
   - `view_sprite` (completo `frames="1-3"`).
   - `lint_sprite` (`detached_count == 0`, `lone_pixel_count == 0` en frames 1–3).
   - `get_bounds` (la altura útil del busto es exactamente `384 px` en `y = 0..383` y la alineación entre frames 1, 2 y 3 permanece estable).
   - Previews de revisión exportados únicamente al directorio temporal de artefactos fuera de `Assets/` (nunca dentro del proyecto Unity).

#### 3.2 Integración nativa con Unity 6 (`com.unity.2d.aseprite`) y calibración de UI (`F06`)

- Unity importa cada `.aseprite` directamente con `AsepriteImporter` en modo **`Animated Sprite` (`fileImportMode: 1`)** + **`Layer Import Mode: Merge Frame` (`1`)** + **`Default Pivot Alignment: Bottom Center` (`7`)**, con `generateAnimationClips: 0`, `generateModelPrefab: 0` y `generateSpriteAtlas: 0` desactivados para exponer los 3 sub-sprites estáticos sin generar clips ni prefabs.
- Cada `.aseprite` expone exactamente **3 sub-sprites estáticos** (`384 px` de alto cada uno, `Filter Mode: Point`, `Compression: None`, `MipMaps: Off`, `PPU: 16`) asignables directamente desde el Inspector a `PerfilDialogador.retratoPorDefecto` y a `IntervencionDialogo.retratoOverride`.
- **Calibración entera `1×` en `1920×1080` (`TD-001`):**
  - `SlotRetratoDialogo.prefab`: `RectTransform.m_SizeDelta` cambia de `{x: 288, y: 288}` a **`{x: 384, y: 384}`** (`384 × 1 = 384`).
  - `SistemaDialogoJRPG.prefab`: `ContenedorRetratosIzquierda` y `ContenedorRetratosDerecha` suben `m_SizeDelta.y` de `320` a **`400`** (`384` de busto + `12` de `offsetVerticalActivo` = `396 ≤ 400`).
  - Presupuesto horizontal en `1920×1080`: cada mitad mide `960 - 48 (margen) = 912 px`. Con 2 retratos en el mismo lado + `spacing = 16`: `384 × 2 + 16 = 784 px ≤ 912 px` (quedan `128 px` libres hacia el centro para 2 izquierda + 1 derecha o 2+2 sin superponerse).
  - Presupuesto vertical en `1920×1080`: `CuadroDialogo` ocupa `y = 24..300`, `ContenedorNombre` llega a `y = 332`, contenedores inician en `y = 330` y terminan en `y = 730` (`330 + 400`), dejando `350 px` (~32% superior) despejados para el escenario.
- **Orientación uniforme (`FR-008`, `TD-004`):**
  - Los 3 archivos se dibujan mirando en 3/4 hacia la derecha (`+X`).
  - Se activa `voltearEnDerecha: 1` en **`Perfil_Juanchi.asset`**, **`Perfil_Gachi.asset`** y **`Perfil_Pachi.asset`** para que cualquiera de los tres mire al centro sin importar si una escena lo ubica en `RetratoIzquierdo` o `RetratoDerecho`.

### 4. Component / Module Structure

```text
Assets/Features/Dialogue/
  Portraits/                                  # NUEVA carpeta (alineada con PLAN.md F19)
    Retrato_Juanchi.aseprite                  # 384x384, 3 frames (Neutral, Serio, Sorprendido)
    Retrato_Gachi.aseprite                    # 384x384, 3 frames (Neutral, Serio, Sorprendido)
    Retrato_Pachi.aseprite                    # 384x384, 3 frames (Neutral, Serio, Sorprendido)
  Data/
    Perfiles/
      Perfil_Juanchi.asset                    # MOD: retratoPorDefecto -> Juanchi Neutral, voltearEnDerecha = 1
      Perfil_Gachi.asset                      # MOD: retratoPorDefecto -> Gachi Neutral, voltearEnDerecha = 1
      Perfil_Pachi.asset                      # MOD: retratoPorDefecto -> Pachi Neutral, voltearEnDerecha = 1
  Prefabs/
    SlotRetratoDialogo.prefab                 # MOD: m_SizeDelta = (384, 384) [1x exacto de 384x384]
    SistemaDialogoJRPG.prefab                 # MOD: ContenedorRetratosIzquierda/Derecha m_SizeDelta.y = 400
  Sprites/
    Placeholders/                             # INTACTO (no borrar para evitar GUIDs huérfanos)
  Scripts/                                    # INTACTO (sin cambios en Orquestador/Vista/Slot/Datos/Dialogo.cs)
  Tests/
    PlayMode/
      ValidadorDialogoJRPGPlayMode.cs         # MOD: conservar 7 casos F06 + agregar caso 8 de validación F19
    Scenes/
      PruebaDialogoJRPG.unity                 # MOD: DemoSecuenciaPrincipal exhibe 3 personajes × 3 expresiones
```

Archivos explícitamente **intactos**:
- `Assets/Features/Dialogue/Scripts/Dialogo.cs`
- `Assets/Scenes/Nivel_00_Intro.unity`
- `Assets/Arte/Sprites/Juancito.ase/Juancito perfil.ase` y `Assets/Arte/Sprites/Sprites Juancito/Juancito perfil.png` (se conservan como referencia histórica sin alterar sus `.meta`).

### 5. Data Model / State & Asset Contracts

No se introducen nuevos tipos de datos ni cambios de estado en runtime; se reutiliza íntegramente el modelo de Spec `007` (`PerfilDialogador`, `ParticipanteDialogo`, `IntervencionDialogo`, `SecuenciaDialogo`). A continuación se fijan los **Asset Contracts** requeridos por `.ai/steering/art-pipeline.md` (§5).

#### 5.1 Plantilla Geométrica Compartida (`384×384 px`, Busto 3/4 mirando a `+X`)

- **Alineación vertical exacta:** el busto ocupa los `384 px` de alto (`y = 0..383`, apoyado al ras del borde inferior del lienzo, pivote `Bottom Center` `{x: 0.5, y: 0}`) para renderizarse a escala exacta `1×` en `SlotRetratoDialogo` (`384×384`) sin huecos ni mixels.
- **Márgenes laterales:** ancho útil `<= 380 px` dentro de `384 px` (Juanchi `347–356×384`, Gachi `323–324×384`, Pachi `380×384`) para evitar recortes laterales.
- **Dirección de luz:** fija desde **arriba-izquierda (*top-left*)**; contorno exterior oscuro definido sin *pillow shading* ni píxeles semitransparentes (`alpha` `0` o `255`).

#### 5.2 Asset Contract: `Retrato_Juanchi.aseprite`

- **Archivo destino:** `Assets/Features/Dialogue/Portraits/Retrato_Juanchi.aseprite`
- **Lienzo y orientación:** `384×384 px` Full RGB | busto 3/4 mirando a `+X` | fondo 100% transparente | `Bottom Center` (`{x: 0.5, y: 0}`)
- **Escala en UI:** `384×384` (`1×` entero exacto en `1920×1080`) | `Filter Mode: Point` | `Compression: None` | `PPU: 16`
- **Identidad y color predominante (Azul):** joven masculino boxeador/tanque, hombros anchos, piel trigueña, pelo negro en puntas (*spiky*), cejas gruesas con cicatriz sutil, buzo azul marino nocturno con capucha, cierre metálico y cordones sobre remera oscura.
- **Frames y Tags (`Animated Sprite` sin clips de animación):**
  - Frame `1` — Tag `Neutral`: mirada relajada/amigable, boca con leve sonrisa tranquila.
  - Frame `2` — Tag `Serio`: ceño fruncido hacia el puente nasal, ojos entrecerrados con intensidad, boca firme/decidida.
  - Frame `3` — Tag `Sorprendido`: cejas elevadas, ojos bien abiertos con pupila más chica y esclerótica visible, boca entreabierta en asombro.

#### 5.3 Asset Contract: `Retrato_Gachi.aseprite`

- **Archivo destino:** `Assets/Features/Dialogue/Portraits/Retrato_Gachi.aseprite`
- **Lienzo y orientación:** `384×384 px` Full RGB | busto 3/4 mirando a `+X` | fondo 100% transparente | `Bottom Center` (`{x: 0.5, y: 0}`)
- **Escala en UI:** `384×384` (`1×` entero exacto en `1920×1080`) | `Filter Mode: Point` | `Compression: None` | `PPU: 16`
- **Identidad y color predominante (Morado — estética ligeramente dark/emo sin exagerar):** joven femenina (tarot/esotérico), piel trigueña clara natural, melena/*bob* negro desmechado con mechón lila frontal, ojos lila intensos con delineado oscuro, labios ciruela, aritos dobles arriba + aro abajo, piercing en ceja, choker negro y campera biker negra sobre top morado oscuro con encaje.
- **Frames y Tags (`Animated Sprite` sin clips de animación):**
  - Frame `1` — Tag `Neutral`: mirada penetrante y serena, boca cerrada neutra.
  - Frame `2` — Tag `Serio`: cejas inclinadas con foco místico, ojos afilados, expresión grave y resuelta.
  - Frame `3` — Tag `Sorprendido`: cejas levantadas, ojos muy abiertos, boca pequeña entreabierta ante un suceso sobrenatural.

#### 5.4 Asset Contract: `Retrato_Pachi.aseprite`

- **Archivo destino:** `Assets/Features/Dialogue/Portraits/Retrato_Pachi.aseprite`
- **Lienzo y orientación:** `384×384 px` Full RGB | busto 3/4 mirando a `+X` | fondo 100% transparente | `Bottom Center` (`{x: 0.5, y: 0}`)
- **Escala en UI:** `384×384` (`1×` entero exacto en `1920×1080`) | `Filter Mode: Point` | `Compression: None` | `PPU: 16`
- **Identidad y color predominante (Amarillo — enérgico y dinámico):** joven masculino afrodescendiente (capoeira), hombros atléticos descubiertos, trenzas pegadas con *fade* lateral y aro sutil, chaleco deportivo con capucha donde predomina el **amarillo** dorado con ribetes negros y remera oscura, coherente con su barra de Estamina.
- **Frames y Tags (`Animated Sprite` sin clips de animación):**
  - Frame `1` — Tag `Neutral`: sonrisa confiada y enérgica, cejas abiertas, mirada viva.
  - Frame `2` — Tag `Serio`: sonrisa desaparece, cejas firmes en V, mirada intensa y mandíbula apretada lista para combatir.
  - Frame `3` — Tag `Sorprendido`: cejas bien arriba, ojos muy abiertos, boca abierta en exclamación dinámica.

#### 5.5 Contrato de Importación en Unity 6 (`com.unity.2d.aseprite`)

| Parámetro del Importer | Valor obligatorio | Motivo |
|---|---|---|
| `File Import Mode` | `Animated Sprite` (`1`) | Empaqueta automáticamente cada frame del `.aseprite` en su sub-sprite exacto con `fileID` estable |
| `Layer Import Mode` | `Merge Frame` (`1`) | Combina todas las capas visibles del frame en un único sub-sprite limpio |
| `Default Pivot Alignment` | `Bottom Center` (`7`) | Asienta el busto al ras del borde inferior del slot sobre el cuadro JRPG |
| `Generate Animation Clips` | `Off` (`0`) | No son sprites animados (animaciones de retrato pertenecen a `F21`) |
| `Generate Model Prefab` | `Off` (`0`) | No se instancian en el mundo 2D |
| `Generate Sprite Atlas` | `Off` (`0`) | Evita artefactos adicionales innecesarios en UI |
| `Pixels Per Unit` | `16` | Coherencia global del proyecto (`art-pipeline.md`) |
| `Filter Mode` | `Point (no filter)` (`0`) | Cero desenfoque bilinear (`NFR-001`) |
| `Compression` | `None` (`0`) | Cero artefactos de compresión en pixel art |
| `Generate Mip Maps` | `Off` (`0`) | Evita degradación en UI |

### 6. API / Integration Contract

- **Sin cambios de API pública en `F06`:** `OrquestadorDialogoJRPG`, `VistaDialogoJRPG`, `SlotRetratoDialogo`, `PerfilDialogador`, `ParticipanteDialogo`, `IntervencionDialogo` y `SecuenciaDialogo` mantienen exactamente las firmas definidas en Spec `007`.
- **Binding de assets de perfil (`Assets/Features/Dialogue/Data/Perfiles/`):**
  - `Perfil_Juanchi.asset`: `retratoPorDefecto` -> sub-sprite frame 0 (`Neutral`) de `Retrato_Juanchi.aseprite`, `voltearEnDerecha = true`.
  - `Perfil_Gachi.asset`: `retratoPorDefecto` -> sub-sprite frame 0 (`Neutral`) de `Retrato_Gachi.aseprite`, `voltearEnDerecha = true`.
  - `Perfil_Pachi.asset`: `retratoPorDefecto` -> sub-sprite frame 0 (`Neutral`) de `Retrato_Pachi.aseprite`, `voltearEnDerecha = true`.
- **Binding de variantes por intervención (`IntervencionDialogo.retratoOverride`):**
  - En cualquier secuencia (empezando por `DemoSecuenciaPrincipal` en `PruebaDialogoJRPG.unity`), dejar `retratoOverride = null` usa el `Neutral` del perfil, y asignar el sub-sprite `Serio` o `Sorprendido` actualiza el slot en tiempo real mediante `SlotRetratoDialogo.ActualizarSprite(...)`.

### 7. Security / Permissions / Privacy

No aplica. Feature local de arte UI y narrativa en juego single-player para PC. La restricción de propiedad intelectual (`P-006` / `D-006` / `NFR-003`) se cumple manteniendo los archivos crudos de difusión fuera de `Assets/` e integrando únicamente `.aseprite` adaptados al flujo pixel art del equipo, sin assets de terceros.

### 8. User Flows

#### Flujo de integración y visualización de expresiones en `PruebaDialogoJRPG`

```mermaid
flowchart TD
    A[Inicio de DemoSecuenciaPrincipal] --> B[Juanchi entra Izq — Neutral via Perfil_Juanchi]
    B --> C[Gachi entra Izq — Neutral via Perfil_Gachi]
    C --> D[Pachi entra Der volteado — Neutral via Perfil_Pachi]
    D --> E[Juanchi cambia a Serio via retratoOverride]
    E --> F[Gachi cambia a Sorprendido via retratoOverride]
    F --> G[Pachi cambia a Serio via retratoOverride]
    G --> H[Juanchi Sorprendido -> Gachi Serio -> Pachi Sorprendido]
    H --> I[Turnos existentes de GameObjectTurno y Narrador]
    I --> J[Cierre limpio y DialogoFinalizado]
```

### 9. Edge Cases

| Case | Expected Behavior |
|------|-------------------|
| 3 retratos simultáneos (2 izquierda + 1 derecha) a `384×384` en `1920×1080` | `2 × 384 + 16 = 784 px ≤ 912 px` por mitad; entran sin recorte ni solapamiento con el lado opuesto y sin invadir `CuadroDialogo` (`y = 330`). |
| Hablante activo sube `+12 px` (`offsetVerticalActivo`) en `SlotRetratoDialogo` | Con contenedores de `400 px` de alto (`384 + 12 = 396 ≤ 400`), el retrato activo no se corta por el borde superior del contenedor. |
| Personaje ubicado a la derecha (`RetratoDerecho`) | Con los 3 retratos dibujados mirando a `+X` y `voltearEnDerecha = true` en los 3 perfiles, `SlotRetratoDialogo` invierte `localScale.x` de la imagen interna para mirar hacia el centro sin afectar entidades del mundo (`P-007`). |
| Retrato atenuado cuando habla otro personaje (`Color(0.45f, 0.45f, 0.45f)`) | Las rampas de color predominante (azul, morado, amarillo) mantienen suficiente luminosidad media en su tono base para seguir siendo distinguibles al 45% de brillo. |
| Cambio de expresión consecutivo en el mismo personaje (`Neutral` -> `Serio` -> `Sorprendido`) | `VistaDialogoJRPG` reutiliza el mismo `SlotRetratoDialogo` y llama `ActualizarSprite(...)` sin duplicar slots ni alterar `SiblingIndex`; gracias al registro/alineación fija de busto y cabeza entre los 3 frames (`y = 0..383`), no hay saltos de posición. |
| Reimportación de `.aseprite` en Unity tras editar un frame | Mantener el orden fijo de frames (`0 = Neutral`, `1 = Serio`, `2 = Sorprendido`) y los `.meta` sincronizados para no romper los `fileID` de los sub-sprites referenciados en `Perfil_*.asset` ni en `PruebaDialogoJRPG.unity`. |
| Escenas o tests que todavía referencien placeholders de `007` | La carpeta `Assets/Features/Dialogue/Sprites/Placeholders/` se mantiene intacta para evitar referencias rotas en tests o recursos legacy. |

### 10. Accessibility / UX Notes

- **Lectura cromática y silueta:** Juanchi (puntas + azul), Gachi (melena bob + morado) y Pachi (afro con fade + amarillo) se diferencian simultáneamente por silueta, valor luminoso y tono dominante, facilitando la identificación incluso con visión de color reducida o cuando los retratos están atenuados.
- **Nitidez absoluta en UI:** `Filter Mode: Point`, `Compression: None`, `MipMaps: Off` y escala entera `1×` (`384 → 384`) en `1920×1080` garantizan píxeles uniformes sin desenfoque.
- **Respeto del área de texto:** El aumento de altura de los contenedores ocurre hacia arriba (`y = 330..730`), manteniendo intacto el `CuadroDialogo` inferior (`y = 24..300`) y su contraste de lectura TMP.

### 11. Observability / Operations

- No requiere telemetría adicional.
- La integridad de los assets importados (existencia de los 3 perfiles, altura `384 px`, `FilterMode.Point`, 3 sub-sprites por archivo y tamaño `384×384` del slot) queda cubierta por la prueba automatizada en `ValidadorDialogoJRPGPlayMode.cs` y el comando PowerShell de auditoría de `.meta` de `.ai/steering/art-pipeline.md` (§6).

### 12. Migration / Rollout

1. Crear los 3 `.aseprite` en `Assets/Features/Dialogue/Portraits/` y pasar todos los Quality Gates de Aseprite MCP.
2. Permitir que Unity importe los `.aseprite` y configurar los `.meta` según §5.5 (`Animated Sprite`, `Merge Frame`, `Bottom Center`, `Point`, `Compression: None`, `PPU: 16`, `generateAnimationClips: 0`, `generateModelPrefab: 0`).
3. Actualizar `SlotRetratoDialogo.prefab` (`384×384`) y `SistemaDialogoJRPG.prefab` (`SizeDelta.y = 400`).
4. Actualizar `Perfil_Juanchi.asset`, `Perfil_Gachi.asset` y `Perfil_Pachi.asset` (sprite `Neutral` + `voltearEnDerecha = 1`).
5. Actualizar `DemoSecuenciaPrincipal` en `PruebaDialogoJRPG.unity` y agregar el caso `RetratosF19PerfilesYExpresiones` en `ValidadorDialogoJRPGPlayMode.cs`.
6. **Rollback simple:** al conservar `Sprites/Placeholders/` intacto y no alterar scripts de runtime, revertir perfiles/prefabs en Git restaura el estado previo de `007` sin impacto en otras escenas. `Nivel_00_Intro.unity` y `Dialogo.cs` nunca se tocan.

### 13. Technical Decisions

#### TD-001: Lienzo `384×384` Full RGB con escala entera `1×` (`384×384`) en `SlotRetratoDialogo`

- **Decision:** Producir todos los retratos en lienzo `384×384 px` (Full RGB, sin cuantización destructiva), ajustar `SlotRetratoDialogo.prefab` a `384×384` y subir la altura de los contenedores de retrato en `SistemaDialogoJRPG.prefab` a `400 px`.
- **Why:** Cierra `D-10` de `PLAN.md` y cumple la validación visual en vivo del usuario: tras comparar `128×128` (`3×`), `192×192` cuantizado (`2×`) y `384×384` Full RGB (`1×`), `384×384` preserva el 100% de los detalles aprobados (encaje, aritos, piercing, pliegues, cierre metálico y trenzas) sin mixels.
- **Trade-off:** Mayor tamaño por archivo `.aseprite` (`~440–585 KB` frente a `128×128`) y admite hasta 2 retratos cómodos por lado (`784 ≤ 912 px`) en `1920×1080`.
- **Alternatives considered:** `128×128` a `384×384` (`3×`, simplifica detalles finos en accesorios y prendas); `192×192` cuantizado a 25 colores (`2×`, aplasta sombreado oscuro de camperas).

#### TD-002: Un `.aseprite` multi-frame por personaje importado en modo `Animated Sprite` sin clips

- **Decision:** Usar un único archivo maestro `.aseprite` por personaje (`Retrato_Juanchi.aseprite`, `Retrato_Gachi.aseprite`, `Retrato_Pachi.aseprite`) con 3 frames/tags (`Neutral`, `Serio`, `Sorprendido`), importado directamente por `com.unity.2d.aseprite` en modo `Animated Sprite` (`fileImportMode: 1`, `Merge Frame`, `generateAnimationClips = false`, `generateModelPrefab = false`).
- **Why:** Permite que Unity empaquete automáticamente cada frame en sub-sprites estáticos exactos con `fileID` estables (`21300000..21300002`) sin exportar PNGs sueltos dentro de `Assets/`.
- **Trade-off:** Requiere respetar el orden estable de frames (`0, 1, 2`) al editar el archivo para preservar los `fileID` de los sub-sprites en Unity.
- **Alternatives considered:** 9 archivos `.aseprite` separados; `Sprite Sheet` manual (`fileImportMode: 0`, requiere precalcular rects empaquetados); exportar 9 PNGs desde Aseprite.

#### TD-003: Registro geométrico y limpieza uniforme entre los 3 frames del `.aseprite`

- **Decision:** Ensamblar los 3 frames (`Neutral`, `Serio`, `Sorprendido`) generados a partir de Nano Banana mediante registro exacto de busto/cabeza sobre la plantilla `384×384` (`y = 0..383`, alineando Juanchi por borde derecho y Gachi/Pachi centrados) sin cuantización agresiva, y verificar con `get_bounds`, `lint_sprite` y `view_sprite` en Aseprite MCP.
- **Why:** Garantiza cumplimiento de `FR-004` (cero saltos abruptos de busto ni deriva de bordes al alternar expresiones en diálogo) aprovechando la fidelidad y detalle completo de la base generada.
- **Trade-off:** Mayor cantidad de tonos RGB por frame en comparación con una paleta estricta de 16–24 colores.
- **Alternatives considered:** Cuantizar a `≤ 24` colores y escalar a `128×128` (descartado tras validación visual por pérdida de detalle en camperas y accesorios).

#### TD-004: Integración 100% por datos y prefabs sobre `F06` sin cambios de lógica C#

- **Decision:** Conectar los retratos mediante los `PerfilDialogador` existentes (`voltearEnDerecha = true` en los 3) y `IntervencionDialogo.retratoOverride`, sin añadir enums de expresiones ni nueva API C# a `F06`.
- **Why:** Cumple `P-004` y evita sobre-ingeniería: `F06` ya soporta `retratoOverride` por línea y `SlotRetratoDialogo.ActualizarSprite(...)`. Un enum o diccionario de expresiones en `PerfilDialogador` puede añadirse en `F21` si el volumen de guiones lo justifica.
- **Trade-off:** En secuencias con cambios de expresión se arrastra el sub-sprite deseado al campo `retratoOverride` en lugar de elegir un nombre en un dropdown.
- **Alternatives considered:** Extender `PerfilDialogador` con un diccionario de expresiones (`Neutral`/`Serio`/`Sorprendido`) — útil a gran escala pero innecesario para el alcance actual y rompería el principio de no tocar runtime de `F06` sin necesidad.

#### TD-005: Calibración de paletas dominantes para legibilidad al 45% de brillo

- **Decision:** Diseñar las rampas de **azul** (Juanchi), **morado** (Gachi) y **amarillo** (Pachi) con tonos base de saturación y valor suficientes (sin caer en negros puros salvo contorno `1 px`) para que conserven lectura clara cuando `SlotRetratoDialogo` aplica `colorAtenuado = Color(0.45f, 0.45f, 0.45f)`.
- **Why:** En `Juancito perfil.ase` original el buzo es azul muy oscuro (`~#161A2A`), que multiplicado por `0.45` se vuelve casi negro; levantar ligeramente la luminosidad del azul (y del morado de Gachi) mantiene intacta la identidad cromática de `F23` aun cuando el personaje escucha.
- **Trade-off:** El buzo de Juanchi y la chaqueta dark de Gachi se perciben un poco más ricos en tono que un negro absoluto, manteniendo igualmente la atmósfera nocturna.
- **Alternatives considered:** Usar prendas casi negras y cambiar `colorAtenuado` de `SlotRetratoDialogo` (afectaría el contraste de foco activo/oyente ya aprobado en `F06`).

### 14. Risks

| Risk | Impact | Mitigation |
|------|--------|------------|
| Halo verde de croma (`#00FF00`) o píxeles semitransparentes al remover fondo en las imágenes de Nano Banana | Alto | Solicitar fondo `#00FF00` plano uniforme sin sombras/spill y aplicar descontaminación de borde + limpieza manual de alpha (`0` o `255` estricto) revisando sobre fondo oscuro y claro con `view_sprite` y `get_color_stats`. |
| Desalineación o variación de tamaño entre paneles de expresiones generadas por Nano Banana | Alto | Recortar cada panel individualmente, alinear por altura útil `384 px` (`y = 0..383`) y borde/centro consistente antes de importar a Aseprite, validando con `get_bounds` y hoja de contacto 3×3. |
| Desincronización de `fileID` de sub-sprites al guardar/reimportar `.aseprite` en Unity | Alto | Importar y validar los `.aseprite` en Unity **antes** de enlazar sus sub-sprites en `Perfil_*.asset` y `PruebaDialogoJRPG.unity`, y no reordenar los frames una vez enlazados. |
| Que los tonos oscuros de Juanchi (azul) o Gachi (morado dark/emo) pierdan lectura al atenuarse al 45% | Medio | Aplicar `TD-005` y verificar visualmente en `PruebaDialogoJRPG.unity` cada personaje tanto en turno activo como atenuado. |
| Que algún cambio en `SlotRetratoDialogo.prefab` o `PruebaDialogoJRPG.unity` rompa los 7 casos existentes de `ValidadorDialogoJRPGPlayMode` | Medio | Conservar intactos todos los nombres de objetos (`DemoSecuenciaPrincipal`, `ObjetoTurnoDemo`) y los 7 casos de prueba existentes, ejecutando PlayMode completo (8/8 PASS). |

### 15. Verification Strategy

- **Quality Gates en Aseprite MCP (por cada uno de los 3 archivos `.aseprite`):**
  - `view_sprite` (tira completa `frames="1-3"`).
  - `lint_sprite` (0 piezas desconectadas ni píxeles aislados en frames `1..3`).
  - `get_bounds` (estabilidad de altura `384 px` y proporciones entre expresiones).
- **Auditoría de importación Unity (PowerShell solo lectura de `art-pipeline.md` §6):**
  - Verificar en `Assets/Features/Dialogue/Portraits/*.aseprite.meta` que `filterMode: 0`, `textureCompression: 0`, `enableMipMap: 0`, `spritePixelsToUnits: 16`, `fileImportMode: 1`, `layerImportMode: 1`, `defaultPivotAlignment: 7`, `generateAnimationClips: 0`, `generateModelPrefab: 0`.
  - Verificar que no existan GIFs, PNGs de preview temporales ni imágenes crudas de difusión dentro de `Assets/`.
- **Pruebas automatizadas en PlayMode (`ValidadorDialogoJRPGPlayMode.cs` en `PruebaDialogoJRPG.unity`):**
  - Los 7 casos originales de `F06` deben seguir en `PASS`.
  - Nuevo caso 8 (`RetratosF19PerfilesYExpresiones`): verifica que `Perfil_Juanchi`, `Perfil_Gachi` y `Perfil_Pachi` apuntan a sprites de `384 px` de alto con `FilterMode.Point` dentro de `Assets/Features/Dialogue/Portraits/`, tienen `VoltearEnDerecha == true`, cada `.aseprite` expone 3 sub-sprites (`height == 384`), `SlotRetratoDialogo.prefab` tiene `sizeDelta == (384, 384)` y `SistemaDialogoJRPG.prefab` tiene contenedores de altura `400`.
- **Verificación manual / visual en Unity Editor (16:9 / `1920×1080`):**
  - Ejecutar `PruebaDialogoJRPG.unity` y recorrer toda `DemoSecuenciaPrincipal`: confirmar los 3 bustos simultáneos (Juanchi izq, Gachi izq, Pachi der mirando al centro), nitidez pixel art sin mixels, claridad de las 9 expresiones, diferenciación de azul/morado/amarillo en foco activo y atenuado, y 0 errores en Console.
  - Abrir `Nivel_00_Intro.unity` y confirmar que permanece intacta y sin errores (`FR-007`).

### 16. Implementation FAQ

**Q:** ¿Se crea código C# nuevo de producción para `F19`?  
**A:** No. Toda la integración funciona con los componentes existentes de `F06` (`PerfilDialogador`, `IntervencionDialogo.retratoOverride`, `SlotRetratoDialogo`, `VistaDialogoJRPG`). Solo se agrega un caso de prueba al validador editor-only `ValidadorDialogoJRPGPlayMode.cs`.

**Q:** ¿Cómo se elige qué expresión mostrar en una línea concreta de diálogo?  
**A:** Si `IntervencionDialogo.retratoOverride` queda vacío (`null`), el orquestador muestra el `retratoPorDefecto` del perfil (`Neutral`). Para mostrar `Serio` o `Sorprendido`, basta arrastrar el sub-sprite correspondiente (frame 1 o frame 2 del `.aseprite`) al campo `retratoOverride` de esa intervención.

**Q:** ¿Qué pasa con `Assets/Arte/Sprites/Juancito.ase/Juancito perfil.ase`?  
**A:** No se mueve ni se borra. Puede inspeccionarse como referencia visual y estructural para `Retrato_Juanchi.aseprite`, manteniendo el arte definitivo de diálogo autocontenido en `Assets/Features/Dialogue/Portraits/`.

**Q:** ¿Qué pasa con `Assets/Features/Dialogue/Sprites/Placeholders/`?  
**A:** Se conserva sin cambios para no romper GUIDs ni pruebas previas, aunque los tres `Perfil_*.asset` pasan a usar los retratos definitivos de `Assets/Features/Dialogue/Portraits/`.

**Q:** ¿Se pueden importar directamente a `Assets/` las imágenes JPG/PNG generadas por Nano Banana o los bocetos del PRD?  
**A:** No (`P-006`, `D-006`, `NFR-003`). Las imágenes de Nano Banana se usan como base fuera de `Assets/`: primero se remueve el fondo croma, se escalan/alinean a grilla limpia `384×384` Full RGB y se ensamblan dentro de los 3 archivos `.aseprite` finales en `Assets/Features/Dialogue/Portraits/`. Los bocetos exploratorios previos del PRD tampoco entran en `Assets/`.
