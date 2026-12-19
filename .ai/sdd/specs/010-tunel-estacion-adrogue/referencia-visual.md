# Documento de referencia visual — Túnel Peatonal de Adrogué (subnivel 01-02)

> Spec: @spec.md · Estado: referencia activa (2026-12-18)
> Imagen principal: @reference-tunel-sidescroller.png (`2720×1530`, 16:9, PNG)
> Foto de materialidad: @reference-tunel-adrogue.png (foto real aportada por el equipo; su cámara en perspectiva **no** se usa)

## 1. Propósito

Fijar la dirección de arte y el encuadre del subnivel 01-02 para redibujar el tileset y los props del túnel. La imagen principal es **side-scroller lateral plano (elevación 2D, sin punto de fuga)** — el mismo lenguaje de bandas horizontales del escenario de la estación (`006`) —, no una vista desde arriba ni en primera persona. La foto real queda solo como fuente de materiales.

Es una referencia de dirección de arte, **no** un asset final: no se copia píxel a píxel; se rebanada y traduce a tiles `16×16` con la paleta de §3.4 del spec.

## 2. Origen (trazabilidad)

- **Generada con Stable Diffusion (texto a imagen)** por el equipo el `2026-12-18`.
- **Prompt principal usado:**

```text
2D side-scrolling beat 'em up video game stage background, flat side-on lateral view, orthographic elevation, camera at character eye level, corridor running horizontally left to right, everything parallel to the picture plane, no perspective, no vanishing point. Retro pixel art, 16-bit, crisp 1px pixels, hard edges, no anti-aliasing, clean 1px outlines, limited 16-color palette, top-left lighting. Inside the pedestrian railway underpass tunnel of Adrogué train station, Argentina, at night. Stacked horizontal bands from top to bottom: a barrel-vaulted ceiling band of pale cream plaster with a dark metal channel and a row of fluorescent tube lights; a middle band of off-white plaster wall with worn patches and red-and-black graffiti tags, a tall black-painted dado band along the base of the wall with a dark pipe conduit; a bottom band of flat grey worn concrete walkable floor with a rectangular metal drain grate. At one end of the corridor, a staircase in profile with dark treads, bright yellow anti-slip nosing stripes and black tubular metal handrails; at the other end, an open bright tunnel mouth. Repeating modular horizontal tile bands, seamless side-scroller level layout, empty scene, no characters, no readable text, no logos, pixelated nearest-neighbor rendering, dithering, low-resolution 480x270 upscaled, Streets of Rage / Final Fight / Castle Crashers stage background style. 16:9 wide composition.
```

- **Negative prompt:**

```text
top-down, bird's eye view, isometric, one-point perspective, vanishing point, converging lines, fisheye, 3d render, photorealistic, depth of field, angled camera, diagonal corridor, tilted view, camera above, camera looking down, characters, people, animals, blur, anti-aliasing, soft gradients, text, watermark, logo, noise, high detail, modern UI
```

## 3. Lectura de la imagen

### 3.1 Encuadre

- Vista lateral plana tipo *beat 'em up*; el corredor corre de izquierda a derecha; las bandas son horizontales y paralelas al plano de la imagen.
- La **banda de piso caminable** es la franja inferior (~20 % de la altura). El muro actúa de fondo y el techo abovedado cierra por arriba.
- La bóveda se insinúa con **nervaduras curvas** (arcos) y grietas; es un recurso de lectura, no una perspectiva real.

### 3.2 Bandas (de arriba a abajo, % aproximado de la altura)

| Banda | % alto | Qué muestra | Traducción al atlas (§3.3) |
|---|---|---|---|
| Techo abovedado | 0–17 % | yeso crema con nervaduras curvas, grietas y sombreado con dither | filas `0–1` (base bóveda + nervios) |
| Canal metálico + luminarias | ~14–22 % | bandeja metálica oscura con soportes verticales; 4 tubos fluorescentes lineales colgando con halo frío | fila `1` (canaleta) + fila `7` (luminarias) |
| Muro de yeso | ~21–61 % | yeso gastado, manchas, grietas; graffitis rojos y negros; 2–3 cañerías horizontales con abrazaderas | fila `2` (yeso) + fila `3` (grafiti, cañería) |
| Zócalo | ~61–77 % | banda ancha azul-gris oscura, borde superior irregular, manchas, cañería baja | fila `3` (dado / dado_top) |
| Base / sombra | ~77–80 % | espesor y sombra de contacto | fila `4` (sombra) o borde del dado |
| Piso | ~80–100 % | losas de hormigón gris con juntas, manchas; rejilla metálica a la izquierda-centro | fila `4` (hormigón, junta, rejilla) |

### 3.3 Elementos laterales

- **Escalera (izquierda, ~0–17 % ancho):** peldaños oscuros con nariz antideslizante amarilla y baranda de tubo negra; sube hacia la izquierda.
- **Boca iluminada (derecha, ~87–100 % ancho):** arco luminoso cálido (crema-amarillo) con derrame de luz sobre piso y pared; cañería vertical junto al marco.
- **Rejilla de desagüe:** rectángulo metálico en el piso, a la izquierda del centro; barras verticales oscuras con marco claro.

### 3.4 Materiales y paleta observada (muestras, no contrato)

