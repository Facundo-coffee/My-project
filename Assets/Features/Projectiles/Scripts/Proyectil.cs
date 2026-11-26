using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Proyectil : MonoBehaviour
{
    private Rigidbody2D cuerpo;
    private Collider2D[] colliders;
    private Renderer[] renderers;
    private readonly HashSet<string> tagsPermitidos = new HashSet<string>(StringComparer.Ordinal);
    private readonly List<IDamageable> receptoresDanados = new List<IDamageable>();

    private Transform emisor;
    private Transform raizEmisor;
    private Vector2 direccion;
    private float velocidad;
    private float dano;
    private float duracionMaxima;
    private float tiempoTranscurrido;
    private LayerMask capasEntorno;
    private bool penetrante;
    private bool enVuelo;
    private Action<Proyectil> alFinalizar;
    private Action<IDamageable> alAplicarDano;

    private void Awake()
    {
        CachearComponentes();
    }

    private void CachearComponentes()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        colliders = GetComponentsInChildren<Collider2D>(true);
        renderers = GetComponentsInChildren<Renderer>(true);
    }

    public bool Inicializar(
        Transform emisor,
        Vector2 direccion,
        float velocidad,
        float dano,
        float duracionMaxima,
        IReadOnlyList<string> tagsPermitidos,
        LayerMask capasEntorno,
        bool penetrante,
        Action<Proyectil> alFinalizar,
        Action<IDamageable> alAplicarDano = null)
    {
        if (cuerpo == null || colliders == null || renderers == null)
        {
            CachearComponentes();
        }

        if (emisor == null)
        {
            return RechazarInicializacion("Falta asignar el emisor.");
        }

        float magnitudCuadrada = direccion.sqrMagnitude;
        if (!EsFinito(direccion.x) ||
            !EsFinito(direccion.y) ||
            !EsFinito(magnitudCuadrada) ||
            magnitudCuadrada <= Mathf.Epsilon)
        {
            return RechazarInicializacion("La dirección del proyectil debe ser finita y no puede ser cero.");
        }

        if (!EsFinito(velocidad) ||
            !EsFinito(dano) ||
            !EsFinito(duracionMaxima) ||
            velocidad <= 0f ||
            duracionMaxima <= 0f ||
            dano < 0f)
        {
            return RechazarInicializacion("La velocidad y duración deben ser finitas y positivas; el daño debe ser finito y no negativo.");
        }

        if (cuerpo == null || colliders == null || colliders.Length == 0)
        {
            return RechazarInicializacion("El proyectil requiere Rigidbody2D y al menos un Collider2D.");
        }

        if (enVuelo)
        {
            return RechazarInicializacion("No se puede reinicializar un proyectil que sigue en vuelo.");
        }

        this.emisor = emisor;
        this.raizEmisor = ObtenerRaizEmisor(emisor);
        this.direccion = direccion.normalized;
        this.velocidad = velocidad;
        this.dano = dano;
        this.duracionMaxima = duracionMaxima;
        this.capasEntorno = capasEntorno;
        this.penetrante = penetrante;
        this.alFinalizar = alFinalizar;
        this.alAplicarDano = alAplicarDano;
        tiempoTranscurrido = 0f;
        receptoresDanados.Clear();
        this.tagsPermitidos.Clear();

        if (tagsPermitidos != null)
        {
            foreach (string tag in tagsPermitidos)
            {
                if (!string.IsNullOrWhiteSpace(tag))
                {
                    this.tagsPermitidos.Add(tag.Trim());
                }
            }
        }

        cuerpo.gravityScale = 0f;
        cuerpo.angularVelocity = 0f;
        cuerpo.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        foreach (Collider2D collider in colliders)
        {
            if (collider != null)
            {
                collider.enabled = true;
            }
        }

        foreach (Renderer projectileRenderer in renderers)
        {
            if (projectileRenderer != null)
            {
                projectileRenderer.enabled = true;
            }
        }

        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }

        cuerpo.simulated = true;
        cuerpo.linearVelocity = this.direccion * this.velocidad;
        enVuelo = true;

        return true;
    }

    private void Update()
    {
        if (!enVuelo)
        {
            return;
        }

        tiempoTranscurrido += Time.deltaTime;
        if (tiempoTranscurrido >= duracionMaxima)
        {
            Finalizar();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!enVuelo || other == null || EsColisionConEmisor(other.transform))
        {
            return;
        }

        IDamageable receptor = BuscarReceptor(other, out Component componenteReceptor);
        if (receptor != null)
        {
            if (receptor is UnityEngine.Object receptorUnity && receptorUnity == null)
            {
                return;
            }

            if (componenteReceptor == null || EsColisionConEmisor(componenteReceptor.transform))
            {
                return;
            }

            if (!tagsPermitidos.Contains(componenteReceptor.gameObject.tag) || YaDanado(receptor))
            {
                return;
            }

            receptoresDanados.Add(receptor);
            receptor.RecibirDano(dano);
            alAplicarDano?.Invoke(receptor);

            if (!penetrante)
            {
                Finalizar();
            }

            return;
        }

        int mascaraEntorno = capasEntorno.value;
        if ((mascaraEntorno & (1 << other.gameObject.layer)) != 0)
        {
            Finalizar();
        }
    }

    private static IDamageable BuscarReceptor(Collider2D collider, out Component componenteReceptor)
    {
        MonoBehaviour[] comportamientos = collider.GetComponentsInParent<MonoBehaviour>(true);
        foreach (MonoBehaviour comportamiento in comportamientos)
        {
            if (comportamiento != null && comportamiento is IDamageable receptor)
            {
                componenteReceptor = comportamiento;
                return receptor;
            }
        }

        componenteReceptor = null;
        return null;
    }

    private static Transform ObtenerRaizEmisor(Transform transformEmisor)
    {
        MonoBehaviour[] comportamientos = transformEmisor.GetComponentsInParent<MonoBehaviour>(true);
        foreach (MonoBehaviour comportamiento in comportamientos)
        {
            if (comportamiento != null && comportamiento is IDamageable)
            {
                return comportamiento.transform;
            }
        }

        return transformEmisor;
    }

    private bool EsColisionConEmisor(Transform transformColision)
    {
        return PerteneceA(transformColision, emisor) || PerteneceA(transformColision, raizEmisor);
    }

    private static bool PerteneceA(Transform transformHijo, Transform posibleRaiz)
    {
        return posibleRaiz != null &&
            (transformHijo == posibleRaiz || transformHijo.IsChildOf(posibleRaiz));
    }

    private bool YaDanado(IDamageable receptor)
    {
        foreach (IDamageable receptorDanado in receptoresDanados)
        {
            if (ReferenceEquals(receptorDanado, receptor))
            {
                return true;
            }
        }

        return false;
    }

    private bool RechazarInicializacion(string motivo)
    {
        Debug.LogError($"No se pudo inicializar el proyectil: {motivo}", this);
        return false;
    }

    private static bool EsFinito(float valor)
    {
        return !float.IsNaN(valor) && !float.IsInfinity(valor);
    }

    private void Finalizar()
    {
        if (!enVuelo)
        {
            return;
        }

        enVuelo = false;
        if (cuerpo != null)
        {
            cuerpo.linearVelocity = Vector2.zero;
            cuerpo.angularVelocity = 0f;
            cuerpo.simulated = false;
        }

        foreach (Collider2D collider in colliders)
        {
            if (collider != null)
            {
                collider.enabled = false;
            }
        }

        foreach (Renderer projectileRenderer in renderers)
        {
            if (projectileRenderer != null)
            {
                projectileRenderer.enabled = false;
            }
        }

        Action<Proyectil> callback = alFinalizar;
        alFinalizar = null;
        alAplicarDano = null;
        emisor = null;
        raizEmisor = null;
        receptoresDanados.Clear();
        tagsPermitidos.Clear();
        callback?.Invoke(this);

        if (callback == null)
        {
            Destroy(gameObject);
        }
    }
}
