# Tasks: Sistema de Diálogo JRPG Orquestable (F06)

> Requirements: @requirements.md
> Design: @design.md
> Status: Approved

## Requirement Coverage

| Requirement | Tasks | Notes |
|-------------|-------|-------|
| FR-001 | T2, T4, T5 | Cuadro JRPG inferior, etiqueta de nombre condicional y validación visual/PlayMode |
| FR-002 | T1, T3, T5 | Listas dinámicas de N dialogadores e intervenciones secuenciales |
| FR-003 | T1, T2, T3, T5 | Modos `RetratoIzquierdo`, `RetratoDerecho`, `GameObjectTurno` y `Narrador` |
| FR-004 | T2, T3, T4, T5 | 2, 3+ retratos simultáneos, entrada progresiva, foco activo sin mover layout |
| FR-005 | T3, T5 | Encendido/apagado estricto de `GameObjectTurno`, continuidad en turnos consecutivos |
| FR-006 | T2, T3, T5 | Máquina de escribir TMP, avance en 2 tiempos (`Submit`/`Click`) e indicador continuar |
| FR-007 | T3, T5 | Inicio automático/bajo demanda, limpieza total al cerrar, evento y reinicio consecutivo |
| FR-008 | T1, T2, T3, T5 | Tolerancia defensiva a secuencias vacías, índices fuera de rango y referencias nulas |
| FR-009 | T1, T2, T4, T5 | `retratoOverride` por intervención, placeholders pixel art y escena de prueba |
| FR-010 | T1, T3, T5 | `Dialogo.cs` y `Nivel_00_Intro.unity` sin modificaciones ni regresiones |
| NFR-001 | T1, T3, T4, T5 | Autoría 100% desde Inspector mediante `PerfilDialogador` + `SecuenciaDialogo` |
| NFR-002 | T2, T4, T5 | Canvas `1920×1080`, placeholders `96×96` -> `288×288` (`Point`), legibilidad 16:9 |
| NFR-003 | T2, T3, T4, T5 | Operable con teclado y clic, alto contraste y completado instantáneo configurable |
| NFR-004 | T2, T3, T5 | Chequeos de nulidad (`P-005`) y 7 casos automatizados en PlayMode sin errores |

## Implementation Readiness Check

| Check | Status | Notes |
|-------|--------|-------|
| Must Have requirements have tasks | Pass | Todos los Must Have (`FR-001`–`FR-008`, `FR-010`) y Should Have (`FR-009`) están mapeados en `T1`–`T5`. |
| Requirements are covered by design | Pass | `requirements:approved` y `design:approved`; mapeo completo en `design.md` §2. |
| Critical Questions are answered | Pass | `Q-001`–`Q-004` en `requirements.md` están resueltas (`D-001`–`D-004`). |
| Tasks have dependencies, acceptance criteria, files, and verification | Pass | Definidos explícitamente para `T1`–`T5` sin ciclos de dependencia. |
| Verification commands are known or marked manual/N/A | Pass | Compilación en Unity Editor + `ValidadorDialogoJRPGPlayMode` en `PruebaDialogoJRPG.unity` + verificación `git diff` para `FR-010` (sin CLI de test automático de Unity configurado). |

## Implementation Slices

### Slice 1 — Núcleo de Datos, UI Multi-Retrato y Orquestación (MVP Lógico)

- **Goal:** Tener compilados y conectados los datos híbridos, la vista UI con múltiples retratos simultáneos y el orquestador con avance JRPG en 2 tiempos y `GameObjectTurno`.
- **User Stories:** US-001, US-002, US-003, US-004
- **Tasks:** T1, T2, T3
- **Independent validation:** Compilación limpia en Unity Editor sin errores ni advertencias críticas de referencias nulas.

### Slice 2 — Prefabs Reutilizables, Placeholders y Validación Completa

- **Goal:** Entregar prefabs listos para arrastrar a escenas con perfiles de Juanchi, Gachi y Pachi, más escena standalone y validador PlayMode pasando `7/7`.
- **User Stories:** US-001, US-002, US-003, US-004
- **Tasks:** T4, T5
- **Independent validation:** Ejecutar `PruebaDialogoJRPG.unity` en PlayMode (validador `7/7 PASS` + prueba interactiva con teclado y clic) y confirmar `Dialogo.cs`/`Nivel_00_Intro.unity` sin cambios.

