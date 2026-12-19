# Feature: Tileset y Props 2.5D (oblicuos) de Estación de Adrogué y Cámara 480×270 (F18 — Estación)

> Plan: @../../PLAN.md
> Status: Approved
> Re-spec: 2026-12-18 — revisión de `spec.md`/`tasks.md` para cumplir `art-pipeline.md` §3.1 (proyección oblicua 2.5D, `/beatemup-oblique-tilesets`). Reemplaza la revisión previa (migrada 2026-12-18 desde `requirements.md` + `design.md`).

## Player Experience (WHAT)

### Overview

Este feature mantiene la resolución virtual Pixel-Perfect **`480×270`** (`16:9`, `PPU = 16`, `orthographicSize = 8.4375`) en todas las escenas y **redibuja** el tileset modular `16×16` y los 4 props de la Estación de Adrogué en **proyección oblicua paralela 2.5D** (estilo *River City Girls*), reemplazando la elevación lateral plana por volúmenes con **cara frontal + cara superior + cara lateral** y **sombra de contacto (AO)**. Los assets se proporcionan a Juancito (`64×64`, ~`54 px`), fieles a `EstacionTren.ase` y `adrogué.ase`.

### Business Context

La regla nueva §3.1 de `art-pipeline.md` obliga a que ningún escenario, tileset ni prop ambiental quede en vista 2D plana: deben leerse en **proyección oblicua paralela** (pendiente `1:1`, compresión vertical `0.5x` en caras superiores/suelo) con jerarquía de luz *top-left* (`Top > Front > Side`). El kit de andenes actual (`EstacionAdrogue_Tileset.aseprite` + 4 props) fue dibujado en elevación lateral por bandas, por lo que no cumple la regla. Este re-spec lo rehace en 2.5D conservando la paleta oficial de 16 colores y la cámara `480×270` ya desplegada en `T1`.

**Señales de éxito:**

- Todas las escenas siguen renderizando a `480×270` (`Ortho = 8.4375`, `PPU = 16`, `Windowbox`, `UpscaleRT`) con píxeles 100% uniformes (sin cambios en `T1`).
- El tileset `256×128 px` y los 4 props se leen en **2.5D oblicuo** a `1x`: piso con guías de profundidad `1:1`, borde de andén con cara superior + caída frontal, pilares con caras, props con 2/3 caras y AO de contacto; sin mezclar ángulos (p. ej. tacho "en picado" junto a cabinas "en perfil").

### User Stories

#### US-001: Jugar con encuadre amplio `480×270` Pixel-Perfect
**Como** jugador  
**Quiero** que la cámara muestre un campo de visión más amplio (`480×270`) sin perder la nitidez Pixel-Perfect  
**Para** tener espacio cómodo para esquivar ataques y leer el escenario completo de la estación.

**Criterios de aceptación:**
- [ ] Todas las escenas del proyecto usan `PixelPerfectCamera` en `480×270` con `PPU = 16` y `orthographicSize = 8.4375`.
- [ ] En `Nivel_01`, las cámaras virtuales de Cinemachine y los límites de confiner acompañan el nuevo alto de `16.875 u`.

#### US-002: Armar la Estación de Adrogué con tileset `16×16` y props `1:1` en 2.5D oblicuo
**Como** desarrollador / artista del equipo  
**Quiero** contar con un tileset modular `16×16` y props separados (`Boletería`, `Refugio`, `Tacho`, `Cartel`) en **proyección oblicua 2.5D** inspirados en `EstacionTren.ase`  
**Para** pintar y rearmar la escena de la Estación de Adrogué en Unity a proporción real respecto a Juancito, con volumen y sin escalar Transforms.

**Criterios de aceptación:**
- [ ] Existe `EstacionAdrogue_Tileset.aseprite` (`256×128 px`, tiles `16×16`) con techo/vigas, pared de fondo, zócalo, piso caminable con guías de profundidad, borde de andén con cara superior + caída, pilares y vías, todos en pendiente `1:1` consistente y paleta ≤ 16 colores.
- [ ] Existen los 4 props modulares en `Assets/Environment/EstacionAdrogue/Props/` con 2/3 caras (frontal + superior + lateral si aplica) y sombra de contacto, proporcionados a Juancito (`~54 px`) y listos para `localScale = (1, 1, 1)` y `PPU = 16`.

### Functional Requirements

#### FR-001: Cámara `480×270` en todas las escenas — Must Have (sin cambios)
WHEN cualquier escena del proyecto se ejecuta  
THE SYSTEM SHALL renderizar con `PixelPerfectCamera` en `480×270`, `assetsPPU = 16`, `orthographicSize = 8.4375` y límites/confiner de `Nivel_01` compatibles con `16.875 u` de altura visible.

