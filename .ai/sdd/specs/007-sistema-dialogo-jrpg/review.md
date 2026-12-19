# Review: Sistema de Diálogo JRPG Orquestable (F06)

> Requirements: @requirements.md
> Design: @design.md
> Tasks: @tasks.md

## Coverage Check

| Requirement | Expected Coverage | Status | Evidence / Notes |
|-------------|-------------------|--------|------------------|
| FR-001 | `VistaDialogoJRPG.cs`, `SistemaDialogoJRPG.prefab` | Pass | Cuadro inferior amplio (`CuadroDialogo`) con etiqueta de nombre condicional (`ActualizarNombre`, oculta `ContenedorNombre` si está vacío) y cuerpo TMP. |
| FR-002 | `SecuenciaDialogo.cs`, `ParticipanteDialogo.cs`, `IntervencionDialogo.cs` | Pass | Listas dinámicas `List<ParticipanteDialogo>` y `List<IntervencionDialogo>` para N dialogadores e intervenciones secuenciales. |
| FR-003 | `ModoPresenciaDialogador.cs`, `VistaDialogoJRPG.cs`, `OrquestadorDialogoJRPG.cs` | Pass | Soporta `RetratoIzquierdo`, `RetratoDerecho`, `GameObjectTurno` y `Narrador`. |
| FR-004 | `VistaDialogoJRPG.cs`, `SlotRetratoDialogo.cs`, `SistemaDialogoJRPG.prefab` | Pass | Entrada progresiva en `HorizontalLayoutGroup` izq/der (`2+` y `3+` retratos simultáneos), foco por tinte + `Canvas.overrideSorting` sin mover hermanos. |
| FR-005 | `OrquestadorDialogoJRPG.cs` (`ApagarObjetosDeParticipantes`, `ActualizarObjetoTurno`) | Pass | Encendido al entrar en turno, permanencia en turnos consecutivos del mismo hablante y apagado estricto al cambiar de turno, finalizar, deshabilitar o destruir. |
| FR-006 | `OrquestadorDialogoJRPG.cs`, `VistaDialogoJRPG.cs` | Pass | Efecto máquina de escribir con `caracteresPorSegundo`, avance JRPG en 2 tiempos (`UI.Submit` / `UI.Click` -> `ProcesarAvance()`) con guardia de primer frame e `IndicadorContinuar`. |
| FR-007 | `OrquestadorDialogoJRPG.cs`, `DisparadorSecuenciaDialogo.cs` | Pass | Soporta inicio automático e invocación repetible bajo demanda, limpieza de retratos y `GameObjectTurno`, ocultamiento de vista y emisión de `alFinalizarDialogo` / `DialogoFinalizado`. |
| FR-008 | `SecuenciaDialogo.cs`, `OrquestadorDialogoJRPG.cs`, `VistaDialogoJRPG.cs` | Pass | Tolerancia segura ante secuencia nula/vacía, `indiceParticipante` fuera de rango (resuelto como `Narrador`), sprite nulo, `objetoTurno` nulo y texto vacío. |
| FR-009 | `IntervencionDialogo.cs`, `Sprites/Placeholders/`, `PruebaDialogoJRPG.unity` | Pass | `retratoOverride` por intervención, 4 placeholders pixel art propios (`96×96` y `16×16`) y escena de prueba standalone. |
| FR-010 | `Dialogo.cs`, `Nivel_00_Intro.unity` | Pass | `Dialogo.cs` sin modificaciones (`git diff` vacío) y `Nivel_00_Intro.unity` no tocado por la implementación de `007`. |
| NFR-001 | `PerfilDialogador.cs`, `SecuenciaDialogo.cs`, `SistemaDialogoJRPG.prefab` | Pass | Autoría 100% configurable en Inspector sin escribir código por conversación. |
| NFR-002 | `SistemaDialogoJRPG.prefab`, `SlotRetratoDialogo.prefab`, `.png.meta` | Pass | Canvas `1920×1080` (`ScaleWithScreenSize`), retratos `288×288` (`3×` entero de `96×96`), `Filter Mode: Point`, `Compression: None`, contenedores por encima del nameplate. |
| NFR-003 | `OrquestadorDialogoJRPG.cs`, `SistemaDialogoJRPG.prefab` | Pass | Operable con teclado (`UI.Submit`) y ratón (`UI.Click`), cuadro oscuro de alto contraste y `permitirCompletadoRapido`. |
| NFR-004 | `OrquestadorDialogoJRPG.cs`, `VistaDialogoJRPG.cs`, `ValidadorDialogoJRPGPlayMode.cs` | Pass | Chequeos de nulidad en toda referencia UI/escena (`P-005`) y 7 casos automatizados en PlayMode. |

## Task Completion Check

| Task | Status | Evidence / Notes |
|------|--------|------------------|
| T1 | Pass | `Datos/*.cs` + `.meta` creados y compilados (`0 Error(s)`). |
| T2 | Pass | `SlotRetratoDialogo.cs` y `VistaDialogoJRPG.cs` + `.meta` creados, validados estáticamente y compilados. |
| T3 | Pass | `OrquestadorDialogoJRPG.cs` y `DisparadorSecuenciaDialogo.cs` + `.meta` creados y compilados. |
| T4 | Pass | 4 PNGs placeholder (`96×96` / `16×16`) con `.meta` `Point`/`None`, `Perfil_Juanchi/Gachi/Pachi.asset`, `SlotRetratoDialogo.prefab` y `SistemaDialogoJRPG.prefab` con `0` GUIDs faltantes. |
| T5 | Pass | `ValidadorDialogoJRPGPlayMode.cs` y `PruebaDialogoJRPG.unity` creados; PlayMode e interacción confirmados por el usuario en Unity Editor; `Dialogo.cs` sin cambios. |

