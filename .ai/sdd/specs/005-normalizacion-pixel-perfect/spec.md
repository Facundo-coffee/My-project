# Feature: Estándar Pixel-Perfect Global, Cámara 2D y Normalización de Prefabs (F16)

> Plan: @../../PLAN.md
> Status: Approved
> Migrated: 2026-12-18 (requirements.md + design.md)

## Player Experience (WHAT)

### Overview

Este feature establece el estándar visual Pixel-Perfect global del proyecto *Juancito de Adrogué* (`PPU = 16`, encuadre virtual `320×180` en `16:9` con escalado entero estricto y *letterbox/pillarbox*, `Transform.localScale = (1, 1, 1)` y filtrado `Point` sin compresión), normaliza todos los prefabs jugables (`Juancito`, `AlmaMula`, `Pickup_Curacion_Mate`, `Pickup_Curacion_Medialuna`, `ProyectilPlaceholder`), recalibra colisiones, ataques y rangos de IA en todas las escenas del proyecto, y limpia únicamente copias duplicadas de assets propios sin referencias.

Las discrepancias de tamaño intrínsecas al dibujo en píxeles de ciertos assets existentes (como `Mate` dibujado en `32×32`, los fondos `750×563` o el banco `353×134`) quedarán expuestas a proporción real `1:1` tras esta normalización y serán redibujadas o reconstruidas posteriormente en `F17` (sprites de entidades/pickups) y `F18` (escenarios de Estación de Adrogué y Castelforte).

### Business Context

Actualmente todos los assets del proyecto comparten `PPU = 100`, pero cada prefab compensa su tamaño visual con escalas dispares en el `Transform` (`Juancito.prefab` en `6.062455`, `Pickup_Curacion_Medialuna.prefab` en `3`, `Pickup_Curacion_Mate.prefab` en `2`, `AlmaMula.prefab` en `1`, `ProyectilPlaceholder.prefab` en `0.25`) y las escenas aplican escalados no uniformes en fondos (`Nivel_01` con `2.70 × 1.76`). Al llevar los objetos a escala `1:1`, las inconsistencias de tamaño y los *mixels* rompen la composición de la escena. Establecer la base técnica común (`PPU = 16`, cámara `320×180` y escala `1:1`) es prerrequisito obligatorio antes de redibujar sprites (`F17`) y escenarios (`F18`).

**Señales de éxito:**

- Cero *mixels* y cero píxeles borrosos o deformados en renderizado (`Filter Mode = Point`, `Compression = None`).
- El 100% de los sprites propios activos bajo `Assets/Features/` y `Assets/Environment/` importados con `PPU = 16`, y el 100% de los prefabs jugables con `Transform.localScale = (1, 1, 1)`.
- Escalado entero limpio en resoluciones 16:9 estándar (`720p ×4`, `1080p ×6`, `1440p ×8`, `4K ×12`) y barras negras (*letterbox/pillarbox*) en resoluciones no múltiplos.
- Validadores PlayMode (`PruebaProyectiles` y `PruebaAlmaMula`) y recorrido jugable sin errores ni regresiones tras recalibrar la escala.

### User Stories

#### US-001: Ver píxeles uniformes y nítidos en todo el juego

**Como** jugador  
**Quiero** que todos los personajes, objetos, escenarios y textos del juego se vean nítidos, con píxeles uniformes del mismo tamaño y sin distorsiones sin importar la resolución de mi monitor  
**Para** disfrutar de una estética Pixel Art coherente y profesional sin bordes borrosos ni estiramientos.

**Criterios de aceptación:**

- [ ] Todos los sprites propios renderizados en pantalla muestran píxeles cuadrados de idéntico tamaño visual entre sí (sin *mixels* ni desenfoque bilinear).
- [ ] En resoluciones 16:9 múltiplos exactos de `320×180` (720p, 1080p, 1440p, 4K), la imagen ocupa la pantalla completa con escalado entero limpio.
- [ ] En ventanas o monitores cuya resolución no sea múltiplo entero de `320×180`, el sistema mantiene el encuadre virtual fijo aplicando barras negras (*letterbox/pillarbox*) sin estirar ni deformar píxeles.
- [ ] La interfaz y el HUD (`MainMenu`, barra de salud, diálogos tipográficos y pantalla de Game Over) se mantienen legibles, alineados y sin obstruir el combate.

#### US-002: Conservar la respuesta de combate, colisiones y comportamientos tras normalizar la escala

**Como** jugador y encargado de QA  
**Quiero** que el movimiento de Juancito, sus golpes, la curación con pickups, los proyectiles y el combate contra Alma Mula sigan respondiendo con proporciones jugables equivalentes tras cambiar el PPU  
**Para** asegurar que la normalización visual no rompa la jugabilidad ni las pruebas existentes.

**Criterios de aceptación:**

- [ ] Las colisiones físicas, áreas de ataque melee de Juancito, triggers de pickups curativos y punto de salida/alcance de proyectiles mantienen su funcionamiento correcto en la nueva escala `PPU = 16`.
- [ ] Los rangos de detección, alineación vertical, reposicionamiento, disparo y embestida de Alma Mula conservan una jugabilidad coherente respecto a la proporción de Juancito.
- [ ] Las escenas de validación (`PruebaProyectiles` y `PruebaAlmaMula`) pasan todas sus verificaciones sin errores ni excepciones en consola.

#### US-003: Armar prefabs y escenas sin escalados arbitrarios

**Como** desarrollador o artista del equipo  
**Quiero** que todos los prefabs jugables usen escala `(1, 1, 1)` con `PPU = 16` y todas las escenas compartan la misma configuración de cámara `320×180`  
**Para** ensamblar niveles y nuevos sprites de forma predecible sin tener que compensar tamaños a mano en cada escena.

**Criterios de aceptación:**

- [ ] Todos los prefabs jugables (`Juancito`, `AlmaMula`, `Pickup_Curacion_Mate`, `Pickup_Curacion_Medialuna`, `ProyectilPlaceholder`) y sus hijos visuales tienen `Transform.localScale = (1, 1, 1)`.
- [ ] El giro de orientación izquierda/derecha de personajes y enemigos ocurre únicamente por espejado visual (`flipX`), sin usar valores negativos de escala.
- [ ] Todas las escenas del proyecto están configuradas bajo el mismo estándar de cámara `320×180` / `PPU = 16`, sin errores ni referencias faltantes (asumiendo que el rearmado visual de niveles se completará con `F18`).

#### US-004: Trabajar sobre un inventario limpio de assets propios

**Como** integrante del equipo  
**Quiero** corregir las importaciones legacy con filtro borroso y remover copias duplicadas que nadie referencia  
**Para** evitar confusiones sobre cuál es el archivo fuente real de cada sprite sin arriesgar escenas ni librerías de respaldo.

**Criterios de aceptación:**