#### FR-002: Tileset modular `16×16` de la Estación de Adrogué en 2.5D oblicuo — Must Have
THE SYSTEM SHALL proveer `Assets/Environment/EstacionAdrogue/EstacionAdrogue_Tileset.aseprite` (`256×128 px`, grilla de tiles `16×16`) redibujado en **proyección oblicua paralela**: pendiente de profundidad fija `1:1` (45°), compresión vertical `0.5x` en caras superiores/suelo, piso caminable con juntas/guías de profundidad oblicuas, borde de andén con cara superior + caída vertical frontal (canto iluminado top-left), transición pared↔piso con AO y transición piso↔borde de andén, manteniendo una paleta unificada de máximo 16 colores derivada de `EstacionTren.ase`.

#### FR-003: Props modulares 1:1 de la Estación en 2.5D — Must Have
THE SYSTEM SHALL proveer en `Assets/Environment/EstacionAdrogue/Props/` los 4 props proporcionados a Juancito (`~54 px`) con **volumen 2.5D** (cara superior + cara frontal + cara lateral según la dirección de pendiente) y **sombra de contacto (AO)** en la base: `Estacion_Boleteria.aseprite` (`96×112`), `Estacion_Refugio.aseprite` (`64×64`), `Estacion_Tacho.aseprite` (`16×32`) y el cartel de Adrogué (ver §3.3 por la reconciliación con `Cartel_Estacion.prefab`/`adrogué.ase`), todos con pivote `Bottom Center`.

#### FR-004: Importación uniforme y guía de ensamblaje en Tilemap — Must Have
THE SYSTEM SHALL importar todos los `.aseprite` con `PPU = 16`, `Filter Mode = Point`, `Compression = None` y `MipMaps = Off`, entregando la guía de capas `Tilemap` + `Sprite Atlas` (`Padding = 4`) para el armado de la escena en Unity, con empaque que prevenga *tilemap seams* en diagonales oblicuas.

### Non-Functional Requirements
- **NFR-001 (`P-007`):** 100% de `.meta` nuevos en `PPU = 16` y `filterMode = 0`; cero *mixels* y paleta controlada (≤ 16 colores en tileset).
- **NFR-002 (`P-005`):** Cero `fileID` duplicados en escenas modificadas y cero `detached`/`lone_pixels` no deseados en props.
- **NFR-003 (`art-pipeline.md` §3.1):** Coherencia de ángulo: un único ángulo de compresión `0.5x` en toda la escena; prohibido mezclar objetos "en picado" con objetos "en perfil". El piso caminable no usa contorno negro puro `1 px` (máximo contraste reservado para Juancito/enemigos/pickups).

### Out of Scope
- Escenarios del **Castillo Castelforte** (`Exterior`, `Interior`) — cubiertos en la siguiente entrega de `F18`.
- Redibujo de personajes y pickups (`Juancito`, `AlmaMula`, `Segundo`, `Mate`) — cubiertos en `F17`.
- Pintado artístico final dentro de `Nivel_01.unity` (se entregan los assets, cámaras `480×270` y guía de capas `Tilemap` / `Sprite Atlas` para el rearmado del usuario).
- **Túnel peatonal de Adrogué (`010`):** su re-spec a 2.5D (su `referencia-visual.md` es side-scroller plano) se trata por separado; no forma parte de esta revisión.
- **Tren `TrenRoca` (`Props/Tren/`):** la cabina/vagón, sus animaciones y su controller son un setpiece móvil independiente; su adecuación a 2.5D se sigue en otra tarea (no forma parte de `FR-002`/`FR-003`).

### Decisions

- **D-001:** Resolución virtual oficial `480×270` (`Ortho = 8.4375`, `PPU = 16`).
- **D-002:** Reconstrucción desde cero en grilla `16×16` + props sueltos usando `EstacionTren.ase` y `adrogué.ase` como referencia visual y de paleta (los splits viejos de `Assets/Arte/Sprites/Escenarios/` están a escala `750×563` y no se reutilizan directamente).
- **D-003 (re-spec):** Dirección de profundidad de la proyección oblicua: **retrocede hacia arriba-izquierda** (se muestra cara frontal + cara derecha + cara superior). *Alternativa registrada: arriba-derecha (cara frontal + cara izquierda + cara superior).*
- **D-004 (re-spec):** Compresión de profundidad `0.5x`: una profundidad real de `16 px` ocupa `8 px` verticales en caras superiores/suelo; toda línea de profundidad usa pendiente `1:1`.
- **D-005 (re-spec):** Jerarquía de valor con luz *top-left*: `Top` (más claro, cálido) > `Front` (base) > `Side`/bajo alero (más oscuro, hue-shift frío); sombra de contacto (AO) de `1–2 px` en toda base apoyada.
- **D-006 (re-spec):** El cartel de Adrogué se reconcilia: se normaliza a `Estacion_CartelAdrogue.aseprite` (`64×48`, pivote `Bottom Center`) con postes + AO, en lugar del estado actual (`Cartel_Estacion.prefab` variante de `adrogué.ase` sin `.aseprite` dedicado). Ver §3.3.

