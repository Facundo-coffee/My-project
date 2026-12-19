# Art Pipeline Steering: Juancito de Adrogué

> Status: Active
> Last Updated: 2026-12-19
> Scope: Diseño, animación, auditoría e importación de pixel art en Unity 6 (`com.unity.2d.aseprite`) usando MCP `aseprite` y `/pixel-art-sprites`.

## 1. Propósito y Alcance

Este documento define el flujo estándar para crear, editar, validar e integrar sprites y animaciones pixel art en *Juancito de Adrogué*, unificando:
- **Criterio artístico y oficio:** skill `/pixel-art-sprites` (`SKILL.md` y sus referencias).
- **Ejecución técnica en Aseprite:** herramientas del servidor MCP `aseprite`.
- **Integración nativa en Unity 6:** paquete `com.unity.2d.aseprite` (`5.0.3`) bajo URP 2D.

Su objetivo central es garantizar **cohesión visual absoluta y densidad de píxeles uniforme (cero mixels)** en todos los assets jugables y ambientales del proyecto.

---

## 2. Ley de Densidad de Píxeles Uniforme (Cero Mixels — Prioridad Crítica)

En Unity 2D, el tamaño en unidades de mundo que ocupa un píxel de textura se define por:

```text
TamañoMundoDe1Pixel = Transform.lossyScale / PPU
```

Este valor debe ser **estrictamente idéntico** para todo sprite visible en juego: protagonista, enemigos, jefes, pickups, proyectiles, props, tilesets y fondos.

### Reglas Innegociables

1. **`Transform.localScale = (1, 1, 1)` siempre:**
   - Todo GameObject con `SpriteRenderer` de arte jugable (y sus ancestros en jerarquía) debe mantener escala `(1, 1, 1)`.
   - **Prohibido** escalar Transforms (ni con enteros distintos entre entidades, ni con decimales como `6.06`) para ajustar tamaños en escena.
   - El volteo horizontal se realiza exclusivamente con `SpriteRenderer.flipX` (nunca `localScale.x = -1`), con todos los sprites base dibujados **mirando hacia la derecha (`+X`)**.

2. **Proporción por Lienzo en Aseprite (`1 px = 1 px`):**
   - Si un objeto o criatura debe verse más grande o más pequeño que Juancito en pantalla, **se dibuja con más o menos píxeles en Aseprite a la misma densidad**, nunca reescalando el sprite en Unity.
   - **Unidad de referencia visual:** La altura corporal de Juancito (**~48–56 px** dentro de un lienzo `64x64`).

| Categoría de Asset | Lienzo Estándar (px) | Arte Útil / Proporción de Referencia | Notas |
|--------------------|----------------------|--------------------------------------|-------|
| **Protagonista (Juancito)** | `64x64` | ~48–56 px de alto | Unidad de referencia visual 1:1 del proyecto |
| **Enemigos humanoides estándar** | `64x64` | ~48–58 px de alto | Misma proporción anatómica y contorno de `1 px` |
| **Criaturas / Jefes grandes** (Alma Mula, Segundo con poncho/ataques amplios) | `64x64`, `80x64` o `96x96` | Según porte real respecto a Juancito | Ampliar el lienzo si el ataque/poncho lo requiere; **no** achicar los píxeles |
| **Pickups** (Mate, Medialuna) | `16x16` o `24x24` (o `32x32` sin reescalar) | ~12–20 px de alto | Aproximadamente 1/4 a 1/3 de la altura de Juancito |
| **Proyectiles y VFX pequeños** | `16x16` o `32x32` | ~8–24 px | Sin escala de Transform; mantener contorno coherente |
| **Tilesets y Props de escenario** | Múltiplos de `16 px` (`16x16`, `32x32`) | 1 tile `16x16` ≈ 1/3 de Juancito | Sin costuras visibles entre tiles adyacentes |
| **Fondos / Capas de Parallax** | Resolución nativa 16:9 **`480x270`** (`17 tiles` = `272 px` en `16x16`) | Píxel 1:1 con la cámara (`×4` entero en 1080p) | Prohibido mezclar fondos de alta resolución arbitraria (ej. `750x563`) con sprites `64x64` |

