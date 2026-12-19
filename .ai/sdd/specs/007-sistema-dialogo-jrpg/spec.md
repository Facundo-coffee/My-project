# Feature: Sistema de Diálogo JRPG Orquestable (F06)

> Plan: @../../PLAN.md
> Status: Approved
> Migrated: 2026-12-18 (requirements.md + design.md)

## Player Experience (WHAT)

### Overview

Esta feature provee un sistema de diálogo reutilizable estilo JRPG clásico para *Juancito de Adrogué*, compuesto por un cuadro de texto amplio en la zona inferior de la pantalla y soporte para retratos pixel art close-up (más detallados que los sprites de juego) y objetos activables por turno.

Permite orquestar conversaciones con cualquier cantidad de dialogadores —pensado inicialmente para **Juanchi**, **Gachi**, **Pachi**, NPCs y jefes— sin escribir código nuevo para cada escena, sirviendo como base para las escenas, diálogos y cinemáticas del juego antes de producir el arte final de retratos (`F19`) y sprites de escena (`F20`).

### Business Context

- **Valor de producto:** Habilita la narrativa progresiva del elenco completo (Juanchi, Gachi, Pachi y figuras del folclore como Segundo) manteniendo a Juancito como único personaje jugable del prototipo (`P-001`).
- **Señales de éxito:**
  - El equipo puede configurar y probar conversaciones de 1, 2, 3 o más dialogadores directamente desde el editor sin modificar código.
  - Los diálogos se leen con claridad y responden al flujo clásico JRPG (avance en 2 tiempos con teclado o clic).
  - La escena actual `Nivel_00_Intro` sigue funcionando sin regresiones.
- **Restricciones relevantes:**
  - Estética Pixel Art nítida coherente con el proyecto (`P-007`, `art-pipeline.md`).
  - Tolerancia a referencias faltantes y transiciones de escena sin errores de consola (`P-005`).
  - Creación original / placeholders propios sin assets de terceros (`P-006`).

### User Stories

#### US-001: Leer un diálogo JRPG con avance cómodo y sin saltos accidentales

**As a** jugador de *Juancito de Adrogué*  
**I want to** leer las conversaciones en un cuadro inferior estilo JRPG con texto progresivo y avanzar con teclado o clic en dos tiempos  
**So that** pueda disfrutar la historia a mi ritmo sin saltarme líneas por accidente.

**Acceptance Criteria:**
- [ ] Al iniciar un diálogo, se muestra un cuadro de diálogo amplio en la zona inferior de la pantalla con el texto revelado carácter por carácter.
- [ ] Si pulso avanzar (teclado `Submit` o clic) mientras la línea se está escribiendo y el completado rápido está habilitado, la línea completa se muestra instantáneamente sin pasar a la siguiente.
- [ ] Cuando la línea termina de escribirse, aparece un indicador visual de "continuar".
- [ ] Al pulsar avanzar con la línea ya completa, se muestra la siguiente intervención o se cierra el diálogo si era la última.

#### US-002: Identificar claramente quién habla entre 3 o más dialogadores simultáneos

**As a** jugador  
**I want to** ver los retratos close-up de los personajes participantes (como Juanchi, Gachi y Pachi) dispuestos a izquierda y derecha, destacando al hablante actual y atenuando a quienes escuchan  
**So that** reconozca de inmediato quién dice cada línea en conversaciones grupales.

**Acceptance Criteria:**
- [ ] Un diálogo admite N dialogadores (1, 2, 3 o más) en una misma conversación.
- [ ] Cada dialogador con retrato aparece en el lado configurado (**Izquierdo** o **Derecho**) la primera vez que habla y permanece visible durante el resto de esa conversación.
- [ ] Un mismo lado (izquierdo o derecho) puede mostrar más de un retrato simultáneamente sin romper la lectura del cuadro de diálogo (por ejemplo, 2 a la izquierda y 1 a la derecha).
- [ ] En cada turno, el retrato del hablante actual se muestra resaltado (color/brillo pleno y prioridad visual) y el resto de los retratos visibles se muestran atenuados.
- [ ] El nombre del dialogador activo se muestra de forma visible y se oculta limpiamente cuando la intervención corresponde a un narrador sin nombre.

#### US-003: Activar y apagar un GameObject específico durante el turno de un dialogador

**As a** diseñador/desarrollador de escenas y cinemáticas  
**I want to** asignar a un dialogador un `GameObject` que se encienda en su turno y se apague al cambiar de turno  
**So that** pueda presentar personajes u objetos especiales (retratos animados, elementos de escena o indicadores propios) de forma sincronizada con el diálogo.

**Acceptance Criteria:**
- [ ] Si un dialogador está configurado en modo `GameObject`, el objeto asignado se activa al comenzar su turno.
- [ ] Al pasar a un turno de otro dialogador (o al finalizar el diálogo), el `GameObject` del turno anterior se desactiva automáticamente.
- [ ] Si un dialogador en modo `GameObject` tiene dos turnos consecutivos, su `GameObject` permanece activo durante ambos turnos y se apaga recién al cambiar de dialogador o terminar la conversación.
- [ ] Durante el turno de un dialogador en modo `GameObject` o narrador, cualquier retrato previamente visible queda atenuado (ningún retrato figura como hablante activo).

#### US-004: Orquestar y reutilizar conversaciones en escenas o cinemáticas sin romper la intro actual

**As a** desarrollador del juego  
**I want to** iniciar diálogos tanto automáticamente al cargar una escena como bajo demanda (múltiples veces en una misma escena), recibiendo una notificación al terminar y dejando la escena limpia  
**So that** pueda usar el mismo sistema en intros, cinemáticas y escenas jugables sin afectar `Nivel_00_Intro`.

**Acceptance Criteria:**
- [ ] El sistema puede configurarse para iniciar un diálogo automáticamente o dispararse bajo demanda desde otra acción o evento.
- [ ] Al finalizar la última intervención, el sistema oculta el cuadro de diálogo, limpia/oculta los retratos visibles, apaga cualquier `GameObject` activo del diálogo y dispara un evento de finalización.
- [ ] Tras finalizar un diálogo, es posible iniciar una nueva conversación diferente en la misma escena sin conservar retratos, textos ni estados residuales de la anterior.
- [ ] El `Dialogo.cs` actual y la escena `Nivel_00_Intro` continúan funcionando exactamente igual que antes.

### Functional Requirements

#### FR-001: Cuadro de diálogo JRPG inferior y visualización de nombre — Must Have