- [ ] Todos los archivos `.png` propios que permanezcan activos bajo `Assets/Features/` y `Assets/Environment/` pasan a `Filter Mode = Point`, `Compression = None` y `PPU = 16`.
- [ ] Únicamente las copias duplicadas confirmadas sin referencias en escenas, prefabs ni controladores (p. ej. duplicados sueltos en `Assets/Arte/` o `Assets/Settings/`) se eliminan junto con su `.meta`.
- [ ] La carpeta `Assets/Material/` permanece intacta en esta spec y ninguna escena ni prefab presenta referencias rotas (`Missing Reference` / `Missing Sprite`) tras la limpieza.

### Functional Requirements

#### FR-001: Estándar global de importación Pixel Art — Must Have

WHEN Unity importa o reimporta cualquier sprite propio activo (`.ase`, `.aseprite` o `.png`) bajo `Assets/Features/` o `Assets/Environment/`  
THE SYSTEM SHALL aplicar de manera uniforme `Pixels Per Unit = 16`, `Filter Mode = Point (no filter)`, `Compression = None` y `MipMaps` desactivados  
SO THAT cada píxel de textura represente exactamente la misma medida física en el mundo y nunca aparezca desenfoque ni compresión con artefactos.

#### FR-002: Escala uniforme `1:1` en prefabs jugables — Must Have

WHEN un prefab jugable (`Juancito`, `AlmaMula`, `Pickup_Curacion_Mate`, `Pickup_Curacion_Medialuna`, `ProyectilPlaceholder`) se instancia o edita en escena  
THE SYSTEM SHALL mantener `Transform.localScale = (1, 1, 1)` tanto en su raíz como en sus objetos visuales hijos, resolviendo cualquier volteo horizontal exclusivamente mediante espejado del sprite  
SO THAT no existan *mixels* introducidos por escalado de Transform ni colisiones distorsionadas.

#### FR-003: Encuadre Pixel-Perfect `320×180` en todas las escenas — Must Have

WHEN cualquier escena del proyecto se ejecuta en Editor o Build  
THE SYSTEM SHALL utilizar una cámara configurada a resolución de referencia `320×180` (`16:9`) y `Assets PPU = 16`, con estrategia de escalado entero estricto (`Upscale Render Texture` + `Crop Frame` con *letterbox/pillarbox* en resoluciones no múltiplos) y manteniendo compatibilidad con las cámaras de seguimiento y transición existentes  
SO THAT todo el juego comparta un único encuadre retro nítido y sin deformaciones en cualquier pantalla.

#### FR-004: Recalibración de gameplay, colisiones y rangos a `PPU = 16` — Must Have

WHEN se aplica `PPU = 16` y `Transform.localScale = (1, 1, 1)` en prefabs y escenas  
THE SYSTEM SHALL recalibrar tamaños/offsets de colisionadores, punto y radio de ataque de Juancito, velocidades de desplazamiento, puntos de salida y alcances de proyectiles, rangos de detección/combate de Alma Mula y límites de cámara/escena  
SO THAT la jugabilidad, las físicas y las suites PlayMode (`PruebaProyectiles` y `PruebaAlmaMula`) mantengan equivalencia funcional sin regresiones.

#### FR-005: Alineación y legibilidad de UI / HUD — Must Have

WHEN se renderizan pantallas de menú, diálogos, HUD de salud o Game Over junto con el encuadre `320×180`  
THE SYSTEM SHALL escalar los lienzos de interfaz de manera consistente con la resolución de referencia y el modo Pixel-Perfect sin recortes, desbordamientos ni obstrucción del área jugable  
SO THAT toda la información de UI siga siendo clara y accesible en cualquier resolución soportada.

#### FR-006: Prevención de artefactos visuales en movimiento y tilemaps — Should Have

WHEN existen tilemaps activos o entidades y cámaras en movimiento continuo  
THE SYSTEM SHALL empaquetar tilesets compatibles con padding adecuado (evitando costuras/sangrado entre tiles) y ajustar el redondeo o snapping de posición necesario  
SO THAT no se produzcan líneas parpadeantes (*seams*) ni vibración de píxeles (*pixel jitter*) durante el desplazamiento.

#### FR-007: Auditoría y limpieza segura de duplicados huérfanos — Should Have

WHEN se auditan copias duplicadas de assets de arte fuera de `Assets/Features/` y `Assets/Environment/` (como copias en `Assets/Arte/Animaciones/AnimacionesDrive/` o `Assets/Settings/`)  
THE SYSTEM SHALL verificar sus referencias en todas las escenas, prefabs y controladores del proyecto, eliminando junto con su `.meta` únicamente los duplicados confirmados sin uso y conservando intacta la carpeta `Assets/Material/`  
SO THAT el repositorio quede limpio sin romper ningún vínculo existente.

### Non-Functional Requirements

#### NFR-001: Consistencia visual y Cero Mixels (`P-007`)
- Los comandos de auditoría definidos en `.ai/steering/art-pipeline.md` deben reportar `spritePixelsToUnits: 16` y `filterMode: 0` en el 100% de los `.meta` de sprites propios activos, y cero prefabs jugables con `localScale != (1, 1, 1)`.

#### NFR-002: Estabilidad y cero errores de consola (`P-005`)
- Todas las escenas activas y de validación deben abrirse y ejecutarse en PlayMode sin `Missing Script`, `Missing Reference`, `Missing Sprite` ni excepciones `NullReferenceException`.

#### NFR-003: Rendimiento en PC de gama media
- El renderizado mediante `Upscale Render Texture` a `320×180` debe mantener una tasa de cuadros fluida y estable en PC de gama media sin degradar la capacidad de respuesta de controles ni animaciones.

#### NFR-004: Integridad de `.meta` y trazabilidad en Git
- Todos los assets conservados preservan exactamente su GUID original en `.meta`; todo archivo duplicado huérfano que se elimine se retira junto con su `.meta` en el mismo cambio.

### Out of Scope

- Redibujar, reescalar lienzos o corregir proporciones artísticas internas de sprites existentes (ej. reducir `Mate` de `32×32` a `16×16`, unificar paletas/mixels de `AlmaMula`, consolidar archivos multi-tag o animar a `Segundo`) — cubierto en **`F17`**.
- Reconstruir artísticamente los escenarios de alta resolución (`750×563`), banco (`353×134`), tacho (`11×39`) y piezas de **Estación de Adrogué** y **Castillo Castelforte** para que encajen con la escala `320×180` — cubierto en **`F18`**.
- Eliminar o modificar los paquetes externos almacenados en `Assets/Material/`.
- Agregar nuevas mecánicas de gameplay, nuevos enemigos o cambios en la historia.

### Decisions

#### D-001: Alcance global de escenas y aceptación de rearmado visual