## Dependency Graph

```mermaid
flowchart LR
    T1["T1: Datos y Perfiles"] --> T2["T2: Vista UI y Slots"]
    T1 --> T3["T3: Orquestador y Disparador"]
    T2 --> T3
    T3 --> T4["T4: Placeholders, Perfiles y Prefabs"]
    T4 --> T5["T5: Escena y Validador PlayMode"]
```

## Task T1: Crear modelo de datos y perfiles reutilizables

**Priority:** P0  
**Dependencies:** none  
**Covers:** FR-002, FR-003, FR-008, FR-009, FR-010, NFR-001, TD-001

### Work

- [x] Crear `ModoPresenciaDialogador.cs` con los valores `RetratoIzquierdo`, `RetratoDerecho`, `GameObjectTurno` y `Narrador`.
- [x] Crear `PerfilDialogador.cs` (`ScriptableObject` con `[CreateAssetMenu(menuName = "Juancito/Dialogo/Perfil Dialogador")]`) exponiendo `nombreVisible`, `retratoPorDefecto` y `voltearEnDerecha`.
- [x] Crear `ParticipanteDialogo.cs` (`[Serializable]`) con `perfil` opcional, `nombreOverride`, `retratoOverride`, `modoPresencia`, `objetoTurno` y métodos defensivos `ResolverNombre()`, `ResolverRetrato()` y `DebeVoltearEnDerecha()`.
- [x] Crear `IntervencionDialogo.cs` (`[Serializable]`) con `indiceParticipante`, `[TextArea(2, 5)] texto` y `retratoOverride` opcional.
- [x] Crear `SecuenciaDialogo.cs` (`[Serializable]`) con `participantes`, `intervenciones`, `caracteresPorSegundo` (`[Min(0.1f)]`, default `35f`), `permitirCompletadoRapido` (default `true`) y helper seguro `TryObtenerParticipante(int indice, out ParticipanteDialogo participante)`.
- [x] Mantener todos los `.meta` sincronizados y no tocar `Dialogo.cs`.

### Acceptance Criteria

- [x] Se pueden definir secuencias con N participantes y N intervenciones desde el Inspector sin escribir código.
- [x] Un `ParticipanteDialogo` resuelve correctamente el orden de prioridad `override -> perfil -> valor vacío/null` sin excepciones.
- [x] `PerfilDialogador` puede crearse desde el menú `Create` de Unity.
- [x] `Dialogo.cs` permanece intacto.

### Files

- `Assets/Features/Dialogue/Scripts/Datos/ModoPresenciaDialogador.cs` — create
- `Assets/Features/Dialogue/Scripts/Datos/PerfilDialogador.cs` — create
- `Assets/Features/Dialogue/Scripts/Datos/ParticipanteDialogo.cs` — create
- `Assets/Features/Dialogue/Scripts/Datos/IntervencionDialogo.cs` — create
- `Assets/Features/Dialogue/Scripts/Datos/SecuenciaDialogo.cs` — create
- `.meta` correspondientes de carpeta y scripts — create

### Verification

- [x] Compilación limpia de los 5 archivos (`dotnet build TempVerifyDialogo.csproj -nologo`, `0 Error(s)`).
- [x] Verificación manual en Inspector: crear un `PerfilDialogador` temporal y revisar headers/tooltips.

## Task T2: Implementar presentación UI y múltiples retratos simultáneos

**Priority:** P0  
**Dependencies:** T1  
**Covers:** FR-001, FR-003, FR-004, FR-006, FR-008, FR-009, NFR-002, NFR-003, NFR-004, TD-002, TD-003, TD-005

### Work