WHEN una conversación está activa  
THE SYSTEM SHALL mostrar un cuadro de diálogo amplio en la zona inferior de la pantalla con el texto de la intervención actual y el nombre del hablante (ocultando el indicador de nombre cuando el hablante no tenga nombre configurado)  
SO THAT la presentación reproduzca la legibilidad clásica de un JRPG y admita también intervenciones de narrador.

#### FR-002: Soporte para N dialogadores e intervenciones secuenciales — Must Have

THE SYSTEM SHALL permitir definir conversaciones con cualquier cantidad de dialogadores (`N >= 1`, incluyendo 3 o más personajes como Juanchi, Gachi y Pachi) y cualquier cantidad de intervenciones ordenadas  
SO THAT una misma escena o cinemática pueda alternar libremente entre todos los personajes necesarios sin límites fijos de participantes.

#### FR-003: Modos de presencia visual por dialogador — Must Have

THE SYSTEM SHALL permitir configurar para cada dialogador uno de los siguientes modos de presentación:
1. **Retrato Izquierdo:** muestra su sprite close-up en la zona izquierda sobre/junto al cuadro de diálogo.
2. **Retrato Derecho:** muestra su sprite close-up en la zona derecha sobre/junto al cuadro de diálogo.
3. **GameObject por turno:** activa un `GameObject` asignado durante su turno y lo desactiva al salir de turno.
4. **Narrador / Sin visual:** muestra solo el cuadro de texto sin retrato ni `GameObject`.  
SO THAT el equipo tenga flexibilidad total para conversaciones estándar, personajes en escena y narración.

#### FR-004: Retratos simultáneos múltiples (2, 3 o más) con entrada progresiva y foco activo — Must Have

WHEN comienza el turno de un dialogador en modo Retrato Izquierdo o Retrato Derecho  
THE SYSTEM SHALL:
- mostrar su retrato en el lado configurado si aún no estaba visible en la conversación actual (entrada progresiva);
- mantener visibles los retratos de los demás dialogadores que ya participaron en la conversación actual, admitiendo múltiples retratos en un mismo lado (izquierdo o derecho);
- resaltar visualmente el retrato del hablante actual (color/brillo pleno y prioridad visual al frente) y atenuar todos los demás retratos visibles  
SO THAT en conversaciones grupales (como Juanchi, Gachi y Pachi) se perciba tanto quiénes participan como quién tiene la palabra en cada momento.

#### FR-005: Encendido y apagado estricto de `GameObject` por turno — Must Have

WHEN el turno cambia desde o hacia un dialogador configurado en modo `GameObject`  
THE SYSTEM SHALL encender el `GameObject` asignado al entrar en su turno, mantenerlo encendido si repite turno consecutivo, y apagarlo inmediatamente al cambiar hacia otro dialogador o al finalizar la conversación  
SO THAT nunca queden objetos de turnos anteriores encendidos por error.

#### FR-006: Efecto máquina de escribir, avance en 2 tiempos e indicador de continuación — Must Have

WHEN se muestra una intervención de texto  
THE SYSTEM SHALL revelar los caracteres progresivamente a una velocidad configurable (caracteres por segundo) y ocultar el indicador de continuación mientras escribe;  
WHEN el jugador pulsa la acción de avance (teclado `Submit` o clic)  
IF la línea aún se está escribiendo y el completado instantáneo está habilitado  
THE SYSTEM SHALL mostrar de inmediato la línea completa sin avanzar a la siguiente intervención;  
WHEN la línea completa es visible  
THE SYSTEM SHALL mostrar un indicador visual de "continuar" y, ante la siguiente acción de avance, pasar a la siguiente intervención o finalizar la conversación si era la última  
SO THAT el jugador controle el ritmo de lectura con una sola interacción natural y sin saltos accidentales.

#### FR-007: Ciclo de vida reutilizable, limpieza de estado y evento de finalización — Must Have

WHEN se inicia una conversación (automáticamente al iniciar o bajo demanda)  
THE SYSTEM SHALL inicializar un estado limpio sin rastros de conversaciones previas;  
WHEN se completa la última intervención  
THE SYSTEM SHALL ocultar la interfaz de diálogo, retirar los retratos de esa conversación, apagar cualquier `GameObject` de turno activo y emitir una notificación/evento de diálogo finalizado  
SO THAT una misma escena pueda encadenar acciones (transiciones, cinemáticas, eventos) o reproducir múltiples diálogos consecutivos de forma confiable.

#### FR-008: Tolerancia a configuraciones vacías o referencias faltantes — Must Have

WHEN se intenta iniciar una conversación sin intervenciones válidas, o una intervención referencia un sprite faltante, un nombre vacío o un `GameObject` nulo  
THE SYSTEM SHALL continuar o finalizar de forma segura sin lanzar excepciones ni bloquear el flujo del juego  
SO THAT errores menores de carga de datos no rompan las escenas en ejecución (`P-005`).

#### FR-009: Retrato configurable por intervención y placeholders de verificación — Should Have

THE SYSTEM SHALL permitir asignar retratos placeholder o sobreescribir el sprite de un dialogador en una intervención concreta (cuando se desee variar pose/expresión) y proveer una escena o configuración de prueba con 3+ dialogadores (incluyendo modos Izquierdo, Derecho, `GameObject` y Narrador)  
SO THAT el sistema sea completamente verificable antes de finalizar el arte definitivo de `F19`.

#### FR-010: Convivencia sin regresión con `Dialogo.cs` y `Nivel_00_Intro` — Must Have

THE SYSTEM SHALL operar sin modificar el comportamiento ni romper referencias del componente legacy `Dialogo.cs` ni de la escena `Nivel_00_Intro`  
SO THAT el flujo actual del prototipo permanezca intacto hasta decidir su migración explícita.

### Non-Functional Requirements

#### NFR-001: Usabilidad y Autoría
- Un integrante del equipo debe poder armar una conversación nueva de 3+ dialogadores (configurando nombres, lados izq/der o `GameObject`, sprites y textos) únicamente desde el Inspector de Unity, sin escribir código.

#### NFR-002: Coherencia Visual Pixel Art y Legibilidad
- Los retratos close-up y elementos visuales del cuadro deben preservar renderizado nítido estilo Pixel Art (sin desenfoque bilinear) y mantenerse legibles en pantalla 16:9 (resolución de referencia del proyecto `480×270` / escalado 1080p) sin solapar ni cortar el texto cuando haya 3 retratos simultáneos en pantalla.

#### NFR-003: Accesibilidad
- El diálogo debe ser completamente operable tanto con teclado (`Submit`) como con ratón (clic), mantener alto contraste entre el fondo del cuadro y el texto, y respetar la opción de acelerar/completar la escritura instantáneamente (`conventions.md`).