**Decision:** Aplicar el estándar `320×180` / `PPU = 16` / `localScale = (1, 1, 1)` en todas las escenas del proyecto, aceptando que la composición visual de niveles se rearmará sobre esta base (y se completará con los escenarios de `F18`).  
**Reason:** Evita dejar escenas olvidadas con configuraciones heredadas incompatibles y unifica todo el proyecto desde una misma línea base.  
**Source:** Q-001  
**Impacts:** US-003, FR-003, FR-004

#### D-002: Estrategia de cámara Pixel-Perfect (`320×180`, escalado entero estricto)

**Decision:** Adoptar `Pixel Perfect Camera` (URP 2D) con `Assets PPU = 16`, `Reference Resolution = 320×180`, `Upscale Render Texture` + `Crop Frame` (*letterbox/pillarbox* en resoluciones no múltiplos), `Filter Mode: Point`, `Compression: None`, prevención de *tilemap seams* / *pixel jitter* y alineación de UI (`Canvas Scaler`).  
**Reason:** Garantiza píxeles 100% cuadrados e idénticos en 720p (`×4`), 1080p (`×6`), 1440p (`×8`) y 4K (`×12`) sin distorsión en pantallas intermedias ni rotación irregular.  
**Source:** Q-002 y `PLAN.md (D-08)`  
**Impacts:** US-001, FR-001, FR-003, FR-005, FR-006, NFR-001

#### D-003: Normalización de assets propios activos y limpieza conservadora de duplicados

**Decision:** Normalizar todos los assets propios activos en `Assets/Features/` y `Assets/Environment/`, corregir los `.png` legacy en Bilinear que sigan en uso, y eliminar únicamente copias duplicadas confirmadas sin referencias (dejando `Assets/Material/` intacta en esta spec).  
**Reason:** Ordena el inventario real del proyecto reduciendo deuda técnica sin riesgo de romper escenas o referencias antiguas.  
**Source:** Q-003  
**Impacts:** US-004, FR-001, FR-007, Out of Scope, NFR-004

### Questions

#### Q-001: Alcance de escenas a ajustar y verificar dentro de `F16`

**Status:** answered (`D-001`)  
**Why it matters:** Unificar `PPU = 16` y escala `(1, 1, 1)` modifica el encuadre y posiciones en cada escena que utiliza los prefabs y fondos.  
**Recommended:** Escenas del prototipo + validadores PlayMode.

| Option | Answer | Choose this if... | Impact |
|--------|--------|-------------------|--------|
| 1 | Escenas del prototipo + escenas PlayMode | Se busca acotar al recorrido principal del MVP | Excluye escenas experimentales |
| 2 | Solo `Nivel_01` + escenas PlayMode | Se busca arreglo puntual rápido | Deja `Exterior` y `Castelforte` desfasadas |
| 3 (Elegida) | Todas las escenas del proyecto | Se prefiere unificar todo el proyecto y rearmar escenas desde cero | Todas las escenas quedan bajo `320×180` / `PPU = 16` |
| Custom | Lista personalizada | Se requiere otro subconjunto | — |

#### Q-002: Comportamiento del encuadre `320×180` en pantallas no múltiplos

**Status:** answered (`D-002`)  
**Why it matters:** Define si se prioriza uniformidad estricta de píxel (con barras negras en resoluciones intermedias) o llenado sin bordes.  
**Recommended:** `Pixel Perfect Camera` con `Upscale Render Texture` + `Crop Frame` (escalado entero y *letterbox/pillarbox*).

| Option | Answer | Choose this if... | Impact |
|--------|--------|-------------------|--------|
| 1 (Elegida) | `Upscale Render Texture` + `Crop Frame` (`320×180`, `PPU = 16`) | Se prioriza estética retro pura sin mixels ni deformación | Píxeles idénticos; franjas negras discretas fuera de múltiplos exactos |
| 2 | Escalado entero expandiendo área visible | Se quieren evitar barras negras sin romper píxeles | Cambia el campo de visión según monitor |
| 3 | Ajuste libre al alto de pantalla | Se prioriza pantalla completa siempre | Puede producir píxeles de distinto grosor en 1366×768 |
| Custom | Otro esquema | — | — |

#### Q-003: Manejo de archivos duplicados y carpetas legacy (`Assets/Arte/`, `Assets/Settings/`, `Assets/Material/`)

**Status:** answered (`D-003`)  
**Why it matters:** Evita normalizar copias muertas o borrar archivos todavía referenciados por alguna escena.  
**Recommended:** Normalizar activos propios y eliminar solo duplicados sin referencias.

| Option | Answer | Choose this if... | Impact |
|--------|--------|-------------------|--------|
| 1 (Elegida) | Normalizar `Features/` y `Environment/` + borrar solo duplicados sin referencias (conservar `Material/`) | Se busca equilibrio entre limpieza y seguridad | Cero referencias rotas y `Material/` intacto |
| 2 | Normalizar sin borrar duplicados | Se prefiere postergar toda limpieza | Mantiene archivos duplicados con PPU viejo |
| 3 | Normalizar y eliminar también `Arte/` y `Material/` | Se busca limpieza total inmediata | Exige auditar y desvincular todo uso residual |
| Custom | Otro criterio | — | — |

### Glossary

- **PPU (Pixels Per Unit):** Cantidad de píxeles de textura que equivalen a `1` unidad de medida en el mundo de Unity.
- **Mixel:** Inconsistencia visual que ocurre cuando en una misma escena conviven píxeles de distinto tamaño o densidad en pantalla.
- **Resolución virtual (`320×180`):** Resolución interna 16:9 a la que se renderiza el juego antes de escalarse por enteros a la pantalla del usuario.
- **Letterbox / Pillarbox:** Franjas negras horizontales o verticales añadidas para conservar la relación de aspecto y el escalado entero sin deformar píxeles.
- **Pixel Jitter:** Vibración visual de bordes de píxeles cuando sprites o cámara se detienen o mueven en fracciones sub-píxel respecto a la grilla.
- **Tilemap Seams:** Líneas o sangrados indeseados entre tiles adyacentes causados por redondeos de muestreo sin padding/atlas.


## Technical Design (HOW)

### 1. Summary

El diseño unifica todo el proyecto *Juancito de Adrogué* bajo un estándar visual único de **`PPU = 16`** y resolución virtual **`320×180`** (`16:9`, `orthographicSize = 5.625f`) mediante `PixelPerfectCamera` (URP `17.6.0`) integrado con `CinemachinePixelPerfect` (Cinemachine `3.1.7`), elimina los escalados arbitrarios en prefabs llevando todas las entidades jugables (`Juancito`, `AlmaMula`, `Pickup_Curacion_Mate`, `Pickup_Curacion_Medialuna`, `ProyectilPlaceholder`) a `Transform.localScale = (1, 1, 1)`, refactoriza `Movimiento2D.Voltear()` (`MOVIMIENTO.cs`) para invertir orientación mediante `SpriteRenderer.flipX` y espejado de `controladorAtaque` (en lugar de `localScale.x *= -1`), reemplaza el placeholder escalado del proyectil por un sprite pixel-art nativo de `8×8 px`, recalibra colisionadores, hitboxes y rangos de IA en prefabs/escenas, alinea los `CanvasScaler` de UI a `16:9` y remueve únicamente los `10` archivos duplicados huérfanos confirmados sin referencias.

