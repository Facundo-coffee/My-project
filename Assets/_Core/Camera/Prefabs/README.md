# Sistema de Cámaras Pixel-Perfect por Nivel

Guía rápida (**How-To**) para configurar la cámara principal, los límites (`Confiner2D`) y las zonas de combate en cualquier escena nueva del proyecto usando los prefabs de esta carpeta.

---

## Contenido de la carpeta

- **`SistemaCamaraNivel.prefab`**: Rig completo de cámara para un nivel (`DirectorCamaras`, `Main Camera`, `LimiteCamaraPrincipal`, `CamaraPrincipal`, `CamaraCombate_01` y `ZonaCombate_01`).
- **`ZonaCombate.prefab`**: Módulo independiente para agregar arenas de combate adicionales (`ZonaCombate_02`, `ZonaCombate_03`, etc.) en el mismo nivel.

---

## Estándar Pixel-Perfect preconfigurado

Los prefabs ya vienen calibrados con la configuración canónica del proyecto:

| Parámetro | Valor |
| --- | --- |
| Resolución de referencia | `480 × 270` (`16:9`) |
| Assets Pixels Per Unit (`PPU`) | `16` |
| `Orthographic Size` | `8.4375` (`30 × 16.875` unidades de mundo visibles) |
| `Grid Snapping` | `Upscale Render Texture` |
| `Crop Frame` | `Windowbox` |
| `Filter Mode` | `Point` |
| Componentes Cinemachine | `CinemachineCamera`, `CinemachineFollow`, `CinemachineConfiner2D`, `CinemachinePixelPerfect` |

> **Regla importante:** Mantener `Transform.localScale = (1, 1, 1)` en todos los objetos de cámara, colliders de límite y bloqueos. Los tamaños de áreas se ajustan siempre desde **`BoxCollider2D.Size`** y **`BoxCollider2D.Offset`**.

---

## Jerarquía de `SistemaCamaraNivel.prefab`

```text
SistemaCamaraNivel                  [DirectorCamaras]
├── Main Camera                     [Camera, AudioListener, UniversalAdditionalCameraData, CinemachineBrain, PixelPerfectCamera]
├── LimiteCamaraPrincipal           [BoxCollider2D (Is Trigger = true, Size = 60 x 18, Layer = Ignore Raycast)]
├── CamaraPrincipal                 [CinemachineCamera (Priority 20), CinemachineFollow, CinemachineConfiner2D, CinemachinePixelPerfect]
├── CamarasCombate
│   └── CamaraCombate_01            [CinemachineCamera (Priority 0), CinemachineConfiner2D, CinemachinePixelPerfect]
└── ZonasCombate
    └── ZonaCombate_01              [BoxCollider2D (Trigger), ZonaCombate]
        └── Bloqueos                [BloqueoZonaCombate]
            ├── Izquierda           [BoxCollider2D físico, pos (-14.5, 0, 0), Size (1, 18)]
            └── Derecha             [BoxCollider2D físico, pos (14.5, 0, 0), Size (1, 18)]
```

---

## How-To: Configurar una escena nueva paso a paso

### 1. Reemplazar la cámara por defecto
1. Abrí tu escena nueva y **eliminá** la `Main Camera` vacía que crea Unity por defecto (para no duplicar `AudioListener` ni cámaras activas).
2. Arrastrá `Assets/_Core/Camera/Prefabs/SistemaCamaraNivel.prefab` a la raíz de la **Hierarchy** (en posición `(0, 0, 0)`).

### 2. Seguimiento automático de Juancito (`DirectorCamaras`)
`DirectorCamaras` incluye los campos:
- **`Auto Asignar Jugador`** (`true` por defecto)
- **`Tag Jugador`** (`"Player"` por defecto)

Al iniciar la escena (`Start()`), si `CamaraPrincipal` no tiene un `TrackingTarget` asignado manualmente, `DirectorCamaras` busca el `GameObject` con tag `"Player"` y lo enlaza solo.
- Verificá que tu prefab de **Juancito** esté en la escena y tenga el tag **`Player`**.
- Si preferís asignarlo a mano (o seguir otro objeto), arrastralo directamente al campo `Tracking Target` de `CamaraPrincipal` (`CinemachineCamera`).