#### NFR-004: Confiabilidad y Estabilidad
- Cero errores o excepciones en consola (`NullReferenceException`, `MissingReferenceException`) al iniciar, avanzar, finalizar o reiniciar múltiples conversaciones consecutivas, incluso ante referencias opcionales vacías (`P-005`).

### Out of Scope

- Producción del arte pixel art final de retratos close-up de Juanchi, Gachi, Pachi y Segundo (pertenece a **`F19`**).
- Producción de sprites `1:1` en mundo de Gachi y Pachi para escenas y cinemáticas (pertenece a **`F20`**).
- Blips de voz diferenciados por dialogador, animaciones de retrato al hablar, triggers físicos de mundo y pausa automática del movimiento de Juancito durante diálogos (pertenece a **`F21`**).
- Diálogos ramificados con opciones múltiples o árboles de decisión (fuera del alcance del proyecto en `PLAN.md`).
- Migración de `Nivel_00_Intro` o eliminación del componente legacy `Dialogo.cs` (decisión `D-004`).
- Botón/atajo dedicado para omitir toda una conversación completa de una sola vez (decisión `D-003`).

### Decisions

#### D-001: Soporte de múltiples retratos simultáneos (2, 3 o más) en el MVP

**Decision:** Incluir soporte para 2, 3 o más retratos simultáneos en pantalla dentro del MVP de `F06`, junto con el modo `GameObject` por turno y líneas de narrador.  
**Reason:** El elenco principal previsto tiene 3 personajes (Juanchi, Gachi y Pachi), por lo que prever conversaciones con 3 retratos simultáneos desde el inicio evita rehacer la disposición después.  
**Source:** Q-001  
**Impacts:** US-002, FR-003, FR-004, NFR-002 (y actualización menor en `PLAN.md` moviendo múltiples retratos simultáneos de `F21` a `F06`).

#### D-002: Entrada progresiva, múltiples retratos por lado, resaltado activo y `GameObject` estricto por turno

**Decision:** Los retratos entran al hablar por primera vez y permanecen visibles en su lado asignado (pudiendo convivir varios en el mismo lado), destacando al hablante actual y atenuando a los demás; el modo `GameObject` enciende el objeto solo en el turno de ese dialogador y lo apaga al salir de turno.  
**Reason:** Reproduce el flujo natural de los JRPG clásicos, escala limpiamente a 3+ personajes y mantiene el comportamiento explícito pedido para `GameObject`.  
**Source:** Q-002  
**Impacts:** US-002, US-003, FR-004, FR-005.

#### D-003: Avance JRPG en 2 tiempos con indicador visual de continuación

**Decision:** Usar una única acción de avance sensible al contexto (teclado `Submit` o clic): completa la línea si está escribiendo (si está habilitado) y avanza a la siguiente cuando la línea terminó, mostrando un indicador visual de "continuar".  
**Reason:** Evita saltos accidentales de líneas sin leer y se alinea con la experiencia JRPG clásica y las convenciones de accesibilidad del proyecto.  
**Source:** Q-003  
**Impacts:** US-001, FR-006, NFR-003, Out of Scope.

#### D-004: Sistema reutilizable autocontenido sin migrar `Nivel_00_Intro` en esta spec

**Decision:** El sistema soporta tanto inicio automático como invocación bajo demanda repetible con limpieza total al cerrar, entregándose validado de forma independiente sin tocar `Dialogo.cs` ni `Nivel_00_Intro`.  
**Reason:** Habilita reutilización en niveles, cinemáticas y escenas futuras sin introducir riesgo de regresión sobre la intro existente.  
**Source:** Q-004  
**Impacts:** US-004, FR-007, FR-010, Out of Scope.

### Questions

#### Q-001: ¿Cómo debe comportarse la presencia visual de los dialogadores en cada turno?

**Status:** answered  
**Why it matters:** Define los estados visibles por turno y si los retratos simultáneos entran en el MVP (`F06`) o en `F21`.  
**Recommended:** Opción A (un hablante activo por turno) — el usuario eligió **Opción B ampliada a 3+ retratos simultáneos** (`D-001`).

| Option | Answer | Choose this if... | Impact |
|--------|--------|-------------------|--------|
| A | Un hablante activo visible por turno (izq/der/`GameObject`/narrador) | MVP mínimo con un solo retrato a la vez | Mantiene retratos simultáneos en `F21` |
| B (Elegida, ampliada a 3+) | Múltiples retratos simultáneos (2, 3 o más) + modo `GameObject` + narrador | El elenco tiene 3 personajes y se prevén charlas grupales | Promueve retratos simultáneos y atenuación a `F06` (`D-001`) |
| C | Solo retrato o `GameObject` obligatorio (sin narrador) | No habrá textos sin hablante | Impide narraciones puras |

#### Q-002: ¿Cómo entran, se acomodan y se destacan 3 o más retratos simultáneos?

**Status:** answered  
**Why it matters:** Fija cuándo aparece cada personaje y cómo conviven varios retratos en un mismo lado.  
**Recommended:** Opción A — elegida por el usuario (`D-002`).

| Option | Answer | Choose this if... | Impact |
|--------|--------|-------------------|--------|
| A (Elegida) | Entrada al hablar + múltiples retratos por lado + hablante resaltado y oyentes atenuados + `GameObject` on/off por turno | Escala a 3+ personajes sin configuración extra por línea | Define `FR-004` y `FR-005` (`D-002`) |
| B | Todos los retratos visibles desde el inicio del diálogo | Querés ver al elenco completo desde la línea 1 | Requiere declarar participantes iniciales |
| C | Entrada progresiva + control explícito de salida/entrada por línea | Necesitás coreografía de entradas/salidas en una misma charla | Suma configuración por línea |

#### Q-003: ¿Cómo responde el sistema al input de avance durante la escritura?

**Status:** answered  
**Why it matters:** Evita saltos accidentales de texto y define la UX de teclado/ratón.  
**Recommended:** Opción A — elegida por el usuario (`D-003`).

| Option | Answer | Choose this if... | Impact |
|--------|--------|-------------------|--------|
| A (Elegida) | Avance en 2 tiempos (teclado `Submit` o clic) + indicador visual de continuar | Estándar JRPG sin saltos accidentales | Define `FR-006` y `NFR-003` (`D-003`) |
| B | Igual a A + atajo para omitir toda la conversación | Se requiere salto completo de escenas | Agrega acción secundaria de skip |
| C | Conservar comportamiento actual de `Dialogo.cs` | No cambiar la entrada legacy | Propenso a saltar líneas sin leer |

#### Q-004: ¿Cómo inicia/cierra el diálogo y cuál es su relación con `Nivel_00_Intro`?

