using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

public class ControladorEnemigo2D : MonoBehaviour
{
    [Header("Referencias de Componentes")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rb2D;
    [SerializeField] private LanzadorProyectiles lanzadorProyectiles;
    [SerializeField] private Transform puntoSalidaProyectil;
    [SerializeField] private SaludEnemigo saludEnemigo;
    [SerializeField] private BehaviorGraphAgent behaviorAgent;

    [Header("Orientación")]
    [Tooltip("Indica si el sprite original sin flipX mira hacia la derecha.")]
    [SerializeField] private bool spriteMiraDerechaPorDefecto = true;

    [Header("Obstáculos 2D")]
    [Tooltip("Capas consideradas obstáculos sólidos o límites del escenario.")]
    [SerializeField] private LayerMask capasObstaculos;
    [SerializeField, Min(0.05f)] private float radioDeteccionObstaculo = 0.35f;
    [SerializeField, Min(0f)] private float margenObstaculo = 0.1f;

    [Header("Parámetros de Animator")]
    [SerializeField] private string parametroCaminando = "EstaCaminando";
    [SerializeField] private string parametroGrito = "Grito";
    [Tooltip("Trigger o Bool opcional del Animator para la telegrafía de embestida. Si no existe en el Animator, usa 'parametroGrito'.")]
    [SerializeField] private string parametroTelegrafiaEmbestida = "TelegrafiaEmbestida";

    [Header("Embestida (Inspector)")]
    [Tooltip("Si está activo, EmbestirObjetivoAction utiliza estos valores del Inspector en lugar de los del nodo en el Behavior Graph.")]
    [SerializeField] private bool sobrescribirEmbestidaDesdeInspector = false;
    [SerializeField, Min(0f)] private float embestidaDuracionTelegrafia = 0.45f;
    [SerializeField, Min(0.1f)] private float embestidaVelocidad = 10.0f;
    [SerializeField, Min(0.2f)] private float embestidaDistanciaMaxima = 6.0f;
    [SerializeField, Min(0.1f)] private float embestidaDuracionMaxima = 0.8f;
    [SerializeField, Min(0f)] private float embestidaDano = 15.0f;
    [SerializeField, Min(0.1f)] private float embestidaRadioImpacto = 0.6f;
    [SerializeField, Min(0f)] private float embestidaDuracionRecuperacion = 0.5f;
    [SerializeField, Min(0f)] private float embestidaCooldown = 3.5f;
    [SerializeField] private AudioClip embestidaSonidoTelegrafia;
    [SerializeField] private AudioClip embestidaSonidoCarga;

    private readonly Dictionary<string, float> cooldownsPorClave = new Dictionary<string, float>();
    private float offsetBasePuntoSalidaX;
    private bool estaActivo = true;
    private bool tieneParametroCaminando;
    private bool tieneParametroGrito;
    private bool tieneParametroTelegrafiaTrigger;
    private bool tieneParametroTelegrafiaBool;
    private int hashCaminando;
    private int hashGrito;
    private int hashTelegrafia;

    public int DireccionHorizontal { get; private set; } = 1;
    public bool EstaActivo => estaActivo && isActiveAndEnabled && (saludEnemigo == null || !saludEnemigo.EstaMuerto);
    public LanzadorProyectiles LanzadorProyectiles => lanzadorProyectiles;
    public Transform PuntoSalidaProyectil => puntoSalidaProyectil;
    public Vector2 PosicionActual => rb2D != null && rb2D.simulated ? rb2D.position : (Vector2)transform.position;
    public bool SobrescribirEmbestidaDesdeInspector => sobrescribirEmbestidaDesdeInspector;
    public float EmbestidaDuracionTelegrafia => embestidaDuracionTelegrafia;
    public float EmbestidaVelocidad => embestidaVelocidad;
    public float EmbestidaDistanciaMaxima => embestidaDistanciaMaxima;
    public float EmbestidaDuracionMaxima => embestidaDuracionMaxima;
    public float EmbestidaDano => embestidaDano;
    public float EmbestidaRadioImpacto => embestidaRadioImpacto;
    public float EmbestidaDuracionRecuperacion => embestidaDuracionRecuperacion;
    public float EmbestidaCooldown => embestidaCooldown;
    public AudioClip EmbestidaSonidoTelegrafia => embestidaSonidoTelegrafia;
    public AudioClip EmbestidaSonidoCarga => embestidaSonidoCarga;
    public LayerMask CapasObstaculos
    {
        get => capasObstaculos;
        set => capasObstaculos = value;
    }

    private void Awake()
    {
        ResolverReferencias();
        CachearOffsetPuntoSalida();
        CachearParametrosAnimator();
    }

    private void OnEnable()
    {
        estaActivo = saludEnemigo == null || !saludEnemigo.EstaMuerto;

        if (saludEnemigo != null)
        {
            saludEnemigo.AlMorir += AlMorirEnemigo;
        }
    }

    private void OnDisable()
    {
        if (saludEnemigo != null)
        {
            saludEnemigo.AlMorir -= AlMorirEnemigo;
        }
    }

    public void ResolverReferencias()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();
        if (rb2D == null) rb2D = GetComponent<Rigidbody2D>();
        if (lanzadorProyectiles == null) lanzadorProyectiles = GetComponent<LanzadorProyectiles>();
        if (saludEnemigo == null) saludEnemigo = GetComponent<SaludEnemigo>();
        if (behaviorAgent == null) behaviorAgent = GetComponent<BehaviorGraphAgent>();

        if (puntoSalidaProyectil == null)
        {
            Transform encontrado = transform.Find("PuntoSalidaProyectil");
            if (encontrado != null)
            {
                puntoSalidaProyectil = encontrado;
            }
        }
    }