### 2. Requirements Mapping

| Requirement | Design Coverage |
|-------------|-----------------|
| FR-001 | §3.1, §5.1, §8 |
| FR-002 | §3.3, §3.4, §3.5, §6, TD-002, TD-003 |
| FR-003 | §3.2, §5.1, §7, TD-001 |
| FR-004 | §3.5, §5.2, §5.3, §7, §8 |
| FR-005 | §3.6, §5.4, TD-004 |
| FR-006 | §3.7, TD-001 |
| FR-007 | §3.8, TD-005 |
| NFR-001 | §3.1, §3.5, §8 |
| NFR-002 | §3.3, §3.5, §3.8, §8 |
| NFR-003 | §3.2, TD-001 |
| NFR-004 | §3.1, §3.8, TD-005 |

### 3. Technical Approach

#### 3.1 Importación global de sprites (`FR-001`, `NFR-001`, `NFR-004`)

- Reconfigurar todos los `.ase.meta`, `.aseprite.meta` y `.png.meta` propios activos bajo `Assets/Features/` y `Assets/Environment/` —más `Assets/Arte/Animaciones/AnimacionesDrive/Juancito Caminar.aseprite.meta` mientras permanezca referenciado por `Player_Walk.anim`— con los siguientes parámetros uniformes:
  - `spritePixelsToUnits: 16`
  - `filterMode: 0` (`Point (no filter)`)
  - `textureCompression: 0` y `compressionQuality: 0` (`None`)
  - `enableMipMap: 0` (`Off`)
- En archivos `.png.meta` legacy que actualmente usan `filterMode: 1` (`Gaucho.png.meta`, `Mula.png.meta`, `Juancito de adrogué.png.meta`), forzar `filterMode: 0` y `PPU = 16` si permanecen en uso.
- Conservar intactos todos los `guid` y tablas de sprites/animaciones existentes (`internalIDToNameTable`, `singleSpriteImportData`) para no romper referencias en `AnimatorController`, `.anim`, prefabs o escenas.

#### 3.2 Cámara Pixel-Perfect `320×180` e integración con Cinemachine 3 (`FR-003`, `TD-001`)

- **Parámetros matemáticos base:**
  - `refResolutionX = 320`, `refResolutionY = 180`, `assetsPPU = 16`.
  - Alto visible en mundo: `180 / 16 = 11.25` unidades Unity; ancho visible: `320 / 16 = 20.0` unidades Unity.
  - **`orthographicSize = 11.25 / 2 = 5.625f`**.
  - Factores de escalado entero limpios: `×4` en `1280×720`, `×6` en `1920×1080`, `×8` en `2560×1440`, `×12` en `3840×2160`.
- **Configuración en `Main Camera` de todas las escenas:**
  - Añadir/ajustar el componente `UnityEngine.Rendering.Universal.PixelPerfectCamera` (incluido en URP `17.6.0`) en la cámara principal de cada escena (`MainMenu`, `Nivel_00_Intro`, `Nivel_01`, `Exterior`, `Interiior de CastleForte`, `PruebaAlmaMula`, `PruebaProyectiles`, `primerPlano`, `Test`) con:
    - `assetsPPU = 16`
    - `refResolutionX = 320`, `refResolutionY = 180`
    - `upscaleRT = true` (*Upscale Render Texture*)
    - `cropFrame = CropFrame.Windowbox` (X + Y, aplica *letterbox/pillarbox* estricto en resoluciones no múltiplos de `320×180`)
  - Establecer `Camera.orthographicSize = 5.625f` como tamaño base consistente.
- **Integración con Cinemachine `3.1.7` (`Nivel_01.unity`):**
  - En todas las `CinemachineCamera` de la escena (`CamaraPrincipal`, `CamaraCombate_01`, etc.): fijar `Lens.OrthographicSize = 5.625f` y añadir la extensión oficial `Unity.Cinemachine.CinemachinePixelPerfect` (`Add Extension -> CinemachinePixelPerfect`) para que `CinemachineBrain` no compita con `PixelPerfectCamera` por el control del tamaño ortográfico.
  - Limitación documentada de Unity: durante un *blend* activo entre dos `CinemachineCamera` en `DirectorCamaras`, la imagen no es estrictamente pixel-perfect hasta completar la transición hacia la cámara de destino.

#### 3.3 Refactor de orientación en `Movimiento2D` (`MOVIMIENTO.cs`) (`FR-002`, `TD-002`)

- Auditoría de scripts: `Assets/Features/Player/Scripts/MOVIMIENTO.cs` es el único script de gameplay que modifica `transform.localScale` (`escala.x *= -1` en `Voltear()`, líneas `106–112`). `ControladorEnemigo2D` y `EnemigoBasico` ya operan con `SpriteRenderer.flipX`.
- **Cambio retrocompatible en `Movimiento2D`:**
  - Añadir referencias serializadas opcionales con auto-resolución segura en `Awake()`/`Start()`:
    - `[SerializeField] private SpriteRenderer spriteRenderer;` (fallback `GetComponent<SpriteRenderer>()` o `GetComponentInChildren<SpriteRenderer>()`).
    - `[SerializeField] private Transform controladorAtaque;` (fallback `GetComponent<CombateJugador>()?.controladorAtaque`).
    - `[SerializeField] private bool spriteMiraDerechaPorDefecto = true;`
  - Al iniciar, cachear `offsetAtaqueBaseX = Mathf.Abs(controladorAtaque.localPosition.x)` si existe `controladorAtaque`.
  - Exponer propiedad de lectura `public int DireccionHorizontal => mirandoDerecha ? 1 : -1;` (alineada con `ControladorEnemigo2D`).
  - Reemplazar `Voltear()` para:
    1. Invertir `mirandoDerecha = !mirandoDerecha`.
    2. Actualizar `spriteRenderer.flipX = spriteMiraDerechaPorDefecto ? !mirandoDerecha : mirandoDerecha;` (validando `spriteRenderer != null`, sin tocar `transform.localScale`).
    3. Espejar `controladorAtaque.localPosition` en X (`Mathf.Abs(offsetAtaqueBaseX) * DireccionHorizontal`) manteniendo `Y` y `Z`.
  - Conservar sin cambios los contratos públicos existentes (`velocidad`, `EstaCaminando`, `EstadoCaminandoCambiado`, `SolicitarBloqueoMovimiento()`).

