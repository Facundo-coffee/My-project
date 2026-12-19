# Feature: Disparador de Audio Multisonido en `AudioSourceTrigger`

> Plan: @../../PLAN.md
> Status: Approved
> Migrated: 2026-12-18 (requirements.md + design.md)

## Player Experience (WHAT)

### Overview

Extender el componente `AudioSourceTrigger` para permitir que un mismo GameObject (específicamente `Juancito`, que ya posee su `AudioSource` configurado) dispare múltiples contenedores o recursos de sonido distintos (por ejemplo, contenedor de golpes y contenedor de pasos) a partir del evento de animación `PlaySound`, identificando cada sonido mediante una clave/nombre configurable en el Inspector.

La solución preserva la compatibilidad hacia atrás con las animaciones actuales que invocan `PlaySound` sin parámetros y garantiza que los sonidos disparados puedan superponerse sin cortarse entre sí.

### Business Context

- **Problema:** Hoy `AudioSourceTrigger` solo reproduce el único recurso asignado directamente al `AudioSource` del GameObject (`Juancito` lo usa para disparar golpes desde su contenedor de golpes). Al incorporar sonidos de locomoción (contenedor de pasos), no es posible distinguir qué contenedor reproducir desde distintos eventos `PlaySound` ni evitar que un paso corte el audio de un golpe en curso.
- **Valor Jugable (Game Feel — `P-003`):** Dotar a `Juancito` (`P-001`) de retroalimentación sonora tanto en locomoción (pasos) como en combate (golpes) sin cortes abruptos entre efectos, manteniendo un único componente modular y fácil de configurar desde el Inspector (`P-004`).
- **Restricciones del Proyecto:**
  - Trabajar sobre la ubicación actual del script (`Assets/Scripts/Audio/AudioSourceTrigger.cs`) conservando intacto su `.meta`/GUID para no romper referencias existentes en escenas como `Nivel_01`.
  - Reutilizar la configuración base del `AudioSource` ya presente en el GameObject `Juancito` (grupo de mezcla SFX, volumen, espacialización).
  - Evitar errores o excepciones en consola si una clave no existe o falta asignar un recurso (`P-005`).

### User Stories

#### US-001: Configuración de Múltiples Contenedores por Nombre en el Inspector
**As a** diseñador/desarrollador en Unity Editor  
**I want to** registrar una lista de sonidos con nombre/clave (ej. `"golpes"`, `"pasos"`) en el Inspector de `AudioSourceTrigger` de `Juancito`  
**So that** pueda centralizar y cambiar los contenedores de audio del personaje desde un solo componente sin duplicar scripts.

**Acceptance Criteria:**
- [ ] El Inspector de `AudioSourceTrigger` permite agregar múltiples entradas compuestas al menos por un identificador de texto (clave) y un recurso/contenedor de audio de Unity 6 (soportando contenedores aleatorios y clips individuales).
- [ ] Es posible definir o mantener un sonido por defecto para llamadas sin clave.

#### US-002: Disparo Selectivo desde Eventos `PlaySound` y Retrocompatibilidad
**As a** animador/integrador en Unity Editor  
**I want to** invocar `PlaySound` desde Animation Events indicando el nombre del sonido (ej. `"pasos"` o `"golpes"`), mientras los eventos `PlaySound` existentes sin parámetro siguen funcionando  
**So that** pueda sumar pasos en las animaciones de caminar/correr sin romper las animaciones de golpe ya configuradas (`Player_Golpe_01`, `Player_Golpe_02`).

**Acceptance Criteria:**
- [ ] Un Animation Event `PlaySound` con parámetro de texto (ej. `"pasos"`) reproduce el contenedor asociado a esa clave.
- [ ] Un Animation Event `PlaySound` con parámetro vacío reproduce el sonido por defecto configurado o el recurso base asignado en el `AudioSource` de `Juancito`.
- [ ] La comparación de claves tolera espacios accidentales al inicio/final o diferencias de mayúsculas/minúsculas (ej. `"Pasos"` y `"pasos"` coinciden).

#### US-003: Reproducción Superpuesta sin Cortes entre Efectos
**As a** jugador de *Juancito de Adrogué*  
**I want to** escuchar el impacto completo de los golpes de `Juancito` aunque coincidan con sonidos de pasos al moverse o atacar  
**So that** el combate mantenga toda su contundencia sonora sin efectos truncados.

