# Tasks: Estándar Pixel-Perfect Global, Cámara 2D y Normalización de Prefabs (F16)

> Requirements: @requirements.md
> Design: @design.md
> Status: Approved

## Requirement Coverage

| Requirement | Tasks | Notes |
|-------------|-------|-------|
| FR-001 | T1, T2, T6 | Importación uniforme `PPU = 16`, `Point`, `Compression = None`, `MipMaps = Off` en `.meta` activos y sprite `ProyectilPlaceholder` |
| FR-002 | T2, T3, T4, T6 | Escala `localScale = (1, 1, 1)` en prefabs jugables, sprite `8×8` nativo y volteo por `SpriteRenderer.flipX` en `MOVIMIENTO.cs` |
| FR-003 | T5, T6 | `PixelPerfectCamera` (`320×180`, `PPU = 16`, `upscaleRT`, `Windowbox`) + `CinemachinePixelPerfect` en todas las escenas |
| FR-004 | T4, T5, T6 | Recalibración de colliders, `ControladorAtaque`, `LanzadorProyectiles`, `ControladorEnemigo2D`, Blackboard de `AlmaMula.asset` y límites de escena |
| FR-005 | T5, T6 | Unificación de `CanvasScaler` (`1920×1080`, `Match = 0.5`, `Screen Space - Overlay`) y legibilidad de UI/HUD |
| FR-006 | T5, T6 | `upscaleRT = true`, `Rigidbody2D.interpolation = None` y estándar `Sprite Atlas` documentado para futuros tilemaps |
| FR-007 | T1, T6 | Eliminación segura únicamente de los `10` duplicados huérfanos con `0` referencias (conservando `Juancito Caminar.aseprite` y `Assets/Material/`) |
| NFR-001 | T1, T2, T3, T4, T6 | Auditoría automatizada PowerShell 5.1: 100% `PPU = 16`, `filterMode = 0` y 0 prefabs con escala != `(1, 1, 1)` |
| NFR-002 | T3, T4, T5, T6 | Cero `Missing Script`, `Missing Reference` ni excepciones en consola |
| NFR-003 | T5, T6 | Fluidez estable en PC de gama media con renderizado `320×180` |
| NFR-004 | T1, T6 | Conservación de GUIDs en `.meta` y remoción emparejada archivo + `.meta` de duplicados huérfanos |

## Implementation Readiness Check

| Check | Status | Notes |
|-------|--------|-------|
| All Must Have requirements have task coverage | Pass | `FR-001`–`FR-005` (y `FR-006`, `FR-007` Should Have) cubiertos en `T1`–`T6` |
| Requirements are covered by approved design decisions | Pass | `requirements.md` y `design.md` aprobados; `TD-001`–`TD-005` cubren todas las decisiones técnicas |
| Critical requirement questions are answered | Pass | `Q-001`–`Q-003` resueltas en `D-001`–`D-003` sin preguntas abiertas |
| Every task has dependencies, acceptance criteria, files, and verification | Pass | Definido explícitamente para `T1`–`T6` |
| Verification commands are known or explicitly marked manual/N/A | Pass | Comandos PowerShell 5.1 de auditoría (`art-pipeline.md`), compilación Unity/C# y pruebas PlayMode/Game View definidos |
| Work is within approved scope | Pass | Sin redibujo de `Mate`/`Segundo` (`F17`), sin reconstrucción de fondos `750×563` (`F18`) y sin borrar `Assets/Material/` |

## Implementation Slices

### Slice 1 — Estándar de importación, arte placeholder y código de orientación (`T1`, `T2`, `T3`)

- **Goal:** Dejar el inventario limpio con `PPU = 16` / `Point` en todos los `.meta` propios activos, el nuevo sprite `8×8 px` del proyectil validado en Aseprite MCP y `Movimiento2D` sin escalado negativo de `Transform`.
- **User Stories:** US-003, US-004
- **Tasks:** T1, T2, T3
- **Independent validation:** Scripts de auditoría `.meta` en `PPU = 16` y `filterMode = 0`, Quality Gates MCP (`view_sprite`, `get_color_stats`, `lint_sprite`) en `ProyectilPlaceholder.aseprite` y compilación limpia de `Assembly-CSharp.csproj`.

### Slice 2 — Prefabs `1:1`, cámaras `320×180`, UI y validación PlayMode (`T4`, `T5`, `T6`)