## Technical Design (HOW)

### 1. Summary

Actualiza la escena de la Estación de Adrogué a un **tileset modular `256×128 px` en proyección oblicua 2.5D** (tiles `16×16`) y 4 props con volumen, conservando la cámara `480×270` ya desplegada (`T1`). La conversión de plano→oblicuo respeta la paleta oficial de 16 colores de `EstacionTren.ase` y la regla §3.1 de `art-pipeline.md`, validándose con `/beatemup-oblique-tilesets`.

### 2. Requirements Mapping

| Requirement | Design Coverage |
|---|---|
| FR-001 | §3.1 (sin cambios respecto a la revisión previa) |
| FR-002 | §3.2, §4, `D-003`–`D-005` |
| FR-003 | §3.3, §4, `D-003`–`D-006` |
| FR-004 | §3.4, §5 |
| NFR-001 | §3.2, §3.3, §3.4 |
| NFR-002 | §3.1, §3.3 |
| NFR-003 | §3.2, §3.3 |

### 3. Technical Approach

#### 3.1 Cámaras `480×270` (`FR-001`, sin cambios)
- Todas las escenas mantienen `PixelPerfectCamera` (`assetsPPU = 16`, `cropFrame = Windowbox`, `gridSnapping = UpscaleRenderTexture`, `filterMode = Point`), `refResolutionX = 480`, `refResolutionY = 270` y `Camera.orthographicSize = 8.4375f`.
- En `Nivel_01.unity`, `CamaraPrincipal` y `CamaraCombate_01` en `OrthographicSize = 8.4375f`; `LimiteCamaraPrincipal` y paredes laterales en altura Y `18` (`> 16.875 u`).

#### 3.2 Tileset `EstacionAdrogue_Tileset.aseprite` (`256×128 px`, `FR-002`)

**Paleta oficial (16 colores, sin cambios):**
- Fondo/sombra oscura: `#111114`, `#231F1E`
- Zócalo y andén azul-grisáceo: `#1C2A44`, `#263A5B`, `#556177`, `#9BA6B8`
- Techo chapa verde-azulada: `#365E5D`, `#5E8C8A`, `#7A998A`, `#98B3A4`
- Vigas/columnas verdes: `#2D3A27`, `#47573D`
- Boletería/borde ocre/vías: `#624020`, `#AD8B70`, `#E1AB6B`, `#E8ECEF`

Las caras superior/lateral nuevas **reutilizan** estos 16 colores mediante la jerarquía de valor (`D-005`); no se agregan colores.

**Regla geométrica (aplicada a toda la escena):**
- Dirección de profundidad: **arriba-izquierda** (`D-003`). Toda diagonal de profundidad usa pendiente `1:1` (por cada `1 px` en Y, `1 px` en X) y compresión `0.5x` en caras superiores/suelo (`D-004`).
- Frente frontal (paredes, carteles, frentes de columnas): `1:1` sin distorsión.
- Cualquier línea diagonal en un tile repetible `16×16` debe entrar/salir en coordenadas equivalentes módulo `16` (wrapping sin costuras).

**Mapa de grilla (`16×16 px` por tile), 8 filas:**
- Filas `0–1` (`y=0..31`): techo chapa acanalada repetible + **alero con espesor** (cara superior comprimida + cara frontal) y vigas que retroceden en la pendiente `1:1`.
- Fila `2` (`y=32..47`): viga horizontal frontal, empalmes diagonales `1:1`, columna vertical con **cara lateral** (lado derecho visible) y base de columna con AO.
- Fila `3` (`y=48..63`): franja oscura superior, malla romboidal `16×16` sin costuras, **transición malla→zócalo**, zócalo azul, y **tile de transición pared↔piso con AO integrado** (`1–2 px` de sombra sobre el piso).
- Fila `4` (`y=64..79`): piso caminable con **juntas/guías de profundidad oblicuas `1:1`** (3 variantes de baldosa + borde con sombra bajo zócalo).
- Fila `5` (`y=80..95`): **borde de andén con cara superior (comprimida `0.5x`) + caída vertical frontal con canto iluminado top-left**, borde ocre sobre capitel/pilar, pilar con caras, vacío oscuro.
- Fila `6` (`y=96..111`): **vía con cara superior de riel comprimida `0.5x`** + durmientes con guía de profundidad, balasto oscuro.
- Fila `7` (`y=112..127`): muro lateral modular (`Estación Muro`) con **cara lateral extruida** en la pendiente `1:1` (extremo izq, centro sup, centro inf, extremo der).

