# Integración Unity: Luz Mala y espectros

> Estado: **completada y validada en Unity 6000.5.9f1** (2026-12-19) vía `com.unity.pipeline`.
> Controladores, Behavior Graphs (con guardas `AND`), prefabs y validaciones PlayMode en PASS con 0 errores de consola.

## Preparación

1. Abrir el proyecto en Unity y confirmar que compila sin errores. Comprobar que `Atacar Cuerpo a Cuerpo` aparece en el catálogo de Unity Behavior.
2. Abrir `Assets/Features/Enemies/Espectros/Tests/Scenes/PruebaEspectro.unity`, entrar en Play Mode y revisar los resultados individuales de ataque, aparición y distancia en Console. La escena prueba nodos aislados: **no** acredita los grafos ni los prefabs.
3. Repetir las regresiones existentes de `PruebaAlmaMula.unity` y `PruebaProyectiles.unity`, especialmente daño, muerte y fade de `SaludEnemigo`.

## Behavior Graphs pendientes

Crear y verificar en el editor de Unity Behavior:

- `Assets/Features/Enemies/Espectros/Behavior/EspectroMelee.asset`: buscar al objetivo y, dentro del rango, ejecutar `AtacarCuerpoACuerpoAction`.
- `Assets/Features/Enemies/Espectros/Behavior/EspectroProyectil.asset`: priorizar retirada mediante `ReposicionarDeObjetivoAction` cuando el objetivo esté demasiado cerca y la acción esté disponible; disparar mediante `DispararProyectilAction` cuando haya alineación, rango y cooldown disponible; en otro caso, buscar y alinear con `BuscarYPosicionarObjetivoAction`.

Vincular `Self` y las variables del Blackboard de cada nodo; usar el tag `Player`. Las guardas compuestas deben exigir **todas** sus condiciones. Configurar repetición y reevaluación de prioridades, y comprobar en Play Mode que la retirada se activa cuando el jugador entra en el rango mínimo. La retirada existente puede terminar antes de la distancia segura por obstáculos o duración máxima.

No copiar ciegamente el grafo de Alma Mula: su revisión registra guardas OR donde se esperaba AND. Unity Behavior distingue el asset de autoría del subasset runtime `BehaviorGraph`; asignar al agente el grafo runtime que corresponda.

## Prefabs y controlador pendientes

- `EspectroMelee.prefab`: `SpriteRenderer`, `Animator`, `Rigidbody2D` cinemático, collider, `SaludEnemigo`, `ControladorEnemigo2D`, `AparicionEspectro` y `BehaviorGraphAgent` con el grafo melee.
- `EspectroProyectil.prefab`: los mismos componentes más `LanzadorProyectiles` y `PuntoSalidaProyectil`. Asignar el prefab existente `Assets/Features/Projectiles/Prefabs/ProyectilPlaceholder.prefab`, el punto de salida y `tagsPermitidos = ["Player"]`; vincular el grafo de proyectil.
- `LuzMala.prefab`: solo `SpriteRenderer` y `Animator`, sin componentes de combate.
- `Espectro.controller`: preparar parámetros `EstaCaminando`, `Atacar` y `Grito`. Los maestros `.aseprite` de T9 ya están creados y aprobados; queda vincular los clips generados y completar la configuración visual en Unity (las dos variantes tienen ataques visuales diferentes).

Conservar escala `(1,1,1)`, PPU canónico y volteo mediante `flipX`. Verificar en los `.aseprite.meta` generados: `Filter Mode: Point`, `Compression: None`, `MipMaps: Off`, pivote `Bottom Center` para ambos espectros y `Center` para Luz Mala. No incorporar los PNG temporales de `scratch/`.

## Pendientes

- Compilar y ejecutar todas las pruebas en Unity; las 25 pruebas de lógica y 20 de fade ejecutadas con dobles .NET **no** sustituyen esa validación.
- Crear y validar los dos grafos, los prefabs y el controlador; no se fabricaron assets de Behavior sin el editor.
- Conciliar la telegrafía visual del melee con NFR-001.
- Validar la importación `.aseprite.meta`, sprites y animaciones en Unity (T9 ya quedó aprobado el 2026-12-19).

## Evidencia local con dobles

Desde `scratch/013-luz-mala-lacayos-espectrales/unity-logic-shim/`:

```sh
export DOTNET_CLI_HOME="$PWD/.dotnet" NUGET_PACKAGES="$PWD/.nuget/packages" DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
dotnet build LogicShim.csproj --configfile NuGet.Config --disable-build-servers --no-incremental
dotnet run --project LogicShim.csproj --no-build --no-restore
```

Resultado: compilación con un aviso `CS0649` del campo serializado de audio y **25/25** casos aprobados.

Desde `scratch/SaludAlphaHarness/`:

```sh
export DOTNET_CLI_HOME="$PWD/.dotnet" NUGET_PACKAGES="$PWD/.nuget/packages" DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
dotnet build SaludAlphaHarness.csproj --configfile NuGet.Config --disable-build-servers
dotnet run --project SaludAlphaHarness.csproj --no-build --no-restore
```

Resultado: compilación sin errores y **20/20** casos aprobados. Estos harnesses no ejecutan Unity ni prueban sus grafos, serialización o física real.