- **Goal:** Llevar todos los prefabs jugables a `localScale = (1, 1, 1)`, configurar `PixelPerfectCamera` (`320×180`) + `CinemachinePixelPerfect` + UI `1920×1080` en todas las escenas, y validar jugabilidad y suites PlayMode sin regresiones.
- **User Stories:** US-001, US-002, US-003
- **Tasks:** T4, T5, T6
- **Independent validation:** Auditoría de prefabs con `0` escalas distintas de `(1, 1, 1)`, Game View en `720p`/`1080p`/`1366×768` sin *mixels*, y 100% PASS en `PruebaProyectiles.unity` y `PruebaAlmaMula.unity`.

## Dependencies

```mermaid
flowchart LR
    T1["T1: Limpieza duplicados y .meta PPU=16"] --> T4["T4: Prefabs 1:1 y recalibración"]
    T2["T2: Sprite 8x8 ProyectilPlaceholder"] --> T4
    T3["T3: Refactor MOVIMIENTO.cs flipX"] --> T4
    T4 --> T5["T5: Cámaras 320x180, Cinemachine y UI"]
    T5 --> T6["T6: Validación PlayMode y auditoría final"]
```

## Task T1: Limpiar duplicados huérfanos y estandarizar importación `.meta` a `PPU = 16`

**Priority:** P0  
**Dependencies:** none  
**Covers:** FR-001, FR-007, NFR-001, NFR-004, TD-005

### Work
- [x] Eliminar únicamente los `10` archivos duplicados confirmados con `0` referencias junto con su correspondiente `.meta`:
  - `Assets/Arte/Animaciones/AnimacionesDrive/`: `Estación Asiento.ase`, `Estación Fondo.ase`, `Estación Muro.ase`, `Estación Piso.ase`, `Estación Tacho.ase`, `Estación Techo.ase`, `Golpe 1.aseprite`, `Golpe 2.aseprite`, `iddle2.ase` (y sus 9 `.meta`).
  - `Assets/Settings/Entrada castillo.ase` (+ `.meta`).
- [x] Conservar `Assets/Arte/Animaciones/AnimacionesDrive/Juancito Caminar.aseprite` (referenciado por `Player_Walk.anim`) con su GUID intacto (o reubicar el par `.aseprite` + `.meta` a `Assets/Features/Player/Sprites/` manteniendo exactamente el mismo GUID) y mantener `Assets/Material/` sin modificaciones.
- [x] Actualizar todos los `.ase.meta`, `.aseprite.meta` y `.png.meta` propios activos bajo `Assets/Features/` y `Assets/Environment/` (más `Juancito Caminar.aseprite.meta`) con:
  - `spritePixelsToUnits: 16`
  - `filterMode: 0` (`Point`) — corrigiendo explícitamente `Gaucho.png.meta`, `Mula.png.meta` y `Juancito de adrogué.png.meta`
  - `textureCompression: 0` y `compressionQuality: 0` (`None`)
  - `enableMipMap: 0` (`Off`)
- [x] Preservar intactos todos los `guid` y tablas de sprites/animaciones existentes.

### Acceptance Criteria
- [x] Los `10` duplicados huérfanos y sus `.meta` ya no existen y ninguna escena, prefab, `.controller`, `.anim` ni `.asset` presenta referencias rotas.
- [x] `Player_Walk.anim` conserva su referencia válida a `Juancito Caminar.aseprite` y `Assets/Material/` permanece intacto.
- [x] El 100% de los `.meta` de sprites propios activos reportan `spritePixelsToUnits: 16` y `filterMode: 0`.

### Files
- `Assets/Features/**/*.meta` (sprites `.ase`, `.aseprite`, `.png`) — modify
- `Assets/Environment/**/*.meta` (sprites `.ase`) — modify
- `Assets/Arte/Animaciones/AnimacionesDrive/Juancito Caminar.aseprite` (+ `.meta`) — modify/move preserving GUID
- `Assets/Arte/Animaciones/AnimacionesDrive/` (9 duplicados + `.meta`) — delete
- `Assets/Settings/Entrada castillo.ase` (+ `.meta`) — delete

### Verification
- [x] Auditoría PowerShell 5.1 de `.meta` (`art-pipeline.md`) devuelve `spritePixelsToUnits: 16 | filterMode: 0` en todos los archivos propios activos.
- [x] Búsqueda por GUID de los `10` archivos eliminados en `Assets/` confirma `0` referencias remanentes.

---

## Task T2: Crear sprite pixel-art `8×8 px` para `ProyectilPlaceholder` (Aseprite MCP)

**Priority:** P0  
**Dependencies:** none  
**Covers:** FR-001, FR-002, NFR-001, TD-003