## Design Check

| Design Area / Decision | Status | Notes |
|------------------------|--------|-------|
| TD-001 (Modelo híbrido `PerfilDialogador` + `SecuenciaDialogo`) | Pass | `PerfilDialogador` reutilizable para Juanchi/Gachi/Pachi + `ParticipanteDialogo` en escena con referencia directa a `GameObject`. |
| TD-002 (Canvas `1920×1080` + retratos `Point` `3×`) | Pass | Canvas `ScreenSpaceOverlay` `1920×1080`, `SlotRetratoDialogo` `288×288` con `preserveAspect = true` y `raycastTarget = false`. |
| TD-003 (Prioridad con `Canvas.overrideSorting` local) | Pass | `SlotRetratoDialogo` actualiza `overrideSorting = true` y `sortingOrder` relativo sin usar `SetAsLastSibling()`. |
| TD-004 (`InputSystem_Actions` + `ProcesarAvance()`) | Pass | Consume `UI.Submit` / `UI.Click` con bloqueo en `Time.frameCount == frameInicioDialogo`. |
| TD-005 (Desacoplamiento Orquestador / Vista) | Pass | `OrquestadorDialogoJRPG` gestiona estado/turnos e invoca `VistaDialogoJRPG` sin mezclar TMP ni layout. |

## Code Quality Check

- [x] Sigue las convenciones del proyecto (`conventions.md`: Vertical Slice en `Assets/Features/Dialogue/`, `[SerializeField]`, `[Header]`, `[Tooltip]`, `PascalCase`/`camelCase`, docstrings XML).
- [x] Sin duplicación innecesaria y responsabilidades separadas (`P-004`).
- [x] Estados vacíos, nulos, índices fuera de rango y cierre en `OnDisable`/`OnDestroy` manejados de forma defensiva (`P-005`).
- [x] Creación original propia en placeholders (`P-006`) y estándar `Filter Mode: Point` / `Compression: None` (`P-007`).
- [x] Accesibilidad cubierta (`UI.Submit` + `UI.Click`, avance en 2 tiempos, alto contraste).
- [x] Sin complejidad innecesaria ni `.asmdef` extras.

## Verification

```text
Command: & "C:\Program Files\Unity\Hub\Editor\6000.5.9f1\Editor\Data\DotNetSdk\dotnet.exe" build Assembly-CSharp.csproj -nologo
Exit code: 0
Summary: Build succeeded. 0 Error(s), 1 Warning(s) preexistente en AdministradorEscenas.cs (0 warnings en los 10 scripts de Dialogue).
Verdict: PASS
```

```text
Command: Auditoría PowerShell de .png.meta (Assets/Features/Dialogue/Sprites/Placeholders/), resolución de GUIDs y git diff -- Assets/Features/Dialogue/Scripts/Dialogo.cs
Exit code: 0
Summary: Los 4 placeholders tienen textureType: 8 | spriteMode: 1 | filterMode: 0 | textureCompression: 0 | enableMipMap: 0 | spritePixelsToUnits: 16; 0 GUIDs faltantes en .asset/.prefab/.unity; Dialogo.cs diff vacío (0 bytes).
Verdict: PASS
```

```text
Command: Ejecución manual en PlayMode dentro de Unity Editor sobre Assets/Features/Dialogue/Tests/Scenes/PruebaDialogoJRPG.unity
Exit code: N/A (manual en Unity Editor)
Summary: Confirmado por el usuario en Unity Editor ("Funciona perfectamente") con la escena activa PruebaDialogoJRPG.unity.
Verdict: PASS
```

## Issues Found

### Issue 1: Ocultamiento inmediato de slots al destruir retratos en `LimpiarRetratos()`

- **Severity:** Low
- **File:** `Assets/Features/Dialogue/Scripts/VistaDialogoJRPG.cs` (líneas 198–216)
- **Problem:** En Unity, `Destroy(par.Value.gameObject)` difiere la destrucción real del `GameObject` hasta el final del frame actual. Si un consumidor externo invoca sincrónicamente `IniciarDialogo(siguienteSecuencia)` *dentro* del callback `DialogoFinalizado`, la vista limpia la lista de seguimiento pero los slots de la charla anterior permanecen visibles en el `HorizontalLayoutGroup` durante ese único frame de transición antes de desaparecer.
- **Requirement/Task Impact:** `FR-007` (limpieza inmediata al encadenar secuencias en el mismo frame dentro de `DialogoFinalizado`).
- **Suggested Fix:** En `VistaDialogoJRPG.LimpiarRetratos()`, llamar a `par.Value.gameObject.SetActive(false);` justo antes de `Destroy(par.Value.gameObject);` (no bloqueante para esta entrega; ya funciona limpiamente entre frames o desde disparadores separados).

## Verdict

- [ ] Approved
- [x] Approved with follow-ups
- [ ] Needs fixes
