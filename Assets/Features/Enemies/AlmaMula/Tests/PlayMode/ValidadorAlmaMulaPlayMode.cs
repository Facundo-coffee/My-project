#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Behavior;
using UnityEditor;
using UnityEngine;
using Node = Unity.Behavior.Node;

public class ValidadorAlmaMulaPlayMode : MonoBehaviour
{
    private const string RutaPrefabProyectil = "Assets/Features/Projectiles/Prefabs/ProyectilPlaceholder.prefab";

    private readonly List<string> resultados = new List<string>();
    private int casosPasados;

    private void Start()
    {
        StartCoroutine(EjecutarValidacion());
    }

    private IEnumerator EjecutarValidacion()
    {
        yield return null;

        List<GameObject> objetosEscenaPausados = PausarObjetosPreexistentes();
        yield return null;

        yield return ValidarCaso("BuscadorObjetivoPorTag", ValidarBuscadorObjetivoPorTag);
        yield return ValidarCaso("MovimientoAlineacionYRango", ValidarMovimientoAlineacionYRango);
        yield return ValidarCaso("ReposicionamientoObstaculoYCooldown", ValidarReposicionamientoObstaculoYCooldown);
        yield return ValidarCaso("DisparoHorizontalSpec003", ValidarDisparoHorizontalSpec003);
        yield return ValidarCaso("EmbestidaTelegrafiaDanoUnicoYObstaculo", ValidarEmbestidaTelegrafiaDanoUnicoYObstaculo);
        yield return ValidarCaso("MuerteLimpiaAlmaMula", ValidarMuerteLimpiaAlmaMula);
        yield return ValidarCaso("ReutilizacionEnOtroEnemigo", ValidarReutilizacionEnOtroEnemigo);

        RestaurarObjetosPreexistentes(objetosEscenaPausados);

        Debug.Log($"[AlmaMula] RESULTADO FINAL: {casosPasados}/{resultados.Count} casos PASS");
        foreach (string resultado in resultados)
        {
            Debug.Log($"[AlmaMula] {resultado}");
        }
    }

    private static List<GameObject> PausarObjetosPreexistentes()
    {
        var pausados = new List<GameObject>();
        string[] tags = { "Player", "Enemigo" };

        for (int t = 0; t < tags.Length; t++)
        {
            GameObject[] encontrados;
            try
            {
                encontrados = GameObject.FindGameObjectsWithTag(tags[t]);
            }
            catch (UnityException)
            {
                continue;
            }

            for (int i = 0; i < encontrados.Length; i++)
            {
                GameObject go = encontrados[i];
                if (go != null && go.activeSelf && !pausados.Contains(go))
                {
                    go.SetActive(false);
                    pausados.Add(go);
                }
            }
        }

        return pausados;
    }

    private static void RestaurarObjetosPreexistentes(List<GameObject> pausados)
    {
        for (int i = 0; i < pausados.Count; i++)
        {
            if (pausados[i] != null)
            {
                pausados[i].SetActive(true);
            }
        }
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
                paso = false;
                Debug.LogException(ex, this);
                break;
            }

            if (!siguiente)
            {
                break;
            }