### Work
- [x] Diseñar `Assets/Features/Projectiles/Sprites/ProyectilPlaceholder.aseprite` usando MCP `aseprite` y `/pixel-art-sprites`:
  - Lienzo `8×8 px`, 1 frame, modo `indexed` o `rgba` limpio.
  - Paleta de 3 colores (`#FFF3B0`, `#FF5A36`, `#5E1722`) con contorno `1 px` coherente con el resto del proyecto.
- [x] Ejecutar Quality Gates en MCP `aseprite`: `view_sprite`, `get_color_stats` (exactamente 3 colores opacos) y `lint_sprite` (`detached_count = 0`, `lone_pixel_count = 0`).
- [x] Importar en Unity generando su `.meta` con `spritePixelsToUnits: 16`, `filterMode: 0`, `textureCompression: 0`, `enableMipMap: 0` y pivote `Center` (`0.5, 0.5`).

### Acceptance Criteria
- [x] `ProyectilPlaceholder.aseprite` mide exactamente `8×8 px` (`0.5 × 0.5 u` a `PPU = 16`), pasa los Quality Gates MCP y queda importado en `Point` sin compresión.

### Files
- `Assets/Features/Projectiles/Sprites/ProyectilPlaceholder.aseprite` — create
- `Assets/Features/Projectiles/Sprites/ProyectilPlaceholder.aseprite.meta` — create

### Verification
- [x] Salida limpia de `view_sprite`, `get_color_stats` y `lint_sprite` en MCP `aseprite`.
- [x] `ProyectilPlaceholder.aseprite.meta` reporta `spritePixelsToUnits: 16 | filterMode: 0`.

---

## Task T3: Refactorizar orientación en `Movimiento2D` (`MOVIMIENTO.cs`) para usar `flipX`

**Priority:** P0  
**Dependencies:** none  
**Covers:** FR-002, NFR-001, NFR-002, TD-002

### Work
- [x] Modificar `Assets/Features/Player/Scripts/MOVIMIENTO.cs`:
  - Añadir referencias `[SerializeField]` opcionales (`spriteRenderer`, `controladorAtaque`, `spriteMiraDerechaPorDefecto = true`) con auto-resolución segura en `Awake()`/`Start()` (`GetComponent<SpriteRenderer>()` / `GetComponentInChildren<SpriteRenderer>()` y `GetComponent<CombateJugador>()?.controladorAtaque`).
  - Cachear `offsetAtaqueBaseX = Mathf.Abs(controladorAtaque.localPosition.x)` al inicializar.
  - Exponer `public int DireccionHorizontal => mirandoDerecha ? 1 : -1;`.
  - Reemplazar `transform.localScale.x *= -1` en `Voltear()` por actualización de `spriteRenderer.flipX` y espejado en X de `controladorAtaque.localPosition`, validando nulidad (`P-005`) y sin modificar `transform.localScale`.
  - Conservar sin cambios `velocidad`, `EstaCaminando`, `EstadoCaminandoCambiado` y `SolicitarBloqueoMovimiento()`.

### Acceptance Criteria
- [x] Al moverse a izquierda/derecha, Juancito invierte su sprite mediante `SpriteRenderer.flipX` y mueve `controladorAtaque` al lado correspondiente manteniendo `Transform.localScale = (1, 1, 1)`. *(Confirmado por el usuario en PlayMode.)*
- [x] Si falta `spriteRenderer` o `controladorAtaque`, el script no arroja `NullReferenceException`.

### Files
- `Assets/Features/Player/Scripts/MOVIMIENTO.cs` — modify

### Verification
- [x] Compilación limpia en Unity Editor / `dotnet build Assembly-CSharp.csproj` sin errores ni warnings nuevos.
- [x] Búsqueda en `Assets/Features/Player/Scripts/MOVIMIENTO.cs` confirma ausencia de mutaciones a `localScale`.

---

## Task T4: Normalizar prefabs jugables a `localScale = (1, 1, 1)` y recalibrar colisionadores y rangos

**Priority:** P0  
**Dependencies:** T1, T2, T3  
**Covers:** FR-002, FR-004, NFR-001, NFR-002, TD-002, TD-003