**Acceptance Criteria:**
- [ ] Si se dispara un sonido mientras otro sonido previo de `Juancito` aún se está reproduciendo (ej. paso seguido inmediatamente de golpe, o golpe seguido de paso), ambos sonidos se escuchan completos sin cortarse mutuamente.
- [ ] Todos los sonidos reproducidos respetan la configuración de salida del `AudioSource` principal de `Juancito` (como su `OutputAudioMixerGroup`, volumen y propiedades 2D/3D).

### Functional Requirements

#### FR-001: Catálogo de Sonidos Configurable en Inspector — Must Have
THE SYSTEM SHALL exponer en el Inspector de `AudioSourceTrigger` una colección configurable de entradas de sonido, donde cada entrada asocia un identificador de texto (clave) con un recurso de audio compatible con contenedores de Unity 6 (`AudioRandomContainer` / `AudioClip`).

#### FR-002: Selección de Sonido por Clave en `PlaySound` — Must Have
WHEN se invoque el evento `PlaySound` con un identificador de texto no vacío  
IF existe una entrada en `AudioSourceTrigger` cuya clave coincida (ignorando mayúsculas/minúsculas y espacios extremos) y tenga un recurso de audio asignado  
THE SYSTEM SHALL reproducir dicho recurso de audio  
SO THAT cada animación pueda disparar su contenedor correspondiente (ej. golpes vs. pasos).

#### FR-003: Retrocompatibilidad para Eventos `PlaySound` sin Clave — Must Have
WHEN se invoque `PlaySound` sin parámetro o con texto vacío  
IF existe un recurso por defecto configurado en `AudioSourceTrigger` o asignado en el `AudioSource` del GameObject  
THE SYSTEM SHALL reproducir ese recurso por defecto  
SO THAT las animaciones actuales de golpe sigan sonando sin requerir edición obligatoria.

#### FR-004: Superposición Sonora Heredando Ajustes del `AudioSource` Base — Must Have
WHEN se dispare un sonido mediante `PlaySound` mientras otro sonido disparado en el mismo GameObject continúa reproduciéndose  
THE SYSTEM SHALL reproducir el nuevo sonido en paralelo sin detener ni truncar el sonido en curso, respetando el grupo de mezcla (`AudioMixerGroup`) y ajustes acústicos del `AudioSource` de `Juancito`  
SO THAT los pasos y los golpes nunca se corten entre sí durante el juego.

#### FR-005: Manejo Seguro de Claves Inexistentes o Recursos Nulos — Should Have
WHEN se invoque `PlaySound` con una clave no registrada o cuyo recurso de audio no esté asignado  
THE SYSTEM SHALL omitir la reproducción sin lanzar excepciones (`NullReferenceException`) y emitir una advertencia clara en consola en modo desarrollo/editor  
SO THAT sea sencillo detectar errores de tipeo en Animation Events sin bloquear la partida (`P-005`).

### Non-Functional Requirements

#### NFR-001: Usabilidad en el Inspector de Unity
- Los campos expuestos en el Inspector deben contar con encabezados (`[Header]`) y descripciones (`[Tooltip]`) claros en español acorde a las convenciones del proyecto (`conventions.md`).

#### NFR-002: Rendimiento y Control de Instancias en Tiempo de Ejecución
- La reproducción superpuesta no debe generar acumulación indefinida de objetos o componentes huérfanos a lo largo de una sesión de juego prolongada.

#### NFR-003: Integridad de Referencias de Unity
- El archivo `Assets/Scripts/Audio/AudioSourceTrigger.cs` debe conservar su nombre de clase y archivo `.meta` actual para mantener intactos los enlaces existentes en escenas y prefabs.

### Out of Scope