3. **PPU Canónico y Cámara Pixel-Perfect:**
   - Todos los sprites del proyecto deben compartir un único `Pixels Per Unit (PPU)` global y coincidente con `Pixel Perfect Camera` (URP 2D), evitando escalados no enteros, shimmer o píxeles de distinto grosor.
   - **Estado actual y ruta de migración segura (Deuda Técnica Documentada):**
     - Actualmente los `.ase.meta`/`.aseprite.meta` existentes usan `spritePixelsToUnits: 100` con escalas desiguales en prefabs (`Juancito.prefab` en `6.062455`, `Pickup_Curacion_Medialuna.prefab` en `3`, `Pickup_Curacion_Mate.prefab` en `2`, `AlmaMula.prefab` en `1`), y tres `.png.meta` legacy (`Gaucho.png.meta`, `Mula.png.meta`, `Juancito de adrogué.png.meta`) conservan `filterMode: 1` (Bilinear).
     - **Objetivo canónico al normalizar prefabs/escenas (`F16`/`F18`):** **`PPU = 16`** + **`localScale = (1, 1, 1)`** (donde `64 px = 4.0` unidades Unity, equivalente a los `~3.88` actuales de Juancito), acompañado de `Pixel Perfect Camera` con resolución de referencia aprobada **`480x270`** (`16:9`, `orthographicSize = 8.4375`, escala entera `×4` en 1080p; `D-08` en `PLAN.md`).
     - **Regla transitoria mientras no se ejecute la spec de normalización:** No modificar masivamente `.meta` ni `localScale` de prefabs existentes fuera de una tarea dedicada (para no romper colliders, `ControladorAtaque` ni tests como `ValidadorAlmaMulaPlayMode`). Sin embargo, **todo asset nuevo** debe dibujarse a proporción real 1:1 respecto a Juancito en Aseprite, importarse con `Filter Mode: Point`, `Compression: None`, `MipMaps: Off`, sin escalas decimales arbitrarias, y quedar listo para operar con `localScale = (1, 1, 1)` al unificar PPU.

---

## 3. Estándar de Oficio Pixel Art (`/pixel-art-sprites`)

- **Lectura a `1x` y prueba de silueta:** Antes de detallar, rellenar la silueta en un solo color plano y verificar que se lea claramente a zoom `1x` (sin detalles que se empasten en juego).
- **Paleta limitada con *Hue Shifting*:**
  - Usar `generate_color_ramp` (3–4 pasos por material): sombras desplazadas hacia tonos fríos (azul/violeta) y luces hacia cálidos (amarillo/naranja).
  - Límites por asset: **4–6 colores** en pickups/proyectiles, **8–12** en personajes, **12–16** en jefes/escenarios. Evitar *palette bloat* (colores casi idénticos).
  - Dos materiales adyacentes deben diferenciarse por **luminosidad**, no solo por tono.
- **Iluminación y sombreado:** Luz direccional fija desde **arriba-izquierda (*top-left*)**; luces en bordes expuestos y sombras bajo salientes (mentón, brazos, ala de sombrero, poncho). **Prohibido el *pillow shading*** (oscurecer uniformemente todos los bordes).
- **Contorno y bordes:**
  - Contorno consistente de **`1 px`** (color más oscuro de la paleta o selectivo en `64x64`, siempre más oscuro que el relleno y que el fondo).
  - Bordes duros sin anti-aliasing hacia un color de fondo y **cero píxeles semitransparentes con color** que generen halos. Evitar dithering en sprites `< 32 px`.
- **Animación pose a pose:**
  - Cada pose clave se dibuja en su propio frame involucrando todo el cuerpo (traslación de peso, inclinación de torso y cabeza).
  - Los pies permanecen sobre la misma línea de piso (pivote `Bottom Center`), salvo en salto o caída.
  - Menos frames bien planteados superan a muchos frames blandos:
    - `Idle`: **4 frames** (`200–300 ms`), loop limpio o `pingpong`.
    - `Walk`: **6 frames** (`100–150 ms`).
    - `Attack`: **4–6 frames** — anticipación (`120–180 ms`), strike/smear (`50–80 ms`), impacto (`80–120 ms`), recuperación (`100–150 ms`).
    - `Hurt`: **2 frames** (`80–120 ms`).
    - `Death`: **4–5 frames** (`100–150 ms`).

### 3.1 Escenarios y Tilesets 2.5D (`/beatemup-oblique-tilesets`)

