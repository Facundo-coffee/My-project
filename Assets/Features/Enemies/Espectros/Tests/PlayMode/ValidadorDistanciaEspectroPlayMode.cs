#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Behavior;
using UnityEditor;
using UnityEngine;
using Node = Unity.Behavior.Node;

// Prueba nodos aislados, NO el grafo, su selector, prioridades ni guardas.
// Ejecutar en Play Mode: Herramientas > Validar distancia de espectro.
public class ValidadorDistanciaEspectroPlayMode : MonoBehaviour
{
    private const string RutaProyectil = "Assets/Features/Projectiles/Prefabs/ProyectilPlaceholder.prefab";
    private static readonly Vector2 Origen = new Vector2(1000f, 1000f);
    private static ValidadorDistanciaEspectroPlayMode instancia;
    private readonly List<GameObject> fixtures = new List<GameObject>();
    private readonly List<GameObject> pausados = new List<GameObject>();
    private readonly List<LanzadorProyectiles> lanzadores = new List<LanzadorProyectiles>();
    private readonly List<Node> nodosActivos = new List<Node>();
    private int ejecutados;
    private int pasados;
    private int errores;
    private bool escuchando;

    [MenuItem("Herramientas/Validar distancia de espectro")]
    private static void Iniciar()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[DistanciaEspectro] Entrar en Play Mode antes de ejecutar.");
            return;
        }
        new GameObject("ValidadorDistanciaEspectroPlayMode").AddComponent<ValidadorDistanciaEspectroPlayMode>();
    }

    private IEnumerator Start()
    {
        if (instancia != null && instancia != this)
        {
            Debug.LogError("[DistanciaEspectro] Ya hay una validación de distancia en curso.");
            Destroy(gameObject);
            yield break;
        }
        instancia = this;
        Debug.Log("[DistanciaEspectro] Solo nodos aislados: NO valida grafo, selector, prioridades ni guardas.");
        if (Time.timeScale <= 0f)
        {
            Debug.LogError("[DistanciaEspectro] FAIL: la escala de tiempo debe ser positiva.");
            Destroy(gameObject);
            yield break;
        }

        // Capturar ambas listas antes de desactivar padres con hijos etiquetados.
        bool errorAislamiento = false;
        try
        {
            foreach (string tag in new[] { "Player", "Enemigo" })
            {
                foreach (GameObject go in GameObject.FindGameObjectsWithTag(tag))
                    if (go != null && go.activeSelf && !pausados.Contains(go))
                        pausados.Add(go);
            }
            foreach (GameObject go in pausados)
                if (go != null) go.SetActive(false);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex, this);
            errorAislamiento = true;
        }
        if (errorAislamiento)
        {
            Restaurar();
            Destroy(gameObject);
            yield break;
        }
        yield return null;

        yield return Caso("Rango preferido, alineación y orientación", RangoYOrientacion);
        yield return Caso("Retirada hasta distancia segura sin Animator", DistanciaSegura);
        yield return Caso("Obstáculo y cooldown de retirada", ObstaculoYCooldown);
        yield return Caso("Objetivo destruido y reemplazo", ObjetivoDestruido);
        yield return Caso("Muerte durante acciones", Muerte);
        yield return Caso("Nodos independientes sin controlador", NodoIndependiente);
        yield return Caso("Disparo, tags, orientación, pool y cooldown", Disparo);

        Restaurar();
        Debug.Log($"[DistanciaEspectro] RESULTADO DE NODOS: {pasados}/{ejecutados} casos PASS; no demuestra integración del grafo.");
        Destroy(gameObject);
    }

    private IEnumerator Caso(string nombre, Func<IEnumerator> prueba)
    {
        bool paso = false;
        errores = 0;
        escuchando = true;
        Application.logMessageReceived += RegistrarError;
        IEnumerator rutina = null;
        try { rutina = prueba(); }
        catch (Exception ex) { Debug.LogException(ex, this); }
        while (rutina != null)
        {
            bool siguiente;
            try { siguiente = rutina.MoveNext(); }
            catch (Exception ex) { Debug.LogException(ex, this); break; }
            if (!siguiente) break;
            if (rutina.Current is bool resultado) paso = resultado;
            else yield return rutina.Current;
        }
        try { (rutina as IDisposable)?.Dispose(); }
        catch (Exception ex) { Debug.LogException(ex, this); }
        try { LimpiarFixtures(); }
        catch (Exception ex) { Debug.LogException(ex, this); }
        DejarDeEscuchar();
        ejecutados++;
        if (paso && errores == 0)
        {
            pasados++;
            Debug.Log("[DistanciaEspectro] PASS - " + nombre);
        }
        else Debug.LogError("[DistanciaEspectro] FAIL - " + nombre, this);
        yield return null; // Destroy diferido antes de la siguiente búsqueda por tag.
    }

    private IEnumerator RangoYOrientacion()
    {
        GameObject jugador = Crear("Jugador", new Vector2(-3f, 0.8f), "Player");
        GameObject enemigo = CrearEnemigo(true, 0);
        var accion = new BuscarYPosicionarObjetivoAction
        {
            Self = new BlackboardVariable<GameObject>(enemigo),
            RangoDeseado = new BlackboardVariable<float>(4f),
            ToleranciaRango = new BlackboardVariable<float>(0.2f),
            ToleranciaVertical = new BlackboardVariable<float>(0.1f),
            Velocidad = new BlackboardVariable<float>(5f)
        };
        Exigir(Inicio(accion) == Node.Status.Running, "búsqueda debe iniciar");
        float x = enemigo.transform.position.x;
        float limite = Time.realtimeSinceStartup + 4f;
        Node.Status estado = Node.Status.Running;
        while (estado == Node.Status.Running && Time.realtimeSinceStartup < limite)
        {
            yield return new WaitForFixedUpdate();
            estado = Actualizar(accion);
            Exigir(Mathf.Abs(enemigo.transform.position.x - x) < 0.02f, "no debe acercarse en X");
        }
        Fin(accion);
        Exigir(estado == Node.Status.Success, "debe alcanzar alineación y rango");
        Exigir(Mathf.Abs(jugador.transform.position.y - enemigo.transform.position.y) <= 0.12f, "alineación vertical");
        Exigir(enemigo.GetComponent<ControladorEnemigo2D>().DireccionHorizontal == -1, "debe mirar a la izquierda");
        yield return true;
    }

    private IEnumerator DistanciaSegura()
    {
        GameObject jugador = Crear("Jugador", new Vector2(-4f, 0f), "Player");
        GameObject enemigo = CrearEnemigo(true, 0);
        // Se simula la entrada en proximidad; la selección por guarda corresponde al grafo.
        jugador.transform.position = Origen + new Vector2(-1f, 0f);
        Physics2D.SyncTransforms();
        var accion = CrearRetirada(enemigo, 3f, 0f);
        Exigir(Inicio(accion) == Node.Status.Running, "retirada debe iniciar");
        float inicial = Vector2.Distance(enemigo.transform.position, jugador.transform.position);
        float limite = Time.realtimeSinceStartup + 4f;
        Node.Status estado = Node.Status.Running;
        while (estado == Node.Status.Running && Time.realtimeSinceStartup < limite)
        {
            yield return new WaitForFixedUpdate();
            estado = Actualizar(accion);
        }
        Fin(accion);
        float distancia = Vector2.Distance(enemigo.transform.position, jugador.transform.position);
        Exigir(estado == Node.Status.Success && distancia >= 3f && distancia > inicial + 1f,
            "debe aumentar distancia hasta el umbral, no solo agotar duración");
        Exigir(enemigo.GetComponent<Animator>() == null, "fixture sin Animator");
        yield return true;
    }

    private IEnumerator ObstaculoYCooldown()
    {
        Crear("Jugador", new Vector2(-1f, 0f), "Player");
        GameObject enemigo = CrearEnemigo(true, 1 << 0);
        GameObject muro = Crear("Muro", new Vector2(1.6f, 0f), "Untagged");
        muro.AddComponent<BoxCollider2D>().size = new Vector2(0.3f, 3f);
        Physics2D.SyncTransforms();
        var accion = CrearRetirada(enemigo, 6f, 0.8f);
        Exigir(Inicio(accion) == Node.Status.Running, "retirada con muro debe iniciar");
        float limite = Time.realtimeSinceStartup + 4f;
        Node.Status estado = Node.Status.Running;
        while (estado == Node.Status.Running && Time.realtimeSinceStartup < limite)
        {
            yield return new WaitForFixedUpdate();
            estado = Actualizar(accion);
        }
        ControladorEnemigo2D controlador = enemigo.GetComponent<ControladorEnemigo2D>();
        Exigir(estado == Node.Status.Success && enemigo.transform.position.x > Origen.x + 0.2f,
            "debe retroceder antes de parar");
        Exigir(enemigo.transform.position.x < muro.transform.position.x - 0.3f
            && controlador.HayObstaculoEn(Vector2.right, 0.2f), "debe frenar por el muro");
        Fin(accion);
        Exigir(controlador.EstaEnCooldown(ReposicionarDeObjetivoAction.ClaveCooldownPorDefecto), "cooldown activo");
        Exigir(Inicio(accion) == Node.Status.Failure, "cooldown debe rechazar reinicio");
        yield return new WaitForSeconds(0.9f);
        Exigir(Inicio(accion) == Node.Status.Running, "retirada disponible tras cooldown");
        Fin(accion);
        yield return true;
    }

    private IEnumerator ObjetivoDestruido()
    {
        GameObject jugador = Crear("Jugador", new Vector2(-1f, 0f), "Player");
        GameObject enemigo = CrearEnemigo(true, 0);
        var buscar = new BuscarYPosicionarObjetivoAction { Self = new BlackboardVariable<GameObject>(enemigo) };
        var retirada = CrearRetirada(enemigo, 3f, 0f);
        var disparo = CrearDisparo(enemigo, 5f, 0f);
        // Un lanzador activo basta para iniciar la pausa; aquí no se dispara.
        lanzadores.Add(enemigo.AddComponent<LanzadorProyectiles>());
        Exigir(Inicio(buscar) == Node.Status.Running && Inicio(retirada) == Node.Status.Running
            && Inicio(disparo) == Node.Status.Running, "las tres acciones deben iniciar");
        Destroy(jugador);
        yield return null;
        Exigir(Actualizar(buscar) == Node.Status.Failure && Actualizar(retirada) == Node.Status.Failure
            && Actualizar(disparo) == Node.Status.Failure, "sin objetivo deben fallar sin excepciones");
        Fin(buscar);
        Fin(retirada);
        Fin(disparo);
        Crear("Reemplazo", new Vector2(1f, 0f), "Player");
        Exigir(Inicio(buscar) == Node.Status.Running && Actualizar(buscar) == Node.Status.Success,
            "debe poder resolver un objetivo de reemplazo");
        Exigir(enemigo.GetComponent<ControladorEnemigo2D>().DireccionHorizontal == 1, "orientación al reemplazo");
        Fin(buscar);
        yield return true;
    }

    private IEnumerator Muerte()
    {
        Crear("Jugador", new Vector2(-1f, 0f), "Player");
        GameObject enemigo = CrearEnemigo(false, 0);
        SaludEnemigo salud = enemigo.AddComponent<SaludEnemigo>();
        salud.fuerzaTambaleo = 0f;
        salud.tiempoDesvanecimiento = 5f;
        ControladorEnemigo2D controlador = enemigo.AddComponent<ControladorEnemigo2D>();
        lanzadores.Add(enemigo.AddComponent<LanzadorProyectiles>());
        controlador.ResolverReferencias();
        yield return null; // SaludEnemigo.Start inicializa vida.
        var buscar = new BuscarYPosicionarObjetivoAction { Self = new BlackboardVariable<GameObject>(enemigo) };
        var retirada = CrearRetirada(enemigo, 3f, 0f);
        var disparo = CrearDisparo(enemigo, 5f, 0f);
        Exigir(Inicio(buscar) == Node.Status.Running && Inicio(retirada) == Node.Status.Running
            && Inicio(disparo) == Node.Status.Running, "acciones deben iniciar antes de morir");
        salud.RecibirDano(salud.vidaMaxima + 1f);
        Vector3 posicion = enemigo.transform.position;
        Exigir(salud.EstaMuerto && !controlador.EstaActivo, "muerte debe desactivar controlador");
        Exigir(Actualizar(buscar) == Node.Status.Failure && Actualizar(retirada) == Node.Status.Failure
            && Actualizar(disparo) == Node.Status.Failure, "acciones deben fallar tras muerte");
        Fin(buscar);
        Fin(retirada);
        Fin(disparo);
        Exigir(enemigo.transform.position == posicion, "sin movimiento posterior");
        yield return true;
    }

    private IEnumerator NodoIndependiente()
    {
        GameObject jugador = Crear("Jugador", new Vector2(-1f, 0f), "Player");
        GameObject enemigo = CrearEnemigo(false, 0);
        var accion = CrearRetirada(enemigo, 2f, 0.3f);
        Exigir(Inicio(accion) == Node.Status.Running, "retirada independiente inicia");
        float inicial = Vector2.Distance(enemigo.transform.position, jugador.transform.position);
        float limite = Time.realtimeSinceStartup + 4f;
        Node.Status estado = Node.Status.Running;
        while (estado == Node.Status.Running && Time.realtimeSinceStartup < limite)
        {
            yield return null;
            estado = Actualizar(accion);
        }
        Fin(accion);
        Exigir(estado == Node.Status.Success && Vector2.Distance(enemigo.transform.position, jugador.transform.position) >= 2f
            && Vector2.Distance(enemigo.transform.position, jugador.transform.position) > inicial, "fallback debe alejarse");
        Exigir(Inicio(accion) == Node.Status.Failure, "cooldown local bloquea");
        yield return new WaitForSeconds(0.4f);
        Exigir(Inicio(accion) == Node.Status.Running, "cooldown local expira");
        Fin(accion);
        Exigir(enemigo.GetComponent<ControladorEnemigo2D>() == null && enemigo.GetComponent<Animator>() == null,
            "fixture independiente");
        yield return true;
    }

    private IEnumerator Disparo()
    {
        Proyectil prefab = AssetDatabase.LoadAssetAtPath<Proyectil>(RutaProyectil);
        // Si el prefab existente no está disponible, se informa FAIL: no se fabrica un recurso ni un PASS.
        Exigir(prefab != null, "falta prefab existente " + RutaProyectil);
        GameObject enemigo = CrearEnemigo(true, 0);
        Receptor emisor = enemigo.AddComponent<Receptor>();
        BoxCollider2D colEmisor = enemigo.GetComponent<BoxCollider2D>();
        GameObject jugador = CrearReceptor("Jugador", new Vector2(-4f, 0f), "Player");
        GameObject invalido = CrearReceptor("TagNoPermitido", new Vector2(-2f, 0f), "Untagged");
        ControladorEnemigo2D controlador = enemigo.GetComponent<ControladorEnemigo2D>();
        LanzadorProyectiles lanzador = enemigo.AddComponent<LanzadorProyectiles>();
        lanzadores.Add(lanzador);
        Campo(lanzador, "prefabProyectil").SetValue(lanzador, prefab);
        Campo(lanzador, "puntoSalida").SetValue(lanzador, controlador.PuntoSalidaProyectil);
        Campo(lanzador, "velocidad").SetValue(lanzador, 10f);
        Campo(lanzador, "dano").SetValue(lanzador, 12f);
        Campo(lanzador, "duracion").SetValue(lanzador, 2f);
        Campo(lanzador, "tagsPermitidos").SetValue(lanzador, new List<string> { "Player" });
        Campo(lanzador, "capasEntorno").SetValue(lanzador, (LayerMask)0);
        controlador.ResolverReferencias();
        Physics2D.SyncTransforms();
        var accion = CrearDisparo(enemigo, 0f, 0.8f);
        Exigir(Inicio(accion) == Node.Status.Success, "primer disparo debe lanzarse");
        Fin(accion);
        Proyectil primero = UnicoProyectilActivo(lanzador);
        Exigir(primero != null && primero.GetComponent<Rigidbody2D>().linearVelocity.x < -9f
            && Mathf.Abs(primero.GetComponent<Rigidbody2D>().linearVelocity.y) < 0.01f
            && controlador.PuntoSalidaProyectil.localPosition.x < 0f, "disparo horizontal a izquierda");
        // El emisor se vuelve Player solo para comprobar exclusión aun con tag autorizado.
        enemigo.tag = "Player";
        Metodo(primero, "OnTriggerEnter2D").Invoke(primero, new object[] { colEmisor });
        enemigo.tag = "Untagged";
        Exigir(emisor.Golpes == 0 && primero.gameObject.activeSelf, "el proyectil debe excluir al emisor");
        Exigir(controlador.EstaEnCooldown(DispararProyectilAction.ClaveCooldownPorDefecto)
            && Inicio(accion) == Node.Status.Failure, "cooldown bloquea disparo");
        float limite = Time.realtimeSinceStartup + 4f;
        while (jugador.GetComponent<Receptor>().Golpes == 0 && Time.realtimeSinceStartup < limite)
            yield return new WaitForFixedUpdate();
        Exigir(jugador.GetComponent<Receptor>().Golpes == 1 && Mathf.Approximately(jugador.GetComponent<Receptor>().Dano, 12f)
            && invalido.GetComponent<Receptor>().Golpes == 0 && !primero.gameObject.activeSelf,
            "impacto permitido único, tag no permitido ignorado y devolución al pool");
        yield return new WaitForSeconds(0.9f);
        jugador.transform.position = Origen + new Vector2(4f, 0f);
        Physics2D.SyncTransforms();
        Exigir(Inicio(accion) == Node.Status.Success, "disparo disponible tras cooldown");
        Fin(accion);
        Proyectil segundo = UnicoProyectilActivo(lanzador);
        Exigir(segundo == primero && segundo.GetComponent<Rigidbody2D>().linearVelocity.x > 9f
            && Mathf.Abs(segundo.GetComponent<Rigidbody2D>().linearVelocity.y) < 0.01f
            && controlador.PuntoSalidaProyectil.localPosition.x > 0f, "pool reutilizado y orientación derecha");
        limite = Time.realtimeSinceStartup + 4f;
        while (jugador.GetComponent<Receptor>().Golpes < 2 && Time.realtimeSinceStartup < limite)
            yield return new WaitForFixedUpdate();
        Exigir(jugador.GetComponent<Receptor>().Golpes == 2 && Mathf.Approximately(jugador.GetComponent<Receptor>().Dano, 24f)
            && !segundo.gameObject.activeSelf, "segundo impacto y devolución");
        yield return true;
    }

    private GameObject Crear(string nombre, Vector2 posicion, string tag)
    {
        GameObject go = new GameObject("PruebaDistancia_" + nombre);
        fixtures.Add(go);
        go.transform.position = Origen + posicion;
        go.tag = tag;
        return go;
    }

    private GameObject CrearEnemigo(bool conControlador, int mascara)
    {
        GameObject go = Crear("Enemigo", Vector2.zero, "Untagged");
        go.layer = 8;
        go.AddComponent<SpriteRenderer>();
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        go.AddComponent<BoxCollider2D>().size = new Vector2(0.8f, 0.8f);
        GameObject salida = Crear("Salida", Vector2.zero, "Untagged");
        salida.transform.SetParent(go.transform, false);
        salida.transform.localPosition = new Vector3(0.6f, 0f, 0f);
        if (conControlador)
        {
            ControladorEnemigo2D controlador = go.AddComponent<ControladorEnemigo2D>();
            controlador.CapasObstaculos = mascara;
            controlador.ConfigurarPuntoSalida(salida.transform);
        }
        else rb.simulated = false; // El fallback mueve transform directamente.
        return go;
    }

    private GameObject CrearReceptor(string nombre, Vector2 posicion, string tag)
    {
        GameObject go = Crear(nombre, posicion, tag);
        go.AddComponent<Receptor>();
        go.AddComponent<BoxCollider2D>().isTrigger = true;
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        return go;
    }

    private static ReposicionarDeObjetivoAction CrearRetirada(GameObject enemigo, float distancia, float cooldown)
    {
        return new ReposicionarDeObjetivoAction
        {
            Self = new BlackboardVariable<GameObject>(enemigo),
            DistanciaSegura = new BlackboardVariable<float>(distancia),
            PausaPrevia = new BlackboardVariable<float>(0f),
            DuracionMaxima = new BlackboardVariable<float>(3f),
            Velocidad = new BlackboardVariable<float>(6f),
            Cooldown = new BlackboardVariable<float>(cooldown)
        };
    }

    private static DispararProyectilAction CrearDisparo(GameObject enemigo, float pausa, float cooldown)
    {
        return new DispararProyectilAction
        {
            Self = new BlackboardVariable<GameObject>(enemigo),
            PausaPrevia = new BlackboardVariable<float>(pausa),
            Cooldown = new BlackboardVariable<float>(cooldown),
            ActivarGrito = new BlackboardVariable<bool>(true)
        };
    }

    private Node.Status Inicio(Node nodo)
    {
        nodosActivos.Add(nodo); // También permite limpiar si OnStart lanza una excepción.
        Node.Status estado = (Node.Status)Metodo(nodo, "OnStart").Invoke(nodo, null);
        if (estado != Node.Status.Running) nodosActivos.Remove(nodo);
        return estado;
    }

    private static Node.Status Actualizar(Node nodo) => (Node.Status)Metodo(nodo, "OnUpdate").Invoke(nodo, null);
    private void Fin(Node nodo)
    {
        nodosActivos.Remove(nodo);
        Metodo(nodo, "OnEnd").Invoke(nodo, null);
    }
    private static MethodInfo Metodo(object objeto, string nombre)
    {
        MethodInfo metodo = objeto.GetType().GetMethod(nombre, BindingFlags.Instance | BindingFlags.NonPublic);
        if (metodo == null) throw new MissingMethodException(objeto.GetType().Name, nombre);
        return metodo;
    }
    private static FieldInfo Campo(object objeto, string nombre)
    {
        FieldInfo campo = objeto.GetType().GetField(nombre, BindingFlags.Instance | BindingFlags.NonPublic);
        if (campo == null) throw new MissingFieldException(objeto.GetType().Name, nombre);
        return campo;
    }
    private static Proyectil UnicoProyectilActivo(LanzadorProyectiles lanzador)
    {
        object pool = Campo(lanzador, "pool").GetValue(lanzador);
        Exigir(pool != null, "el lanzador debe crear su pool");
        var activos = (HashSet<Proyectil>)Campo(pool, "activos").GetValue(pool);
        Exigir(activos.Count == 1, "debe existir exactamente un proyectil activo");
        foreach (Proyectil proyectil in activos) return proyectil;
        return null;
    }
    private static void Exigir(bool condicion, string mensaje)
    {
        if (!condicion) throw new InvalidOperationException(mensaje);
    }

    private void RegistrarError(string mensaje, string traza, LogType tipo)
    {
        if (tipo == LogType.Error || tipo == LogType.Exception || tipo == LogType.Assert) errores++;
    }
    private void DejarDeEscuchar()
    {
        if (!escuchando) return;
        Application.logMessageReceived -= RegistrarError;
        escuchando = false;
    }
    private void LimpiarFixtures()
    {
        foreach (Node nodo in nodosActivos)
        {
            try { Metodo(nodo, "OnEnd").Invoke(nodo, null); }
            catch (Exception ex) { Debug.LogException(ex, this); }
        }
        nodosActivos.Clear();
        // Cerrar el lanzador destruye los inactivos; sus proyectiles activos sobreviven,
        // así que se desactivan y destruyen explícitamente antes de destruir el emisor.
        foreach (LanzadorProyectiles lanzador in lanzadores)
        {
            if (lanzador == null) continue;
            try
            {
                object pool = Campo(lanzador, "pool").GetValue(lanzador);
                if (pool == null) continue;
                var activos = (HashSet<Proyectil>)Campo(pool, "activos").GetValue(pool);
                foreach (Proyectil proyectil in activos)
                    if (proyectil != null) { proyectil.gameObject.SetActive(false); Destroy(proyectil.gameObject); }
            }
            catch (Exception ex) { Debug.LogException(ex, this); }
        }
        lanzadores.Clear();
        foreach (GameObject go in fixtures)
        {
            if (go == null) continue;
            try { go.SetActive(false); Destroy(go); }
            catch (Exception ex) { Debug.LogException(ex, this); }
        }
        fixtures.Clear();
    }
    private void Restaurar()
    {
        try { LimpiarFixtures(); }
        finally
        {
            DejarDeEscuchar();
            foreach (GameObject go in pausados)
            {
                if (go == null) continue;
                try { go.SetActive(true); }
                catch (Exception ex) { Debug.LogException(ex, this); }
            }
            pausados.Clear();
        }
    }
    private void OnDisable()
    {
        if (instancia != this) return;
        Restaurar();
        instancia = null;
    }

    private class Receptor : MonoBehaviour, IDamageable
    {
        public int Golpes { get; private set; }
        public float Dano { get; private set; }
        public void RecibirDano(float cantidad) { Golpes++; Dano += cantidad; }
    }
}
#endif