- **Configuración manual de assets y animaciones de pasos:** Extraer archivos `.zip` de sonidos, crear el asset contenedor de pasos en Unity y agregar los Animation Events en los clips de caminata/corrida lo realizará el usuario directamente en el Editor de Unity.
- **Migración de carpetas (`F00`):** Este cambio se aplica sobre `Assets/Scripts/Audio/AudioSourceTrigger.cs` en su ruta actual; su eventual mudanza a `Assets/_Core/Audio/` corresponde a la spec `001-reestructuracion-feature-folders`.
- **Modificación del `AudioManager` global:** No se altera la música ni el singleton `AudioManager`, ya que este requerimiento opera sobre el componente local `AudioSourceTrigger` del GameObject `Juancito`.
- **Detección automática de superficies (pasto, piedra, madera):** Todos los pasos se dispararán desde el contenedor que se asocie a la clave correspondiente; cambios dinámicos de contenedor por tipo de suelo quedan fuera de esta iteración.

### Decisions

#### D-001: Especificación Puntual Independiente (`002-audio-trigger-multisonido`)
**Decision:** Gestionar esta mejora como una spec puntual en `.ai/sdd/specs/002-audio-trigger-multisonido/` sobre la ruta actual `Assets/Scripts/Audio/AudioSourceTrigger.cs`.  
**Reason:** Es un cambio acotado a un único componente existente y no amerita reabrir el roadmap general ni bloquearse esperando la migración de carpetas `F00`.  
**Source:** Consulta inicial de encauce SDD con el usuario.  
**Impacts:** Overview, Business Context, NFR-003, Out of Scope.

#### D-002: Identificación de Sonidos por Lista con Clave/Nombre + Fallback por Defecto
**Decision:** Configurar los contenedores en una lista con nombre/clave en el Inspector de `Juancito` (ej. `"golpes"`, `"pasos"`) y mantener un sonido por defecto cuando el evento `PlaySound` llega vacío.  
**Reason:** Centraliza la asignación de contenedores en el Inspector de `Juancito` y evita romper los eventos `PlaySound` vacíos ya presentes en `Player_Golpe_01.anim` y `Player_Golpe_02.anim`.  
**Source:** Q-001.  
**Impacts:** US-001, US-002, FR-001, FR-002, FR-003.

#### D-003: Reproducción Superpuesta sin Cortes Heredando el `AudioSource` de `Juancito`
**Decision:** Los sonidos disparados deben superponerse sin cortarse mutuamente, tomando los ajustes de salida/mezcla del `AudioSource` ya presente en `Juancito`.  
**Reason:** En un Beat 'em up (`P-003`), un paso nunca debe truncar el sonido de impacto de un golpe ni viceversa.  
**Source:** Q-002.  
**Impacts:** US-003, FR-004, NFR-002.

#### D-004: Alcance Acotado al Componente `AudioSourceTrigger`
**Decision:** Entregar el script `AudioSourceTrigger` listo para configurar en el Editor; la asignación del contenedor de pasos y de los eventos en las animaciones la realiza el usuario en Unity.  
**Reason:** Mantiene el cambio limpio en código C# sin modificar escenas o binarios de animación innecesariamente (`conventions.md`).  
**Source:** Q-003.  
**Impacts:** US-001, Out of Scope.

### Questions

#### Q-001: Selección del contenedor desde eventos `PlaySound` en Unity Editor
**Status:** answered  
**Why it matters:** Define el flujo de trabajo en el Inspector y en la ventana Animation, además de la compatibilidad con los clips existentes.  
**Answer:** Lista con nombre/clave en el Inspector de `Juancito` + sonido por defecto si el evento va vacío (`D-002`).

#### Q-002: Comportamiento audible ante sonidos simultáneos o consecutivos cercanos
**Status:** answered  
**Why it matters:** Determina si un paso puede cortar la cola sonora de un golpe en el `AudioSource` de `Juancito`, impactando directamente en el Game Feel.  
**Answer:** Reproducción superpuesta sin cortarse entre sí, heredando el mixer y ajustes del `AudioSource` de `Juancito` (`D-003`).

#### Q-003: Límite de alcance sobre assets y animaciones de pasos
**Status:** answered  
**Why it matters:** Delimita los criterios de aceptación entre código del componente y edición manual en el Editor de Unity.  
**Answer:** Alcance enfocado exclusivamente en dejar el componente `AudioSourceTrigger` listo para configurar en el Editor (`D-004`).

### Glossary

- **Contenedor de Audio (`AudioRandomContainer` / `AudioResource`):** Recurso nativo de Unity 6 que agrupa múltiples clips de audio (ej. variaciones de golpes o de pasos) con reglas de selección aleatoria, volumen y tono, reproducible a través de un `AudioSource`.
- **Animation Event (`PlaySound`):** Marcador temporal dentro de un clip de animación de Unity que invoca un método público por nombre en los componentes del mismo GameObject donde reside el `Animator`.



