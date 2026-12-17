using System.Collections.Generic;
using UnityEngine;

public class LanzadorProyectiles : MonoBehaviour
{
    [Header("Prefab y punto de salida")]
    [SerializeField] private Proyectil prefabProyectil;
    [SerializeField] private Transform puntoSalida;

    [Header("Movimiento")]
    [SerializeField] private Vector2 direccion = Vector2.right;
    [SerializeField] private float velocidad = 8f;
    [SerializeField] private float duracion = 3f;

    [Header("Daño y contacto")]
    [SerializeField] private float dano = 10f;
    [SerializeField] private bool penetrante;
    [SerializeField] private List<string> tagsPermitidos = new List<string>();
    [SerializeField] private LayerMask capasEntorno;

    [Header("Audio")]
    [SerializeField] private AudioClip sonidoLanzamiento;
    [SerializeField] private AudioClip sonidoImpacto;

    [Header("Pool")]
    [SerializeField, Min(1)] private int capacidadInactivos = 10;
    [SerializeField, Min(1)] private int capacidadMaximaActivos = 100;

    private PoolProyectiles pool;

    private void Awake()
    {
        if (prefabProyectil != null)
        {
            CrearPool();
        }
    }

    private void OnDestroy()
    {
        pool?.Cerrar();
        pool = null;
    }

    private void OnValidate()
    {
        if (!EsFinito(velocidad) || velocidad <= 0f)
        {
            Debug.LogWarning("La velocidad del lanzador debe ser mayor que cero.", this);
        }

        if (!EsFinito(duracion) || duracion <= 0f)
        {
            Debug.LogWarning("La duración del lanzador debe ser mayor que cero.", this);
        }

        if (!EsFinito(dano) || dano < 0f)
        {
            Debug.LogWarning("El daño del lanzador no puede ser negativo.", this);
        }

        if (!EsFinito(direccion.x) ||
            !EsFinito(direccion.y) ||
            !EsFinito(direccion.sqrMagnitude) ||
            direccion.sqrMagnitude <= Mathf.Epsilon)
        {
            Debug.LogWarning("La dirección del lanzador no puede ser cero.", this);
        }

        if (puntoSalida == null)
        {
            Debug.LogWarning("Debes asignar el punto de salida del proyectil.", this);
        }

        if (prefabProyectil == null)
        {
            Debug.LogWarning("Debes asignar el prefab del proyectil.", this);
        }
    }

    public bool Lanzar()
    {
        return Lanzar(direccion);
    }

    public bool Lanzar(Vector2 direccionPersonalizada)
    {
        if (!isActiveAndEnabled)
        {
            Debug.LogError("No se puede lanzar desde un LanzadorProyectiles deshabilitado.", this);
            return false;
        }

        if (prefabProyectil == null)
        {
            Debug.LogError("No hay prefab de proyectil asignado.", this);
            return false;
        }

        if (puntoSalida == null)
        {
            Debug.LogError("No hay punto de salida asignado.", this);
            return false;
        }

        if (!EsFinito(direccionPersonalizada.x) ||
            !EsFinito(direccionPersonalizada.y) ||
            !EsFinito(direccionPersonalizada.sqrMagnitude) ||
            direccionPersonalizada.sqrMagnitude <= Mathf.Epsilon)
        {
            Debug.LogError("La dirección de lanzamiento no puede ser cero.", this);
            return false;
        }

        if (!EsFinito(velocidad) ||
            !EsFinito(duracion) ||
            !EsFinito(dano) ||
            velocidad <= 0f ||
            duracion <= 0f ||
            dano < 0f)
        {
            Debug.LogError("Velocidad y duración deben ser positivas; el daño no puede ser negativo.", this);
            return false;
        }

        if (pool == null)
        {
            CrearPool();
        }

        Proyectil proyectil = pool.Obtener();
        if (proyectil == null)
        {
            Debug.LogError("No fue posible obtener un proyectil del pool.", this);
            return false;
        }

        proyectil.transform.position = puntoSalida.position;
        proyectil.transform.rotation = Quaternion.identity;

        bool inicializado = proyectil.Inicializar(
            transform,
            direccionPersonalizada,
            velocidad,
            dano,
            duracion,
            tagsPermitidos,
            capasEntorno,
            penetrante,
            AlFinalizarProyectil,
            ReproducirImpacto);

        if (!inicializado)
        {
            pool.Liberar(proyectil);
            return false;
        }

        ReproducirLanzamiento();
        return true;
    }

    private void CrearPool()
    {
        pool = new PoolProyectiles(prefabProyectil, capacidadInactivos, capacidadMaximaActivos);
    }

    private void AlFinalizarProyectil(Proyectil proyectil)
    {
        if (proyectil == null)
        {
            return;
        }

        if (pool == null)
        {
            Destroy(proyectil.gameObject);
            return;
        }

        pool.Liberar(proyectil);
    }

    private void ReproducirLanzamiento()
    {
        ReproducirSonido(sonidoLanzamiento);
    }

    private void ReproducirImpacto(IDamageable receptor)
    {
        ReproducirSonido(sonidoImpacto);
    }

    private void ReproducirSonido(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (AudioManager.Instance == null)
        {
            Debug.LogWarning("No hay AudioManager disponible para reproducir el clip del proyectil.", this);
            return;
        }

        AudioManager.Instance.PlaySFX(clip);
    }

    private static bool EsFinito(float valor)
    {
        return !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