Todo escenario, tileset y prop ambiental de *Juancito de Adrogué* debe seguir **proyección oblicua paralela (estilo *River City Girls*)** y validarse con `/beatemup-oblique-tilesets`:

- **Pendiente oblicua estándar:** `1:1` (45°) sobre grilla `16x16`, con dirección de profundidad consistente en toda la escena y compresión vertical de `0.5x` en caras superiores/suelo.
- **Volumen obligatorio:** Ningún prop o arquitectura de piso puede quedar en vista 2D plana; debe mostrar cara frontal + cara superior (y lateral si aplica) con jerarquía de luz *top-left* (`Top > Front > Side`) y sombra de contacto (AO) en la base.
- **Separación figura-fondo:** Menor contraste y sin contornos negros puros de `1 px` en pisos caminables, reservando el máximo contraste para Juancito, enemigos y pickups.

---

## 4. Flujo Operativo en 6 Pasos (MCP `aseprite` + `/pixel-art-sprites`)

### Paso 0 (opcional): Concepto por difusión con gate de aprobación
Para retratos close-up, ilustraciones de UI y sprites de gameplay, se permite generar el concepto/arte base con difusión (Nano Banana, GPT o similares), conforme a `P-006`:
- Generar el concepto y someterlo a **gate de aprobación explícita del usuario/equipo**.
- Tras la aprobación, adaptar/recortar/cuantizar/limpiar el concepto al lenguaje pixel art; se puede usar el flujo de recuperación de grilla de abajo para producir un PNG de trabajo antes de finalizar en Aseprite (Pasos 1–5).
- Mantener las salidas crudas de difusión **fuera de `Assets/`** (no commitearlas); solo se versionan los `.aseprite` limpios.

#### Concepto asistido por IA con recuperación de grilla pixel art

Este flujo busca conservar la pose, silueta y colores del concepto aprobado al convertirlo a la resolución de la spec. Es una técnica adaptable, no una conversión automática garantizada:

1. **Analizar el original:** comprobar dimensiones, fondo y tamaño/alineación de los bloques. Si hay una grilla recuperable, muestrear sus celdas; si no, probar segmentación y un método de reducción adecuado. Ajustar los parámetros a cada imagen, sin asumir una grilla fija.
2. **Crear el PNG de trabajo:** separar el fondo, limitar la paleta y adaptar la figura al lienzo y proporción de la spec. Usar bordes de píxel nítidos, transparencia binaria (`alpha` 0/255) y evitar halos, interpolación con el fondo y dithering no deseado.
3. **Revisar y aprobar:** comparar el PNG con el concepto original y con la referencia de escala del proyecto a `1x` y con ampliación por vecino más cercano. Revisar silueta, pose, detalles, paleta y píxeles sueltos; corregir las pérdidas visibles y solicitar aprobación explícita antes de animar.
4. **Finalizar:** mantener PNG, originales y previews de trabajo fuera de `Assets/`; llevar el diseño aprobado a un `.aseprite` maestro, limpiarlo y ejecutar los Quality Gates de la Sección 4 antes de integrarlo en Unity.

### Paso 1: Brief & Spec Visual
Antes de abrir o crear un archivo `.aseprite`, definir en el `design.md` de la feature (usando la plantilla de la Sección 5):
- Cajas de píxeles por parte (cabeza, torso, piernas, arma/accesorio) con 1–2 px de margen.
- Proporción exacta respecto a Juancito (`~48–56 px` en `64x64`).
- Dirección por defecto (`+X`, mirando a la derecha).
- Paleta base (rampas por material) y lista de `tags` (`Idle`, `Walk`, `Attack`, etc.), cantidad de frames y duraciones en ms.

### Paso 2: Lienzo, Paleta y Silueta
- Crear lienzo con `create_canvas` (tamaño exacto según tabla de Sección 2, modo `indexed` o `rgba` según necesidad de transparencia, manteniendo paleta controlada).
- Generar rampas con `generate_color_ramp` y fijar la paleta con `set_palette`.
- Trazar la **silueta plana** con formas grandes (`draw_line_at`, `draw_ellipse_at`, `fill_area_at`) y detalles `< 12 px` (manos, rostros, objetos pequeños) píxel a píxel con `draw_rows`.
- Cuidar bordes limpios: pasos iguales en diagonales rectas (`1-1-1`), progresivos en curvas (`1-2-3`, nunca `1-3-1`), sin dobles en L en líneas de `1 px` ni píxeles aislados.