            if (rutina.Current is bool resultado)
            {
                paso = resultado;
            }
            else
            {
                yield return rutina.Current;
            }
        }

        if (paso)
        {
            casosPasados++;
            resultados.Add($"PASS - {nombre}");
        }
        else
        {
            resultados.Add($"FAIL - {nombre}");
            Debug.LogError($"[AlmaMula] FAIL en caso {nombre}", this);
        }

        yield return null;
    }

    private IEnumerator ValidarBuscadorObjetivoPorTag()
    {
        GameObject sinObjetivo = BuscadorObjetivoPorTag.BuscarPorTag("Player");
        bool nuloInicial = sinObjetivo == null;

        GameObject tagInvalido = BuscadorObjetivoPorTag.BuscarPorTag("TagInexistenteAlmaMulaTest");
        bool tagInvalidoSeguro = tagInvalido == null;

        GameObject jugador = CrearReceptor("JugadorTest", "Player", new Vector2(2f, 0f), false);
        yield return null;

        GameObject encontrado = BuscadorObjetivoPorTag.BuscarPorTag("Player");
        bool encontroJugador = encontrado == jugador;

        Destroy(jugador);
        yield return null;

        GameObject trasDestruir = BuscadorObjetivoPorTag.ResolverObjetivo(encontrado, "Player");
        bool nuloTrasDestruir = trasDestruir == null;

        yield return nuloInicial && tagInvalidoSeguro && encontroJugador && nuloTrasDestruir;
    }

    private IEnumerator ValidarMovimientoAlineacionYRango()
    {
        GameObject jugador = CrearReceptor("JugadorMov", "Player", new Vector2(8f, 3f), false);
        GameObject enemigo = CrearEnemigoPrueba("EnemigoMov", new Vector2(0f, 0f), 0);
        ControladorEnemigo2D controlador = enemigo.GetComponent<ControladorEnemigo2D>();
        yield return null;

        var accion = new BuscarYPosicionarObjetivoAction
        {
            Self = new BlackboardVariable<GameObject>(enemigo),
            TagObjetivo = new BlackboardVariable<string>("Player"),
            RangoDeseado = new BlackboardVariable<float>(4.0f),
            ToleranciaRango = new BlackboardVariable<float>(0.4f),
            ToleranciaVertical = new BlackboardVariable<float>(0.25f),
            PriorizarAlineacionVertical = new BlackboardVariable<bool>(true),
            PesoVertical = new BlackboardVariable<float>(2.0f),
            Velocidad = new BlackboardVariable<float>(12.0f)
        };

        Node.Status estado = InvocarOnStart(accion);
        float tiempo = 0f;
        while (estado == Node.Status.Running && tiempo < 2.0f)
        {
            yield return new WaitForFixedUpdate();
            estado = InvocarOnUpdate(accion);
            tiempo += Time.deltaTime;
        }
        InvocarOnEnd(accion);

        float distY = Mathf.Abs(jugador.transform.position.y - enemigo.transform.position.y);
        float distX = Mathf.Abs(jugador.transform.position.x - enemigo.transform.position.x);
        bool alineado = estado == Node.Status.Success && distY <= 0.35f;
        bool respetoRango = distX >= 3.5f && distX <= 4.6f;
        bool miroDerecha = controlador.DireccionHorizontal == 1;

        Destroy(enemigo);
        Destroy(jugador);
        yield return null;

        yield return alineado && respetoRango && miroDerecha;
    }

    private IEnumerator ValidarReposicionamientoObstaculoYCooldown()
    {
        GameObject jugador = CrearReceptor("JugadorRepo", "Player", new Vector2(0f, 0f), false);
        GameObject enemigo = CrearEnemigoPrueba("EnemigoRepo", new Vector2(1.0f, 0f), 1 << 0);
        ControladorEnemigo2D controlador = enemigo.GetComponent<ControladorEnemigo2D>();

        GameObject muro = new GameObject("MuroRepo");
        muro.layer = 0;
        muro.transform.position = new Vector2(3.0f, 0f);
        BoxCollider2D colMuro = muro.AddComponent<BoxCollider2D>();
        colMuro.size = new Vector2(0.5f, 4f);

        yield return new WaitForFixedUpdate();

        var accion = new ReposicionarDeObjetivoAction
        {
            Self = new BlackboardVariable<GameObject>(enemigo),
            TagObjetivo = new BlackboardVariable<string>("Player"),
            DistanciaSegura = new BlackboardVariable<float>(8.0f),
            PausaPrevia = new BlackboardVariable<float>(0.05f),
            DuracionMaxima = new BlackboardVariable<float>(1.5f),
            Velocidad = new BlackboardVariable<float>(8.0f),
            Cooldown = new BlackboardVariable<float>(2.0f)
        };

        float xInicial = enemigo.transform.position.x;
        Node.Status estado = InvocarOnStart(accion);
        float tiempo = 0f;
        while (estado == Node.Status.Running && tiempo < 1.5f)
        {
            yield return new WaitForFixedUpdate();
            estado = InvocarOnUpdate(accion);
            tiempo += Time.deltaTime;
        }
        InvocarOnEnd(accion);

        bool retrocedioYSeDetuvoEnMuro = estado == Node.Status.Success
            && enemigo.transform.position.x > xInicial
            && enemigo.transform.position.x < muro.transform.position.x;
        bool quedoEnCooldown = controlador.EstaEnCooldown(ReposicionarDeObjetivoAction.ClaveCooldownPorDefecto);
        bool rechazadoEnCooldown = InvocarOnStart(accion) == Node.Status.Failure;

        Destroy(muro);
        Destroy(enemigo);
        Destroy(jugador);
        yield return null;

        yield return retrocedioYSeDetuvoEnMuro && quedoEnCooldown && rechazadoEnCooldown;
    }

    private IEnumerator ValidarDisparoHorizontalSpec003()
    {
        Proyectil prefab = AssetDatabase.LoadAssetAtPath<Proyectil>(RutaPrefabProyectil);
        if (prefab == null)
        {
            Debug.LogError($"No se encontró el prefab de proyectil en {RutaPrefabProyectil}");
            yield return false;
            yield break;
        }

        GameObject jugadorIzq = CrearReceptor("JugadorDisparoIzq", "Player", new Vector2(-3.0f, 0f), false);
        ReceptorPruebaDano receptor = jugadorIzq.GetComponent<ReceptorPruebaDano>();
        GameObject enemigo = CrearEnemigoPrueba("EnemigoDisparo", new Vector2(0f, 0f), 0);
        ControladorEnemigo2D controlador = enemigo.GetComponent<ControladorEnemigo2D>();
        LanzadorProyectiles lanzador = enemigo.AddComponent<LanzadorProyectiles>();

        ConfigurarLanzador(lanzador, prefab, controlador.PuntoSalidaProyectil, 12f, 12f, 2f, new List<string> { "Player" });
        controlador.ResolverReferencias();

        yield return new WaitForFixedUpdate();

        var accion = new DispararProyectilAction
        {
            Self = new BlackboardVariable<GameObject>(enemigo),
            TagObjetivo = new BlackboardVariable<string>("Player"),
            PausaPrevia = new BlackboardVariable<float>(0f),
            Cooldown = new BlackboardVariable<float>(1.5f),
            ActivarGrito = new BlackboardVariable<bool>(true)
        };

        Node.Status estado = InvocarOnStart(accion);
        InvocarOnEnd(accion);

        bool puntoSalidaEspejadoIzq = controlador.PuntoSalidaProyectil.localPosition.x < 0f;

        float espera = 0f;
        while (receptor.TotalGolpes == 0 && espera < 1.2f)
        {
            yield return new WaitForFixedUpdate();
            espera += Time.fixedDeltaTime;
        }

        bool impactoIzquierda = estado == Node.Status.Success
            && puntoSalidaEspejadoIzq
            && receptor.TotalGolpes == 1
            && Mathf.Approximately(receptor.DanoAcumulado, 12f);
        bool enCooldown = controlador.EstaEnCooldown(DispararProyectilAction.ClaveCooldownPorDefecto);

        Destroy(enemigo);
        Destroy(jugadorIzq);
        yield return null;

        yield return impactoIzquierda && enCooldown;
    }

    private IEnumerator ValidarEmbestidaTelegrafiaDanoUnicoYObstaculo()
    {
        GameObject jugador = CrearReceptor("JugadorEmbestida", "Player", new Vector2(2.0f, 0f), true);
        ReceptorPruebaDano receptor = jugador.GetComponent<ReceptorPruebaDano>();
        GameObject enemigo = CrearEnemigoPrueba("EnemigoEmbestida", new Vector2(0f, 0f), 1 << 0);
        ControladorEnemigo2D controlador = enemigo.GetComponent<ControladorEnemigo2D>();

        GameObject muro = new GameObject("MuroEmbestida");
        muro.layer = 0;
        muro.transform.position = new Vector2(4.0f, 0f);
        BoxCollider2D colMuro = muro.AddComponent<BoxCollider2D>();
        colMuro.size = new Vector2(0.5f, 4f);

        yield return new WaitForFixedUpdate();

        var accion = new EmbestirObjetivoAction
        {
            Self = new BlackboardVariable<GameObject>(enemigo),
            TagObjetivo = new BlackboardVariable<string>("Player"),
            DuracionTelegrafia = new BlackboardVariable<float>(0.1f),
            VelocidadEmbestida = new BlackboardVariable<float>(14.0f),
            DistanciaMaxima = new BlackboardVariable<float>(8.0f),
            DuracionMaxima = new BlackboardVariable<float>(1.0f),
            Dano = new BlackboardVariable<float>(15.0f),
            RadioImpacto = new BlackboardVariable<float>(0.75f),
            DuracionRecuperacion = new BlackboardVariable<float>(0.1f),
            Cooldown = new BlackboardVariable<float>(2.5f)
        };

        Node.Status estado = InvocarOnStart(accion);
        float tiempo = 0f;
        while (estado == Node.Status.Running && tiempo < 2.0f)
        {
            yield return new WaitForFixedUpdate();
            estado = InvocarOnUpdate(accion);
            tiempo += Time.deltaTime;
        }
        InvocarOnEnd(accion);

        bool danoUnico = receptor.TotalGolpes == 1 && Mathf.Approximately(receptor.DanoAcumulado, 15f);
        bool frenoAntesDelMuro = enemigo.transform.position.x < muro.transform.position.x;
        bool cooldownActivo = controlador.EstaEnCooldown(EmbestirObjetivoAction.ClaveCooldownPorDefecto);

        Destroy(muro);
        Destroy(enemigo);
        Destroy(jugador);
        yield return null;

        yield return estado == Node.Status.Success && danoUnico && frenoAntesDelMuro && cooldownActivo;
    }

    private IEnumerator ValidarMuerteLimpiaAlmaMula()
    {
        GameObject enemigo = CrearEnemigoPrueba("EnemigoMuerte", new Vector2(0f, 0f), 0);
        SaludEnemigo salud = enemigo.AddComponent<SaludEnemigo>();
        salud.vidaMaxima = 20f;
        salud.tiempoDesvanecimiento = 0.05f;
        salud.duracionTambaleo = 0.01f;

        ControladorEnemigo2D controlador = enemigo.GetComponent<ControladorEnemigo2D>();
        controlador.ResolverReferencias();
        enemigo.SetActive(false);
        enemigo.SetActive(true);
        yield return null;

        salud.RecibirDano(25f);
        yield return null;

        bool inactivoAlMorir = !controlador.EstaActivo && salud.EstaMuerto;

        yield return new WaitForSeconds(0.15f);
        yield return inactivoAlMorir;
    }

    private IEnumerator ValidarReutilizacionEnOtroEnemigo()
    {
        GameObject blanco = CrearReceptor("BlancoAlternativo", "Enemigo", new Vector2(3.0f, 0.1f), false);
        GameObject otroEnemigo = CrearEnemigoPrueba("OtroEnemigoGenerico", new Vector2(0f, 0f), 0);
        yield return null;

        var condRango = new ObjetivoEnRangoCondition
        {
            Self = new BlackboardVariable<GameObject>(otroEnemigo),
            TagObjetivo = new BlackboardVariable<string>("Enemigo"),
            Operator = new BlackboardVariable<ConditionOperator>(ConditionOperator.LowerOrEqual),
            Umbral = new BlackboardVariable<float>(4.0f),
            SoloDistanciaHorizontal = new BlackboardVariable<bool>(true)
        };

        var condAlineado = new ObjetivoAlineadoVerticalmenteCondition
        {
            Self = new BlackboardVariable<GameObject>(otroEnemigo),
            TagObjetivo = new BlackboardVariable<string>("Enemigo"),
            ToleranciaVertical = new BlackboardVariable<float>(0.3f)
        };

        var condDisponible = new AccionDisponibleCondition
        {
            Self = new BlackboardVariable<GameObject>(otroEnemigo),
            ClaveAccion = new BlackboardVariable<string>("Disparo")
        };

        bool rangoOk = condRango.IsTrue();
        bool alineadoOk = condAlineado.IsTrue();
        bool disponibleOk = condDisponible.IsTrue();

        Destroy(otroEnemigo);
        Destroy(blanco);
        yield return null;

        yield return rangoOk && alineadoOk && disponibleOk;
    }

    private static GameObject CrearEnemigoPrueba(string nombre, Vector2 posicion, int mascaraObstaculos)
    {
        GameObject go = new GameObject(nombre);
        go.layer = 8;
        go.transform.position = posicion;

        go.AddComponent<SpriteRenderer>();
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.8f, 0.8f);

        GameObject puntoSalida = new GameObject("PuntoSalidaProyectil");
        puntoSalida.transform.SetParent(go.transform);
        puntoSalida.transform.localPosition = new Vector3(0.6f, 0f, 0f);

        ControladorEnemigo2D controlador = go.AddComponent<ControladorEnemigo2D>();
        controlador.CapasObstaculos = mascaraObstaculos;
        controlador.ConfigurarPuntoSalida(puntoSalida.transform);
        controlador.ResolverReferencias();

        return go;
    }

    private static GameObject CrearReceptor(string nombre, string tag, Vector2 posicion, bool conMultiplesColliders)
    {
        GameObject go = new GameObject(nombre);
        go.tag = tag;
        go.layer = 2;
        go.transform.position = posicion;
        go.AddComponent<ReceptorPruebaDano>();

        BoxCollider2D col1 = go.AddComponent<BoxCollider2D>();
        col1.size = new Vector2(0.8f, 0.8f);
        col1.isTrigger = true;

        if (conMultiplesColliders)
        {
            GameObject hijo = new GameObject("ColliderHijo");
            hijo.transform.SetParent(go.transform);
            hijo.transform.localPosition = new Vector3(0.2f, 0f, 0f);
            CircleCollider2D col2 = hijo.AddComponent<CircleCollider2D>();
            col2.radius = 0.5f;
            col2.isTrigger = true;
        }

        return go;
    }

    private static void ConfigurarLanzador(
        LanzadorProyectiles lanzador,
        Proyectil prefab,
        Transform puntoSalida,
        float dano,
        float velocidad,
        float duracion,
        List<string> tags)
    {
        SetCampoPrivado(lanzador, "prefabProyectil", prefab);
        SetCampoPrivado(lanzador, "puntoSalida", puntoSalida);
        SetCampoPrivado(lanzador, "direccion", Vector2.right);
        SetCampoPrivado(lanzador, "dano", dano);
        SetCampoPrivado(lanzador, "velocidad", velocidad);
        SetCampoPrivado(lanzador, "duracion", duracion);
        SetCampoPrivado(lanzador, "tagsPermitidos", tags);
        SetCampoPrivado(lanzador, "capasEntorno", (LayerMask)0);
        SetCampoPrivado(lanzador, "pool", null);
    }

    private static void SetCampoPrivado(object instancia, string nombreCampo, object valor)
    {
        FieldInfo campo = instancia.GetType().GetField(nombreCampo, BindingFlags.Instance | BindingFlags.NonPublic);
        campo?.SetValue(instancia, valor);
    }

    private static Node.Status InvocarOnStart(Node nodo)
    {
        MethodInfo metodo = nodo.GetType().GetMethod("OnStart", BindingFlags.Instance | BindingFlags.NonPublic);
        return (Node.Status)metodo.Invoke(nodo, null);
    }

    private static Node.Status InvocarOnUpdate(Node nodo)
    {
        MethodInfo metodo = nodo.GetType().GetMethod("OnUpdate", BindingFlags.Instance | BindingFlags.NonPublic);
        return (Node.Status)metodo.Invoke(nodo, null);
    }

    private static void InvocarOnEnd(Node nodo)
    {
        MethodInfo metodo = nodo.GetType().GetMethod("OnEnd", BindingFlags.Instance | BindingFlags.NonPublic);
        metodo?.Invoke(nodo, null);
    }

    private class ReceptorPruebaDano : MonoBehaviour, IDamageable
    {
        public int TotalGolpes { get; private set; }
        public float DanoAcumulado { get; private set; }

        public void RecibirDano(float cantidad)
        {
            TotalGolpes++;
            DanoAcumulado += cantidad;
        }
    }
}
#endif
