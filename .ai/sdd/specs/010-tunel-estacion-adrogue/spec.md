# Feature: Atlas y Props del Túnel Peatonal de Adrogué — Subnivel 01-02 (F18 — Estación, continuación)

> Plan: @../../PLAN.md
> Status: Approved
> Referencia visual: @reference-tunel-adrogue.png (foto del pasaje peatonal real, aportada por el equipo)
> Referencia de arte (side-scroller): @referencia-visual.md · @reference-tunel-sidescroller.png
> Spec base: @../006-escenario-estacion-adrogue/spec.md

## Player Experience (WHAT)

### Overview

Entrega **solo arte** para el pasaje por el túnel de la Estación de Adrogué (subnivel 01-02): un tileset modular `16×16` (`256×160 px`) y 5 props `1:1` que reproducen la lectura del túnel peatonal real —bóveda clara con luminarias fluorescentes, muro de yeso blanco con graffitis, zócalo negro alto, piso de hormigón con rejilla de desagüe y escalones oscuros con banda amarilla y barandas metálicas negras—. Se apoya en las convenciones de la spec `006` y **no** incluye código, escena ni colisiones.

**Señales de éxito:**
- El kit se lee como el túnel real a `1x` y compone en cámara `480×270` (`PPU = 16`) sin mixels ni costuras.
- La paleta de 16 colores conserva la identidad del túnel y reutiliza 4 anclas de la paleta de la estación (`#111114`, `#231F1E`, `#556177`, `#E8ECEF`).

### User Stories

#### US-001: Armar el corredor del túnel con piezas modulares
**Como** artista / diseñador del equipo
**Quiero** contar con un tileset `16×16` del túnel peatonal con bóveda, muro yeso, zócalo, piso, escalones y barandas
**Para** pintar el corredor del subnivel 01-02 en Unity Tilemap sin cortes ni escalados.

**Criterios de aceptación:**
- [ ] Existe `EstacionAdrogue_Tunel_Tileset.aseprite` (`256×160 px`, 16 columnas × 10 filas de `16×16`) con las 10 bandas temáticas definidas en §3.3.
- [ ] Los tiles repetibles empalman sin costura en horizontal y la bóveda conecta con el muro mediante tile de transición.
- [ ] La paleta del tileset es ≤ 16 colores, sin semitransparencias ni halos.

#### US-002: Vestir el túnel con props 1:1 reutilizables
**Como** artista / diseñador del equipo
**Quiero** props sueltos de baranda, luminaria, rejilla, cartel y grafiti proporcionados a Juancito
**Para** vestir el subnivel 01-02 y reutilizarlos en otros tramos del túnel sin reescalar.

**Criterios de aceptación:**
- [ ] Existen los 5 props en `Assets/Environment/EstacionAdrogue/Tunel/Props/` con lienzo múltiplo de `16 px` y pivote `Bottom Center`.
- [ ] Cada prop se lee a `1x`, respeta la unidad de Juancito (`~54 px` en `64×64`) y usa la paleta del túnel.

#### US-003: Leer la identidad del túnel real de Adrogué
**Como** jugador
**Quiero** que el pasaje por el túnel se sienta como el túnel peatonal real de la estación
**Para** sostener la identidad territorial del juego.

**Criterios de aceptación:**
- [ ] La bóveda clara con luminaria fluorescente central, el yeso blanco con graffiti, el zócalo negro alto, el hormigón gris con rejilla y el escalón con banda amarilla + baranda negra están presentes y son reconocibles.
- [ ] La luz llega desde arriba-izquierda y las luminarias tienen halo frío en colores sólidos de la paleta.

### Functional Requirements

#### FR-001: Tileset modular `16×16` del túnel — Must Have
THE SYSTEM SHALL proveer `Assets/Environment/EstacionAdrogue/Tunel/EstacionAdrogue_Tunel_Tileset.aseprite` (`256×160 px`, grilla `16×16`) con las 10 filas temáticas de §3.3: bóveda/cañón, bóveda lateral + canaleta, muro yeso, zócalo negro + grafiti + cañería, piso hormigón, escalones con banda amarilla, barandas, luminarias, cartelería y bocas/transiciones.