#### 3.3 Props Modulares `1:1` en 2.5D (`FR-003`)

Todos con pivote `Bottom Center`, densidad 1:1 con Juancito (`~54 px`), luz *top-left* y **sombra de contacto (AO) `1–2 px`** pegada a la base. Cada prop muestra **cara frontal `1:1` + cara superior comprimida `0.5x` + cara lateral (lado derecho) en pendiente `1:1`**, según `D-003`/`D-004`.

1. `Estacion_Boleteria.aseprite` (`96×112 px`): fachada `#AD8B70`, marco verde, cañería superior izquierda, zócalo azul `24 px`, ventanilla `22×24 px` y puerta `28×64 px`. **Añade:** cara superior de techo (comprimida `0.5x`), cara lateral derecha en pendiente `1:1`, y AO en la base.
2. `Estacion_Refugio.aseprite` (`64×64 px`): 1 módulo repetible del refugio/banco con barras celestes `#2D8BD8`, franja negra `#111114` con placa `#E8ECEF` y asiento inferior. **Añade:** cara superior del asiento/módulo (comprimida) y AO en la base.
3. `Estacion_Tacho.aseprite` (`16×32 px`, arte útil `12×24 px`): cesto cilíndrico metálico. **Redibuja:** elipse superior (boca en el mismo ángulo `0.5x` de la escena) + cara frontal + AO; sin vista "en picado" inconsistente con la boletería/refugio.
4. `Estacion_CartelAdrogue.aseprite` (`64×48 px`, `D-006`): normaliza el cartel actual (que vive como `Cartel_Estacion.prefab` variante de `adrogué.ase`) a un `.aseprite` dedicado: postes `#6C5726` apoyados al piso y conectados al cartel verde `#126937` (`detached_count = 0`), con cara superior del cartel y AO en la base de los postes.

#### 3.4 Importación y Capas de Escena en Unity (`FR-004`)
- Todos los `.meta` nuevos en `PPU = 16`, `filterMode = 0` (`Point`), `enableMipMap = 0`, `compressionQuality = 0`.
- En Unity, agrupar bajo un `Grid` (`Cell Size = 1, 1, 0`):
  - `Tilemap_Fondo` (`Order = -30`): franja oscura, malla romboidal, zócalo, transición pared↔piso.
  - `Tilemap_PisoYVias` (`Order = -20`): carril caminable (`4` tiles), borde de andén, pilares, vías.
  - `Props_Estacion` (`Order = -10`): boletería, refugios, muro lateral, tacho, cartel (`localScale = 1,1,1`).
  - `Entidades` (`Order = 0..5`): Juancito, Alma Mula, Pickups.
  - `Tilemap_TechoVigas` (`Order = -5` o `+10`): columnas y techo acanalado.
- Empaquetar los tiles del tileset en un `Sprite Atlas` (`Padding = 4`, `Point`, `Compression = None`) para prevenir *tilemap seams*, incluidos los empalmes de diagonales oblicuas.

### 4. Component / Module Structure

```text
Assets/Environment/EstacionAdrogue/
  EstacionAdrogue_Tileset.aseprite (+ .meta)
  Props/
    Estacion_Boleteria.aseprite (+ .meta)
    Estacion_Refugio.aseprite (+ .meta)
    Estacion_Tacho.aseprite (+ .meta)
    Estacion_CartelAdrogue.aseprite (+ .meta)   # D-006: normaliza Cartel_Estacion.prefab/adrogué.ase
```

### 5. Verification Strategy
- Quality Gates MCP `aseprite` (`view_sprite` a `1x` y por región, `get_color_stats` ≤ 16 sin deriva, `lint_sprite` sin huérfanos/desconectados) en los 5 `.aseprite`.
- **Auditoría oblíqua** (`/beatemup-oblique-tilesets` §5): checklist de piso sin líneas de profundidad, volúmenes sin cara superior/lateral, ángulos inconsistentes entre props, falta de AO, techo sin profundidad.
- Seam test manual (repetir tiles diagonales 3–5× en horizontal) + mock `480×270` para verificar lectura y coherencia de pendiente `1:1`.
- Auditoría PowerShell 5.1 de `.meta` (`PPU = 16`, `filterMode = 0`, `enableMipMap = 0`, `compressionQuality = 0`) y de las 9 escenas (`480×270`, `Ortho = 8.4375`, `DupID = 0`).
- Validación manual final pintando el Tilemap y creando el `Sprite Atlas` en Unity Editor (Inspector + Console).