**Status:** answered  
**Why it matters:** Define reutilización en múltiples escenas y si migrar `Nivel_00_Intro` entra en esta spec.  
**Recommended:** Opción A — elegida por el usuario (`D-004`).

| Option | Answer | Choose this if... | Impact |
|--------|--------|-------------------|--------|
| A (Elegida) | Reutilizable (auto-inicio o bajo demanda), limpieza al cerrar, sin tocar `Nivel_00_Intro` | Querés un componente listo para escenas/cinemáticas sin riesgo de regresión | Define `FR-007` y `FR-010` (`D-004`) |
| B | Igual a A + migrar `Nivel_00_Intro` en esta misma spec | Querés unificar desde ya la intro | Suma criterios y pruebas sobre `Nivel_00_Intro` |
| C | Solo auto-inicio de una conversación por escena | Solo se usará en pantallas de intro | Limita reutilización en niveles |

### Glossary

- **Dialogador (Speaker):** Personaje o entidad que emite una o más intervenciones en una conversación (ej. Juanchi, Gachi, Pachi, Segundo, Narrador).
- **Intervención (Línea / Turno):** Cada entrada secuencial de una conversación, compuesta por el dialogador asignado, el texto a mostrar y, opcionalmente, una variante de retrato.
- **Retrato Close-Up:** Sprite pixel art de primer plano más detallado que los sprites in-game, mostrado en el lado izquierdo o derecho asociado al cuadro de diálogo.
- **Modo `GameObject` por turno:** Modo de presentación donde el dialogador no usa un slot de retrato estándar, sino un `GameObject` asignado que se activa únicamente durante su turno y se desactiva al concluirlo.
- **Avance en 2 tiempos:** Interacción clásica JRPG donde pulsar avanzar mientras escribe completa la línea actual, y pulsar nuevamente cuando terminó pasa a la siguiente intervención.


## Technical Design (HOW)

### 1. Summary

El sistema se implementará como un módulo autocontenido dentro de `Assets/Features/Dialogue/`, separado en tres responsabilidades claras (`P-004`): **datos configurables** (enfoque híbrido: `PerfilDialogador` como `ScriptableObject` reutilizable + `SecuenciaDialogo` serializada en escena con referencias directas a `GameObject`), **orquestación de estado y entrada** (`OrquestadorDialogoJRPG`), y **presentación UI** (`VistaDialogoJRPG` + `SlotRetratoDialogo`).

El Canvas UI reutiliza la configuración estándar del proyecto (`ScreenSpaceOverlay`, `1920×1080`, `ScaleWithScreenSize`, `Match = 0.5`), soportando 2, 3 o más retratos simultáneos en contenedores Izquierdo y Derecho con entrada progresiva, resaltado por color/prioridad de capa sin alterar el orden horizontal, y encendido/apagado estricto de `GameObject` por turno. El componente legacy `Dialogo.cs` y la escena `Nivel_00_Intro.unity` permanecen sin cambios.

### 2. Requirements Mapping

| Requirement | Design Coverage |
|-------------|-----------------|
| FR-001 | §§3, 4, 5, 10 (`VistaDialogoJRPG`: cuadro inferior, nameplate condicional) |
| FR-002 | §§3, 5 (`SecuenciaDialogo`: listas dinámicas de N participantes y N intervenciones) |
| FR-003 | §§3, 5 (`ModoPresenciaDialogador`: Izquierdo, Derecho, GameObjectTurno, Narrador) |
| FR-004 | §§3, 5, 8, 13 (`VistaDialogoJRPG` + `SlotRetratoDialogo`, `TD-002`, `TD-003`) |
| FR-005 | §§3, 5, 8, 9 (`OrquestadorDialogoJRPG`: transición estricta de `objetoTurnoActivo`) |
| FR-006 | §§3, 6, 8, 10 (`EstadoDialogo`, `ProcesarAvance`, `InputSystem_Actions`, `TD-004`) |
| FR-007 | §§3, 6, 8 (`IniciarDialogo`, `FinalizarDialogo`, limpieza completa y `UnityEvent`) |
| FR-008 | §§3, 9 (validaciones defensivas contra secuencias vacías, índices inválidos y nulos) |
| FR-009 | §§4, 5, 15 (`retratoOverride` por intervención, placeholders propios y `PruebaDialogoJRPG`) |
| FR-010 | §§4, 12 (`Dialogo.cs` y `Nivel_00_Intro.unity` sin modificaciones) |
| NFR-001 | §§3, 5, 13 (`TD-001`: autoría 100% desde Inspector sin código por charla) |
| NFR-002 | §§3, 10, 13 (`TD-002`: Canvas `1920×1080`, `Point`, escala entera de retratos `96×96` -> `288×288`) |
| NFR-003 | §§3, 10 (`UI.Submit` + `UI.Click`, contraste, `permitirCompletadoRapido`) |
| NFR-004 | §§3, 9, 15 (chequeos de nulidad `P-005` y validador PlayMode dedicado) |

### 3. Technical Approach

#### Responsabilidades de componentes

- **Capa de Datos (`Assets/Features/Dialogue/Scripts/Datos/`):**
  - `ModoPresenciaDialogador` (`enum`): `RetratoIzquierdo`, `RetratoDerecho`, `GameObjectTurno`, `Narrador`.
  - `PerfilDialogador` (`ScriptableObject`): almacena identidad reutilizable del personaje (`nombreVisible`, `retratoPorDefecto`, `voltearSiDerecha`). Permite crear assets para `Juanchi`, `Gachi`, `Pachi`, `Segundo` y reemplazar sprites en un solo lugar al llegar `F19`.
  - `ParticipanteDialogo` (`[Serializable]`): instancia de un dialogador dentro de una conversación concreta (`perfil` opcional, `nombreOverride`, `retratoOverride`, `modoPresencia`, `objetoTurno` como referencia directa a `GameObject` de escena).
  - `IntervencionDialogo` (`[Serializable]`): cada turno de texto (`indiceParticipante`, `texto` con `[TextArea]`, `retratoOverride` opcional para variar pose/expresión en una línea puntual).
  - `SecuenciaDialogo` (`[Serializable]`): agrupa `participantes`, `intervenciones`, `caracteresPorSegundo` y `permitirCompletadoRapido`.

