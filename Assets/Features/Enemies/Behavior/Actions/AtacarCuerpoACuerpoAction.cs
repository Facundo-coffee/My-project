using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Atacar Cuerpo a Cuerpo",
    description: "Telegrafía, golpe de área único y recuperación con cooldown.",
    story: "[Self] ataca cuerpo a cuerpo a [TagObjetivo] con daño [Dano]",
    category: "Action/Enemies",
    id: "c5fd8b3279bf49fcbf4d9a862c00a132")]
public partial class AtacarCuerpoACuerpoAction : Action
{
    public const string ClaveCooldownPorDefecto = "Melee";

    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<string> TagObjetivo = new BlackboardVariable<string>(BuscadorObjetivoPorTag.TagPorDefecto);
    [SerializeReference] public BlackboardVariable<float> Dano = new BlackboardVariable<float>(10f);
    [SerializeReference] public BlackboardVariable<float> RadioGolpe = new BlackboardVariable<float>(0.6f);
    [SerializeReference] public BlackboardVariable<Vector2> OffsetGolpe = new BlackboardVariable<Vector2>(new Vector2(0.6f, 0f));
    [SerializeReference] public BlackboardVariable<float> PausaPrevia = new BlackboardVariable<float>(0.30f);
    [SerializeReference] public BlackboardVariable<float> DuracionRecuperacion = new BlackboardVariable<float>(0.15f);
    [SerializeReference] public BlackboardVariable<float> Cooldown = new BlackboardVariable<float>(1f);
    [SerializeReference] public BlackboardVariable<string> ClaveCooldown = new BlackboardVariable<string>(ClaveCooldownPorDefecto);
    [SerializeReference] public BlackboardVariable<string> ParametroAnimacion = new BlackboardVariable<string>("Atacar");
    [SerializeReference] public BlackboardVariable<AudioClip> SonidoGolpe;

    private enum Fase { Telegrafia, Recuperacion }

    private readonly HashSet<IDamageable> receptoresDanados = new HashSet<IDamageable>();
    // El fallback pertenece a esta instancia del nodo; el controlador comparte cooldowns entre nodos.
    private readonly Dictionary<string, float> cooldownsLocales = new Dictionary<string, float>();
    private GameObject atacante;
    private GameObject objetivo;
    private ControladorEnemigo2D controlador;
    private SaludEnemigo salud;
    private SpriteRenderer sprite;
    private Animator animator;
    private Animator animatorCache;
    private RuntimeAnimatorController controllerCache;
    private string nombreTriggerCache;
    private int hashTrigger;
    private bool tieneTrigger;
    private bool triggerActivado;
    private bool iniciada;
    private Fase fase;
    private float temporizador;
    private string claveActiva;
    private string tagActivo;

    protected override Status OnStart()
    {
        iniciada = false;
        triggerActivado = false;
        receptoresDanados.Clear();
        atacante = Self != null ? Self.Value : null;
        if (atacante == null || !atacante.activeInHierarchy)
            return Status.Failure;

        controlador = atacante.GetComponent<ControladorEnemigo2D>();
        salud = atacante.GetComponent<SaludEnemigo>();
        sprite = atacante.GetComponent<SpriteRenderer>();
        animator = atacante.GetComponent<Animator>();
        if (!AtacanteValido())
            return Status.Failure;

        claveActiva = ClaveCooldown != null && !string.IsNullOrWhiteSpace(ClaveCooldown.Value)
            ? ClaveCooldown.Value.Trim() : ClaveCooldownPorDefecto;
        if (controlador != null
            ? controlador.EstaEnCooldown(claveActiva)
            : cooldownsLocales.TryGetValue(claveActiva, out float fin) && Time.time < fin)
            return Status.Failure;

        tagActivo = BuscadorObjetivoPorTag.NormalizarTag(TagObjetivo != null ? TagObjetivo.Value : null);
        if (!SeleccionarObjetivo())
            return Status.Failure;

        iniciada = true;
        fase = Fase.Telegrafia;
        temporizador = 0f;
        if (controlador != null)
            controlador.DetenerMovimiento();
        OrientarHaciaObjetivo();
        ActivarTrigger();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!iniciada || !AtacanteValido())
            return Status.Failure;

        temporizador += Time.deltaTime;
        if (fase == Fase.Telegrafia)
        {
            if (!ObjetivoValido())
                return Status.Failure;

            if (temporizador < NoNegativo(PausaPrevia != null ? PausaPrevia.Value : 0.30f))
                return Status.Running;

            // No se busca un sustituto: el objetivo original debe seguir activo.
            if (!AtacanteValido() || !ObjetivoValido())
                return Status.Failure;

            int direccion = OrientarHaciaObjetivo();
            AplicarGolpe(direccion);
            if (!AtacanteValido())
                return Status.Failure;
            fase = Fase.Recuperacion;
            temporizador = 0f;
            return Status.Running;
        }

