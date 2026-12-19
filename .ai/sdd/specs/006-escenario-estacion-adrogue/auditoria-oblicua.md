# Auditoría Oblicua 2.5D y Quality Gates — `006-escenario-estacion-adrogue`

> Fecha: 2026-12-18  
> Estándar: `.ai/steering/art-pipeline.md` (§3.1, §4 Paso 5–6) + `/beatemup-oblique-tilesets` (§6)  
> Spec: `@spec.md` (`Status: Approved`)

---

## 1. Nota de Trazabilidad Geométrica (`D-003` / `D-004` / `D-005`)

- La proyección aprobada muestra **`Front` (`1:1`) + `Top` (`0.5x`) + `Right Side`** bajo luz fija *top-left* (`Top > Front > Side`).
- Para que la cara lateral derecha sea geométricamente visible en proyección oblicua paralela (`1:1`), los trazos de profundidad retroceden en diagonal `/` con vector **`(dx = +1, dy = -1)`** (hacia arriba-derecha en pantalla; equivalente a avanzar hacia abajo-izquierda).
- Todas las familias de la escena comparten exactamente esta pendiente `1:1` (`(x + y) % 16`) y factor de compresión `0.5x` (`16 px` reales = `8 px` en caras superiores/suelo).

---

## 2. Checklist de Auditoría Oblicua (`/beatemup-oblique-tilesets` §6)

| Criterio | Estado | Evidencia por archivo y coordenadas |
|---|---|---|
| **Piso plano sin líneas de profundidad oblicuas** | **PASS** | `EstacionAdrogue_Tileset.aseprite` fila `4` (`y=64..79`, `x=0..63`, `_22.._25`): grilla oblicua `1:1` (`(x+y+2)%16==0`) + junta horizontal `0.5x` cada `8 px` (`y=71, 79`), variantes de desgaste (`c1`, `c2`), AO bajo zócalo (`c3`, `y=64..66`) y **0 píxeles** de `#111114` (`NFR-003`). |
| **Volúmenes sin cara superior/lateral** | **PASS** | `Estacion_Boleteria.aseprite` (`Top` techo `y=1..9`, `Right Side` `x=86..93`); `Estacion_Refugio.aseprite` (`Top` travesaño `y=4..7`, `Top` asiento `y=45..50`, `Right Side` `x=57..61`); `Estacion_CartelAdrogue.aseprite` (`Top` `y=3..5`, `Right Side` `x=59..61`); tileset filas `2, 5, 7` (vigas, columnas, capitel, borde de andén, muro lateral extruido `c3` `x=48..63, y=112..127`). |
| **Inconsistencia de ángulo entre props** | **PASS** | `Estacion_Tacho.aseprite` (`16×32`) redibujado con elipse superior comprimida `0.5x` (`y=8..11`, apertura interior `2 px`) y nervadura curva en `y=19..20`; comparte exactamente el mismo ángulo que asiento de `Refugio`, techo de `Boleteria` y labio de andén. |
| **Falta de sombra de contacto (AO)** | **PASS** | `Estacion_Boleteria` (`y=110..111` + base lateral `/`), `Estacion_Refugio` (`y=62..63` + base lateral `/`), `Estacion_Tacho` (`y=30..31`), `Estacion_CartelAdrogue` (`y=46..47` en ambos postes), tileset `_15` base columna (`y=46..47`), `_21` pared↔piso (`y=61..62`), `_25` piso bajo zócalo (`y=64..66`), `_34.._37` base de muro (`y=126..127`). |
| **Techo/alero sin profundidad ni vigas en ángulo** | **PASS** | Tileset filas `0–1` (`y=0..31`, `x=0..95`, `_0.._11`): chapa acanalada en pendiente `1:1` (`/`), alero con labio superior iluminado (`y=22..23`), frente (`y=25..27`), sombra inferior (`y=28..29`) y vigas/cabriadas retrocediendo en `1:1` (`c4..c5`, `x=64..95, y=26..31`). |

---

## 3. Resultados de Quality Gates Aseprite MCP

| Asset | Dimensiones / Color Mode | `get_color_stats` | `lint_sprite` | `get_bounds` | Lectura `1x` (`view_sprite`) |
|---|---|---|---|---|---|
| `EstacionAdrogue_Tileset.aseprite` | `256×128` / `rgb` (`Layer 1`) | `16` colores exactos (`extra=0`, `8915` px opacos) | `detached=0`, `lone=0`, `orphan=4` *(puntas de durmientes/balasto en borde de tile r6)* | N/A (atlas `16×16` modular) | **PASS** |
| `Estacion_Boleteria.aseprite` | `96×112` / `rgb` (`Boleteria`) | `12` colores (`10265` px opacos) | `detached=0`, `lone=0`, `orphan=0` | `x=0, y=1, w=94, h=111` (apoya en `y=111`) | **PASS** |
| `Estacion_Refugio.aseprite` | `64×64` / `rgb` (`Refugio`) | `8` colores (`2873` px opacos) | `detached=0`, `lone=0`, `orphan=0` | `x=1, y=3, w=62, h=61` (apoya en `y=63`) | **PASS** |
| `Estacion_Tacho.aseprite` | `16×32` / `rgb` (`Layer 1`) | `6` colores (`275` px opacos) | `detached=0`, `lone=0`, `orphan=0` | `x=2, y=8, w=13, h=24` (apoya en `y=31`) | **PASS** |
| `Estacion_CartelAdrogue.aseprite` | `64×48` / `rgb` (`Layer 1`) | `9` colores (`1448` px opacos) | `detached=0`, `lone=0`, `orphan=0` | `x=2, y=3, w=60, h=45` (apoya en `y=47`) | **PASS** |

---

## 4. Seam Test + Mock `480×270`

- **Seam Test (`scratch/006_estacion_oblicua/verify/seam_test_sheet.png`):** repetición horizontal `4×` de chapa (`r0`), alero (`r1`), viga (`r2`), malla (`r3`), piso (`r4 c0..c2`), borde de andén (`r5`), vías (`r6 c2`) y muro (`r7 c1`) sin cortes ni saltos de fase módulo `16`.
- **Mock `480×270` (`scratch/006_estacion_oblicua/verify/mock_480x270.png` y `mock_960x540_ref.png`):** composición nativa `1:1` de todos los elementos junto a caja de referencia de `54 px` (altura útil de Juancito). Separación figura-fondo clara, ángulo `0.5x` uniforme y lectura nítida sin escalados.
- **Reconciliación `D-006` (`Cartel_Estacion.prefab`):** `Estacion_CartelAdrogue.aseprite` + `.meta` (`PPU=16`, `Point`, `Bottom Center`) creados. `Cartel_Estacion.prefab` y `adrogué.ase` se conservan intactos hasta re-vincular o reemplazar la instancia en `Nivel_01_Estacion_Adrogue.unity` dentro de Unity Editor (`T6`).
