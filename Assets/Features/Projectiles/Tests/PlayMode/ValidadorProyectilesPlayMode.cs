using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ValidadorProyectilesPlayMode : MonoBehaviour
{
    private readonly List<string> resultados = new List<string>();
    private int casosPasados;

    private void Start()
    {
        StartCoroutine(EjecutarValidacion());
    }

    private IEnumerator EjecutarValidacion()
    {
        yield return null;

        yield return ValidarCaso("OrigenDireccionDuracion", ValidarOrigenDireccionDuracion);
        yield return ValidarCaso("TagYDaño", ValidarTagYDano);
        yield return ValidarCaso("ReceptorMultiplesColliders", ValidarReceptorMultiplesColliders);
        yield return ValidarCaso("Penetracion", ValidarPenetracion);
        yield return ValidarCaso("Entorno", ValidarEntorno);
        yield return ValidarCaso("Reutilizacion", ValidarReutilizacion);
        yield return ValidarCaso("EmisorDestruido", ValidarEmisorDestruido);

        Debug.Log($"[Proyectiles] RESULTADO FINAL: {casosPasados}/{resultados.Count} casos PASS");
        foreach (string resultado in resultados)
        {
            Debug.Log($"[Proyectiles] {resultado}");
        }
    }

    private IEnumerator ValidarCaso(string nombre, System.Func<IEnumerator> prueba)
    {
        bool paso = false;
        IEnumerator pruebaActual = prueba();

        while (true)
        {
            bool tieneSiguiente;
            try
            {
                tieneSiguiente = pruebaActual.MoveNext();
            }
            catch (System.Exception excepcion)
            {
                paso = false;
                Debug.LogException(excepcion, this);
                break;
            }

            if (!tieneSiguiente)
            {
                break;
            }

            object resultado = pruebaActual.Current;
            if (resultado is bool resultadoBooleano)
            {
                paso = resultadoBooleano;
            }

            yield return resultado;
        }

        if (paso)
        {
            casosPasados++;
            resultados.Add($"PASS {nombre}");
        }
        else
        {
            resultados.Add($"FAIL {nombre}: expected PASS; observed FAIL");
        }
    }

    private IEnumerator ValidarOrigenDireccionDuracion()
    {
        GameObject emisor = new GameObject("ValidadorEmisorOrigen");
        Transform punto = new GameObject("PuntoSalida").transform;
        punto.SetParent(emisor.transform);
        punto.position = new Vector3(-4f, 1f, 0f);

        Proyectil proyectil = CrearProyectil(punto.position);
        bool finalizado = false;
        bool inicializado = proyectil.Inicializar(
            emisor.transform,
            Vector2.right,
            3f,
            5f,
            0.25f,
            new[] { "Enemigo" },
            0,
            false,
            p => finalizado = true);

        yield return new WaitForSeconds(0.4f);

        bool paso = inicializado &&
            finalizado &&
            proyectil.transform.position.x > punto.position.x;

        Destroy(proyectil.gameObject);
        Destroy(punto.gameObject);
        Destroy(emisor);
        yield return paso;
    }

    private IEnumerator ValidarTagYDano()
    {
        GameObject emisor = new GameObject("EmisorTag");
        ReceptorPrueba permitido = CrearReceptor("Permitido", "Enemigo", new Vector3(1f, 0f));
        ReceptorPrueba ignorado = CrearReceptor("NoPermitido", "Untagged", new Vector3(3f, 0f));
        Proyectil proyectil = CrearProyectil(Vector3.zero);

        bool finalizado = false;
        bool inicializado = proyectil.Inicializar(
            emisor.transform,
            Vector2.right,
            5f,
            10f,
            2f,
            new[] { "Enemigo" },
            0,
            false,
            p => finalizado = true);

        yield return new WaitForSeconds(0.8f);

        bool paso = inicializado &&
            permitido.DanoRecibido == 10f &&
            ignorado.DanoRecibido == 0f &&
            finalizado;

        Destroy(proyectil.gameObject);
        Destroy(permitido.gameObject);
        Destroy(ignorado.gameObject);
        Destroy(emisor);
        yield return paso;
    }

    private IEnumerator ValidarReceptorMultiplesColliders()
    {
        GameObject emisor = new GameObject("EmisorColliderMultiple");
        ReceptorPrueba receptor = CrearReceptor("ColliderMultiple", "Enemigo", Vector3.zero);
        receptor.gameObject.AddComponent<CircleCollider2D>().radius = 0.8f;
        receptor.gameObject.tag = "Enemigo";

        Proyectil proyectil = CrearProyectil(new Vector3(-2f, 0f));
        bool inicializado = proyectil.Inicializar(
            emisor.transform,
            Vector2.right,
            4f,
            7f,
            1f,
            new[] { "Enemigo" },
            0,
            true,
            p => { });

        yield return new WaitForSeconds(0.7f);

        bool paso = inicializado && receptor.DanoRecibido == 7f;

        Destroy(proyectil.gameObject);
        Destroy(receptor.gameObject);
        Destroy(emisor);
        yield return paso;
    }

    private IEnumerator ValidarPenetracion()
    {
        GameObject emisor = new GameObject("EmisorPenetrante");
        ReceptorPrueba primero = CrearReceptor("PenetranteUno", "Enemigo", new Vector3(1f, 0f));
        ReceptorPrueba segundo = CrearReceptor("PenetranteDos", "Enemigo", new Vector3(3f, 0f));
        Proyectil proyectil = CrearProyectil(Vector3.zero);

        bool inicializado = proyectil.Inicializar(
            emisor.transform,
            Vector2.right,
            5f,
            4f,
            2f,
            new[] { "Enemigo" },
            0,
            true,
            p => { });

        yield return new WaitForSeconds(1.2f);

        bool paso = inicializado &&
            primero.DanoRecibido == 4f &&
            segundo.DanoRecibido == 4f;

        Destroy(proyectil.gameObject);
        Destroy(primero.gameObject);
        Destroy(segundo.gameObject);
        Destroy(emisor);
        yield return paso;
    }

    private IEnumerator ValidarEntorno()
    {
        GameObject emisor = new GameObject("EmisorEntorno");
        GameObject entorno = new GameObject("EntornoConMascara");
        entorno.transform.position = new Vector3(1f, 0f);
        entorno.layer = 9;
        BoxCollider2D trigger = entorno.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(1f, 1f);

        Proyectil proyectil = CrearProyectil(Vector3.zero);
        bool finalizado = false;
        bool inicializado = proyectil.Inicializar(
            emisor.transform,
            Vector2.right,
            5f,
            12f,
            2f,
            new[] { "Enemigo" },
            1 << 9,
            false,
            p => finalizado = true);

        yield return new WaitForSeconds(0.8f);

        bool paso = inicializado && finalizado;

        Destroy(proyectil.gameObject);
        Destroy(entorno);
        Destroy(emisor);
        yield return paso;
    }

    private IEnumerator ValidarReutilizacion()
    {
        GameObject emisor = new GameObject("EmisorReutilizacion");
        Proyectil prefab = CrearProyectil(Vector3.zero);
        prefab.gameObject.SetActive(false);
        PoolProyectiles pool = new PoolProyectiles(prefab, 2, 10);
        Proyectil primerUso = pool.Obtener();
        bool finalizadoPrimero = false;

        primerUso.transform.position = Vector3.zero;
        bool primerInicializado = primerUso.Inicializar(
            emisor.transform,
            Vector2.right,
            4f,
            3f,
            0.15f,
            new[] { "Enemigo" },
            0,
            false,
            p => { finalizadoPrimero = true; pool.Liberar(p); });

        yield return new WaitForSeconds(0.2f);

        Proyectil segundoUso = pool.Obtener();
        bool finalizadoSegundo = false;
        segundoUso.transform.position = Vector3.zero;
        bool segundoInicializado = segundoUso.Inicializar(
            emisor.transform,
            Vector2.left,
            6f,
            8f,
            0.15f,
            new[] { "Enemigo" },
            0,
            true,
            p => { finalizadoSegundo = true; pool.Liberar(p); });

        yield return new WaitForSeconds(0.2f);
        pool.Cerrar();

        bool paso = primerInicializado &&
            segundoInicializado &&
            ReferenceEquals(primerUso, segundoUso) &&
            finalizadoPrimero &&
            finalizadoSegundo;

        Destroy(prefab.gameObject);
        Destroy(emisor);
        yield return paso;
    }

    private IEnumerator ValidarEmisorDestruido()
    {
        GameObject emisor = new GameObject("EmisorDestruido");
        Proyectil proyectil = CrearProyectil(Vector3.zero);
        bool finalizado = false;
        bool inicializado = proyectil.Inicializar(
            emisor.transform,
            Vector2.right,
            2f,
            5f,
            0.3f,
            new[] { "Enemigo" },
            0,
            false,
            p => finalizado = true);

        Destroy(emisor);
        yield return new WaitForSeconds(0.45f);

        bool paso = inicializado && finalizado;
        Destroy(proyectil.gameObject);
        yield return paso;
    }

    private static Proyectil CrearProyectil(Vector3 posicion)
    {
        GameObject objeto = new GameObject("ProyectilPrueba");
        objeto.transform.position = posicion;
        objeto.transform.localScale = Vector3.one * 0.25f;

        Rigidbody2D cuerpo = objeto.AddComponent<Rigidbody2D>();
        cuerpo.bodyType = RigidbodyType2D.Kinematic;
        cuerpo.gravityScale = 0f;

        CircleCollider2D trigger = objeto.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 0.5f;

        Texture2D textura = new Texture2D(1, 1);
        textura.SetPixel(0, 0, Color.red);
        textura.Apply();
        SpriteRenderer renderer = objeto.AddComponent<SpriteRenderer>();
        renderer.sprite = Sprite.Create(textura, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        renderer.color = Color.red;
        renderer.sortingOrder = 20;

        return objeto.AddComponent<Proyectil>();
    }

    private static ReceptorPrueba CrearReceptor(string nombre, string tag, Vector3 posicion)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.position = posicion;
        objeto.tag = tag;

        ReceptorPrueba receptor = objeto.AddComponent<ReceptorPrueba>();
        CircleCollider2D trigger = objeto.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 0.8f;
        return receptor;
    }
}

public class ReceptorPrueba : MonoBehaviour, IDamageable
{
    public float DanoRecibido { get; private set; }

    public void RecibirDano(float cantidad)
    {
        DanoRecibido += cantidad;
    }
}