## Technical Design (HOW)

### 1. Summary

Extensión modular del componente `AudioSourceTrigger` en Unity 6 (`6000.5.9f1`) para permitir que un mismo GameObject (`Juancito`) reproduzca múltiples recursos de audio (`UnityEngine.Audio.AudioResource`, compatible tanto con `AudioRandomContainer` como con `AudioClip`) identificados por clave desde eventos de animación `PlaySound`.

Para lograr superposición sonora sin cortes (`FR-004`) respetando que `AudioRandomContainer` no soporta `PlayOneShot(AudioClip)`, el componente gestionará un mini-pool acotado de `AudioSource` bajo demanda clonando la configuración acústica y el `OutputAudioMixerGroup` del `AudioSource` base de `Juancito`.

### 2. Requirements Mapping

| Requirement | Design Coverage |
|-------------|-----------------|
| **FR-001** (Catálogo en Inspector) | Sección 5 (`EntradaSonido`, lista serializada `sonidos`) y `TD-001` (`AudioResource`). |
| **FR-002** (Selección por clave en `PlaySound`) | Sección 3, Sección 6 (`PlaySound(string)`) y `TD-002` (normalización `Trim` + `OrdinalIgnoreCase`). |
| **FR-003** (Fallback para `PlaySound` vacío) | Sección 5 (`recursoPorDefecto` + `recursoInicialFuente` cacheado en `Awake()`) y Sección 8. |
| **FR-004** (Superposición heredando `AudioSource` base) | Sección 3, Sección 5 (`poolFuentes`, `maxFuentesSimultaneas`) y `TD-003`. |
| **FR-005** (Manejo seguro de claves/nulos) | Sección 9 (Edge Cases) y validaciones explícitas con `Debug.LogWarning` en Editor/Development Build. |
| **NFR-001** (Usabilidad en Inspector) | Sección 5 y 10 (`[Header]`, `[Tooltip]`, `[Range]` en español según `conventions.md`). |
| **NFR-002** (Control de instancias / rendimiento) | Sección 5 y `TD-003`: límite estricto `maxFuentesSimultaneas` (por defecto `4`) y diccionario en memoria. |
| **NFR-003** (Integridad de `.meta` y clase) | Sección 4 y 12: modificación in-place del archivo `AudioSourceTrigger.cs` conservando su `.meta` (`221b63f03b983bf48b39758f3672b7c6`). |

### 3. Technical Approach

1. **Unificación con `AudioResource` (Unity 6):** Cada entrada del catálogo almacena un `UnityEngine.Audio.AudioResource` junto con su `id` (`string`) y una escala de volumen opcional (`[Range(0f, 1.5f)] float volumen = 1f`). Esto admite de forma nativa tanto `AudioRandomContainer` (ej. `Player_Golpes.asset` y el futuro contenedor de pasos) como `AudioClip` tradicionales.
2. **Búsqueda `O(1)` insensible a mayúsculas/espacios:** En `Awake()` (y reconstruible en `OnValidate()` en Editor) se indexan las entradas en un `Dictionary<string, EntradaSonido>` con `StringComparer.OrdinalIgnoreCase` aplicando `.Trim()` a cada clave.
3. **Firma única `PlaySound(string nombreSonido = "")` para Animation Events:** Se mantiene un único método llamado `PlaySound` con parámetro `string` opcional. Así:
   - En la ventana Animation de Unity aparece `PlaySound ( string )` habilitando el campo `String` para escribir `"pasos"` o `"golpes"`.
   - Los clips existentes (`Player_Golpe_01.anim`, `Player_Golpe_02.anim`) que invocan `PlaySound` con `data: ""` siguen funcionando sin editarse, cayendo en el recurso por defecto.
   - Se evita el conocido problema de sobrecarga de métodos en `MonoBehaviour` con `AnimationEvent`/`SendMessage`.