### 6. Edge Cases

| Caso | Comportamiento esperado |
|---|---|
| Tile diagonal repetido en horizontal | Sin costura; wrapping módulo `16` (entra en `(x,0)` y sale en `((x+16)%16, 15)`) |
| Transición pared↔piso | Tile propio con AO integrado (1–2 px); no se mezcla por composición |
| Borde de andén | Cara superior `0.5x` + caída vertical frontal con canto iluminado top-left |
| Pilar / columna | Cara frontal `1:1` + cara lateral en pendiente `1:1` + AO en base |
| Tacho vs. boletería | Mismo ángulo de compresión `0.5x`; sin boca ovalada "en picado" |
| Paleta (16 colores) | El volumen extra reutiliza los 16 colores vía jerarquía `Top > Front > Side`; sin colores nuevos |
| Lectura a `1x` | Silueta y contraste antes que detalle en caras pequeñas (elipse del tacho, laterales de pilar) |
| Fondo de tiles | Alpha limpio (0 o 255), sin halos ni semitransparencias con color |

### 7. Technical Decisions

#### TD-001: Re-spec in place de `006` en vez de nueva spec
- **Decision:** revisar `spec.md`/`tasks.md` de `006` en su directorio, conservando `T1` (cámaras) como hecho.
- **Why:** `006` está `implementation:in-progress` (no `done`) y es la misma escena; evita dos specs sobre el mismo kit.
- **Trade-off:** se reabre el gate de spec para una feature ya en implementación.
- **Alternatives considered:** nueva spec `013` (rechazada: duplica la escena).

#### TD-002: Convertir el tileset plano existente en oblicuo (no redibujar de cero la paleta)
- **Decision:** conservar la paleta de 16 colores y el encuadre de bandas, añadiendo caras/guías de profundidad.
- **Why:** la paleta `EstacionTren.ase` ya está aprobada y `T1` ya está desplegado; minimiza re-trabajo.
- **Trade-off:** los `16` colores quedan más exigidos por el volumen extra (caras superior/lateral + AO).
- **Alternatives considered:** paleta nueva (rechazada: rompe cohesión con `010` y excede el límite).

### 8. Risks

| Riesgo | Impacto | Mitigación |
|---|---|---|
| La pendiente `1:1` en `16 px` pierde lectura en caras pequeñas | Medio | Silueta a `1x`; caras superiores de 2–4 px con valor claro |
| Paleta de 16 colores apretada con volumen extra | Medio | Reutilizar anclas; hue-shift en sombras en vez de colores nuevos |
| Costuras en diagonales oblicuas | Alto | Wrapping módulo `16`; seam test 3–5×; Atlas `Padding = 4` |
| Mezcla de ángulos (tacho en picado vs. boletería en perfil) | Medio | Auditoría oblíqua §5; un único ángulo `0.5x` |
| Romper `T1` (cámaras) o `.meta` ya correctos | Bajo | El rework es solo dibujo Aseprite; no tocar escenas ni `.meta` |

### 9. Implementation FAQ

**Q:** ¿La dirección de pendiente es fija?  
**A:** Sí, arriba-izquierda (`D-003`). Si el equipo prefiere arriba-derecha, se cambia en `D-003` antes de dibujar y se mantiene consistente en toda la escena.

**Q:** ¿El piso caminable lleva contorno negro?  
**A:** No. Sin contorno negro puro `1 px` en pisos; el máximo contraste queda para personajes/pickups (`NFR-003`).

**Q:** ¿El tacho se dibuja en picado?  
**A:** No. Elipse superior en el mismo ángulo `0.5x` de la escena (no una boca ovalada vista desde arriba) + cara frontal + AO.

**Q:** ¿Qué pasa con el cartel actual (`Cartel_Estacion.prefab`)?  
**A:** Se normaliza a `Estacion_CartelAdrogue.aseprite` (`D-006`); el prefab/variante se re-vincula o se retira en el rearmado de escena.

**Q:** ¿El tren (`TrenRoca`) se rehace acá?  
**A:** No. Es un setpiece móvil independiente, fuera de `FR-002`/`FR-003`; su adecuación a 2.5D se sigue por separado.