#### 3.4 Sprite Pixel-Perfect para `ProyectilPlaceholder.prefab` (`FR-002`, `TD-003`)

- Actualmente `ProyectilPlaceholder.prefab` referencia el sprite built-in `Circle` (`1×1 u`) escalado a `localScale = (0.25, 0.25, 1)` con `CircleCollider2D.radius = 0.5`.
- Crear un asset propio minimalista con MCP `aseprite` en `Assets/Features/Projectiles/Sprites/ProyectilPlaceholder.aseprite`:
  - Lienzo `8×8 px` (`0.5 × 0.5` unidades Unity a `PPU = 16` con `localScale = (1, 1, 1)`).
  - Paleta limitada de 2–3 colores con contorno `1 px`, validado con `view_sprite`, `get_color_stats` y `lint_sprite`, importado con `PPU = 16`, `Filter Mode = Point`, `Compression = None`, `MipMaps = Off`, pivote `Center`.
- Actualizar `ProyectilPlaceholder.prefab` asignando el nuevo sprite, `Transform.localScale = (1, 1, 1)` y `CircleCollider2D.radius = 0.25f` (mismo tamaño físico de colisión que `0.5 × 0.25 = 0.125`–`0.25 u` ajustado al nuevo encuadre).
- Revisar `ValidadorProyectilesPlayMode.cs` (que instancia un fallback runtime con `localScale = Vector3.one * 0.25f` en la línea `315` solo cuando crea el dummy en tests): verificar si el test usa `ProyectilPlaceholder.prefab` o el dummy de prueba para mantener 100% PASS sin violar la regla en prefabs.

#### 3.5 Recalibración de prefabs, colisionadores, rangos y escenas (`FR-002`, `FR-004`)

Al migrar de `PPU = 100` con escalas mixtas a `PPU = 16` con `Transform.localScale = (1, 1, 1)`, los valores de física y rangos se recalibran proporcionalmente para mantener el comportamiento jugable equivalente:

| Entidad / Prefab | Tamaño actual en mundo | Tamaño objetivo (`PPU = 16`, `scale 1,1,1`) | Ajustes técnicos requeridos |
|---|---|---|---|
| **`Juancito.prefab`** (`64×64`) | `3.88 u` (`scale 6.062455`) | `4.00 u` (`+3%`) | `localScale = (1, 1, 1)`. `BoxCollider2D` pies: `size ≈ (2.0, 0.42)`, `offset ≈ (-0.06, 0.21)`. `ControladorAtaque.localPosition ≈ (1.12, 2.25, 0)`. `CombateJugador.radioAtaque ≈ 0.80f`. `Movimiento2D.velocidad = 5f` (ajustable en PlayMode). |
| **`AlmaMula.prefab`** (`64×64`) | `0.64 u` (`scale 1`) | `4.00 u` (`×6.25`) | `localScale = (1, 1, 1)`. `BoxCollider2D` pies: `size ≈ (3.4, 0.72)`, `offset` ajustado al pivote del sprite asignado (`Bottom Center` vs `Center` en `AlmaMulaIddle.ase`). Trigger hurtbox: `size ≈ (3.4, 3.85)`. `PuntoSalidaProyectil.localPosition ≈ (1.15, 1.15, 0)`. `ControladorEnemigo2D`: `radioDeteccionObstaculo ≈ 1.0f`, `margenObstaculo ≈ 0.2f`, `embestidaRadioImpacto ≈ 1.1f`, `embestidaDistanciaMaxima ≈ 8.0f`, `embestidaVelocidad ≈ 12f`. |
| **`AlmaMula.asset`** (Blackboard) | `RangoMinimo=2.2`, `DistanciaSegura=4.5`, `RangoDeseado=5`, `RangoAtaque=7`, `ToleranciaVertical=0.4` | Proporcional a `4.00 u` y cámara `20×11.25 u` | Recalibrar Blackboard sugerido a `RangoMinimo ≈ 3.0`, `DistanciaSegura ≈ 5.5`, `RangoDeseado ≈ 6.5`, `RangoAtaque ≈ 9.0`, `ToleranciaVertical ≈ 0.75` (y corregir `LanzadorProyectiles` si requiere ajuste de velocidad/alcance en escena). |
| **`Pickup_Curacion_Mate.prefab`** (`32×32`) | `0.64 u` (`scale 2`) | `2.00 u` *(temporal hasta `F17` a `16×16`)* | `localScale = (1, 1, 1)`. Recalibrar `Collider2D` trigger al área real del sprite sin escala (`size/radius` en unidades `PPU = 16`). |
| **`Pickup_Curacion_Medialuna.prefab`** (`16×16`) | `0.48 u` (`scale 3`) | `1.00 u` | `localScale = (1, 1, 1)`. Recalibrar `Collider2D` trigger al área real del sprite `16×16` (`1.0 u`). |
| **`ProyectilPlaceholder.prefab`** (`8×8` nuevo) | `0.25 u` (`scale 0.25`) | `0.50 u` | `localScale = (1, 1, 1)`, `CircleCollider2D.radius = 0.25f`. |

- **Limpieza en escenas:** Remover overrides no unitarios en instancias de prefabs y fondos temporales en `Nivel_01.unity` (p. ej. `Escenario juancito` actualmente en `(2.7022958, 1.7646161, 2.18)` pasa a `(1, 1, 1)` hasta que `F18` reconstruya los escenarios), reubicar posiciones iniciales de entidades/límites (`Pared Izquierda/Derecha/Inferior`, `LimiteCamaraPrincipal`, `ZonaCombate`) para que las escenas permanezcan jugables dentro del encuadre `20 × 11.25 u` sin errores.

#### 3.6 Estrategia de UI / HUD (`FR-005`, `TD-004`)

- Auditoría actual en escenas:
  - `Nivel_01.unity`: `Scale With Screen Size`, `800×600` (4:3), `Screen Space - Overlay`, `PixelPerfect = 0`.
  - `MainMenu.unity`: `Scale With Screen Size`, `800×600` (4:3), `Screen Space - Camera`, `PixelPerfect = 0`.
  - `Nivel_00_Intro.unity`: `Constant Pixel Size`, `Screen Space - Camera`, `PixelPerfect = 1`.
  - `Exterior.unity` y `Interiior de CastleForte.unity`: tienen `CanvasScaler` activos que requieren unificación.
- **Unificación propuesta (`TD-004`):**
  - Configurar todos los `Canvas` principales de UI en `Scale With Screen Size`, `Reference Resolution = (1920, 1080)` (múltiplo entero `×6` exacto de `320×180`, relación `16:9`), `Screen Match Mode = Match Width Or Height` (`Match = 0.5`), y `Render Mode = Screen Space - Overlay` para evitar que la UI sea re-sampleada o recortada por el `Upscale Render Texture` de `320×180`, preservando legibilidad impecable de `TextMesh Pro` en diálogos, barra de salud (HUD superior izquierdo según `conventions.md`), `MainMenu` y `TextoGameOver` (normalizando escalas excesivas como `2.3` en `TextoGameOver` mediante tamaño de fuente/RectTransform).