4. **Polifonía acotada heredando el `AudioSource` de `Juancito`:** Dado que en Unity 6 `AudioSource.PlayOneShot` solo acepta `AudioClip` y no `AudioResource`, `AudioSourceTrigger` utiliza el `AudioSource` existente de `Juancito` cuando está libre (`!isPlaying`) y, si está ocupado reproduciendo otro contenedor, reutiliza o crea hasta `maxFuentesSimultaneas` (por defecto `4`) fuentes auxiliares en el mismo GameObject copiando los parámetros del `AudioSource` base (`outputAudioMixerGroup`, `spatialBlend`, `pitch`, `volume`, curvas 2D/3D, etc.).

### 4. Component / Module Structure

```text
Assets/Scripts/Audio/                  (o Assets/_Core/Audio/ tras ejecutar spec 001)
└── AudioSourceTrigger.cs              # MonoBehaviour en Juancito
    └── struct EntradaSonido           # [Serializable] { string id, AudioResource recurso, float volumen }
```

### 5. Data Model / State

#### Datos Serializados (Inspector)
- `recursoPorDefecto` (`AudioResource`, opcional): Recurso a reproducir cuando `PlaySound` llega sin clave. Si se deja nulo, se usa el `AudioResource` que tenía asignado originalmente el `AudioSource` de `Juancito` al iniciar (`recursoInicialFuente`).
- `sonidos` (`List<EntradaSonido>`): Lista configurable de entradas:
  - `id` (`string`): Identificador del sonido (ej. `"golpes"`, `"pasos"`).
  - `recurso` (`AudioResource`): Contenedor aleatorio o clip de audio.
  - `volumen` (`float`, rango `0f..1.5f`, default `1f`): Multiplicador relativo sobre el volumen del `AudioSource` base.
- `maxFuentesSimultaneas` (`int`, rango `1..8`, default `4`): Tope máximo de `AudioSource` en el pool local del GameObject para superponer sonidos sin cortes.

#### Estado en Tiempo de Ejecución (Privado)
- `fuenteBase` (`AudioSource`): Referencia al `AudioSource` original de `Juancito`.
- `recursoInicialFuente` (`AudioResource`): Captura de `fuenteBase.resource` en `Awake()` para que nunca se pierda el sonido original de `Juancito` al alternar contenedores en `fuenteBase`.
- `mapaSonidos` (`Dictionary<string, EntradaSonido>`): Índice normalizado por clave.
- `poolFuentes` (`List<AudioSource>`): Lista acotada donde `poolFuentes[0]` es `fuenteBase` y `poolFuentes[1..N-1]` son canales auxiliares bajo demanda (`HideFlags.DontSave`).
- `indiceReemplazo` (`int`): Cursor circular para reutilizar una fuente existente si las `maxFuentesSimultaneas` están ocupadas simultáneamente.

### 6. API / Integration Contract

```csharp
[RequireComponent(typeof(AudioSource))]
public class AudioSourceTrigger : MonoBehaviour
{
    // Invocado por Animation Events (con String vacío o con clave ej. "pasos" / "golpes") y desde C#
    public void PlaySound(string nombreSonido = "");

    // Método auxiliar explícito sin parámetros por si se vincula desde un UnityEvent en Inspector
    public void PlayDefaultSound();
}
```

### 7. Security / Permissions / Privacy

Not applicable (componente local de audio en cliente standalone).

### 8. User Flows

```mermaid
flowchart TD
    A["Animation Event dispara PlaySound(nombreSonido)"] --> B{"¿fuenteBase != null?"}
    B -- No --> Z["Salir de forma segura"]
    B -- Sí --> C{"¿nombreSonido vacío o espacios?"}
    C -- Sí --> D["Resolver recursoPorDefecto ?? recursoInicialFuente"]
    C -- No --> E["Buscar nombreSonido.Trim() en mapaSonidos (IgnoreCase)"]
    E -- No existe --> W["LogWarning en Editor y salir"]
    E -- Existe --> F["Tomar entrada.recurso y entrada.volumen"]
    D --> G{"¿recurso != null?"}
    F --> G
    G -- No --> W
    G -- Sí --> H["Obtener AudioSource libre en poolFuentes (o crear hasta maxFuentesSimultaneas)"]
    H --> I["Sincronizar mixer/ajustes desde fuenteBase + aplicar volumen"]
    I --> J["fuente.resource = recurso; fuente.Play()"]
```

### 9. Edge Cases

