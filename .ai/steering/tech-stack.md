# Tech Stack Steering: Juancito de Adrogué

## Runtime / Platform

- **Motor de Desarrollo:** Unity 6 (`6000.5.9f1`).
- **Lenguaje de Programación:** C# (.NET Standard / Unity Mono Runtime).
- **Plataforma Objetivo:** PC (Windows Standalone x64), con objetivo de rendimiento fluido y estable en computadoras de gama media.
- **Control de Versiones:** Git con repositorio alojado en GitHub y configuración `.gitignore` específica para Unity (`Library/`, `Temp/`, `Logs/`, `UserSettings/` excluidas).

## Packages & Librerías Clave

- **Render Pipeline:** Universal Render Pipeline (URP `17.6.0`).
- **Sistema de Entrada:** Unity Input System (`com.unity.inputsystem` `1.20.0`) con soporte para teclado y mouse.
- **Cámara & Composición:** Cinemachine (`com.unity.cinemachine` `3.1.7`) para seguimiento lateral 2D.
- **2D & Sprites:**
  - 2D Animation (`com.unity.2d.animation` `15.1.0`).
  - 2D Aseprite Importer (`com.unity.2d.aseprite` `5.0.3`) para importación directa de archivos `.ase`/`.aseprite` (generando Sprite Atlas y Animation Clips sin exportaciones PNG+JSON intermedias).
  - 2D Tilemap & Extras (`com.unity.2d.tilemap` `1.0.0`, `com.unity.2d.tilemap.extras` `8.0.3`).
  - 2D SpriteShape (`com.unity.2d.spriteshape` `15.0.3`).
- **UI & Tipografía:** TextMesh Pro (`com.unity.ugui` `2.5.0` y `TextMesh Pro`) para textos tipográficos y UI en pantalla.
- **Audio:** Unity AudioMixer con buses enrutados (`Master`, `Musica`, `SFX`) y persistencia vía `AudioManager`.
- **IA y Comportamientos:** Unity Behavior (`com.unity.behavior` `1.0.17`) para Behavior Graphs y acciones/condiciones atómicas reutilizables de enemigos.
- **Pruebas:** Unity Test Framework (`com.unity.test-framework` `1.7.0`) y validadores PlayMode locales.

### Herramientas de Producción de Arte (MCP & Skills)

- **Servidor MCP `aseprite` + Skill `/pixel-art-sprites`:** Flujo asistido para diseño, edición píxel a píxel, gestión de paletas/tags, animación pose-a-pose y auditoría (`view_sprite`, `get_color_stats`, `lint_sprite`, `audit_animation`). Ver detalle operativo en `.ai/steering/art-pipeline.md`.

## Testing / Verificación

- **Compilación en Editor:** Unity Editor Console sin errores de compilación (`CS0xxx`) ni advertencias críticas de referencias nulas.
- **Pruebas en PlayMode:** Verificación interactiva de escenas (`MainMenu`, `Nivel_00_Intro`, `Nivel_01`, `Exterior`, `Interiior de CastleForte`, `PruebaProyectiles`, `PruebaAlmaMula`).
- **Física y Colisiones:** Gizmos visuales de depuración en editor (`OnDrawGizmosSelected` para hitboxes circulares y radios de detección).

## Constraints

- **Estándar Gráfico Pixel Art y Densidad de Píxeles Uniforme (Cero Mixels):** Texturas y sprites importados con `Filter Mode: Point (no filter)`, compresión desactivada (`None`), `MipMaps: Off`, pivote `Bottom Center` y PPU global uniforme conforme a `.ai/steering/art-pipeline.md`. Todo sprite jugable debe dibujarse a proporción 1:1 respecto a Juancito (`64x64` px) manteniendo `Transform.localScale = (1, 1, 1)` (volteo horizontal exclusivamente vía `SpriteRenderer.flipX`) y compatibilidad con `Pixel Perfect Camera` (URP 2D).
- **Físicas 2D:** Uso de `Rigidbody2D` con detección cinemática/dinámica según corresponda, sin uso innecesario de físicas 3D.
- **Dependencias Externas:** Mantener dependencias mínimas basadas exclusivamente en paquetes oficiales de Unity Package Manager.
- **Rendimiento y Extensibilidad (PC Gama Media):** Mantener controles precisos, animaciones fluidas y framerate estable en equipos de gama media, con estructura modular que permita incorporar futuros niveles y personajes sin reescribir el núcleo.

## Architectural Decisions

- **Separación de Responsabilidades en Componentes:**
  - El jugador no es un monolito: `Movimiento2D` gestiona la traslación y orientación; `CombateJugador` gestiona ataques y cooldowns; `SaludJugador` gestiona daño, curación y Game Over.
- **Lógica de Daño Reactiva:** Quien recibe el impacto gestiona el daño (`SaludJugador` y `SaludEnemigo`), exponiendo métodos públicos como `RecibirDano(float cantidad)` y `Curar(float cantidad)`.
- **Persistencia de Audio:** `AudioManager` opera como Singleton persistente con `DontDestroyOnLoad` para evitar interrupciones de música entre transiciones de escenas.
- **Diálogos Modulares:** `Dialogo.cs` utiliza eventos desacoplados (`UnityEvent dialogoFinalizado`) para desencadenar el avance de nivel o eventos jugables al concluir el texto.
- **IA Modular con Unity Behavior:** Los comportamientos de enemigos se construyen como acciones y condiciones atómicas reutilizables en `Assets/Features/Enemies/Behavior/`, integradas con `IDamageable` y `LanzadorProyectiles`.