#### 3.7 Prevención de *Tilemap Seams* y *Pixel Jitter* (`FR-006`)

- **Pixel Jitter:** Con `upscaleRT = true` en `PixelPerfectCamera`, toda la escena se renderiza primero al target entero `320×180` y luego se escala por enteros, evitando distorsión diagonal y saltos de sub-píxel en rotación/cámara. Se mantiene `Rigidbody2D.interpolation = None` en jugador y enemigos (evita interpolación sub-píxel inconsistente respecto al renderizado pixelado).
- **Tilemap Seams:** Actualmente ninguna escena posee un componente `Tilemap` activo (`Tile = False` en las 9 escenas auditadas). Se deja establecido y documentado en esta spec el uso de `Sprite Atlas` (`Padding = 4`, `Filter Mode = Point`, `Compression = None`) para cualquier tilemap que se incorpore en `F18` o niveles futuros.

#### 3.8 Auditoría y limpieza conservadora de duplicados (`FR-007`, `TD-005`)

Auditoría de GUIDs ejecutada sobre `Assets/Arte/` y `Assets/Settings/` contra todos los `.unity`, `.prefab`, `.controller`, `.anim` y `.asset`:

- **10 archivos duplicados confirmados con `0` referencias** → **Eliminar junto con su `.meta`:**
  1. `Assets/Arte/Animaciones/AnimacionesDrive/Estación Asiento.ase` (+ `.meta`)
  2. `Assets/Arte/Animaciones/AnimacionesDrive/Estación Fondo.ase` (+ `.meta`)
  3. `Assets/Arte/Animaciones/AnimacionesDrive/Estación Muro.ase` (+ `.meta`)
  4. `Assets/Arte/Animaciones/AnimacionesDrive/Estación Piso.ase` (+ `.meta`)
  5. `Assets/Arte/Animaciones/AnimacionesDrive/Estación Tacho.ase` (+ `.meta`)
  6. `Assets/Arte/Animaciones/AnimacionesDrive/Estación Techo.ase` (+ `.meta`)
  7. `Assets/Arte/Animaciones/AnimacionesDrive/Golpe 1.aseprite` (+ `.meta`)
  8. `Assets/Arte/Animaciones/AnimacionesDrive/Golpe 2.aseprite` (+ `.meta`)
  9. `Assets/Arte/Animaciones/AnimacionesDrive/iddle2.ase` (+ `.meta`)
  10. `Assets/Settings/Entrada castillo.ase` (+ `.meta`)
- **Excepción crítica detectada:** `Assets/Arte/Animaciones/AnimacionesDrive/Juancito Caminar.aseprite` **SÍ está referenciado por `Assets/Features/Player/Animations/Player_Walk.anim`**. No se elimina; se conserva con su GUID intacto (o se traslada junto con su `.meta` a `Assets/Features/Player/Sprites/` preservando el mismo GUID) y se normaliza a `PPU = 16`, `Point`, `Compression = None`.
- **Fuera de alcance:** `Assets/Material/` permanece intacto.

### 4. Component / Module Structure

```text
Assets/Features/Player/
  Scripts/
    MOVIMIENTO.cs                           # Modificado: flipX + espejado de controladorAtaque (sin localScale.x *= -1)
  Prefabs/
    Juancito.prefab                         # Modificado: localScale (1,1,1), colliders y ControladorAtaque recalibrados
  Sprites/
    Juancito Caminar.aseprite (+ .meta)     # Opcional: reubicado desde Arte/AnimacionesDrive preservando GUID (o normalizado in-place)
    *.meta                                  # Modificados: PPU = 16, Point, Compression = None

Assets/Features/Projectiles/
  Sprites/
    ProyectilPlaceholder.aseprite (+ .meta) # Nuevo: sprite pixel art 8x8 px (PPU = 16, Point, Compression = None)
  Prefabs/
    ProyectilPlaceholder.prefab             # Modificado: sprite 8x8, localScale (1,1,1), CircleCollider2D radius = 0.25

Assets/Features/Enemies/
  AlmaMula/
    AlmaMula.asset                          # Modificado: umbrales/rangos de Blackboard recalibrados a PPU = 16
    Prefabs/
      AlmaMula.prefab                       # Modificado: localScale (1,1,1), colliders, PuntoSalidaProyectil y ControladorEnemigo2D
  Sprites/ y Animaciones/*.meta             # Modificados: PPU = 16, Point, Compression = None

Assets/Features/Pickups/
  Prefabs/
    Pickup_Curacion_Mate.prefab             # Modificado: localScale (1,1,1), collider recalibrado
    Pickup_Curacion_Medialuna.prefab        # Modificado: localScale (1,1,1), collider recalibrado
  Sprites/*.meta                            # Modificados: PPU = 16, Point, Compression = None

Assets/Environment/*.meta                   # Modificados: PPU = 16, Point, Compression = None

Assets/Scenes/ y Assets/Features/*/Tests/Scenes/
  MainMenu.unity                            # Modificado: PixelPerfectCamera 320x180 + CanvasScaler 1920x1080
  Nivel_00_Intro.unity                      # Modificado: PixelPerfectCamera 320x180 + CanvasScaler 1920x1080
  Nivel_01.unity                            # Modificado: PixelPerfectCamera + CinemachinePixelPerfect + CanvasScaler + escala 1:1
  Exterior.unity                            # Modificado: PixelPerfectCamera 320x180 + CanvasScaler 1920x1080
  Interiior de CastleForte.unity            # Modificado: PixelPerfectCamera 320x180 + CanvasScaler 1920x1080
  PruebaAlmaMula.unity                      # Modificado: PixelPerfectCamera 320x180 + instancias/rangos actualizados
  PruebaProyectiles.unity                   # Modificado: PixelPerfectCamera 320x180 + instancias actualizadas
  primerPlano.unity / Test.unity            # Modificados: PixelPerfectCamera 320x180

Assets/Arte/ y Assets/Settings/
  [10 duplicados huérfanos + .meta]         # Eliminados (ver §3.8)
```

### 5. Data Model / State

#### 5.1 Parámetros globales de cámara e importación

| Parámetro | Valor estándar | Ubicación |
|---|---|---|
| `spritePixelsToUnits` / `assetsPPU` | `16` | Todos los `.meta` de sprites propios y `PixelPerfectCamera` |
| `refResolutionX × refResolutionY` | `320 × 180` | `PixelPerfectCamera` en todas las escenas |
| `upscaleRT` / `cropFrame` | `true` / `Windowbox` (X + Y) | `PixelPerfectCamera` |
| `orthographicSize` | `5.625f` | `Camera` y `CinemachineCamera.Lens` |
| `filterMode` / `compression` / `mipMaps` | `Point (0)` / `None (0)` / `Off (0)` | Importer de todos los sprites propios |

