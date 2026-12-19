#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Behavior;
using UnityEditor;
using UnityEngine;
using Node = Unity.Behavior.Node;

// Ejecutar desde Tools > Validar ataque melee durante Play Mode; no requiere escena de prueba.
public class ValidadorAtaqueMeleePlayMode : MonoBehaviour
{
    private readonly List<GameObject> creados = new List<GameObject>();
    private readonly List<GameObject> pausados = new List<GameObject>();
    private readonly List<string> resultados = new List<string>();
    private int pasados;

    [MenuItem("Tools/Validar ataque melee")]
    private static void IniciarDesdeMenu()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[Melee] Entrar en Play Mode antes de ejecutar el validador.");
            return;
        }

        new GameObject("ValidadorAtaqueMeleePlayMode").AddComponent<ValidadorAtaqueMeleePlayMode>();
    }

    private IEnumerator Start()
    {
        PausarObjetosPreexistentes();
        yield return null;
        yield return ValidarCaso("Telegrafía, daño único, tags y exclusión", ValidarGolpe);
        yield return ValidarCaso("Orientación del controlador y objetivo móvil", ValidarOrientacion);
        yield return ValidarCaso("Fallback sin controlador ni Animator y cooldown por clave", ValidarFallback);
        yield return ValidarCaso("Objetivo destruido o desactivado", ValidarObjetivoInvalidado);
        yield return ValidarCaso("Golpe múltiple y recuperación tras desactivar objetivo", ValidarGolpeMultiple);
        yield return ValidarCaso("Muerte del atacante durante el golpe", ValidarMuerteDuranteGolpe);
        yield return ValidarCaso("Muerte del atacante durante recuperación", ValidarMuerteDuranteRecuperacion);
        yield return ValidarCaso("Muerte del atacante con y sin controlador", ValidarMuerte);
        yield return ValidarCaso("Interrupción y parámetros inválidos", ValidarInterrupcion);
        RestaurarObjetos();
        Debug.Log($"[Melee] RESULTADO FINAL: {pasados}/{resultados.Count} casos PASS");
        foreach (string resultado in resultados)
            Debug.Log("[Melee] " + resultado);
        Destroy(gameObject);
    }

    private IEnumerator ValidarCaso(string nombre, Func<IEnumerator> prueba)
    {
        bool paso = false;
        IEnumerator rutina = prueba();
        while (true)
        {
            bool siguiente;
            try
            {
                siguiente = rutina.MoveNext();
            }
            catch (Exception ex)
            {
                Debug.LogException(ex, this);
                break;
            }

            if (!siguiente)
                break;
            if (rutina.Current is bool resultado)
                paso = resultado;
            else
                yield return rutina.Current;
        }

        (rutina as IDisposable)?.Dispose();
        LimpiarFixtures();
        if (paso)
            pasados++;
        resultados.Add((paso ? "PASS - " : "FAIL - ") + nombre);
        if (!paso)
            Debug.LogError("[Melee] FAIL - " + nombre, this);
        yield return null;
    }

    private IEnumerator ValidarGolpe()
    {
        GameObject jugador = CrearReceptor("Jugador", "Player", new Vector2(0.6f, 0f), true);
        ReceptorMelee receptor = jugador.GetComponent<ReceptorMelee>();
        GameObject enemigo = CrearAtacante(true);
        ReceptorMelee propio = enemigo.AddComponent<ReceptorMelee>();
        enemigo.AddComponent<CircleCollider2D>().isTrigger = true;
        GameObject invalido = CrearReceptor("TagIncorrecto", "Untagged", new Vector2(0.8f, 0f), true);
        ReceptorMelee receptorInvalido = invalido.GetComponent<ReceptorMelee>();
        // El tag del collider no autoriza al receptor padre.
        invalido.transform.GetChild(0).gameObject.tag = "Player";
        invalido.transform.GetChild(0).gameObject.SetActive(false);
        var accion = CrearAccion(enemigo);
        bool defecto = Mathf.Approximately(accion.PausaPrevia.Value, 0.30f);
        accion.ClaveCooldown.Value = "MeleePrueba";
        Physics2D.SyncTransforms();
        Node.Status estado = Inicio(accion);
        bool comenzo = estado == Node.Status.Running;
        enemigo.tag = "Player";
        GameObject hijo = CrearReceptor("Propio", "Player", new Vector2(0.6f, 0f), false);
        hijo.transform.SetParent(enemigo.transform, true);
        ReceptorMelee receptorHijo = hijo.GetComponent<ReceptorMelee>();
        invalido.transform.GetChild(0).gameObject.SetActive(true);
        Physics2D.SyncTransforms();
        bool sinDanoAlInicio = receptor.Golpes == 0 && Actualizar(accion) == Node.Status.Running && receptor.Golpes == 0;
        float inicio = Time.time;
        bool sinDanoDuranteTelegrafia = true;
        while (Time.time - inicio < 0.20f && estado == Node.Status.Running)
        {
            yield return new WaitForFixedUpdate();
            estado = Actualizar(accion);
            if (Time.time - inicio < 0.20f && receptor.Golpes != 0)
                sinDanoDuranteTelegrafia = false;
        }
        while (Time.time - inicio < 0.4f && receptor.Golpes == 0 && estado == Node.Status.Running)
        {
            yield return new WaitForFixedUpdate();
            estado = Actualizar(accion);
        }
        bool golpeUnico = receptor.Golpes == 1 && Mathf.Approximately(receptor.Dano, 10f);
        bool exclusiones = propio.Golpes == 0 && receptorHijo.Golpes == 0 && receptorInvalido.Golpes == 0;
        float espera = Time.time;
        while (estado == Node.Status.Running && Time.time - espera < 1f)
        {
            yield return new WaitForFixedUpdate();
            estado = Actualizar(accion);
        }
        Fin(accion);
        ControladorEnemigo2D controlador = enemigo.GetComponent<ControladorEnemigo2D>();
        bool cooldown = controlador.EstaEnCooldown("MeleePrueba") && !controlador.EstaEnCooldown("Otra")
            && Inicio(accion) == Node.Status.Failure;
        Fin(accion);
        yield return defecto && comenzo && sinDanoAlInicio && sinDanoDuranteTelegrafia && golpeUnico && exclusiones
            && estado == Node.Status.Success && receptor.Golpes == 1 && cooldown;
    }

    private IEnumerator ValidarOrientacion()
    {
        GameObject jugador = CrearReceptor("JugadorMovil", "Player", new Vector2(-0.6f, 0f), false);
        GameObject enemigo = CrearAtacante(true);
        ControladorEnemigo2D controlador = enemigo.GetComponent<ControladorEnemigo2D>();
        SpriteRenderer sprite = enemigo.GetComponent<SpriteRenderer>();
        typeof(ControladorEnemigo2D).GetField("spriteMiraDerechaPorDefecto", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(controlador, false);
        var accion = CrearAccion(enemigo);
        accion.PausaPrevia.Value = 0f;
        Physics2D.SyncTransforms();
        bool inicio = Inicio(accion) == Node.Status.Running;
        bool izquierda = controlador.DireccionHorizontal == -1 && !sprite.flipX;
        jugador.transform.position = new Vector2(10000.6f, 10000f);
        GameObject senuelo = CrearReceptor("SenueloIzquierdo", "Player", new Vector2(-0.6f, 0f), false);
        Physics2D.SyncTransforms();
        Node.Status estado = Actualizar(accion);
        bool derecha = controlador.DireccionHorizontal == 1 && sprite.flipX;
        bool areaCorrecta = jugador.GetComponent<ReceptorMelee>().Golpes == 1
            && senuelo.GetComponent<ReceptorMelee>().Golpes == 0;
        Fin(accion);
        yield return inicio && izquierda && derecha && areaCorrecta && estado == Node.Status.Running;
    }

    private IEnumerator ValidarFallback()
    {
        GameObject jugador = CrearReceptor("JugadorIzquierda", "Player", new Vector2(-0.6f, 0f), false);
        GameObject enemigo = CrearAtacante(false);
        var accion = CrearAccion(enemigo);
        accion.PausaPrevia.Value = 0f;
        accion.ClaveCooldown.Value = "Primera";
        Physics2D.SyncTransforms();
        bool inicio = Inicio(accion) == Node.Status.Running;
        Actualizar(accion);
        bool golpe = jugador.GetComponent<ReceptorMelee>().Golpes == 1 && enemigo.GetComponent<SpriteRenderer>().flipX;
        Fin(accion);
        bool bloqueado = Inicio(accion) == Node.Status.Failure;
        Fin(accion);
        accion.ClaveCooldown.Value = "Segunda";
        bool otraClave = Inicio(accion) == Node.Status.Running;
        Fin(accion);
        accion.ClaveCooldown.Value = "Primera";
        bool conservaClave = Inicio(accion) == Node.Status.Failure;
        Fin(accion);
        yield return new WaitForSeconds(1.05f);
        bool vencio = Inicio(accion) == Node.Status.Running;
        Fin(accion);
        yield return inicio && golpe && bloqueado && otraClave && conservaClave && vencio
            && enemigo.GetComponent<Animator>() == null;
    }

    private IEnumerator ValidarObjetivoInvalidado()
    {
        GameObject jugador = CrearReceptor("ObjetivoOriginal", "Player", new Vector2(0.6f, 0f), false);
        GameObject enemigo = CrearAtacante(false);
        var accion = CrearAccion(enemigo);
        accion.Cooldown.Value = 0f;
        bool inicio = Inicio(accion) == Node.Status.Running;
        GameObject reemplazo = CrearReceptor("Reemplazo", "Player", new Vector2(0.6f, 0f), false);
        Destroy(jugador);
        yield return null;
        Physics2D.SyncTransforms();
        bool destruido = Actualizar(accion) == Node.Status.Failure && reemplazo.GetComponent<ReceptorMelee>().Golpes == 0;
        Fin(accion);
        bool segundoInicio = Inicio(accion) == Node.Status.Running;
        reemplazo.SetActive(false);
        GameObject otro = CrearReceptor("OtroReemplazo", "Player", new Vector2(0.6f, 0f), false);
        Physics2D.SyncTransforms();
        bool desactivado = Actualizar(accion) == Node.Status.Failure && otro.GetComponent<ReceptorMelee>().Golpes == 0;
        Fin(accion);
        bool tercerInicio = Inicio(accion) == Node.Status.Running;
        otro.SetActive(false);
        bool nuevoObjetivoDesactivado = Actualizar(accion) == Node.Status.Failure
            && otro.GetComponent<ReceptorMelee>().Golpes == 0;
        Fin(accion);
        yield return inicio && destruido && segundoInicio && desactivado && tercerInicio && nuevoObjetivoDesactivado;
    }

    private IEnumerator ValidarGolpeMultiple()
    {
        GameObject primeroCreado = CrearReceptor("ReceptorA", "Player", new Vector2(0.5f, 0f), true);
        GameObject enemigo = CrearAtacante(false);
        var accion = CrearAccion(enemigo);
        accion.PausaPrevia.Value = 0f;
        accion.DuracionRecuperacion.Value = 0f;
        bool inicio = Inicio(accion) == Node.Status.Running;
        GameObject segundoCreado = CrearReceptor("ReceptorB", "Player", new Vector2(0.7f, 0f), true);
        ReceptorMelee receptorA = primeroCreado.GetComponent<ReceptorMelee>();
        ReceptorMelee receptorB = segundoCreado.GetComponent<ReceptorMelee>();
        ReceptorMelee primerImpacto = null;
        FieldInfo campoObjetivo = typeof(AtacarCuerpoACuerpoAction).GetField("objetivo", BindingFlags.Instance | BindingFlags.NonPublic);

        // Fija como objetivo el primer receptor que Physics2D entregue, sea A o B.
        // Así la prueba no depende del orden de colliders de la plataforma.
        System.Action<ReceptorMelee> desactivarPrimero = receptor =>
        {
            if (primerImpacto != null)
                return;
            primerImpacto = receptor;
            campoObjetivo.SetValue(accion, receptor.gameObject);
            receptor.gameObject.SetActive(false);
        };
        receptorA.AlRecibir = desactivarPrimero;
        receptorB.AlRecibir = desactivarPrimero;
        Physics2D.SyncTransforms();
        Node.Status golpe = Actualizar(accion);
        bool ambosUnaVez = receptorA.Golpes == 1 && receptorB.Golpes == 1
            && Mathf.Approximately(receptorA.Dano, 10f) && Mathf.Approximately(receptorB.Dano, 10f);
        bool objetivoDesactivado = primerImpacto != null && !primerImpacto.gameObject.activeInHierarchy;
        Node.Status recuperacion = Actualizar(accion);
        bool sinDanoResidual = receptorA.Golpes == 1 && receptorB.Golpes == 1;
        Fin(accion);
        yield return inicio && golpe == Node.Status.Running && ambosUnaVez && objetivoDesactivado
            && recuperacion == Node.Status.Success && sinDanoResidual;
    }

    private IEnumerator ValidarMuerteDuranteGolpe()
    {
        GameObject objetivo = CrearReceptor("ReceptorMuerteA", "Player", new Vector2(0.5f, 0f), false);
        GameObject segundo = CrearReceptor("ReceptorMuerteB", "Player", new Vector2(0.7f, 0f), false);
        GameObject enemigo = CrearAtacante(false);
        SaludEnemigo salud = enemigo.AddComponent<SaludEnemigo>();
        salud.tiempoDesvanecimiento = 1f;
        yield return null; // SaludEnemigo.Start inicializa vida y SpriteRenderer.

        ReceptorMelee receptorA = objetivo.GetComponent<ReceptorMelee>();
        ReceptorMelee receptorB = segundo.GetComponent<ReceptorMelee>();
        receptorA.AlRecibir = receptor => salud.RecibirDano(1000f);
        receptorB.AlRecibir = receptor => salud.RecibirDano(1000f);
        var accion = CrearAccion(enemigo);
        accion.PausaPrevia.Value = 0f;
        Physics2D.SyncTransforms();
        bool inicio = Inicio(accion) == Node.Status.Running;
        Node.Status golpe = Actualizar(accion);
        bool soloUnGolpe = receptorA.Golpes + receptorB.Golpes == 1;
        Node.Status posterior = Actualizar(accion);
        bool sinDanoPosterior = receptorA.Golpes + receptorB.Golpes == 1;
        Fin(accion);
        yield return inicio && salud.EstaMuerto && golpe == Node.Status.Failure
            && posterior == Node.Status.Failure && soloUnGolpe && sinDanoPosterior;
    }

    private IEnumerator ValidarMuerteDuranteRecuperacion()
    {
        GameObject objetivo = CrearReceptor("ReceptorRecuperacion", "Player", new Vector2(0.6f, 0f), false);
        GameObject enemigo = CrearAtacante(false);
        SaludEnemigo salud = enemigo.AddComponent<SaludEnemigo>();
        salud.tiempoDesvanecimiento = 1f;
        yield return null;

        var accion = CrearAccion(enemigo);
        accion.PausaPrevia.Value = 0f;
        Physics2D.SyncTransforms();
        bool inicio = Inicio(accion) == Node.Status.Running;
        Node.Status golpe = Actualizar(accion);
        ReceptorMelee receptor = objetivo.GetComponent<ReceptorMelee>();
        salud.RecibirDano(1000f);
        Node.Status recuperacion = Actualizar(accion);
        bool sinDanoPosterior = receptor.Golpes == 1;
        Fin(accion);
        yield return inicio && golpe == Node.Status.Running && salud.EstaMuerto
            && recuperacion == Node.Status.Failure && sinDanoPosterior;
    }

    private IEnumerator ValidarMuerte()
    {
        GameObject jugador = CrearReceptor("JugadorMuerte", "Player", new Vector2(0.6f, 0f), false);
        GameObject conControlador = CrearAtacante(true);
        GameObject sinControlador = CrearAtacante(false);
        SaludEnemigo saludA = conControlador.AddComponent<SaludEnemigo>();
        SaludEnemigo saludB = sinControlador.AddComponent<SaludEnemigo>();
        saludA.tiempoDesvanecimiento = saludB.tiempoDesvanecimiento = 1f;
        ControladorEnemigo2D controlador = conControlador.GetComponent<ControladorEnemigo2D>();
        controlador.ResolverReferencias();
        conControlador.SetActive(false);
        conControlador.SetActive(true);
        yield return null; // SaludEnemigo.Start inicializa vida y SpriteRenderer.
        var accionA = CrearAccion(conControlador);
        var accionB = CrearAccion(sinControlador);
        bool inicios = Inicio(accionA) == Node.Status.Running && Inicio(accionB) == Node.Status.Running;
        saludA.RecibirDano(1000f);
        saludB.RecibirDano(1000f);
        bool canceladas = Actualizar(accionA) == Node.Status.Failure && Actualizar(accionB) == Node.Status.Failure;
        Fin(accionA);
        Fin(accionB);
        yield return inicios && saludA.EstaMuerto && saludB.EstaMuerto && canceladas
            && jugador.GetComponent<ReceptorMelee>().Golpes == 0;
    }

    private IEnumerator ValidarInterrupcion()
    {
        GameObject jugador = CrearReceptor("JugadorInterrupcion", "Player", new Vector2(0.6f, 0f), false);
        GameObject enemigo = CrearAtacante(false);
        enemigo.AddComponent<Animator>(); // Un Animator sin controller también debe ser seguro.
        var accion = CrearAccion(enemigo);
        accion.Cooldown.Value = 0f;
        bool inicio = Inicio(accion) == Node.Status.Running;
        Fin(accion);
        bool cancelada = Actualizar(accion) == Node.Status.Failure && jugador.GetComponent<ReceptorMelee>().Golpes == 0;
        accion.PausaPrevia.Value = -1f;
        accion.RadioGolpe.Value = -1f;
        bool reinicio = Inicio(accion) == Node.Status.Running;
        Actualizar(accion);
        bool rangoLimitado = jugador.GetComponent<ReceptorMelee>().Golpes == 0;
        Fin(accion);
        accion.Self.Value = null;
        bool faltaSelf = Inicio(accion) == Node.Status.Failure;
        Fin(accion);
        yield return inicio && cancelada && reinicio && rangoLimitado && faltaSelf;
    }

    private GameObject CrearAtacante(bool conControlador)
    {
        GameObject go = Crear("Atacante");
        go.transform.position = new Vector2(10000f, 10000f);
        go.AddComponent<SpriteRenderer>();
        if (conControlador)
            go.AddComponent<ControladorEnemigo2D>();
        return go;
    }

    private GameObject CrearReceptor(string nombre, string tag, Vector2 posicionRelativa, bool multiples)
    {
        GameObject go = Crear(nombre);
        go.tag = tag;
        go.transform.position = new Vector2(10000f, 10000f) + posicionRelativa;
        go.AddComponent<ReceptorMelee>();
        go.AddComponent<CircleCollider2D>().isTrigger = true;
        if (multiples)
        {
            GameObject hijo = Crear(nombre + "ColliderHijo");
            hijo.transform.SetParent(go.transform, false);
            hijo.AddComponent<BoxCollider2D>().isTrigger = true;
        }
        return go;
    }

    private GameObject Crear(string nombre)
    {
        GameObject go = new GameObject(nombre);
        creados.Add(go);
        return go;
    }

    private static AtacarCuerpoACuerpoAction CrearAccion(GameObject atacante)
    {
        return new AtacarCuerpoACuerpoAction
        {
            Self = new BlackboardVariable<GameObject>(atacante)
        };
    }

    private static Node.Status Inicio(Node nodo) => InvocarEstado(nodo, "OnStart");
    private static Node.Status Actualizar(Node nodo) => InvocarEstado(nodo, "OnUpdate");
    private static Node.Status InvocarEstado(Node nodo, string nombre)
    {
        return (Node.Status)nodo.GetType().GetMethod(nombre, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(nodo, null);
    }

    private static void Fin(Node nodo)
    {
        nodo.GetType().GetMethod("OnEnd", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(nodo, null);
    }

    private void PausarObjetosPreexistentes()
    {
        foreach (string tag in new[] { "Player", "Enemigo" })
        {
            foreach (GameObject go in GameObject.FindGameObjectsWithTag(tag))
            {
                if (go != null && go.activeSelf && !transform.IsChildOf(go.transform))
                {
                    pausados.Add(go);
                    go.SetActive(false);
                }
            }
        }
    }

    private void LimpiarFixtures()
    {
        foreach (GameObject go in creados)
            if (go != null)
                Destroy(go);
        creados.Clear();
    }

    private void RestaurarObjetos()
    {
        LimpiarFixtures();
        foreach (GameObject go in pausados)
            if (go != null)
                go.SetActive(true);
        pausados.Clear();
    }

    private void OnDestroy()
    {
        RestaurarObjetos();
    }

    private class ReceptorMelee : MonoBehaviour, IDamageable
    {
        public int Golpes { get; private set; }
        public float Dano { get; private set; }
        public System.Action<ReceptorMelee> AlRecibir;
        public void RecibirDano(float cantidad)
        {
            Golpes++;
            Dano += cantidad;
            AlRecibir?.Invoke(this);
        }
    }
}
#endif