#### FR-002: Props 1:1 del túnel — Must Have
THE SYSTEM SHALL proveer en `Assets/Environment/EstacionAdrogue/Tunel/Props/` los 5 props `Tunel_Baranda.aseprite` (`48×32`), `Tunel_Luminaria.aseprite` (`32×16`), `Tunel_Rejilla.aseprite` (`32×16`), `Tunel_CartelAnden.aseprite` (`64×32`) y `Tunel_Graffiti.aseprite` (`48×32`), todos con pivote `Bottom Center`, densidad 1:1 con Juancito y la paleta del túnel.

#### FR-003: Paleta cerrada y oficio pixel art — Must Have
THE SYSTEM SHALL limitar el kit completo a la paleta única de 16 colores de §3.4, con luz fija arriba-izquierda, contorno selectivo de `1 px`, sin anti-aliasing hacia el fondo, sin pillow shading y sin píxeles semitransparentes con color.

#### FR-004: Importación uniforme y guía de armado — Must Have
THE SYSTEM SHALL importar todos los `.aseprite` nuevos con `PPU = 16`, `Filter Mode = Point`, `Compression = None` y `MipMaps = Off`, entregar la paleta `EstacionAdrogue_Tunel_Palette.tileset`, el `Sprite Atlas` del túnel con `Padding = 4`, y el mapa de tiles (fila → banda) + guía de capas `Tilemap` para montar el subnivel 01-02.

### Non-Functional Requirements
- **NFR-001 (`P-007`):** todos los `.meta` nuevos en `PPU = 16` y `filterMode = 0`; `localScale = (1,1,1)`; cero mixels.
- **NFR-002 (`P-005`):** `lint_sprite` sin `detached`/`lone_pixels` en props; tileset sin píxeles huérfanos.
- **NFR-003 (`P-002`):** fidelidad material al túnel peatonal real de Adrogué según la foto de referencia, con el encuadre lateral side-scroller y la lectura de `referencia-visual.md`.

### Out of Scope
- Código C#, escena/subnivel Unity montado, Tilemap pintado, colisiones, cámara, iluminación dinámica y triggers de entrada/salida.
- Rediseño de la estación de superficie y de sus 4 props (spec `006`).
- Sprites de personajes, enemigos, pickups o proyectiles.
- Animaciones (no hay tags ni frames): todos los assets son estáticos.
- Audio / SFX del túnel.

### Decisions

#### D-001: Solo arte
**Decision:** la feature entrega tileset + props + importación/guía; no toca escenas ni código.
**Reason:** pedido del usuario ("solo arte: atlas + props").
**Source:** respuesta del usuario al alcance.
**Impacts:** Out of Scope, FR-001–FR-004.