- [x] Crear `SlotRetratoDialogo.cs` controlando `Image` (`preserveAspect = true`, `raycastTarget = false`), `Canvas` local (`overrideSorting = true`), `sortingOrder` relativo al Canvas raíz (`baseOrder + 2` activo / `baseOrder + 1` inactivo), tinte `colorActivo`/`colorAtenuado`, elevación vertical sutil opcional en hijo visual y volteo horizontal UI cuando corresponda.
- [x] Crear `VistaDialogoJRPG.cs` gestionando `panelRaiz`, `contenedorNombre` + `textoNombre` (ocultamiento automático si nombre vacío), `textoCuerpo` (`TMP_Text` con `ForceMeshUpdate()` y `maxVisibleCharacters`), `indicadorContinuar` (visibilidad + pulso suave opcional), `contenedorIzquierda`, `contenedorDerecha` y `prefabSlotRetrato`.
- [x] Implementar el diccionario `slotsActivosPorParticipante` con entrada progresiva por `indiceParticipante`, actualización de sprite cuando llega `retratoOverride`, resaltado exclusivo del hablante activo sin alterar el orden horizontal de hermanos, y atenuación global en modos `GameObjectTurno` y `Narrador`.
- [x] Implementar `LimpiarRetratos()` y `OcultarVista()` liberando/destruyendo slots activos sin errores nulos (`P-005`), más `OnValidate()` preventivo en editor.

### Acceptance Criteria

- [x] Al mostrar 3 retratos simultáneos (ej. 2 en Izquierda + 1 en Derecha), cada uno aparece la primera vez que habla y conserva su posición horizontal al cambiar turnos.
- [x] Solo el retrato del hablante activo tiene brillo pleno y `sortingOrder` superior; los demás quedan atenuados.
- [x] En modo `Narrador` o sin nombre, la etiqueta de nombre queda oculta; con sprite nulo, no se crea un slot vacío ni se lanzan excepciones.
- [x] `MostrarTexto` soporta etiquetas Rich Text de TMP revelando solo los caracteres visibles.

### Files

- `Assets/Features/Dialogue/Scripts/SlotRetratoDialogo.cs` — create
- `Assets/Features/Dialogue/Scripts/VistaDialogoJRPG.cs` — create
- `.meta` correspondientes — create

### Verification

- [x] Compilación limpia de ambos scripts (`dotnet build TempVerifyDialogo.csproj -nologo`, `0 Error(s)`).
- [x] Revisión estática de chequeos `!= null` sobre todas las referencias UI serializadas (`P-005`).

## Task T3: Implementar orquestador de diálogo, entrada y disparador reutilizable

**Priority:** P0  
**Dependencies:** T1, T2  
**Covers:** FR-002, FR-003, FR-004, FR-005, FR-006, FR-007, FR-008, FR-010, NFR-001, NFR-003, NFR-004, TD-004, TD-005

### Work

- [x] Crear `OrquestadorDialogoJRPG.cs` con `EstadoDialogo` (`Inactivo`, `Escribiendo`, `EsperandoAvance`), propiedades públicas de lectura (`EstaActivo`, `EstadoActual`, `IndiceIntervencionActual`), `secuenciaPorDefecto`, `iniciarAlComenzar`, `debugMode`, `UnityEvent` (`alIniciarDialogo`, `alFinalizarDialogo`) y eventos C# (`DialogoIniciado`, `IntervencionMostrada`, `DialogoFinalizado`).
- [x] Integrar `InputSystem_Actions` (`UI.Submit` y `UI.Click`) con ciclo de vida limpio (`Awake`/`OnEnable`/`OnDisable`/`OnDestroy`), bloqueo de consumo en el frame de inicio (`Time.frameCount == frameInicioDialogo`) y delegación en `public void ProcesarAvance()`.
- [x] Implementar el flujo en 2 tiempos: en `Escribiendo`, completa la línea si `permitirCompletadoRapido` está activo y pasa a `EsperandoAvance` mostrando el indicador; en `EsperandoAvance`, avanza a la siguiente intervención o ejecuta `FinalizarDialogo()`.
- [x] Implementar la gestión estricta de `objetoTurnoActivo`: apagar los `objetoTurno` declarados en los participantes al iniciar secuencia, activar el del turno actual, mantenerlo activo si repite turno consecutivo, y apagarlo al cambiar de hablante, al finalizar o en `OnDisable`/`OnDestroy`.
- [x] Implementar tolerancia defensiva ante `secuencia == null`, lista vacía, `indiceParticipante` inválido, `objetoTurno == null`, texto vacío y reinicio de `IniciarDialogo` sobre una conversación en curso.
- [x] Crear `DisparadorSecuenciaDialogo.cs` con `OrquestadorDialogoJRPG`, `SecuenciaDialogo` y `public void Disparar()`.