        return temporizador >= NoNegativo(DuracionRecuperacion != null ? DuracionRecuperacion.Value : 0.15f)
            ? Status.Success : Status.Running;
    }

    private bool AtacanteValido()
    {
        return atacante != null && atacante.activeInHierarchy && Self != null && Self.Value == atacante
            && (salud == null || !salud.EstaMuerto)
            && (controlador == null || controlador.EstaActivo);
    }

    private bool ObjetivoValido()
    {
        return objetivo != null && objetivo.activeInHierarchy && atacante != null
            && !objetivo.transform.IsChildOf(atacante.transform)
            && BuscadorObjetivoPorTag.CompararTagSeguro(objetivo, tagActivo);
    }

    private bool SeleccionarObjetivo()
    {
        objetivo = BuscadorObjetivoPorTag.BuscarPorTag(tagActivo);
        if (ObjetivoValido())
            return true;

        // El primer objeto con el tag puede ser el propio atacante.
        try
        {
            foreach (GameObject candidato in GameObject.FindGameObjectsWithTag(tagActivo))
            {
                objetivo = candidato;
                if (ObjetivoValido())
                    return true;
            }
        }
        catch (UnityException)
        {
            // El buscador ya informa una vez sobre tags no registrados.
        }

        objetivo = null;
        return false;
    }

    private int OrientarHaciaObjetivo()
    {
        if (controlador != null)
        {
            controlador.MirarHacia(objetivo.transform.position);
            return controlador.DireccionHorizontal;
        }

        float deltaX = objetivo.transform.position.x - atacante.transform.position.x;
        int direccion = Mathf.Abs(deltaX) > 0.01f ? (deltaX > 0f ? 1 : -1)
            : (sprite != null && sprite.flipX ? -1 : 1);
        if (sprite != null)
            sprite.flipX = direccion < 0;
        return direccion;
    }

    private void AplicarGolpe(int direccion)
    {
        float dano = NoNegativo(Dano != null ? Dano.Value : 10f);
        float radio = NoNegativo(RadioGolpe != null ? RadioGolpe.Value : 0.6f);
        if (dano <= 0f || radio <= 0f)
            return;

        Vector2 offset = OffsetGolpe != null ? OffsetGolpe.Value : new Vector2(0.6f, 0f);
        float x = float.IsNaN(offset.x) || float.IsInfinity(offset.x) ? 0f : Mathf.Abs(offset.x);
        float y = float.IsNaN(offset.y) || float.IsInfinity(offset.y) ? 0f : offset.y;
        Vector2 posicion = controlador != null ? controlador.PosicionActual : (Vector2)atacante.transform.position;
        Collider2D[] colisiones = Physics2D.OverlapCircleAll(posicion + new Vector2(x * direccion, y), radio);
        AudioClip clip = SonidoGolpe != null ? SonidoGolpe.Value : null;
        if (clip != null)
        {
            if (controlador != null)
                controlador.ReproducirSFX(clip);
            else if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(clip);
        }

        foreach (Collider2D col in colisiones)
        {
            // Una víctima puede morir por este mismo golpe; las demás siguen recibiéndolo.
            if (!AtacanteValido())
                break;
            if (col == null || !col.isActiveAndEnabled || col.transform.IsChildOf(atacante.transform))
                continue;

            IDamageable receptor = col.GetComponentInParent<IDamageable>();
            Component componente = receptor as Component;
            if (componente == null || !componente.gameObject.activeInHierarchy
                || componente.transform.IsChildOf(atacante.transform)
                || !BuscadorObjetivoPorTag.CompararTagSeguro(componente.gameObject, tagActivo))
                continue;

            if (receptoresDanados.Add(receptor))
                receptor.RecibirDano(dano);
        }
    }

    private void ActivarTrigger()
    {
        string nombre = ParametroAnimacion != null ? ParametroAnimacion.Value : "Atacar";
        RuntimeAnimatorController controller = animator != null ? animator.runtimeAnimatorController : null;
        if (animatorCache != animator || controllerCache != controller || nombreTriggerCache != nombre)
        {
            animatorCache = animator;
            controllerCache = controller;
            nombreTriggerCache = nombre;
            tieneTrigger = false;
            if (animator != null && controller != null && !string.IsNullOrWhiteSpace(nombre))
            {
                hashTrigger = Animator.StringToHash(nombre);
                foreach (AnimatorControllerParameter parametro in animator.parameters)
                {
                    if (parametro.nameHash == hashTrigger && parametro.type == AnimatorControllerParameterType.Trigger)
                    {
                        tieneTrigger = true;
                        break;
                    }
                }
            }
        }

        if (animator != null && animator.isActiveAndEnabled && controller != null && tieneTrigger)
        {
            animator.SetTrigger(hashTrigger);
            triggerActivado = true;
        }
    }

    protected override void OnEnd()
    {
        if (triggerActivado && animator != null && animator.isActiveAndEnabled
            && animator.runtimeAnimatorController == controllerCache && tieneTrigger)
            animator.ResetTrigger(hashTrigger);

        if (iniciada)
        {
            float duracion = NoNegativo(Cooldown != null ? Cooldown.Value : 1f);
            if (controlador != null)
                controlador.IniciarCooldown(claveActiva, duracion);
            else if (atacante != null)
                cooldownsLocales[claveActiva] = Time.time + duracion;
        }

        iniciada = false;
        triggerActivado = false;
        receptoresDanados.Clear();
        objetivo = null;
        atacante = null;
        controlador = null;
        salud = null;
        sprite = null;
        animator = null;
    }

    private static float NoNegativo(float valor)
    {
        return float.IsNaN(valor) || float.IsInfinity(valor) ? 0f : Mathf.Max(0f, valor);
    }
}