| Case | Expected Behavior |
|------|-------------------|
| `Player_Golpe_01.anim` / `Player_Golpe_02.anim` llaman `PlaySound` con `data: ""` | `string.IsNullOrWhiteSpace(nombreSonido)` es `true` → reproduce `recursoPorDefecto` o `recursoInicialFuente` (`Player_Golpes.asset`) sin romper nada, incluso si `fuenteBase.resource` cambió antes a `"pasos"`. |
| Error de mayúsculas o espacios en Animation Event (ej. `" Pasos "`, `"PASOS"`) | Se normaliza con `.Trim()` y `StringComparer.OrdinalIgnoreCase` → coincide con `"pasos"`. |
| Clave inexistente en `PlaySound("salto")` o entrada con `recurso == null` | No lanza excepción (`P-005`); emite `Debug.LogWarning` contextualizado al GameObject (solo en Editor / Development Build) y omite la reproducción. |
| Claves duplicadas en el Inspector | Se conserva la última/primera entrada válida de forma determinista y se avisa con `Debug.LogWarning` para facilitar su corrección en el Inspector. |
| Más de `maxFuentesSimultaneas` sonidos disparados al mismo tiempo | No crea nuevos `AudioSource`; recicla en *round-robin* una fuente del pool acotado cumpliendo `NFR-002`. |
| Nueva entrada `EntradaSonido` agregada en el Inspector de Unity (donde `float` inicia en `0` por defecto en structs) | Se usa una clase `[Serializable]` (`class EntradaSonido`) con inicializador `volumen = 1f` para que Unity serialice `1f` por defecto al agregar un elemento con `+` en la lista del Inspector. |

### 10. Accessibility / UX Notes

- **Experiencia en Inspector (DX):** Uso de `class EntradaSonido` serializable para que al pulsar `+` en la lista `Sonidos` en Unity el multiplicador `volumen` nazca en `1f` (y no en `0f`, evitando el clásico error de sonidos mudos al crear entradas nuevas en listas de structs en Unity).

### 11. Observability / Operations

- Advertencias en consola de Unity (`#if UNITY_EDITOR || DEVELOPMENT_BUILD`) indicando el nombre del `GameObject` y la clave faltante/duplicada pasando `this` como contexto para hacer clic en el mensaje y resaltar a `Juancito` en la jerarquía.

### 12. Migration / Rollout

- **Compatibilidad inmediata:** Al actualizar `AudioSourceTrigger.cs`, las escenas existentes (`Nivel_01`) mantienen su componente gracias a la preservación del `.meta` y `Juancito` sigue reproduciendo `Player_Golpes.asset` sin requerir tocar los clips actuales.
- **Convivencia con spec `001`:** Si `AudioSourceTrigger.cs` aún reside en `Assets/Scripts/Audio/` al ejecutar `tasks.md`, se edita allí; si la migración `001` ya lo movió a `Assets/_Core/Audio/`, se edita en esa ruta preservando el mismo GUID.

### 13. Technical Decisions

#### TD-001: Uso de `UnityEngine.Audio.AudioResource` en lugar de `AudioClip`
- **Decision:** Tipar los recursos de sonido como `AudioResource`.
- **Why:** En Unity 6, los contenedores de golpes y pasos (`AudioRandomContainer`) heredan de `AudioResource` y no de `AudioClip`. Usar `AudioResource` soporta ambos tipos transparentemente en el mismo campo del Inspector.
- **Trade-off:** No se puede usar `AudioSource.PlayOneShot(AudioClip)` directamente para contenedores.
- **Alternatives considered:** Usar `AudioClip[]` y programar aleatoriedad manual en C# (descartado porque desaprovecha los `AudioRandomContainer` que el proyecto ya usa en `Player_Golpes.asset`).