### Paso 3: Colores Base, Sombreado y Contorno
- Aplicar colores planos, luego sombrear desde luz *top-left*.
- Aplicar contorno exterior de `1 px` con `outline_cel` (o trazado manual selectivo en `64x64`).
- Usar siempre las herramientas nativas del MCP (`draw_rows`, `read_rows`, `replace_color`, `remap_colors_in_cel_range`); **evitar `run_lua_script` salvo último recurso**.

### Paso 4: Animación Pose a Pose
- **Obligatorio:** invocar `animation_workflow_guide` (`use_case: "character"` o `"idle"`) antes de animar.
- Construir poses clave mediante `copy_frame` -> `erase_region` de las partes que se mueven -> redibujar la nueva pose (nunca pintar un miembro encima del anterior).
- Ajustar el ritmo frame a frame con `set_frame_duration` y etiquetar cada ciclo con `set_tag`.
- Reservar `tween_cel_positions`, `offset_cel_positions` u `oscillate_cel_positions` exclusivamente para objetos rígidos o movimiento secundario (capa, poncho, respiración sutil), nunca como animación principal.

### Paso 5: Quality Gates en Aseprite MCP (tras cada pase)
Ejecutar obligatoriamente antes de dar por cerrado el sprite:
1. **`view_sprite`:** inspeccionar el sprite completo y usar `region="x,y,w,h"` o `frames="1-N"` para revisar detalles y fluidez de poses.
2. **`get_color_stats`:** comprobar que el conteo `unique_colors` y los colores coincidan en todos los frames; si hubo deriva, corregir con `set_palette` + `quantize_to_palette`.
3. **`lint_sprite`:** detectar y corregir píxeles huérfanos y partes desconectadas por coordenada.
4. **`render_onion_skin`, `get_bounds`, `compare_frames`:** verificar estabilidad de línea de piso, volumen y ausencia de *drift* entre frames.
5. **`audit_animation`:** validar que no existan cels faltantes ni errores de estructura de capas.
6. **Previews GIF (`export_animation` / `export_tag`):** si se generan previews visuales para revisión, guardarlos **exclusivamente fuera de `Assets/`** (p. ej. en directorio `scratch` o carpeta temporal ignorada por Git). Nunca commitear GIFs de revisión en el proyecto Unity.

### Paso 6: Importación e Integración en Unity 6 (`com.unity.2d.aseprite`)
- **Ubicación:**
  - Feature vertical: `Assets/Features/<Feature>/Sprites/` o `Assets/Features/<Feature>/Animations/`.
  - Escenarios compartidos: `Assets/Environment/`.
- **Archivo maestro por entidad nueva:** **un único archivo `.aseprite` multi-tag** por entidad (ej. `Segundo.aseprite` con tags `Idle`, `Walk`, `Attack`, `Hurt`, `Death`), sin espacios ni acentos en el nombre. Mantener archivos legacy existentes sin renombrar salvo tarea dedicada con preservación de `.meta`.
- **Importación directa (sin exportar PNG+JSON intermedios):** Unity importa el `.aseprite` nativamente mediante `com.unity.2d.aseprite`. Verificar en el Inspector del importer:
  - `File Import Mode`: `Animated Sprite` (o `Sprite Sheet` para tiles/estáticos).
  - `Layer Import Mode`: `Merge Frame`.
  - `Default Pivot Alignment`: `Bottom Center` (`7`).
  - `Generate Animation Clips`: `On` (para entidades animadas).
  - `Filter Mode`: `Point (no filter)` (`0`).
  - `Compression`: `None` (`0`).
  - `Generate Mip Maps`: `Off` (`0`).
  - `Pixels Per Unit`: valor uniforme definido por la Sección 2.
- **Vínculo en Unity:** Conectar los clips generados en el `AnimatorController` de la feature, validar el prefab con `localScale = (1, 1, 1)` (o la regla vigente de la spec) y conservar siempre el par `<archivo>.aseprite` + `<archivo>.aseprite.meta` sincronizado en Git.

---

## 5. Plantilla de "Sprite & Animation Brief" (para `design.md`)