- **Orquestación (`OrquestadorDialogoJRPG`):**
  - Posee la máquina de estados (`Inactivo`, `Escribiendo`, `EsperandoAvance`), el índice de intervención actual, la lectura de entrada (`InputSystem_Actions` sobre `UI.Submit` y `UI.Click`) y la gestión estricta del `GameObject` activo por turno (`objetoTurnoActivo`).
  - Soporta inicio automático (`iniciarAlComenzar`) e inicio bajo demanda (`IniciarDialogo()` / `IniciarDialogo(SecuenciaDialogo)`).
  - Protege el primer frame de apertura (`frameInicioDialogo == Time.frameCount`) para evitar que el mismo clic/Submit que abrió la charla complete instantáneamente la primera línea.
  - Emite eventos desacoplados al iniciar y finalizar (`UnityEvent dialogoFinalizado` y evento C# `event Action DialogoFinalizado`).

- **Presentación UI (`VistaDialogoJRPG` y `SlotRetratoDialogo`):**
  - `VistaDialogoJRPG` administra la visibilidad del panel raíz, el cuadro de diálogo inferior, la etiqueta de nombre (se oculta si el nombre resuelto es vacío), el `TMP_Text` con `maxVisibleCharacters` (compatible con Rich Text), el indicador visual de "continuar" y los dos contenedores de retratos (`contenedorIzquierda` y `contenedorDerecha`).
  - Para soportar **2, 3 o más retratos simultáneos** sin que cambien de posición horizontal al alternar turnos, cada contenedor usa un `HorizontalLayoutGroup` (`LowerLeft` a la izquierda; `LowerRight` con `reverseArrangement = true` a la derecha para crecer desde el borde exterior hacia el centro).
  - Cada retrato visible se instancia desde `SlotRetratoDialogo.prefab` la primera vez que habla ese `indiceParticipante` y se registra en `Dictionary<int, SlotRetratoDialogo>`.
  - En cada cambio de turno, `SlotRetratoDialogo.AplicarFoco(bool activo)` cambia el tinte (`colorActivo = Color.white` vs `colorAtenuado = Color(0.45f, 0.45f, 0.45f, 1f)`), aplica un leve énfasis vertical opcional sobre el hijo visual y ajusta un `Canvas` local (`overrideSorting = true`, `sortingOrder` mayor para el activo) para traerlo al frente **sin llamar a `SetAsLastSibling()`** ni mover su celda en el layout.

- **Disparador reutilizable opcional (`DisparadorSecuenciaDialogo`):**
  - Componente liviano opcional que aloja una `SecuenciaDialogo` adicional y expone `public void Disparar()` para invocar `orquestador.IniciarDialogo(secuencia)` desde botones UI, eventos de escena o futuras cinemáticas sin duplicar Canvas.

#### Resolución de visuales por turno

1. Se resuelve el `ParticipanteDialogo` usando `intervencion.indiceParticipante` (si está fuera de rango, se trata de forma segura como `Narrador`).
2. Se resuelve `nombre`: `participante.nombreOverride` si no está vacío; si no, `perfil.nombreVisible`; si ambos están vacíos, se oculta la etiqueta de nombre.
3. **Gestión de `GameObjectTurno`:**
   - Si el nuevo participante es `GameObjectTurno`, `nuevoObjeto = participante.objetoTurno`; en cualquier otro modo, `nuevoObjeto = null`.
   - Si `objetoTurnoActivo != null && objetoTurnoActivo != nuevoObjeto`, se ejecuta `objetoTurnoActivo.SetActive(false)`.
   - Si `nuevoObjeto != null` y no estaba activo, se ejecuta `nuevoObjeto.SetActive(true)`. Si repite turno consecutivo, permanece encendido sin parpadeo.
   - `objetoTurnoActivo = nuevoObjeto`.
4. **Gestión de retratos:**
   - Si el modo es `RetratoIzquierdo` o `RetratoDerecho`, se resuelve `sprite = intervencion.retratoOverride ?? participante.ResolverRetrato()`.
   - Si no existe aún un `SlotRetratoDialogo` para `indiceParticipante` y `sprite != null`, se instancia en el contenedor correspondiente. Si ya existe y `sprite != null`, se actualiza su sprite (`FR-009`).
   - Se marca ese slot como activo y todos los demás slots visibles como atenuados.
   - Si el modo es `GameObjectTurno` o `Narrador`, todos los slots de retrato previamente visibles se marcan como atenuados.

### 4. Component / Module Structure

```text
Assets/Features/Dialogue/
  Scripts/
    Dialogo.cs                                # Legacy intacto (Nivel_00_Intro, FR-010)
    Datos/
      ModoPresenciaDialogador.cs
      PerfilDialogador.cs
      ParticipanteDialogo.cs
      IntervencionDialogo.cs
      SecuenciaDialogo.cs
    OrquestadorDialogoJRPG.cs
    VistaDialogoJRPG.cs
    SlotRetratoDialogo.cs
    DisparadorSecuenciaDialogo.cs
  Data/
    Perfiles/
      Perfil_Juanchi.asset
      Perfil_Gachi.asset
      Perfil_Pachi.asset
  Sprites/
    Placeholders/
      RetratoPlaceholder_Juanchi.png          # 96x96 px, Point, Compression None
      RetratoPlaceholder_Gachi.png            # 96x96 px, Point, Compression None
      RetratoPlaceholder_Pachi.png            # 96x96 px, Point, Compression None
      IndicadorContinuarPlaceholder.png       # 16x16 px, Point, Compression None
  Prefabs/
    SistemaDialogoJRPG.prefab                 # Canvas 1920x1080 + Orquestador + Vista
    SlotRetratoDialogo.prefab                 # Slot reutilizable de retrato close-up
  Tests/
    PlayMode/
      ValidadorDialogoJRPGPlayMode.cs         # #if UNITY_EDITOR
    Scenes/
      PruebaDialogoJRPG.unity                 # Escena standalone de verificación
```

Todos los scripts permanecen en el assembly por defecto (`Assembly-CSharp`), siguiendo la convención actual del proyecto sin crear `.asmdef` nuevos. Todos los archivos y carpetas nuevos conservan su par `.meta`.

### 5. Data Model / State

#### Datos de autoría (Inspector / Assets)

- **`PerfilDialogador` (`ScriptableObject`, `[CreateAssetMenu(menuName = "Juancito/Dialogo/Perfil Dialogador")]`):**
  - `string nombreVisible`
  - `Sprite retratoPorDefecto`
  - `bool voltearEnDerecha` (default `false`)
- **`ParticipanteDialogo` (`[Serializable]`):**
  - `PerfilDialogador perfil` (opcional)
  - `string nombreOverride` (opcional; sobreescribe `perfil.nombreVisible`)
  - `Sprite retratoOverride` (opcional; sobreescribe `perfil.retratoPorDefecto`)
  - `ModoPresenciaDialogador modoPresencia`
  - `GameObject objetoTurno` (usado cuando `modoPresencia == GameObjectTurno`)
- **`IntervencionDialogo` (`[Serializable]`):**
  - `int indiceParticipante`
  - `[TextArea(2, 5)] string texto`
  - `Sprite retratoOverride` (opcional; sobreescribe el sprite solo para esta intervención)
- **`SecuenciaDialogo` (`[Serializable]`):**
  - `List<ParticipanteDialogo> participantes`
  - `List<IntervencionDialogo> intervenciones`
  - `[Min(0.1f)] float caracteresPorSegundo = 35f`
  - `bool permitirCompletadoRapido = true`

#### Estado en ejecución (Runtime)

- **Propiedad de `OrquestadorDialogoJRPG`:**
  - `EstadoDialogo estadoActual` (`Inactivo`, `Escribiendo`, `EsperandoAvance`)
  - `SecuenciaDialogo secuenciaActual`
  - `int indiceIntervencionActual`
  - `int totalCaracteresLinea`
  - `float caracteresMostrados`
  - `int frameInicioDialogo`
  - `GameObject objetoTurnoActivo`
  - `InputSystem_Actions inputActions`
- **Propiedad de `VistaDialogoJRPG`:**
  - `Dictionary<int, SlotRetratoDialogo> slotsActivosPorParticipante`
  - Referencias serializadas a `panelRaiz`, `contenedorNombre`, `textoNombre`, `textoCuerpo`, `indicadorContinuar`, `contenedorIzquierda`, `contenedorDerecha` y `prefabSlotRetrato`.

### 6. API / Integration Contract

Contrato público mínimo de `OrquestadorDialogoJRPG`:

```csharp
public bool EstaActivo { get; }
public EstadoDialogo EstadoActual { get; }
public int IndiceIntervencionActual { get; }

public void IniciarDialogo();                               // Usa secuenciaPorDefecto del Inspector
public void IniciarDialogo(SecuenciaDialogo secuencia);     // Permite múltiples secuencias en una escena
public void ProcesarAvance();                               // Avance en 2 tiempos (llamado por input o tests)
public void CancelarYLimpiar();                             // Cierra y limpia sin errores si se requiere corte externo

public event Action DialogoIniciado;
public event Action<int> IntervencionMostrada;
public event Action DialogoFinalizado;
// Más [SerializeField] UnityEvent alIniciarDialogo / alFinalizarDialogo en Inspector
```

Contrato público mínimo de `DisparadorSecuenciaDialogo`:

```csharp
public void Disparar(); // Llama orquestador.IniciarDialogo(secuencia) con validación nula
```

No hay acoplamiento con `Movimiento2D`, `SaludJugador`, `AudioManager` ni `Dialogo.cs`; futuras integraciones de `F21` (pausa de control, blips de voz, triggers de mundo) se conectarán escuchando los eventos `DialogoIniciado`, `IntervencionMostrada` y `DialogoFinalizado`.

### 7. Security / Permissions / Privacy

Not applicable. Feature local de UI y narrativa para un juego single-player en PC.

### 8. User Flows

```mermaid
flowchart TD
    A[IniciarDialogo secuencia] --> B{Secuencia y Vista válidas con >= 1 intervención?}
    B -- No --> C[Limpiar UI y GameObjects -> Emitir DialogoFinalizado]
    B -- Yes --> D[Limpiar estado previo y apagar objetos de turno de la secuencia]
    D --> E[Mostrar panel raíz y cargar intervención 0]
    E --> F[Resolver participante, nombre, GameObject de turno y retratos]
    F --> G{totalCaracteres > 0?}
    G -- Yes --> H[Estado = Escribiendo; ocultar indicador continuar]
    G -- No --> K[Estado = EsperandoAvance; mostrar indicador continuar]
    H --> I[Avanzar caracteresPorSegundo * dt]
    I --> J{Input Submit/Click o fin de caracteres?}
    J -- Fin de caracteres --> K
    J -- Input y completado rápido activo --> L[Mostrar línea completa] --> K
    J -- Input y completado rápido inactivo --> I
    K --> M{Input Submit/Click}
    M --> N{Quedan más intervenciones?}
    N -- Yes --> O[Incrementar índice] --> F
    N -- No --> P[Ocultar panel, destruir/limpiar retratos, apagar GameObject activo]
    P --> Q[Estado = Inactivo -> Emitir DialogoFinalizado]
```

### 9. Edge Cases

| Case | Expected Behavior |
|------|-------------------|
| `secuencia == null` o `intervenciones.Count == 0` | No lanza excepciones; asegura UI oculta, limpia cualquier estado previo, registra advertencia si `debugMode` está activo y dispara `DialogoFinalizado` de forma segura (`FR-008`). |
| `indiceParticipante` negativo o `>= participantes.Count` | Se resuelve como modo `Narrador` (nombre oculto, retratos previos atenuados, `GameObject` anterior apagado) y el diálogo continúa sin fallar. |
| Participante en modo `RetratoIzquierdo`/`Derecho` sin sprite (ni perfil ni override) | No instancia un slot en blanco; muestra nombre/texto normalmente y atenúa los demás retratos visibles. |
| Participante en modo `GameObjectTurno` con `objetoTurno == null` | Apaga el `GameObject` del turno anterior si existía, atenúa retratos visibles y continúa sin `NullReferenceException`. |
| Mismo participante `GameObjectTurno` en dos intervenciones consecutivas | Su `GameObject` permanece activo sin apagarse ni reactivarse entre ambos turnos. |
| `GameObjectTurno` dejado encendido en escena antes de iniciar el diálogo | Al iniciar la secuencia, se apagan los `objetoTurno` declarados en `participantes` que no correspondan al turno 0, garantizando estado inicial limpio. |
| Clic/Submit usado para disparar `IniciarDialogo` en el mismo frame | `frameInicioDialogo == Time.frameCount` evita consumir ese mismo input como avance en el frame de apertura. |
| Intervención con texto vacío o solo espacios | `totalCaracteres == 0` -> pasa directo a `EsperandoAvance` mostrando el indicador de continuar para no bloquear al jugador. |
| Texto con etiquetas Rich Text de TMP (`<b>`, `<color>`) | `ForceMeshUpdate()` + `maxVisibleCharacters` revela solo caracteres visibles sin mostrar código de etiquetas. |
| Se invoca `IniciarDialogo(nuevaSecuencia)` mientras otro diálogo está activo | Limpia retratos anteriores y apaga `objetoTurnoActivo` anterior antes de inicializar la nueva secuencia (sin dejar objetos huérfanos). |
| Objeto del orquestador desactivado o destruido en medio de una conversación | `OnDisable`/`OnDestroy` apaga `objetoTurnoActivo` (si sigue vivo), deshabilita y libera `inputActions` (`P-005`). |
| 3 o más retratos visibles simultáneamente (ej. 2 izquierda + 1 derecha) | Cada retrato ocupa su celda en el `HorizontalLayoutGroup` correspondiente; el hablante activo pasa al frente mediante `sortingOrder` local sin alterar posiciones horizontales. |

### 10. Accessibility / UX Notes

- **Entrada dual:** Totalmente operable mediante teclado (`UI.Submit`: Enter/Espacio) y ratón (`UI.Click`), consistente con `InputSystem_Actions`.
- **Legibilidad en 16:9:** Cuadro inferior oscuro de alto contraste (~25–28% inferior de pantalla, ~`280 px` en referencia `1920×1080`) con borde visible, margen interno generoso y tipografía `TextMeshPro` (`LiberationSans SDF` existente por defecto, reemplazable por fuente pixel art cuando el equipo la incorpore).
- **Retratos Pixel Art nítidos:** Placeholders importados con `Filter Mode: Point`, `Compression: None`, `MipMaps: Off`. En el Canvas `1920×1080`, cada `SlotRetratoDialogo` se dimensiona a `288×288` (`3×` entero de un lienzo `96×96`, alineado con `D-10` de `PLAN.md`) con `Image.preserveAspect = true` y `raycastTarget = false` para no interferir con clics.
- **Indicador de continuación:** Ícono en esquina inferior derecha del cuadro, visible únicamente en estado `EsperandoAvance`, con parpadeo/pulso suave opcional.

### 11. Observability / Operations

- Bandera serializada `[SerializeField] private bool debugMode = false` en `OrquestadorDialogoJRPG` (mismo patrón que `Dialogo.cs`) para registrar inicio, cambio de turno, advertencias de configuración y finalización en consola durante desarrollo sin ensuciar la consola en uso normal.
- Validación preventiva en `OnValidate()` (en editor) para avisar si faltan referencias esenciales en el prefab (`vista`, `prefabSlotRetrato`).

### 12. Migration / Rollout

- **Cero impacto sobre escenas actuales:** `Dialogo.cs` y `Nivel_00_Intro.unity` no se tocan (`FR-010`, `D-004`).
- **Adopción progresiva:** El prefab `SistemaDialogoJRPG.prefab` puede soltarse directamente en nuevas escenas o cinemáticas. Cuando se produzcan los retratos definitivos en `F19`, bastará reemplazar `retratoPorDefecto` en `Perfil_Juanchi.asset`, `Perfil_Gachi.asset` y `Perfil_Pachi.asset` sin tocar escenas ni scripts.

### 13. Technical Decisions

#### TD-001: Modelo híbrido (`PerfilDialogador` ScriptableObject + `SecuenciaDialogo` en escena)

- **Decision:** Separar la identidad reutilizable del personaje (`PerfilDialogador`, `ScriptableObject`) de la configuración de escena (`SecuenciaDialogo` serializada con `ParticipanteDialogo` e `IntervencionDialogo`).
- **Why:** Permite reutilizar a Juanchi, Gachi y Pachi en todo el proyecto (actualizando sus retratos de `F19` en un único asset) y al mismo tiempo arrastrar referencias directas a `GameObject` de escena en el Inspector sin tablas de IDs frágiles.
- **Trade-off:** Las secuencias viven en escena (o en prefabs de escena) y requieren crear un asset `PerfilDialogador` por personaje recurrente.
- **Alternatives considered:** Todo inline en escena (duplica sprites y dificulta actualizar `F19`); guion completo en `ScriptableObject` + tabla aparte de bindings de `GameObject` (doble punto de mantenimiento).

#### TD-002: Canvas `ScreenSpaceOverlay` `1920×1080` con retratos a escala entera `Point`

- **Decision:** Montar `SistemaDialogoJRPG.prefab` sobre un Canvas `ScreenSpaceOverlay` (`ScaleWithScreenSize`, `1920×1080`, `Match = 0.5`) con retratos `Point` escalados en múltiplos enteros (`96×96` -> `288×288`, `3×`).
- **Why:** Coincide exactamente con los Canvas existentes en `Nivel_00_Intro.unity` y `Nivel_01.unity`, garantiza tipografía `TextMeshPro` nítida sin empaste y permite que retratos close-up pixel art luzcan más detallados que los sprites in-game `64×64` en cámara `480×270`, cabiendo cómodamente 3+ retratos sobre el cuadro inferior.
- **Trade-off:** La densidad de píxeles del retrato close-up en HUD es intencionalmente mayor a la del mundo `480×270` (requerido explícitamente por la definición de "close up más detallado que los sprites de juego").
- **Alternatives considered:** Renderizar el cuadro de diálogo en espacio de mundo/cámara `480×270` (deteriora legibilidad de texto largo y obliga a acoplar UI a `Pixel Perfect Camera`).

#### TD-003: Prioridad visual de retratos mediante `Canvas.overrideSorting` local en lugar de reordenar hermanos

- **Decision:** Cada `SlotRetratoDialogo` incluye un `Canvas` con `overrideSorting = true` (sin `GraphicRaycaster`) cuyo `sortingOrder` sube cuando ese slot es el hablante activo, manteniéndose fijo dentro de su `HorizontalLayoutGroup`.
- **Why:** Llamar a `SetAsLastSibling()` dentro de un `HorizontalLayoutGroup` movería el retrato de lugar en la fila en cada turno; `overrideSorting` garantiza foco visual al frente incluso si se configura solapamiento leve entre retratos, manteniendo posiciones estables.
- **Trade-off:** Un sub-Canvas liviano por retrato visible (3–5 retratos simultáneos, costo despreciable en PC de gama media).
- **Alternatives considered:** `SetAsLastSibling()` (desordena la fila en cada turno); slots fijos preposicionados a mano (rompe el soporte flexible para N dialogadores).

#### TD-004: Lectura de entrada con `InputSystem_Actions` + método público `ProcesarAvance()`

- **Decision:** Consumir `UI.Submit` y `UI.Click` desde `InputSystem_Actions` (mismo patrón que `Dialogo.cs`), delegando en `public void ProcesarAvance()` y bloqueando el input en `Time.frameCount == frameInicioDialogo`.
- **Why:** Reutiliza las acciones oficiales del proyecto sin crear dependencias nuevas y permite pruebas automatizadas deterministas en PlayMode invocando `ProcesarAvance()`.
- **Trade-off:** `UI.Click` responde a clic en cualquier zona de la pantalla durante el diálogo (estándar JRPG); cuando en `F21` existan otros botones simultáneos de pausa, podrá filtrarse con `EventSystem` si hace falta.
- **Alternatives considered:** Usar `UnityEngine.Input` legacy (incompatible con el estándar de `tech-stack.md`); depender únicamente de un `Button` sobre el cuadro (dificulta el avance cómodo por teclado/clic global).

#### TD-005: Desacoplamiento de `OrquestadorDialogoJRPG` y `VistaDialogoJRPG`

- **Decision:** Separar la lógica de flujo/estado/turnos (`OrquestadorDialogoJRPG`) de la manipulación de elementos UI (`VistaDialogoJRPG`).
- **Why:** Cumple `P-004` (responsabilidad única), facilita rediseñar el estilo visual del cuadro (ej. marco estilo pergamino o clásico pixel art) sin tocar la máquina de estados, y simplifica la verificación automatizada.
- **Trade-off:** Requiere asignar la referencia de `VistaDialogoJRPG` en el prefab `SistemaDialogoJRPG.prefab`.
- **Alternatives considered:** Un único script monolítico mezclando TMP, LayoutGroups, entrada y estado.

### 14. Risks

| Risk | Impact | Mitigation |
|------|--------|------------|
| Que `Canvas.overrideSorting` en `SlotRetratoDialogo` no tenga en cuenta el `sortingOrder` base del Canvas padre si el usuario lo cambia | Medio | Calcular el orden del slot relativo al `sortingOrder` del Canvas raíz (`baseOrder + 2` activo, `baseOrder + 1` inactivo). |
| Que un clic sobre un botón de UI que dispara `IniciarDialogo` complete instantáneamente la línea 0 | Medio | Bloquear la lectura de avance durante `Time.frameCount == frameInicioDialogo`. |
| Desborde visual si una escena intenta mostrar 5+ retratos del mismo lado | Bajo | Configurar `HorizontalLayoutGroup` con espaciado configurable y `preserveAspect = true`; documentar que para 3–4 personajes estándar (2+2 o 2+1) `288×288` entra con margen amplio en `1920×1080`. |
| Pérdida de referencias o `.meta` desincronizados al crear prefabs y assets | Medio | Generar assets/prefabs desde Unity o con pares `.meta` válidos y verificar en PlayMode sin `Missing Script` ni errores en consola. |

### 15. Verification Strategy

- **Pruebas automatizadas en PlayMode (`Assets/Features/Dialogue/Tests/PlayMode/ValidadorDialogoJRPGPlayMode.cs`, `#if UNITY_EDITOR`):**
  1. `AvanceEnDosTiemposEIndicador`: verifica estado `Escribiendo` -> primer `ProcesarAvance()` completa texto sin cambiar de línea y muestra indicador -> segundo `ProcesarAvance()` pasa a línea siguiente.
  2. `MultiplesRetratosSimultaneos3Personajes`: verifica conversación con Juanchi (Izq), Gachi (Izq) y Pachi (Der): entrada progresiva, 2 retratos en contenedor Izquierdo + 1 en Derecho sin reordenar índices de hermanos, foco activo en color pleno + mayor `sortingOrder`, oyentes atenuados.
  3. `ModoGameObjectTurnoEstricto`: verifica encendido en turno, permanencia en turnos consecutivos, apagado inmediato al cambiar de hablante y atenuación de retratos visibles durante su turno.
  4. `ModoNarradorYNombreCondicional`: verifica ocultamiento del contenedor de nombre en modo Narrador y ausencia de slot de retrato nuevo.
  5. `OverrideRetratoPorIntervencion`: verifica cambio de sprite de un personaje ya visible en una intervención posterior (`FR-009`).
  6. `CierreLimpioYReinicioConsecutivo`: verifica evento `DialogoFinalizado`, limpieza de retratos, apagado de `GameObject`, ocultamiento de UI y ejecución limpia de una segunda conversación en la misma escena (`FR-007`).
  7. `ToleranciaErroresYReferenciasNulas`: verifica secuencia vacía, `indiceParticipante` inválido, `objetoTurno == null` y sprite nulo sin excepciones (`FR-008`, `NFR-004`).
- **Verificación manual / visual (`Assets/Features/Dialogue/Tests/Scenes/PruebaDialogoJRPG.unity`):**
  - Reproducir conversación completa con teclado (`Enter`/`Espacio`) y clic en 16:9 comprobando legibilidad, nitidez `Point` de placeholders y ausencia de solapamiento de texto con 3 retratos simultáneos.
  - Abrir `Nivel_00_Intro.unity` y verificar que `Dialogo.cs` sigue intacto (`FR-010`).
- **Compilación en Unity Editor:** Cero errores `CS0xxx` y cero advertencias críticas de referencias nulas en Console.

### 16. Implementation FAQ

**Q:** ¿Cómo se configura en el Inspector una conversación con Juanchi, Gachi, Pachi y un objeto de escena?  
**A:** En `SecuenciaDialogo.participantes` se agregan 4 entradas: índice `0` (`Perfil_Juanchi`, `RetratoIzquierdo`), índice `1` (`Perfil_Gachi`, `RetratoIzquierdo`), índice `2` (`Perfil_Pachi`, `RetratoDerecho`), índice `3` (nombre "Cartel Misterioso", `GameObjectTurno` arrastrando el `GameObject` de la escena). Luego en `intervenciones` se cargan las líneas indicando `indiceParticipante` y `texto`.

**Q:** ¿Qué pasa si un diálogo tiene un narrador sin perfil ni nombre?  
**A:** Se agrega un participante con `perfil = null`, `nombreOverride = ""` y `modoPresencia = Narrador`. Al llegar su turno, la etiqueta de nombre se oculta, cualquier `GameObject` anterior se apaga y los retratos previos quedan atenuados.

**Q:** ¿Por qué el `SlotRetratoDialogo` no usa `SpriteRenderer.flipX` si el proyecto usa `flipX` en personajes?  
**A:** Los retratos viven dentro de un Canvas UI (`UnityEngine.UI.Image`), que no dispone de `SpriteRenderer.flipX`. Si un perfil activa `voltearEnDerecha`, el volteo se aplica exclusivamente sobre la imagen interna del slot UI, sin afectar prefabs ni entidades de mundo reguladas por `P-007`.

**Q:** ¿Qué pasa si en `F19` cambiamos los retratos placeholder por arte Aseprite definitivo?  
**A:** Solo se reemplaza la referencia `retratoPorDefecto` en los assets `Perfil_Juanchi.asset`, `Perfil_Gachi.asset` y `Perfil_Pachi.asset`. Todas las escenas que usen esos perfiles reflejan los retratos nuevos automáticamente.