### Acceptance Criteria

- [x] Pulsar `Submit` o `Click` (o invocar `ProcesarAvance()`) mientras escribe completa la línea sin saltarla; pulsarlo al finalizar avanza o cierra.
- [x] Un `GameObjectTurno` se enciende en su turno, permanece encendido en turnos consecutivos del mismo dialogador y se apaga al cambiar de hablante o terminar.
- [x] Al finalizar, se oculta la vista, se limpian los retratos, se apaga cualquier `objetoTurnoActivo`, el estado vuelve a `Inactivo` y se emiten `alFinalizarDialogo` y `DialogoFinalizado`.
- [x] Se pueden ejecutar dos o más secuencias consecutivas sin residuos de estado ni excepciones en consola.

### Files

- `Assets/Features/Dialogue/Scripts/OrquestadorDialogoJRPG.cs` — create
- `Assets/Features/Dialogue/Scripts/DisparadorSecuenciaDialogo.cs` — create
- `.meta` correspondientes — create

### Verification

- [x] Compilación limpia (`dotnet build TempVerifyDialogo.csproj -nologo`, `0 Error(s)`).
- [x] Revisar en código que `OnDisable`/`OnDestroy` desactiven `objetoTurnoActivo` y liberen `InputSystem_Actions`.

## Task T4: Crear placeholders pixel art, perfiles del elenco y prefabs reutilizables

**Priority:** P0  
**Dependencies:** T1, T2, T3  
**Covers:** FR-001, FR-004, FR-009, NFR-001, NFR-002, NFR-003, TD-001, TD-002, TD-003

### Work

- [x] Generar 3 retratos placeholder pixel art originales propios (`96×96 px`, paleta distintiva por personaje, `P-006`) para `Juanchi`, `Gachi` y `Pachi`, más `IndicadorContinuarPlaceholder.png` (`16×16 px`).
- [x] Configurar sus `.png.meta` con `Texture Type: Sprite (2D and UI)`, `Filter Mode: Point (0)`, `Compression: None (0)` y `MipMaps: Off (0)`.
- [x] Crear los assets `Perfil_Juanchi.asset`, `Perfil_Gachi.asset` y `Perfil_Pachi.asset` con nombre visible y su sprite placeholder asignado.
- [x] Construir `SlotRetratoDialogo.prefab` (`288×288` = `3×` entero de `96×96`, `Image` con `preserveAspect = true` y `raycastTarget = false`, `Canvas` local con `overrideSorting = true` y componente `SlotRetratoDialogo`).
- [x] Construir `SistemaDialogoJRPG.prefab` con Canvas `ScreenSpaceOverlay` (`1920×1080`, `ScaleWithScreenSize`, `Match = 0.5`), contenedores `HorizontalLayoutGroup` Izquierda (`LowerLeft`) y Derecha (`LowerRight` + `reverseArrangement = true`), cuadro inferior oscuro de alto contraste (~`280 px`), etiqueta de nombre, `TMP_Text` (`LiberationSans SDF`), indicador de continuar y referencias completas en `VistaDialogoJRPG` y `OrquestadorDialogoJRPG`.

### Acceptance Criteria

- [x] Los 4 sprites placeholder tienen `Filter Mode: Point`, `Compression: None` y `MipMaps: Off` en sus `.meta`.
- [x] `SistemaDialogoJRPG.prefab` y `SlotRetratoDialogo.prefab` no tienen `Missing Script` ni referencias serializadas vacías (GUIDs validados 0 faltantes; verificado en Unity Editor).
- [x] Arrastrar `SistemaDialogoJRPG.prefab` a una escena permite configurar una conversación de 3+ personajes solo desde el Inspector.
- [x] En Game View 16:9 (`1920×1080` y `1280×720`), el cuadro inferior y 3 retratos simultáneos se ven nítidos y sin solapar el texto.

### Files