| Zona | Promedio |
|---|---|
| Bóveda alta | `#ada386` |
| Bóveda media | `#9b9179` |
| Muro yeso | `#96907e` |
| Zócalo | `#303030` |
| Piso | `#7d7e76` |
| Boca cálida | `#e9dcb4` |
| Escalera / sombra | `#2a2a28` |
| Metal | `#2d2d2c` |

Buckets más frecuentes: `#d8d8b8`, `#888878`, `#b8a888`, `#d8c8a8`, `#383838`, `#282828`, `#a89878`, `#686868`, `#989878`, `#b8a898`, `#f8f8d8`, `#c8c8a8`, `#787878`. Rojos de grafiti: `#a85858`, `#a86858`. Amarillos: `#c8a848`, `#b89848`.

> **Contrato vigente:** la paleta del kit sigue siendo la de §3.4 del spec (16 colores exactos). Esta imagen aporta matices para reajustar hex **si el equipo lo aprueba**: yeso más beige/cálido, dado azul-gris y una luz de boca crema-amarilla.

### 3.5 Jerarquía de luz

- Fuente principal: los 4 tubos fluorescentes colgantes (luz fría blanco-azulada) + ambiente cálido del yeso.
- La **boca derecha** aporta un gradiente cálido crema-amarillo que baña el piso y el borde del muro.
- Sombras: esquina superior izquierda de la bóveda, bajo el canal, bajo el zócalo y en los peldaños.
- La imagen usa dither ordenado en las gradaciones; a `16×16` eso se simplifica a 2–3 tonos por material.
- Respeta la regla del pipeline: luz key desde arriba (equivalente al *top-left* del proyecto).

## 4. Mapeo al kit a redibujar

| Fila del atlas | En la imagen |
|---|---|
| 0–1 bóveda / canaleta | techo crema con nervaduras + bandeja metálica y soportes |
| 2 muro yeso | yeso viejo con grietas, manchas y desprendimientos |
| 3 zócalo + grafiti + cañería | dado oscuro, tags rojos/negros, caños horizontales y abrazaderas |
| 4 piso hormigón | losas con juntas, manchas, rejilla |
| 5 escalones banda amarilla | escalera izquierda: huella oscura + nariz amarilla |
| 6 barandas | baranda de tubo negra de la escalera / borde |
| 7 luminarias | 4 tubos fluorescentes con halo frío + perfiles del canal |
| 8 cartelería | **no aparece** en la imagen: se mantiene el set propio del spec (panel, flecha, placa, «ANDEN»/«SALIDA») |
| 9 bocas / transiciones | arco luminoso cálido de la derecha y sombra de acceso |

Props: `Tunel_Baranda` (baranda de escalera), `Tunel_Luminaria` (tubo + halo), `Tunel_Rejilla` (rejilla de piso), `Tunel_CartelAnden` (propio, no en la imagen), `Tunel_Graffiti` (grafiti original, no copiar los tags de la imagen).

## 5. Qué se toma y qué no

- **Tomar:** encuadre lateral plano, bandas horizontales, proporciones de bandas, materiales, paleta, jerarquía de luz, los elementos (nervaduras, canal + 4 luminarias, cañerías con abrazaderas, dado oscuro, losas + rejilla, escalera con banda amarilla y baranda negra, boca cálida).
- **No copiar:** los graffitis/textos literales de la imagen (deben ser propios, `P-006`), la resolución exacta ni el dither fino (se traduce a `16×16` / 2–3 tonos); la imagen es un keyframe de referencia, no un tile sheet.
- **No hay logos ni personajes** en la imagen: mantener el escenario vacío.

## 6. Uso rápido (checklist para redibujar T1/T2)

1. Mirar las bandas de §3.2 y fijar la altura de cada una en tiles `16×16` (encaje: bóveda 2, yeso 3, zócalo 2, piso 4, sombra 1 → 192 px dentro de 480×270).
2. Cortar los elementos: nervadura de bóveda, canal + soporte, luminaria de 32 px, cañería con abrazadera, dado con borde irregular, losa con junta, rejilla 32×16, peldaño con nariz amarilla, baranda, boca/arco.
3. Recolorear con la paleta de §3.4 (≤16 colores) y resolver la lectura a `1x` (silueta y contraste antes que detalle).
4. Respetar luz arriba-izquierda, contorno de 1 px, sin AA ni semitransparencias con color.
5. Pasar Quality Gates (`view_sprite`, `get_color_stats`, `lint_sprite`), seam test 4× y mock 480×270.
6. Contrastar el resultado contra esta imagen: ¿se lee como el mismo túnel a `1x`?

## 7. Diferencias con el spec que podrían pedir ajuste

- La bóveda de la referencia tiene **nervaduras curvas** más marcadas que la descripción textual de §3.3 → conviene reforzar el tile de nervadura.
- La referencia muestra **4 luminarias** por ancho de pantalla → en atlas: un módulo `32×16` repetido cada ~8 tiles.
- La **boca** es un arco de ~2–3 tiles de ancho con luz cálida; §3.3 la describía como tile de boca → puede necesitar 2–3 tiles de ancho.
- La paleta se mantiene en 16 colores; los hex propuestos en §3.4 quedan sujetos a aprobación si se quiere acercar al beige cálido de la imagen.
- **Cartelería (fila 8):** la referencia no la muestra; se conserva la propuesta propia del spec.