#### 5.2 Estado de sprites en `ProyectilPlaceholder.aseprite`

- **Asset & Animation Contract:**
  - Archivo: `Assets/Features/Projectiles/Sprites/ProyectilPlaceholder.aseprite`
  - Lienzo: `8×8 px` (equivale a `0.5 × 0.5 u` en `PPU = 16`, escala `(1, 1, 1)`)
  - Paleta: 3 colores (núcleo claro `#FFF3B0`, cuerpo `#FF5A36`, contorno `1 px` `#5E1722`)
  - Pivote: `Center` (`{x: 0.5, y: 0.5}`), 1 frame estático, `Filter Mode: Point`, `Compression: None`

#### 5.3 Estado recalibrado del Blackboard de `AlmaMula.asset`

Los parámetros dependientes de distancia (`RangoMinimo`, `DistanciaSegura`, `RangoDeseado`, `RangoAtaque`, `ToleranciaVertical`) y los overrides de `ControladorEnemigo2D` se recalibran proporcionalmente a la altura de `4.00 u` y el ancho de cámara de `20.0 u` (ver valores objetivo en §3.5), verificando en `PruebaAlmaMula.unity` que `DistanciaSegura <= RangoDeseado < RangoAtaque` y `RangoMinimo < DistanciaSegura` sigan evitando ping-pong.

#### 5.4 Parámetros unificados de `CanvasScaler`

- `uiScaleMode`: `ScaleWithScreenSize` (`1`)
- `referenceResolution`: `{x: 1920, y: 1080}`
- `screenMatchMode`: `MatchWidthOrHeight` (`0`), `matchWidthOrHeight = 0.5f`
- `renderMode`: `ScreenSpaceOverlay` (`0`)

### 6. API / Integration Contract

#### Contrato retrocompatible de `Movimiento2D` (`Assets/Features/Player/Scripts/MOVIMIENTO.cs`)

- **Superficie pública preservada:**
  - `public float velocidad`
  - `public event Action<bool> EstadoCaminandoCambiado`
  - `public bool EstaCaminando { get; }`
  - `public IDisposable SolicitarBloqueoMovimiento()`
- **Adición pública:**
  - `public int DireccionHorizontal { get; }` (`+1` derecha, `-1` izquierda)
- **Comportamiento de orientación:**
  - Cambia `SpriteRenderer.flipX` según `spriteMiraDerechaPorDefecto` y actualiza `controladorAtaque.localPosition.x = Mathf.Abs(offsetAtaqueBaseX) * DireccionHorizontal`.
  - No modifica `transform.localScale`.

### 7. Edge Cases

- **Monitores/ventanas no múltiplos de `320×180` (ej. `1366×768`, 16:10, ultrawide):** `CropFrame.Windowbox` + `upscaleRT = true` selecciona el mayor múltiplo entero que cabe en pantalla y rellena el margen restante con barras negras limpias sin deformar píxeles.
- **`Blend` entre `CinemachineCamera` en `Nivel_01`:** Durante el tiempo de transición de `CinemachineBrain`, Cinemachine interpola posición/tamaño; al completar el blend hacia `CamaraPrincipal` o `CamaraCombate_01`, `CinemachinePixelPerfect` restaura el tamaño pixel-perfect exacto.
- **`controladorAtaque` o `SpriteRenderer` no asignados en `Movimiento2D`:** `Awake()`/`Start()` los resuelve automáticamente en el propio GameObject o hijos/componentes (`CombateJugador.controladorAtaque`); si faltan, `Voltear()` degrada sin lanzar `NullReferenceException` (`P-005`).
- **Pivote heterogéneo en sprites existentes de `AlmaMula`:** `AlmaMulaIddle.ase` tiene `defaultPivotAlignment: 7` (`Bottom Center`) mientras que sprites legacy como `AlmaMula2.ase` pueden diferir; en la recalibración de `AlmaMula.prefab` se verifican los offsets de ambos `BoxCollider2D` respecto al pivote real del sprite activo (`AlmaMulaIddle`).
- **Overrides de escena vs. Prefab:** Cualquier escena que contenga instancias de `Juancito`, `AlmaMula` o `Pickups` con modificaciones locales de `m_LocalScale` en el archivo `.unity` debe revertir/limpiar esos overrides para heredar `(1, 1, 1)` del prefab.
- **Dummy de test en `ValidadorProyectilesPlayMode.cs`:** La línea `315` crea un fallback visual sin prefab usando `localScale = 0.25f` solo en test unitario; se verifica en PlayMode que `PruebaProyectiles.unity` pase tanto con `ProyectilPlaceholder.prefab` (`8×8`, `scale 1`) como con los casos internos del validador.

### 8. Verification Strategy

1. **Auditoría estática automatizada (PowerShell 5.1 — `.ai/steering/art-pipeline.md`):**
   - Confirmar que el 100% de `.ase.meta`, `.aseprite.meta` y `.png.meta` bajo `Assets/Features/` y `Assets/Environment/` reportan `spritePixelsToUnits: 16` y `filterMode: 0` (y compresión desactivada).
   - Confirmar que el script de auditoría de `.prefab` bajo `Assets/Features/` devuelve **0** prefabs con `m_LocalScale` distinto de `(1, 1, 1)`.
   - Confirmar ausencia de referencias rotas a los `10` archivos eliminados en `.unity`, `.prefab`, `.controller`, `.anim` y `.asset`.
2. **Verificación en Unity Editor / Game View:**
   - Abrir todas las escenas del proyecto sin errores ni advertencias de `Missing Script` / `Missing Reference`.
   - Probar Game View en `1280×720` (`×4`), `1920×1080` (`×6`), `1366×768` (con *letterbox/pillarbox*) y `Free Aspect` verificando píxeles uniformes en `Juancito`, `AlmaMula`, `Pickups`, `ProyectilPlaceholder` y legibilidad del HUD/diálogos.
3. **Pruebas PlayMode:**
   - Ejecutar `PruebaProyectiles.unity` (`ValidadorProyectilesPlayMode`) → `PASS` en todos los casos.
   - Ejecutar `PruebaAlmaMula.unity` (`ValidadorAlmaMulaPlayMode`) → `PASS` en todos los casos.
   - Recorrer `MainMenu -> Nivel_00_Intro -> Nivel_01 -> Exterior -> Interiior de CastleForte` verificando movimiento, volteo de Juancito con ataque melee a derecha e izquierda, curación con Mate/Medialuna y 0 errores en Console.

### 9. Technical Decisions