- `Assets/Features/Dialogue/Sprites/Placeholders/RetratoPlaceholder_Juanchi.png` — create
- `Assets/Features/Dialogue/Sprites/Placeholders/RetratoPlaceholder_Gachi.png` — create
- `Assets/Features/Dialogue/Sprites/Placeholders/RetratoPlaceholder_Pachi.png` — create
- `Assets/Features/Dialogue/Sprites/Placeholders/IndicadorContinuarPlaceholder.png` — create
- `Assets/Features/Dialogue/Data/Perfiles/Perfil_Juanchi.asset` — create
- `Assets/Features/Dialogue/Data/Perfiles/Perfil_Gachi.asset` — create
- `Assets/Features/Dialogue/Data/Perfiles/Perfil_Pachi.asset` — create
- `Assets/Features/Dialogue/Prefabs/SlotRetratoDialogo.prefab` — create
- `Assets/Features/Dialogue/Prefabs/SistemaDialogoJRPG.prefab` — create
- `.meta` correspondientes de carpetas y assets — create

### Verification

- [x] Auditoría de `.meta` con PowerShell confirmando `filterMode: 0` (Point) y `textureCompression: 0` (None) en `Assets/Features/Dialogue/Sprites/Placeholders/`.
- [x] Inspección en Unity Editor de ambos prefabs sin `Missing Script` ni advertencias de `OnValidate()`.

## Task T5: Crear escena de prueba standalone, validador PlayMode y verificar no regresión

**Priority:** P0  
**Dependencies:** T3, T4  
**Covers:** FR-001, FR-002, FR-003, FR-004, FR-005, FR-006, FR-007, FR-008, FR-009, FR-010, NFR-001, NFR-002, NFR-003, NFR-004

### Work

- [x] Crear `ValidadorDialogoJRPGPlayMode.cs` (`#if UNITY_EDITOR`, patrón de `ValidadorProyectilesPlayMode` / `ValidadorAlmaMulaPlayMode`) automatizando los 7 casos de `design.md` §15:
  1. `AvanceEnDosTiemposEIndicador`
  2. `MultiplesRetratosSimultaneos3Personajes`
  3. `ModoGameObjectTurnoEstricto`
  4. `ModoNarradorYNombreCondicional`
  5. `OverrideRetratoPorIntervencion`
  6. `CierreLimpioYReinicioConsecutivo`
  7. `ToleranciaErroresYReferenciasNulas`
- [x] Crear la escena `PruebaDialogoJRPG.unity` con `SistemaDialogoJRPG.prefab`, un `GameObject` visible de prueba para `GameObjectTurno`, una conversación demo completa (Juanchi Izq, Gachi Izq, Pachi Der, `GameObjectTurno`, Narrador), un `DisparadorSecuenciaDialogo` para probar una segunda charla consecutiva, y un objeto con `ValidadorDialogoJRPGPlayMode`.
- [x] Ejecutar las pruebas en PlayMode dentro de Unity Editor, corregir cualquier detalle detectado y confirmar ejecución final.

### Acceptance Criteria

- [x] `ValidadorDialogoJRPGPlayMode` reporta `7/7 casos PASS` en Unity Console sin errores ni excepciones.
- [x] En modo interactivo manual dentro de `PruebaDialogoJRPG.unity`, la conversación completa funciona con teclado (`Enter`/`Espacio`) y clic en 16:9, mostrando 3 retratos simultáneos nítidos, encendiendo/apagando el `GameObject` en su turno y permitiendo iniciar una segunda secuencia limpia.
- [x] `Assets/Features/Dialogue/Scripts/Dialogo.cs` presenta cero modificaciones (y `Nivel_00_Intro.unity` no fue modificado por esta spec).

### Files

- `Assets/Features/Dialogue/Tests/PlayMode/ValidadorDialogoJRPGPlayMode.cs` — create
- `Assets/Features/Dialogue/Tests/Scenes/PruebaDialogoJRPG.unity` — create
- `.meta` correspondientes — create

### Verification

- [x] Ejecución PlayMode en Unity Editor sobre `PruebaDialogoJRPG.unity`: `[DialogoJRPG] RESULTADO FINAL: 7/7 casos PASS` y Console limpia (confirmado por el usuario).
- [x] Prueba manual interactiva en Game View 16:9 (teclado `Submit` + clic; confirmada por el usuario).
- [x] Auditoría de no regresión: `git diff -- Assets/Features/Dialogue/Scripts/Dialogo.cs` vacío (`0` bytes) y `Nivel_00_Intro.unity` sin cambios respecto al estado previo a `/sdd-exec`.