### Work
- [x] **`Juancito.prefab`:** fijar `localScale = (1, 1, 1)`, recalibrar `BoxCollider2D` de pies (`size ≈ (2.0, 0.42)`, `offset ≈ (-0.06, 0.21)`), posicionar `ControladorAtaque` (`localPosition ≈ (1.12, 2.25, 0)`), ajustar `CombateJugador.radioAtaque ≈ 0.80f` y validar `Movimiento2D.velocidad` respecto al tamaño `4.00 u`.
- [x] **`AlmaMula.prefab` y `AlmaMula.asset`:** fijar `localScale = (1, 1, 1)`, recalibrar ambos `BoxCollider2D` (pies `size ≈ (3.4, 0.72)` y trigger hurtbox `size ≈ (3.4, 3.85)` con offsets acordes al pivote real del sprite activo), `PuntoSalidaProyectil` (`localPosition ≈ (1.15, 1.15, 0)`), parámetros de `ControladorEnemigo2D` (`radioDeteccionObstaculo ≈ 1.0f`, `margenObstaculo ≈ 0.2f`, `embestidaRadioImpacto ≈ 1.1f`, `embestidaDistanciaMaxima ≈ 8.0f`, `embestidaVelocidad ≈ 12f`) y umbrales del Blackboard en `AlmaMula.asset` (`RangoMinimo ≈ 3.0`, `DistanciaSegura ≈ 5.5`, `RangoDeseado ≈ 6.5`, `RangoAtaque ≈ 9.0`, `ToleranciaVertical ≈ 0.75`).
- [x] **`Pickup_Curacion_Mate.prefab` y `Pickup_Curacion_Medialuna.prefab`:** fijar `localScale = (1, 1, 1)` y recalibrar sus `Collider2D` trigger al tamaño nativo (`2.0 u` para `Mate` temporal hasta `F17`; `1.0 u` para `Medialuna`).
- [x] **`ProyectilPlaceholder.prefab`:** `localScale = (1, 1, 1)`, `CircleCollider2D.radius = 0.25f` y sprite de `ProyectilPlaceholder.aseprite` (`8×8`, `guid: 136e35b58ed044ab8675b7fb98645061`) asignado.

### Acceptance Criteria
- [x] Los 5 prefabs jugables y todos sus hijos visuales tienen `Transform.localScale = (1, 1, 1)`.
- [x] Los colliders, radios de ataque, punto de salida de proyectiles y rangos de IA mantienen coherencia espacial a escala `PPU = 16` sin ping-pong en el Blackboard. *(Confirmado por el usuario en PlayMode.)*

### Files
- `Assets/Features/Player/Prefabs/Juancito.prefab` — modify
- `Assets/Features/Enemies/AlmaMula/Prefabs/AlmaMula.prefab` — modify
- `Assets/Features/Enemies/AlmaMula/AlmaMula.asset` — modify
- `Assets/Features/Pickups/Prefabs/Pickup_Curacion_Mate.prefab` — modify
- `Assets/Features/Pickups/Prefabs/Pickup_Curacion_Medialuna.prefab` — modify
- `Assets/Features/Projectiles/Prefabs/ProyectilPlaceholder.prefab` — modify

### Verification
- [x] Auditoría PowerShell 5.1 de `.prefab` (`art-pipeline.md`) reporta **0** prefabs con `m_LocalScale` distinto de `1`.

---

## Task T5: Configurar `PixelPerfectCamera` (`320×180`), `CinemachinePixelPerfect`, UI y escenas

**Priority:** P0  
**Dependencies:** T4  
**Covers:** FR-003, FR-004, FR-005, FR-006, NFR-002, NFR-003, TD-001, TD-004

### Work
- [x] Añadir/configurar `PixelPerfectCamera` (URP) en la cámara principal de todas las escenas del proyecto (`MainMenu`, `Nivel_00_Intro`, `Nivel_01`, `Exterior`, `Interiior de CastleForte`, `PruebaAlmaMula`, `PruebaProyectiles`, `primerPlano`, `Test`) con `assetsPPU = 16`, `refResolutionX = 320`, `refResolutionY = 180`, `upscaleRT = true`, `cropFrame = Windowbox` y `orthographicSize = 5.625f`.
- [x] En `Nivel_01.unity`, fijar `Lens.OrthographicSize = 5.625f` y añadir la extensión `CinemachinePixelPerfect` en cada `CinemachineCamera` (`CamaraPrincipal`, `CamaraCombate_01`, etc.), ajustando `LimiteCamaraPrincipal`, paredes/bloqueos y `ZonaCombate` al encuadre `20 × 11.25 u`.
- [x] Limpiar overrides de escala no unitaria en instancias de escena (incluyendo instancias de prefabs y fondos temporales de `Nivel_01` como `Escenario juancito`, llevándolos a `localScale = (1, 1, 1)` hasta su reconstrucción en `F18`).
- [x] Unificar `CanvasScaler` en `MainMenu`, `Nivel_00_Intro`, `Nivel_01`, `Exterior` e `Interiior de CastleForte` a `Scale With Screen Size` (`1920×1080`, `Match = 0.5`, `Screen Space - Overlay`) y normalizar escalas excesivas como `TextoGameOver` (`2.3` → tamaño de fuente/RectTransform acorde).
- [x] Verificar ausencia de `Rigidbody2D.interpolation` distinto de `None` en entidades 2D y documentar/aplicar `Sprite Atlas` (`Padding = 4`, `Point`, `Compression = None`) si existe algún tilemap activo.