#### TD-001: `PixelPerfectCamera` (URP `17.6.0`) + `CinemachinePixelPerfect` (`3.1.7`) con `upscaleRT` + `Windowbox`
- **Decisión:** Usar el componente oficial `PixelPerfectCamera` en todas las cámaras principales (`320×180`, `assetsPPU = 16`, `upscaleRT = true`, `cropFrame = Windowbox`) y acoplar `CinemachinePixelPerfect` en las `CinemachineCamera` de `Nivel_01`.
- **Alternativas descartadas:** Cámara ortográfica manual sin `PixelPerfectCamera` (no garantiza escalado entero en resoluciones variables ni alinea rotaciones/sub-píxeles) o `Pixel Snapping` sin `upscaleRT` (produce *shimmer* o píxeles rotados irregulares).
- **Trade-off:** En resoluciones que no son múltiplos enteros de `320×180` (ej. `1366×768`) aparecen franjas negras discretas (*letterbox/pillarbox*) y durante blends de Cinemachine hay una breve interpolación hasta estabilizar la cámara activa.

#### TD-002: Volteo en `Movimiento2D` vía `SpriteRenderer.flipX` y espejado de `controladorAtaque`
- **Decisión:** Reemplazar `transform.localScale.x *= -1` en `MOVIMIENTO.cs` por `SpriteRenderer.flipX` + espejado de `controladorAtaque.localPosition.x`, replicando `ControladorEnemigo2D`.
- **Alternativas descartadas:** Mantener `localScale.x = -1` (viola la regla de `Transform.localScale = (1, 1, 1)` en prefabs y complica auditorías/colliders asimétricos) o mover a Juancito a un hijo visual separado (innecesario y rompería referencias de escenas/animaciones existentes).
- **Trade-off:** Requiere que `ControladorAtaque` sea un hijo separado cuyo `localPosition.x` se espeja explícitamente; cualquier nuevo punto hijo dependiente del lado de vista de Juancito deberá seguir el mismo patrón.

#### TD-003: Sprite placeholder pixel-art propio (`8×8 px`) para `ProyectilPlaceholder`
- **Decisión:** Crear `ProyectilPlaceholder.aseprite` (`8×8 px`, `PPU = 16`, `0.5 u`) con MCP `aseprite` en lugar de escalar el círculo built-in de Unity a `(0.25, 0.25, 1)`.
- **Alternativas descartadas:** Mantener el círculo built-in escalado (introduce un prefab fuera de `localScale = (1, 1, 1)` y un círculo vectorial no pixel art).
- **Trade-off:** Agrega un archivo `.aseprite` liviano en `Assets/Features/Projectiles/Sprites/`, fácilmente reemplazable por el arte final del proyectil en `F17`.

#### TD-004: `CanvasScaler` en `1920×1080` (`×6` de `320×180`) bajo `Screen Space - Overlay`
- **Decisión:** Unificar las pantallas UI con `Scale With Screen Size` en `1920×1080` (`16:9`, `Overlay`) en lugar de `800×600` (4:3) o `320×180` con `Canvas.pixelPerfect`.
- **Alternativas descartadas:** `CanvasScaler` a `320×180` (degrada/pixeliza las fuentes vectoriales actuales de `TextMesh Pro` usadas en diálogos y `MainMenu`, dificultando la lectura hasta crear fuentes bitmap dedicadas).
- **Trade-off:** La UI conserva tipografía TMP nítida en `16:9` (múltiplo exacto `×6` de `320×180`) mientras el mundo 2D renderiza en pixel-perfect puro; si en el futuro se adopta una fuente pixel bitmap, puede migrarse a `320×180` sin cambiar el gameplay.

#### TD-005: Limpieza conservadora únicamente de duplicados sin referencias
- **Decisión:** Eliminar solo los `10` archivos confirmados con `0` referencias en `Assets/Arte/` y `Assets/Settings/`, conservando `Juancito Caminar.aseprite` (referenciado por `Player_Walk.anim`) y `Assets/Material/`.
- **Alternativas descartadas:** Borrado completo de `Assets/Arte/` (rompería `Player_Walk.anim` si no se reencamina) o no borrar ningún duplicado (deja archivos muertos con `PPU = 100`).
- **Trade-off:** Mantiene `Player_Walk.anim` 100% operativo sin reconstruir clips de animación en esta spec (eso corresponde a `F17`).

### 10. Risks & Mitigations

| Riesgo | Impacto | Mitigación |
|---|---|---|
| Descalibración de físicas, colliders o rangos de IA al pasar `AlmaMula` de `0.64 u` a `4.00 u` | Alto | Recalibrar sistemáticamente los 2 `BoxCollider2D`, `PuntoSalidaProyectil`, `ControladorEnemigo2D` y Blackboard de `AlmaMula.asset` según la tabla §3.5 y validar con `ValidadorAlmaMulaPlayMode`. |
| Ruptura de `Player_Walk.anim` al limpiar `Assets/Arte/` | Alto | No eliminar `Juancito Caminar.aseprite`; conservar su GUID intacto y normalizar su `.meta` a `PPU = 16`. |
| Escenas con fondos temporales (`750×563`) viéndose demasiado grandes al quitar el escalado `2.70×1.76` | Medio | Esperado tras `D-001` y documentado como puente hacia `F18`; ajustar límites/encuadre mínimo para mantener la escena navegable y testeable hasta reconstruir los fondos en `F18`. |
| Conflicto entre `CinemachineCamera` y `PixelPerfectCamera` en `Nivel_01` | Medio | Añadir la extensión oficial `CinemachinePixelPerfect` en todas las cámaras virtuales y fijar `Lens.OrthographicSize = 5.625f`. |

### 11. Implementation FAQ

- **¿Por qué `orthographicSize = 5.625f` y no `5f`?**  
  Porque con `PPU = 16` y resolución virtual `320×180`, la altura visible exacta en unidades Unity es `180 / 16 = 11.25 u`, cuya mitad (el tamaño ortográfico de cámara) es `5.625f`.
- **¿Por qué no se redibuja `Mate` (`32×32`) ni los fondos (`750×563`) en esta spec?**  
  Para mantener `F16` enfocada en el estándar técnico de importación, cámara, escala `1:1` de prefabs y recalibración jugable sin bloquearse en redibujo artístico, que pertenece a `F17` (sprites/pickups) y `F18` (escenarios).
- **¿Qué pasa si en una escena nueva se agrega una `CinemachineCamera`?**  
  Debe llevar la extensión `CinemachinePixelPerfect` y `Lens.OrthographicSize = 5.625f`.
- **¿Por qué `Juancito Caminar.aseprite` se conserva si está en `Assets/Arte/Animaciones/AnimacionesDrive/`?**  
  Porque la auditoría de GUIDs confirmó que `Assets/Features/Player/Animations/Player_Walk.anim` depende directamente de ese archivo; puede reubicarse junto con su `.meta` a `Assets/Features/Player/Sprites/` conservando exactamente su GUID.