#### TD-002: Firma Única `PlaySound(string nombreSonido = "")` sin Sobrecarga `PlaySound()`
- **Decision:** Exponer un único método llamado `PlaySound` que recibe `string nombreSonido = ""` y ofrecer `PlayDefaultSound()` con nombre distinto para `UnityEvent`s sin parámetros.
- **Why:** El sistema de `AnimationEvent` de Unity invoca métodos por nombre sin resolución completa de sobrecargas; coexistir `PlaySound()` y `PlaySound(string)` provoca que el Inspector de Animation oculte el parámetro `String` o invoque la versión sin argumentos ignorando la clave. Con `PlaySound(string)`, los eventos viejos pasan `""` automáticamente y los nuevos habilitan el campo `String`.
- **Trade-off:** Si un `UnityEvent` de UI requiriera invocar sin parámetros estáticos, debe apuntar a `PlayDefaultSound()` o a `PlaySound (string)` con texto vacío.
- **Alternatives considered:** Sobrecargar `PlaySound()` y `PlaySound(string)` (descartado por incompatibilidad conocida con Unity Animation Events); usar `PlaySound(AudioResource)` pasando el asset en el evento (descartado por decisión de producto `D-002`).

#### TD-003: Mini-Pool Acotado de `AudioSource` en el Mismo GameObject
- **Decision:** Reutilizar el `AudioSource` de `Juancito` como canal primario + plantilla y crear bajo demanda hasta `maxFuentesSimultaneas` (default `4`) `AudioSource` auxiliares en el mismo GameObject cuando haya solapamiento.
- **Why:** Es la forma nativa en Unity 6 de reproducir dos `AudioRandomContainer` superpuestos sin que uno trunque al otro (`FR-004`), respetando exactamente el `OutputAudioMixerGroup`, espacialización y posición del GameObject `Juancito` y con costo de memoria constante (`NFR-002`).
- **Trade-off:** Agrega hasta 3 componentes `AudioSource` transitorios en tiempo de ejecución cuando ocurren solapamientos simultáneos.
- **Alternatives considered:** Un único `AudioSource` (descartado en `Q-002` porque corta sonidos en curso); instanciar GameObjects hijos por cada sonido y destruirlos (descartado por generar basura/GC innecesaria en cada paso y golpe).

### 14. Risks

| Risk | Impact | Mitigation |
|------|--------|------------|
| Entrada nueva en el Inspector creada con `volumen = 0` por serialización de `struct` | Medio | Declarar `EntradaSonido` como `class` serializable con `public float volumen = 1f;`. |
| Pérdida del recurso original de `Juancito` tras cambiar `fuenteBase.resource` en runtime | Alto | Cachear `recursoInicialFuente = fuenteBase.resource` en `Awake()` antes de cualquier reproducción. |
| Colisión con el traslado de archivos de la spec `001` | Bajo | Verificar la ruta real de `AudioSourceTrigger.cs` por su GUID (`221b63f03b983bf48b39758f3672b7c6`) antes de editar en `sdd-exec`. |

### 15. Verification Strategy

- **Build / Compilación C#:** Ejecutar `dotnet build Assembly-CSharp.csproj -nologo` verificando `Exit code: 0` y `0 Error(s)`.
- **Integridad de Metadatos:** Verificar que `AudioSourceTrigger.cs.meta` mantiene intacto el GUID `221b63f03b983bf48b39758f3672b7c6`.
- **Verificación Manual en Unity Editor (PlayMode):**
  1. Comprobar en `Nivel_01` que `Juancito` sigue reproduciendo sus golpes actuales sin tocar `Player_Golpe_01.anim` ni `Player_Golpe_02.anim`.
  2. Agregar entradas `"golpes"` y `"pasos"` en el Inspector de `AudioSourceTrigger` de `Juancito`, configurar `"pasos"` en el Animation Event de caminata/corrida y comprobar que pasos y golpes suenan superpuestos sin cortarse.

### 16. Implementation FAQ

**Q: ¿Por qué `EntradaSonido` es `class` y no `struct`?**  
**A:** En el serializador del Inspector de Unity, agregar un elemento a una `List<Struct>` inicializa todos sus campos a `0` (`volumen = 0f`), dejando el sonido en silencio si el usuario olvida subir el slider. Con `[Serializable] public class EntradaSonido`, Unity respeta el inicializador `volumen = 1f`.

**Q: ¿Tengo que editar `Player_Golpe_01.anim` y `Player_Golpe_02.anim` para que sigan sonando?**  
**A:** No. Esos clips ya envían `PlaySound` con `string` vacío (`""`), lo cual dispara automáticamente `recursoPorDefecto` o el `AudioResource` que ya tiene asignado el `AudioSource` de `Juancito` (`Player_Golpes.asset`). Si más adelante querés unificar todo por nombre, opcionalmente podés escribir `"golpes"` en esos eventos.