    public void ConfigurarPuntoSalida(Transform nuevoPuntoSalida)
    {
        puntoSalidaProyectil = nuevoPuntoSalida;
        CachearOffsetPuntoSalida();
        AplicarEspejadoPuntoSalida();
    }

    public void MirarHacia(Vector2 posicionObjetivo)
    {
        float deltaX = posicionObjetivo.x - PosicionActual.x;
        if (Mathf.Abs(deltaX) > 0.01f)
        {
            MirarDireccionX(deltaX);
        }
    }

    public void MirarDireccionX(float direccionX)
    {
        if (Mathf.Abs(direccionX) <= Mathf.Epsilon)
        {
            return;
        }

        DireccionHorizontal = direccionX >= 0f ? 1 : -1;

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = spriteMiraDerechaPorDefecto
                ? DireccionHorizontal < 0
                : DireccionHorizontal > 0;
        }

        AplicarEspejadoPuntoSalida();
    }

    public bool HayObstaculoEn(Vector2 direccion, float distancia)
    {
        if (capasObstaculos.value == 0 || direccion.sqrMagnitude <= Mathf.Epsilon)
        {
            return false;
        }

        Vector2 dirNormalizada = direccion.normalized;
        float distanciaConsulta = Mathf.Max(0.01f, distancia) + margenObstaculo;
        RaycastHit2D[] impactos = Physics2D.CircleCastAll(
            PosicionActual,
            radioDeteccionObstaculo,
            dirNormalizada,
            distanciaConsulta,
            capasObstaculos);

        for (int i = 0; i < impactos.Length; i++)
        {
            Collider2D col = impactos[i].collider;
            if (col == null || col.isTrigger)
            {
                continue;
            }

            if (col.transform.IsChildOf(transform))
            {
                continue;
            }

            if (col.GetComponentInParent<IDamageable>() != null)
            {
                continue;
            }

            return true;
        }

        return false;
    }

    public bool IntentarMover(Vector2 desplazamiento)
    {
        if (!EstaActivo)
        {
            return false;
        }

        float distancia = desplazamiento.magnitude;
        if (distancia <= Mathf.Epsilon)
        {
            return true;
        }

        Vector2 direccion = desplazamiento / distancia;
        if (HayObstaculoEn(direccion, distancia))
        {
            DetenerMovimiento();
            return false;
        }

        if (rb2D != null && rb2D.simulated)
        {
            rb2D.linearVelocity = Vector2.zero;
            rb2D.MovePosition(rb2D.position + desplazamiento);
        }
        else
        {
            transform.position += new Vector3(desplazamiento.x, desplazamiento.y, 0f);
        }

        return true;
    }

    public void DetenerMovimiento()
    {
        if (rb2D != null && rb2D.simulated)
        {
            rb2D.linearVelocity = Vector2.zero;
        }

        SetCaminando(false);
    }

    public bool EstaEnCooldown(string clave)
    {
        if (string.IsNullOrWhiteSpace(clave))
        {
            return false;
        }

        return cooldownsPorClave.TryGetValue(clave, out float tiempoFin) && Time.time < tiempoFin;
    }

    public void IniciarCooldown(string clave, float duracion)
    {
        if (string.IsNullOrWhiteSpace(clave) || duracion <= 0f)
        {
            return;
        }

        cooldownsPorClave[clave] = Time.time + duracion;
    }

    public void LimpiarCooldowns()
    {
        cooldownsPorClave.Clear();
    }

    public void SetCaminando(bool caminando)
    {
        if (animator == null || !animator.isActiveAndEnabled || !tieneParametroCaminando)
        {
            return;
        }

        animator.SetBool(hashCaminando, caminando);
    }

    public void DispararGrito()
    {
        if (animator == null || !animator.isActiveAndEnabled || !tieneParametroGrito)
        {
            return;
        }

        animator.SetTrigger(hashGrito);
    }

    public void IniciarTelegrafiaEmbestida()
    {
        if (animator == null || !animator.isActiveAndEnabled)
        {
            return;
        }

        if (tieneParametroTelegrafiaTrigger)
        {
            animator.SetTrigger(hashTelegrafia);
            return;
        }

        if (tieneParametroTelegrafiaBool)
        {
            animator.SetBool(hashTelegrafia, true);
            return;
        }

        DispararGrito();
    }

    public void FinalizarTelegrafiaEmbestida()
    {
        if (animator == null || !animator.isActiveAndEnabled || !tieneParametroTelegrafiaBool)
        {
            return;
        }

        animator.SetBool(hashTelegrafia, false);
    }

    public void ReproducirSFX(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (AudioManager.Instance == null)
        {
            return;
        }

        AudioManager.Instance.PlaySFX(clip);
    }

    private void AlMorirEnemigo(SaludEnemigo salud)
    {
        estaActivo = false;
        DetenerMovimiento();

        if (behaviorAgent != null)
        {
            behaviorAgent.enabled = false;
        }
    }

    private void CachearOffsetPuntoSalida()
    {
        if (puntoSalidaProyectil != null)
        {
            offsetBasePuntoSalidaX = Mathf.Abs(puntoSalidaProyectil.localPosition.x);
        }
    }

    private void AplicarEspejadoPuntoSalida()
    {
        if (puntoSalidaProyectil == null)
        {
            return;
        }

        Vector3 localPos = puntoSalidaProyectil.localPosition;
        localPos.x = offsetBasePuntoSalidaX * DireccionHorizontal;
        puntoSalidaProyectil.localPosition = localPos;
    }

    private void CachearParametrosAnimator()
    {
        tieneParametroCaminando = false;
        tieneParametroGrito = false;
        tieneParametroTelegrafiaTrigger = false;
        tieneParametroTelegrafiaBool = false;

        if (animator == null || animator.runtimeAnimatorController == null)
        {
            return;
        }

        hashCaminando = Animator.StringToHash(parametroCaminando);
        hashGrito = Animator.StringToHash(parametroGrito);
        bool tieneNombreTelegrafia = !string.IsNullOrWhiteSpace(parametroTelegrafiaEmbestida);
        hashTelegrafia = tieneNombreTelegrafia ? Animator.StringToHash(parametroTelegrafiaEmbestida) : 0;

        AnimatorControllerParameter[] parametros = animator.parameters;
        for (int i = 0; i < parametros.Length; i++)
        {
            AnimatorControllerParameter p = parametros[i];
            if (p.type == AnimatorControllerParameterType.Bool && p.nameHash == hashCaminando)
            {
                tieneParametroCaminando = true;
            }
            else if (p.type == AnimatorControllerParameterType.Trigger && p.nameHash == hashGrito)
            {
                tieneParametroGrito = true;
            }
            else if (tieneNombreTelegrafia && p.nameHash == hashTelegrafia)
            {
                if (p.type == AnimatorControllerParameterType.Trigger)
                {
                    tieneParametroTelegrafiaTrigger = true;
                }
                else if (p.type == AnimatorControllerParameterType.Bool)
                {
                    tieneParametroTelegrafiaBool = true;
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 centro = transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(centro, radioDeteccionObstaculo);

        if (sobrescribirEmbestidaDesdeInspector)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(centro, embestidaRadioImpacto);
        }

        if (puntoSalidaProyectil != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(puntoSalidaProyectil.position, 0.12f);
        }
    }
}