```markdown
### Asset & Animation Contract: <Entidad / Prop>
- **Archivo destino:** `Assets/Features/<Feature>/Sprites/<Entidad>.aseprite`
- **Lienzo y proporción:** `<W>x<H> px` (referencia: Juancito ~52 px en `64x64`; densidad 1:1, mirando a `+X`)
- **PPU / Escala en Prefab:** PPU `<valor>` | `Transform.localScale = (1, 1, 1)` | Volteo por `SpriteRenderer.flipX`
- **Pivote:** `Bottom Center` (`{x: 0.5, y: 0}`)
- **Paleta (N colores máx.):**
  - Material 1 (`<nombre>`): `<#hex1, #hex2, #hex3>`
  - Contorno (`1 px`): `<#hex>`
- **Tags y Timings:**
  - `Idle`: frames `1-4` (`220 ms`, loop/pingpong)
  - `Walk`: frames `5-10` (`120 ms`, loop)
  - `Attack`: frames `11-15` (`150, 60, 60, 100, 120 ms`, once) — frame activo de hitbox: `13`
- **Parámetros de Animator:** `<Bool/Trigger esperados por los scripts>`
```

---

## 6. Checklist de Quality Gate & Auditoría de Densidad de Píxeles

### Checklist de Revisión (`REVIEW`)
- [ ] **Densidad uniforme (Cero Mixels):** `lossyScale / PPU` idéntico al estándar; `Transform.localScale = (1, 1, 1)` en el prefab; sin proporciones forzadas por Transform.
- [ ] **Oficio Pixel Art:** silueta clara a `1x`, luz *top-left* sin *pillow shading*, contorno consistente `1 px`, sin halos semitransparentes.
- [ ] **Quality Gates MCP:** `view_sprite`, `get_color_stats` (sin colores extraños entre frames), `lint_sprite` (sin píxeles sueltos), `audit_animation` (sin cels vacíos/rotos).
- [ ] **Unity Importer:** `Filter Mode = Point`, `Compression = None`, `MipMaps = Off`, pivote `Bottom Center`, archivo `.aseprite` y `.meta` presentes; cero GIFs temporales en `Assets/`.

### Comandos de Auditoría (PowerShell 5.1 — Solo Lectura)

Verificar `spritePixelsToUnits` y `filterMode` en todos los `.meta` de sprites bajo `Assets\Features` y `Assets\Environment` (`filterMode: 0` = Point; `1` = Bilinear; `2` = Trilinear):

```powershell
Get-ChildItem -Path "Assets\Features","Assets\Environment" -Recurse -Include "*.ase.meta","*.aseprite.meta","*.png.meta" | ForEach-Object {
    $m = Select-String -Path $_.FullName -Pattern "spritePixelsToUnits:|filterMode:"
    [PSCustomObject]@{
        File    = $_.FullName.Replace((Get-Location).Path + "\", "")
        Metrics = ($m.Line.Trim() -join " | ")
    }
} | Format-Table -AutoSize -Wrap
```

Detectar escalas distintas de `1` en los `.prefab` bajo `Assets\Features`:

```powershell
Get-ChildItem -Path "Assets\Features" -Recurse -Include "*.prefab" | ForEach-Object {
    $raw = Get-Content $_.FullName -Raw
    $issues = @()
    foreach ($m in [regex]::Matches($raw, 'm_LocalScale:\s*\{x:\s*([^,]+),\s*y:\s*([^,]+),\s*z:\s*([^}]+)\}')) {
        if ($m.Groups[1].Value.Trim() -ne '1' -or $m.Groups[2].Value.Trim() -ne '1' -or $m.Groups[3].Value.Trim() -ne '1') {
            $issues += "m_LocalScale: ($($m.Groups[1].Value.Trim()), $($m.Groups[2].Value.Trim()), $($m.Groups[3].Value.Trim()))"
        }
    }
    foreach ($m in [regex]::Matches($raw, 'propertyPath:\s*m_LocalScale\.(x|y|z)\r?\n\s*value:\s*([^\r\n]+)')) {
        if ($m.Groups[2].Value.Trim() -ne '1') {
            $issues += "m_LocalScale.$($m.Groups[1].Value): $($m.Groups[2].Value.Trim())"
        }
    }
    if ($issues.Count -gt 0) {
        [PSCustomObject]@{
            Prefab = $_.FullName.Replace((Get-Location).Path + "\", "")
            Scales = ($issues -join "; ")
        }
    }
} | Format-Table -AutoSize -Wrap
```