#### D-002: Foto del túnel real como referencia
**Decision:** la foto del pasaje peatonal aportada por el equipo es la fuente visual de materiales, paleta y elementos.
**Reason:** `P-002` identidad territorial; el túnel es el acceso real a los andenes de Adrogué ([Wikipedia](https://es.wikipedia.org/wiki/Estaci%C3%B3n_Adrogu%C3%A9)).
**Source:** usuario (imagen adjunta `reference-tunel-adrogue.png`).
**Impacts:** FR-001, FR-002, NFR-003, §3.4.

#### D-003: Geometría del kit
**Decision:** el kit cubre el pasaje completo "bajar → cruzar → subir": corredor abovedado + módulos de escalón/baranda + boca iluminada de transición.
**Reason:** la foto muestra el acceso por escalera y la bóveda; el subnivel 01-02 es el pasaje.
**Source:** respuesta del usuario (imagen).
**Impacts:** FR-001, US-001, §3.3.

#### D-004: Paleta única de 16 colores
**Decision:** una sola paleta cerrada de 16 colores derivada de la foto y anclada en 4 colores de la estación (tabla §3.4).
**Reason:** coherencia con el kit de superficie y control de palette bloat (`art-pipeline.md` §3).
**Source:** direct user instruction (imagen) + `art-pipeline.md`.
**Impacts:** FR-003, NFR-001, §3.4.

#### D-005: Grilla del atlas `256×160` (16×10)
**Decision:** el tileset es `256×160 px`, una fila temática por banda, 16 columnas de `16×16`.
**Reason:** 10 bandas necesarias (bóveda → boca) en una única textura; misma convención que `006` (`16×16` / `256×128`).
**Source:** direct user instruction (imagen) + spec `006`.
**Impacts:** FR-001, §3.3, TD-001.

#### D-006: Referencia de arte side-scroller
**Decision:** se agrega `referencia-visual.md` + `reference-tunel-sidescroller.png` (imagen generada con Stable Diffusion, vista lateral plana) como dirección de arte principal para redibujar el kit. La foto `reference-tunel-adrogue.png` queda como referencia de materiales.
**Reason:** el encuadre en perspectiva de la foto no se leía como el side-scroller del juego.
**Source:** instrucción del usuario (2026-12-18).
**Impacts:** §3.3, §3.4, NFR-003.

### Questions

| ID | Pregunta | Estado | Respuesta |
|----|----------|--------|-----------|
| Q-001 | ¿Qué alcance tiene la spec? | answered | Solo arte: atlas + props (D-001) |
| Q-002 | ¿Qué geometría cubre? | answered | La foto de referencia condensa el pedido: corredor abovedado + escalera + boca (D-003) |
| Q-003 | ¿Cuál es la referencia visual? | answered | Foto del túnel peatonal real adjunta (D-002) |
| Q-004 | ¿Qué paleta usa? | answered | 16 colores derivados de la foto + 4 anclas de `006` (D-004) |

Sin preguntas abiertas.

## Technical Design (HOW)

### 3.1 Summary

Feature de **arte puro**: se agrega una carpeta `Assets/Environment/EstacionAdrogue/Tunel/` con el tileset `256×160 px` (`16×16`, 10 filas temáticas), 5 props `1:1`, su paleta `.tileset` y su `Sprite Atlas`. Se reutilizan las convenciones de la spec `006` (`PPU = 16`, `Filter Mode = Point`, `Compression = None`, `MipMaps = Off`, pivote `Bottom Center`, Sprite Atlas `Padding = 4`). No se agregan scripts ni se modifica ninguna escena.

### 3.2 Requirements Mapping

| Requirement | Design Coverage |
|---|---|
| FR-001 | §3.3, §3.6, TD-001, TD-004 |
| FR-002 | §3.5, §3.6, TD-005 |
| FR-003 | §3.4, TD-002, TD-006 |
| FR-004 | §3.6, §3.9, §3.11 |
| NFR-001 | §3.6, §3.9 |
| NFR-002 | §3.7, §3.9 |
| NFR-003 | §3.3, §3.4 |

### 3.3 Tileset: `EstacionAdrogue_Tunel_Tileset.aseprite` (`256×160 px`)

Grilla de `16×16 px`, 16 columnas × 10 filas. **Una fila temática por banda** (row-per-band): el índice de fila se usa como guía de armado del Tilemap.

| Fila | y (px) | Banda | Contenido mínimo |
|------|--------|-------|------------------|
| 0 | 0–15 | Bóveda — cañón iluminado | 4 variantes repetibles de bóveda clara (yeso iluminado → sombra de curva), 2 nervios/arcos transversales, 1 transición muro→bóveda, 1 sombra de curva |
| 1 | 16–31 | Bóveda lateral + canaleta | 2 variantes de bóveda en sombra, 2 piezas de canaleta metálica central (con orificios), 2 soportes de luminaria, 2 uniones |
| 2 | 32–47 | Muro yeso blanco | 3 variantes repetibles de yeso, 1 mancha/humedad, 1 transición superior, 1 junta vertical |
| 3 | 48–63 | Zócalo negro + grafiti + cañería | 3 variantes de dado negro, 1 línea divisoria yeso/dado, 3 graffitis (grafito/rojo óxido), 2 cañería horizontal, 1 soporte de cañería |
| 4 | 64–79 | Piso hormigón | 3 variantes de hormigón, 2 sombras bajo muro, 2 rejilla de desagüe (par de 2 tiles), 1 losa con junta |
| 5 | 80–95 | Escalones | 2 peldaños con banda amarilla, 2 contrahuellas oscuras, 1 rellano, 1 unión escalera↔piso, 1 nariz gastada |
| 6 | 96–111 | Barandas | poste, tramo recto horizontal, curva/esquina, diagonal de escalera, pie/base |
| 7 | 112–127 | Luminarias | tubo encendido, tubo apagado, soporte/cápsula, halo frío (2) |
| 8 | 128–143 | Cartelería / señalética | panel vacío, marco, flecha, cartel Andén/Salida (placeholder de texto), placa |
| 9 | 144–159 | Bocas / transiciones | boca iluminada al fondo, marco de boca, transición muro recto→bóveda, rejilla de salida |

**Composición vertical sugerida del corredor (guía de pintado, no bloqueante):** bóveda `2` tiles (32 px) + muro yeso `3` tiles (48 px) + zócalo negro `2` tiles (32 px) + piso hormigón `4` tiles (64 px) + sombra inferior `1` tile (16 px) = `12` tiles / `192 px`, dentro de la cámara `480×270`. El tramo de acceso reemplaza la banda de piso por los módulos de escalón (fila 5) + barandas (fila 6).

**Regla de costura:** cada tile repetible debe ser idéntico en su borde izquierdo y derecho; los empalmes que lo requieran (muro↔zócalo, bóveda↔muro, escalón↔piso, boca) tienen su tile de transición propio. Prohibido depender del anti-aliasing para ocultar costuras.

### 3.4 Paleta única del kit (16 colores)

| Rampa / uso | Hex |
|---|---|
| Oscuros compartidos con la estación (`006`) | `#111114` contorno / negro zócalo · `#231F1E` sombra cálida |
| Metal / acero (baranda, canaleta, rejilla) | `#2E3236` metal oscuro · `#4A4F55` metal medio |
| Hormigón | `#556177` sombra fría (ancla `006`) · `#6E7378` hormigón medio · `#8F9395` hormigón claro |
| Yeso / bóveda | `#B9B4A8` yeso sombra · `#D8D2C5` yeso luz · `#EFEADF` yeso iluminado |
| Luz fluorescente | `#E8ECEF` núcleo luz (ancla `006`) · `#DCE4E0` halo frío |
| Amarillo seguridad (banda antideslizante) | `#D9A326` luz · `#A9791C` sombra |
| Graffiti | `#8E3B34` rojo óxido · `#3A3D42` tinta grafito |

Reglas: la luz viene de arriba-izquierda; el halo de la luminaria se dibuja con colores **sólidos** de la paleta (nunca semitransparencia con color). El grafiti se estampa sobre el muro yeso (nunca sobre el zócalo negro). No se copian tags/grafitis reales de la foto: trazos originales (P-006).

### 3.5 Props (`Assets/Environment/EstacionAdrogue/Tunel/Props/`)

| Asset | Lienzo | Pivote | Descripción |
|---|---|---|---|
| `Tunel_Baranda.aseprite` | `48×32` | Bottom Center | Módulo de baranda metálica negra: poste + pasamanos + curva, para escalera y borde de rellano |
| `Tunel_Luminaria.aseprite` | `32×16` | Bottom Center | Luminaria fluorescente lineal con cápsula y halo frío (la del centro de la bóveda) |
| `Tunel_Rejilla.aseprite` | `32×16` | Bottom Center | Rejilla de desagüe metálica de piso |
| `Tunel_CartelAnden.aseprite` | `64×32` | Bottom Center | Cartel de señalética ferroviaria (Andén 1 / Andén 2 / Salida) sobre placa, texto original sin logos |
| `Tunel_Graffiti.aseprite` | `48×32` | Bottom Center | Grafiti original (tinta grafito + rojo óxido) para estampar sobre el muro yeso |

### 3.6 Asset & Animation Contract

**Contrato común (tileset + props):**
- Densidad 1:1 con Juancito (`~54 px` en `64×64`); sin escalado por Transform: `localScale = (1, 1, 1)`.
- `Pixels Per Unit = 16`; `Filter Mode = Point`; `Compression = None`; `Generate Mip Maps = Off`.
- Tileset importado como **Sprite Sheet** (estático, sin tags ni frames).
- Pivote de props: **Bottom Center** (`{x: 0.5, y: 0}`); arte base a `+X`.
- Sin anti-aliasing hacia el fondo, sin halos semitransparentes, sin pillow shading.
- Sin GIFs/PNGs de preview dentro de `Assets/`.

**Assets nuevos:**

| Ruta | Tipo | Lienzo | Notas |
|---|---|---|---|
| `Assets/Environment/EstacionAdrogue/Tunel/EstacionAdrogue_Tunel_Tileset.aseprite` | Tileset (Sprite Sheet) | `256×160` | 16×10 tiles de `16×16`, 10 filas temáticas (§3.3) |
| `Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_Baranda.aseprite` | Prop | `48×32` | Bottom Center |
| `Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_Luminaria.aseprite` | Prop | `32×16` | Bottom Center |
| `Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_Rejilla.aseprite` | Prop | `32×16` | Bottom Center |
| `Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_CartelAnden.aseprite` | Prop | `64×32` | Bottom Center |
| `Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_Graffiti.aseprite` | Prop | `48×32` | Bottom Center |
| `Assets/Environment/EstacionAdrogue/Tunel/EstacionAdrogue_Tunel_Palette.tileset` | Paleta | — | 16 colores §3.4 |
| `Assets/Environment/EstacionAdrogue/Tunel/Tiles/EstacionAdrogue_Tunel_Atlas.spriteatlasv2` | Sprite Atlas | — | `Padding = 4`, `Point`, `Compression = None` |

### 3.7 Edge Cases

| Caso | Comportamiento esperado |
|---|---|
| Tile repetido en horizontal | Sin costura visible; bordes izq./der. compatibles (seam test 3–5×) |
| Unión muro yeso ↔ zócalo | Se usa el tile de línea divisoria propio; no se mezcla por composición |
| Escalón con banda amarilla repetido | La banda queda continua en la huella; no se corta en el empalme |
| Bóveda → muro | Existe tile de transición (fila 9) para evitar esquina dura |
| Luz de luminaria | Halo frío con colores sólidos de la paleta; sin semitransparencia con color |
| Grafiti | Se estampa como decal sobre yeso; nunca sobre el zócalo negro ni la bóveda |
| Fondo de tiles | Alpha limpio (0 o 255), sin halos |
| Nombres de archivo | PascalCase ASCII con prefijo `Tunel_`, sin acentos ni espacios |

### 3.8 Technical Decisions

#### TD-001: Atlas `256×160` con grilla `16×16`
- **Decision:** un único tileset de 16 columnas × 10 filas (`256×160 px`).
- **Why:** 10 bandas temáticas en una textura pequeña, alineada a la convención `16×16` de `006`.
- **Trade-off:** más grande que el tileset de superficie (`256×128`); no es un empaque mínimo.
- **Alternatives considered:** `256×128` (no alcanza para 10 bandas) / un atlas por banda (más archivos y peor gestión).

#### TD-002: Paleta de 16 colores derivada de la foto con 4 anclas de `006`
- **Decision:** paleta §3.4, con anclas `#111114`, `#231F1E`, `#556177`, `#E8ECEF`.
- **Why:** coherencia con el kit de superficie y control del palette bloat.
- **Trade-off:** yeso, hormigón, amarillo y grafiti compiten por los mismos 16 lugares; se reservan 2 tintas para grafiti.
- **Alternatives considered:** paleta nueva de 24+ colores (rechazada: rompe cohesión y excede el límite de escenario).

#### TD-003: Solo arte, sin escena ni código
- **Decision:** la feature entrega assets + importación + guía; el montaje del Tilemap queda para el usuario.
- **Why:** alcance pedido por el usuario.
- **Trade-off:** no hay verificación en PlayMode; el seam test es manual.
- **Alternatives considered:** incluir escena jugable (descartado por pedido del usuario).

#### TD-004: Atlas "una fila por banda"
- **Decision:** cada fila temática agrupa variantes de la misma banda.
- **Why:** legible en el mapa de tiles y fácil de mantener.
- **Trade-off:** desperdicia celdas libres por fila.
- **Alternatives considered:** empaque tipo bin-packing (menos legible para el mapeo).

#### TD-005: Props separados del tileset
- **Decision:** los 5 props son archivos `.aseprite` independientes en `Props/`.
- **Why:** reutilizables y con pivote propio, como en la spec `006`.
- **Trade-off:** más archivos y `.meta`.
- **Alternatives considered:** todo dentro del tileset (peor reutilización).

#### TD-006: Halo con colores sólidos
- **Decision:** el glow de las luminarias usa tonos sólidos de la paleta.
- **Why:** evita halos semitransparentes en pixel art (`art-pipeline.md` §3).
- **Trade-off:** transición de luz más escalonada.
- **Alternatives considered:** alpha parcial (rechazado).

### 3.9 Verification Strategy

- **Alcance:** feature **solo arte**; `tech-stack.md` no define un comando ejecutable para pixel art, por lo que la verificación es **manual + Quality Gates de Aseprite MCP** (`art-pipeline.md` §5). PlayMode / compilación: `N/A` (sin código ni escena).
- **Aseprite MCP (por asset):** `view_sprite` (1x + regiones por fila), `get_color_stats` (≤ 16 colores únicos, sin deriva), `lint_sprite` (sin huérfanos/desconectados no deseados), `get_bounds`.
- **Manual:** seam test (repetir el tile 3–5 veces en horizontal), lectura a 1x, verificación de pivote `Bottom Center` y de lienzos múltiplo de `16`.
- **Unity (manual):** en el Inspector de cada `.aseprite`: `PPU = 16`, `Filter Mode = Point`, `Compression = None`, `Generate Mip Maps = Off`, `File Import Mode = Sprite Sheet`; confirmar `Sprite Atlas` con `Padding = 4`; Editor Console sin errores de importación.
- **Auditoría `.meta` (manual):** `spritePixelsToUnits: 16`, `filterMode: 0` en todos los `.meta` nuevos.

### 3.10 Risks

| Riesgo | Impacto | Mitigación |
|---|---|---|
| La bóveda en `16 px` pierde lectura | Medio | Probar silueta a 1x; usar contraste yeso claro / zócalo negro |
| Paleta de 16 colores apretada (yeso + hormigón + amarillo + grafiti) | Medio | Reutilizar 4 anclas de `006`; grafiti limitado a 2 tintas |
| Costuras en tiles repetibles | Alto | Seam test repetido; tiles de transición explícitos (fila 9) |
| Que el kit se lea en perspectiva en vez de elevación 2D | Medio | Diseñar en elevación lateral; la foto es referencia de materiales, no de cámara |
| La grilla no alcanza para escalones + barandas | Medio | Módulos de 2 tiles y props de baranda `48×32` |

### 3.11 Implementation FAQ

**Q:** ¿El atlas es empaque bin-packing o bandas por fila?
**A:** Bandas por fila (una fila temática por banda); el índice de fila es el mapa de tiles (§3.3).

**Q:** ¿La bóveda se dibuja en perspectiva como la foto?
**A:** No. Es elevación lateral 2D coherente con el beat 'em up; la foto aporta materialidad, color y elementos.

**Q:** ¿Los graffitis deben decir lo mismo que la foto?
**A:** No: trazos originales y abstractos en grafito/rojo óxido; nada de copiar tags reales (P-006).

**Q:** ¿La luminaria va en el tileset o en props?
**A:** En ambos: variantes de techo en el tileset (fila 7) y prop `Tunel_Luminaria.aseprite` reutilizable.

**Q:** ¿Hay animaciones/tags?
**A:** No. Todos los assets son estáticos (sin tags ni frames).

**Q:** ¿Se crean los `.meta`?
**A:** Sí: `PPU = 16`, `filterMode: 0`, `enableMipMap: 0` y `compressionQuality: 0` (T3).