### 3. Ajustar el Confiner del nivel (`LimiteCamaraPrincipal`)
`LimiteCamaraPrincipal` define el rectángulo del mundo del cual las cámaras no pueden salirse (`CinemachineConfiner2D`).
1. Seleccioná el hijo **`LimiteCamaraPrincipal`**.
2. Dejá `Transform.Scale` en **`(1, 1, 1)`**.
3. Modificá **`BoxCollider2D > Size` y `Offset`** (o usá *Edit Collider* en la vista Scene) para cubrir exactamente el área jugable de tu nivel:
   - **Alto (`Size.y`) mínimo recomendado:** **`≥ 18`** (debe ser mayor o igual a las `16.875` unidades que mide la vista vertical de la cámara; si es menor, `CinemachineConfiner2D` puede clavarse o fallar al confinar).
   - **Ancho (`Size.x`):** todo el recorrido horizontal del nivel (por defecto viene en `60`, equivalente a 2 pantallas de ancho).
   - Mantené **`Is Trigger = true`** y el Layer en **`Ignore Raycast`** para no interferir con colliders o raycasts de gameplay.

### 4. Configurar la primera zona de combate (`ZonaCombate_01` + `CamaraCombate_01`)
1. Posicioná **`CamarasCombate/CamaraCombate_01`** en el centro exacto donde querés que quede fija la cámara durante la pelea (con `Z = -10`).
2. Posicioná **`ZonasCombate/ZonaCombate_01`** en la misma coordenada `(X, Y)` que `CamaraCombate_01` (con `Z = 0`), o donde corresponda al centro de la arena:
   - **`ZonaCombate_01 > BoxCollider2D`** (`Is Trigger = true`): es el gatillo que dispara el combate cuando entra el jugador. Ajustá su `Offset` y `Size` al punto de entrada de la arena.
   - **`Bloqueos/Izquierda` y `Bloqueos/Derecha`**: por defecto están en `x = -14.5` y `x = +14.5` respecto de `ZonaCombate_01` (bordes izquierdo y derecho de la pantalla de `30` unidades de ancho). Ajustalos si tu arena es más angosta o desplazada; no cambies su `Scale`, usá posición y `BoxCollider2D.Size`. Estos muros permanecen desactivados hasta que inicia el combate.
3. En el componente **`ZonaCombate`** de `ZonaCombate_01`:
   - Ya viene conectado a `DirectorCamaras` y `CamaraCombate_01`.
   - Arrastrá todos los enemigos de ese encuentro a la lista **`Enemigos Zona`** (componentes `SaludEnemigo`).
   - Con **`Finalizar Al Morir Todos`** activo, al derrotar al último enemigo se desbloquean las salidas y la cámara vuelve suavemente a `CamaraPrincipal`.

### 5. Agregar más zonas de combate (`ZonaCombate.prefab`)
Si el nivel tiene un segundo o tercer combate:
1. Arrastrá `Assets/_Core/Camera/Prefabs/ZonaCombate.prefab` dentro de `SistemaCamaraNivel/ZonasCombate` y renombralo (por ejemplo `ZonaCombate_02`).
2. Ubicalo en la `(X, Y)` de la nueva arena (su hijo **`CamaraCombate`** ya tiene `Z = -10`, `OrthographicSize = 8.4375` y `CinemachinePixelPerfect`).
3. **(Opcional)** Si querés que `CamaraCombate` también respete los bordes del nivel, arrastrá `LimiteCamaraPrincipal` al campo **`Bounding Shape 2D`** de su componente `CinemachineConfiner2D`.
4. En el componente **`ZonaCombate`** de la raíz:
   - Podés dejar `Director Camaras` vacío: en `Awake()` busca automáticamente el `DirectorCamaras` de la escena.
   - Cargá los `SaludEnemigo` de esa arena en **`Enemigos Zona`**.

---

## Solución rápida de problemas

- **La cámara no sigue a Juancito en Play:**
  - Revisá que Juancito tenga el tag **`Player`** y que haya una sola `Main Camera` con `CinemachineBrain` en la escena.
  - Verificá en Console si `DirectorCamaras` emitió la advertencia `No se encontró un GameObject con el tag 'Player'`.
- **La cámara tiembla, no se mueve o ignora los bordes:**
  - Revisá que el `BoxCollider2D` de `LimiteCamaraPrincipal` tenga **`Size.y >= 17`** (recomendado `18` o más) y `Size.x >= 30`, con `Transform.Scale = (1, 1, 1)`.
  - Si modificaste el tamaño de `LimiteCamaraPrincipal` en Play Mode o por script, recordá que `CinemachineConfiner2D` cachea la forma inicial al habilitarse (`InvalidateBoundingShapeCache()` si se cambia en runtime).
- **Los píxeles se ven estirados o de distinto tamaño al Play:**
  - Confirmá que no haya quedado otra cámara activa compitiendo en la escena y que `Main Camera` conserve `PixelPerfectCamera` (`480×270`, `PPU = 16`) y `Orthographic Size = 8.4375`.
- **Entro a la zona de combate y no vuelve a la cámara principal al terminar:**
  - Asegurate de haber cargado los enemigos (`SaludEnemigo`) en **`Enemigos Zona`** de `ZonaCombate` y de tener marcado **`Finalizar Al Morir Todos`**.
