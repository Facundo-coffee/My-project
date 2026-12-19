# Mapa de Tiles, Setpieces y Guía de Capas — Túnel Peatonal de Adrogué (Subnivel 01-02 · v8)

> Spec: [spec.md](file:///c:/Users/facun/source/repos/repos%20diplo-2026/Juanchi/.ai/sdd/specs/010-tunel-estacion-adrogue/spec.md)
> Skill 2.5D (§5 Tileset vs. Setpieces): [beatemup-oblique-tilesets/SKILL.md](file:///C:/Users/facun/.agents/skills/beatemup-oblique-tilesets/SKILL.md)
> Atlas: [EstacionAdrogue_Tunel_Tileset.aseprite](file:///c:/Users/facun/source/repos/repos%20diplo-2026/Juanchi/Assets/Environment/EstacionAdrogue/Tunel/EstacionAdrogue_Tunel_Tileset.aseprite) (`256×160 px`, grilla `16×16`, `58` tiles repetibles `_0.._57`)

---

## 1. Tileset Modular Simple (`EstacionAdrogue_Tunel_Tileset.aseprite`)

Siguiendo la **Regla de Oro (§5)** del skill `beatemup-oblique-tilesets`, el tileset contiene **únicamente superficies repetibles simples** (`58` tiles `_0.._57` en `9` filas, cero escaleras ni arcos diagonales tileados).

### Fila 0 (`y = 0–15`) — Bóveda repetible (`6` tiles `_0.._5`)
| Col | Índice | Nombre lógico | Repetible H | Uso |
|---|---|---|---|---|
| 0 | `_0` | `boveda_clave_t` | Sí | Clave superior `#3A3D42` → `#B9B4A8` |
| 1 | `_1` | `boveda_media_y` | Sí | Banda media `#B9B4A8` → `#D8D2C5` |
| 2 | `_2` | `boveda_baja_w` | Sí | Panza baja `#EFEADF` |
| 3 | `_3` | `boveda_reflejo_h` | Sí | `#EFEADF` con reflejo frío `#DCE4E0` |
| 4 | `_4` | `boveda_cornisa` | Sí | Moldura cornisa bóveda ↔ muro |
| 5 | `_5` | `boveda_sombra_ext` | Sí | Rampa de sombra vertical limpia |

### Fila 1 (`y = 16–31`) — Bóveda lateral + canaleta (`8` tiles `_6.._13`)
| Col | Índice | Nombre lógico | Uso |
|---|---|---|---|
| 0 | `_6` | `boveda_lat_y` | Transición `#D8D2C5` → `#EFEADF` |
| 1 | `_7` | `boveda_lat_p` | Transición `#B9B4A8` → `#D8D2C5` |
| 2 | `_8` | `canaleta_tramo_a` | Bandeja metálica continua (transparente) |
| 3 | `_9` | `canaleta_tramo_b` | Bandeja con placa de unión abulonada |
| 4 | `_10` | `canaleta_soporte_techo` | Tensor vertical anclado al techo |
| 5 | `_11` | `canaleta_soporte_lum` | Bandeja con grapas para luminarias |
| 6 | `_12` | `canaleta_union_izq` | Tapa izquierda |
| 7 | `_13` | `canaleta_union_der` | Tapa derecha |

### Fila 2 (`y = 32–47`) — Muro yeso blanco (`6` tiles `_14.._19`)
| Col | Índice | Nombre lógico | Uso |
|---|---|---|---|
| 0 | `_14` | `muro_yeso_a` | Yeso plano `#EFEADF` |
| 1 | `_15` | `muro_yeso_b` | Yeso con sombra sup. `#D8D2C5` |
| 2 | `_16` | `muro_yeso_c` | Junta horizontal de yeso |
| 3 | `_17` | `muro_yeso_humedad` | Mancha limpia contigua sin dithering |
| 4 | `_18` | `muro_yeso_top` | AO `2 px` bajo cornisa |
| 5 | `_19` | `muro_yeso_junta` | Junta de dilatación vertical |

### Fila 3 (`y = 48–63`) — Zócalo negro + cañería (`9` tiles `_20.._28`)
| Col | Índice | Nombre lógico | Uso |
|---|---|---|---|
| 0 | `_20` | `zocalo_dado_a` | Dado sólido `#231F1E` |
| 1 | `_21` | `zocalo_dado_b` | Dado con bisel inferior `#111114` |
| 2 | `_22` | `zocalo_dado_c` | Dado con roce `#2E3236` |
| 3 | `_23` | `zocalo_linea_divisoria` | Transición yeso ↔ `#111114` ↔ zócalo |
| 4 | `_24` | `zocalo_divisoria_ao` | Transición con sombra AO `#D8D2C5` |
| 5 | `_25` | `caneria_horiz_a` | Caño horizontal sobre yeso (transparente) |
| 6 | `_26` | `caneria_horiz_zocalo` | Caño horizontal sobre zócalo (transparente) |
| 7 | `_27` | `caneria_soporte` | Caño con abrazadera metálica |
| 8 | `_28` | `caneria_vertical` | Bajada vertical de cañería |

### Fila 4 (`y = 64–79`) — Piso hormigón limpio (`9` tiles `_29.._37`)
| Col | Índice | Nombre lógico | Uso |
|---|---|---|---|
| 0 | `_29` | `piso_base_s` | Piso plano `#556177` (sin dithering ni contornos negros) |
| 1 | `_30` | `piso_junta_horiz` | Junta horizontal sutil `#6E7378` |
| 2 | `_31` | `piso_junta_vert` | Junta de fuga vertical sutil `#6E7378` |
| 3 | `_32` | `piso_junta_cruz` | Cruce V+H `#6E7378` |
| 4 | `_33` | `piso_sombra_zocalo_a` | AO bajo zócalo (`3 px`) |
| 5 | `_34` | `piso_sombra_zocalo_b` | AO bajo zócalo + junta vertical |
| 6 | `_35` | `piso_sutil_desgaste` | Parche sutil limpio sin ruido |
| 7 | `_36` | `piso_borde_anden` | Borde frontal primer plano |
| 8 | `_37` | `piso_frente_oscuro` | Base oscura primer plano |

### Fila 5 (`y = 80–95`) — Barandas rectas (`4` tiles `_38.._41`)
`baranda_poste` (`_38`), `baranda_horiz` (`_39`), `baranda_remate_izq` (`_40`), `baranda_remate_der` (`_41`).

### Fila 6 (`y = 96–111`) — Luminarias modulares (`5` tiles `_42.._46`)
`luminaria_enc_izq` (`_42`), `luminaria_enc_centro` (`_43`), `luminaria_enc_der` (`_44`), `luminaria_apagada` (`_45`), `luminaria_halo` (`_46`).

### Fila 7 (`y = 112–127`) — Cartelería frontal modular (`6` tiles `_47.._52`)
`cartel_panel_vacio` (`_47`), `cartel_flecha_der` (`_48`), `cartel_flecha_izq` (`_49`), `cartel_anden_txt` (`_50`), `cartel_salida_txt` (`_51`), `cartel_placa_num` (`_52`).

### Fila 8 (`y = 128–143`) — Transiciones rectas (`5` tiles `_53.._57`)
`transicion_muro_boveda` (`_53`), `transicion_pilastra_muro` (`_54`), `transicion_base_pilastra` (`_55`), `transicion_umbral_piso` (`_56`), `transicion_sombra_acceso` (`_57`).

---

## 2. Setpieces Continuos `1:1` (`Assets/Environment/EstacionAdrogue/Tunel/Setpieces/`)

En lugar de tilear diagonales complejas, las escaleras 2.5D y los arcos abovedados son sprites continuos `1:1` (`PPU = 16`, `Point`, `Compression = None`, `MipMaps = Off`, pivote `Bottom Center`, `localScale = (1, 1, 1)`):

| Archivo | Lienzo | Pivote | Layer / Order | Contenido |
|---|---|---|---|---|
| [Tunel_Setpiece_EscaleraIzq.aseprite](file:///c:/Users/facun/source/repos/repos%20diplo-2026/Juanchi/Assets/Environment/EstacionAdrogue/Tunel/Setpieces/Tunel_Setpiece_EscaleraIzq.aseprite) | `144×112` | Bottom Center | `Setpieces_Tunel` (`-15`) | Escalera izq. completa (`bajada +X`), rellano superior, baranda `1:2` y AO |
| [Tunel_Setpiece_EscaleraDer.aseprite](file:///c:/Users/facun/source/repos/repos%20diplo-2026/Juanchi/Assets/Environment/EstacionAdrogue/Tunel/Setpieces/Tunel_Setpiece_EscaleraDer.aseprite) | `176×112` | Bottom Center | `Setpieces_Tunel` (`-15`) | Escalera der. completa (`subida +X`), contrahuellas izquierdas cerradas, baranda y AO |
| [Tunel_Setpiece_ArcoBoveda.aseprite](file:///c:/Users/facun/source/repos/repos%20diplo-2026/Juanchi/Assets/Environment/EstacionAdrogue/Tunel/Setpieces/Tunel_Setpiece_ArcoBoveda.aseprite) | `48×80` | Bottom Center | `Setpieces_Tunel` (`-25`) | Nervio continuo de bóveda curvado hacia `+X` (repetible como overlay libre sobre el techo) |

---

## 3. Props `1:1` (`Assets/Environment/EstacionAdrogue/Tunel/Props/`)

| Archivo | Lienzo | Pivote | Order sugerido | Uso en escena |
|---|---|---|---|---|
| [Tunel_Baranda.aseprite](file:///c:/Users/facun/source/repos/repos%20diplo-2026/Juanchi/Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_Baranda.aseprite) | `48×32` | Bottom Center | `+5` / `-12` | Módulo recto estructural de pasamanos doble |
| [Tunel_Luminaria.aseprite](file:///c:/Users/facun/source/repos/repos%20diplo-2026/Juanchi/Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_Luminaria.aseprite) | `32×16` | Bottom Center | `-8` | Tubo fluorescente con tensores y halo sólido `#DCE4E0` |
| [Tunel_Rejilla.aseprite](file:///c:/Users/facun/source/repos/repos%20diplo-2026/Juanchi/Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_Rejilla.aseprite) | `32×16` | Bottom Center | `-18` | Rejilla oblicua `1:1` sobre piso `#556177` |
| [Tunel_CartelAnden.aseprite](file:///c:/Users/facun/source/repos/repos%20diplo-2026/Juanchi/Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_CartelAnden.aseprite) | `64×32` | Bottom Center | `-10` | Cartel `ANDEN 1 >` (`Top + Left + Front` coherente) |
| [Tunel_Graffiti.aseprite](file:///c:/Users/facun/source/repos/repos%20diplo-2026/Juanchi/Assets/Environment/EstacionAdrogue/Tunel/Props/Tunel_Graffiti.aseprite) | `48×32` | Bottom Center | `-25` | Grafiti original limpio (solo sobre yeso) |

---

## 4. Guía de Armado en Unity (`Nivel_01_Tunel.unity`)

La escena de ejemplo generada por [Nivel01TunelSceneBuilder.cs](file:///c:/Users/facun/source/repos/repos%20diplo-2026/Juanchi/Assets/Editor/Nivel01TunelSceneBuilder.cs) muestra esta separación limpia:
- `Grid` (`1×1`):
  - `Tilemap_Fondo` (`-30`): bandas rectas de bóveda, muro yeso y zócalo negro.
  - `Tilemap_Piso` (`-20`): piso `#556177` con juntas H/V, AO bajo zócalo y borde frontal.
  - `Tilemap_Estructura` (`-10`): bandeja metálica y cañerías continuas.
- `Setpieces_Tunel`: instancias `1:1` de `Tunel_Setpiece_ArcoBoveda` (`-25`), `Tunel_Setpiece_EscaleraIzq` (`-15`) y `Tunel_Setpiece_EscaleraDer` (`-15`).
- `Props_Tunel`: instancias `1:1` de luminarias (`-8`), cartel (`-10`), rejilla (`-18`), grafiti (`-25`) y baranda (`+5`).