### Acceptance Criteria
- [x] Todas las escenas renderizan bajo `320×180` / `PPU = 16` con escalado entero en `720p`/`1080p` y *letterbox/pillarbox* limpio en resoluciones no múltiplos. *(Confirmado por el usuario con alineación visual correcta; el rearmado visual de escenas continúa junto con `F18`.)*
- [x] Ninguna instancia en escena conserva overrides de `localScale != (1, 1, 1)` sobre prefabs jugables o sprites propios.
- [x] El HUD de salud, diálogos y menús se muestran legibles y sin recortes ni superposiciones. *(Confirmado en revisión visual; sujeto al rearmado visual de escenas junto con `F18`.)*

### Files
- `Assets/Scenes/MainMenu.unity` — modify
- `Assets/Scenes/Nivel_01/Nivel_00_Intro.unity` — modify
- `Assets/Scenes/Nivel_01/Nivel_01.unity` — modify
- `Assets/Scenes/Exterior.unity` — modify
- `Assets/Scenes/Interiior de CastleForte.unity` — modify
- `Assets/Scenes/primerPlano.unity` — modify
- `Assets/Scenes/Test.unity` — modify
- `Assets/Features/Enemies/AlmaMula/Tests/Scenes/PruebaAlmaMula.unity` — modify
- `Assets/Features/Projectiles/Tests/Scenes/PruebaProyectiles.unity` — modify

### Verification
- [x] Inspección en Game View confirmando píxeles cuadrados, alineación de sprites y UI legible *(confirmado por el usuario; el rearmado estético de escenas continúa en `F18`)*.
- [x] Apertura de escenas en Unity Editor sin errores bloqueantes de `Missing Script` ni `Missing Reference`.

---

## Task T6: Validar suites PlayMode, recorrido jugable y auditoría final `P-007`

**Priority:** P0  
**Dependencies:** T5  
**Covers:** FR-001, FR-002, FR-003, FR-004, FR-005, FR-006, FR-007, NFR-001, NFR-002, NFR-003, NFR-004

### Work
- [x] Ejecutar `PruebaProyectiles.unity` (`ValidadorProyectilesPlayMode`) y `PruebaAlmaMula.unity` (`ValidadorAlmaMulaPlayMode`) en PlayMode *(PASS confirmado por el usuario)*.
- [x] Ejecutar validación visual en PlayMode / Game View (`sprites alineados` confirmado por el usuario; el rearmado de composición de escenas continúa con `F18`).
- [x] Ejecutar los comandos PowerShell 5.1 finales de auditoría de `.meta`, `.prefab` y verificación de GUIDs/referencias.

### Acceptance Criteria
- [x] `ValidadorProyectilesPlayMode` y `ValidadorAlmaMulaPlayMode` reportan 100% de casos `PASS` *(confirmado por el usuario)*.
- [x] Validación en PlayMode sin errores bloqueantes y sprites alineados *(confirmado por el usuario)*.
- [x] Las auditorías automatizadas de `.meta` y `.prefab` cierran con `0` discrepancias de `PPU`, `filterMode` o `localScale`.

### Files
- `Assets/Features/Enemies/AlmaMula/Tests/PlayMode/ValidadorAlmaMulaPlayMode.cs` — modify (solo si requiere ajustar distancias/posiciones de prueba para `PPU = 16`)
- `Assets/Features/Projectiles/Tests/PlayMode/ValidadorProyectilesPlayMode.cs` — modify (solo si requiere ajustar dummy/escala de test para `PPU = 16`)

### Verification
- [x] `PruebaProyectiles.unity` → PASS confirmado por el usuario.
- [x] `PruebaAlmaMula.unity` → PASS confirmado por el usuario.
- [x] Comandos PowerShell 5.1 de `.ai/steering/art-pipeline.md` → 0 errores / 0 anomalías.
