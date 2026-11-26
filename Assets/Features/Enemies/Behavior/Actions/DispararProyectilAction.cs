using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Disparar Proyectil Horizontal",
    description: "Orienta al enemigo hacia el objetivo por tag y dispara un proyectil horizontal reutilizando LanzadorProyectiles.",
    story: "[Self] dispara proyectil horizontal hacia [TagObjetivo]",
    category: "Action/Enemies",
    id: "a1e4c9107b2f4d8e9a11000000000003")]
public partial class DispararProyectilAction : Action
{
    public const string ClaveCooldownPorDefecto = "Disparo";

    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<string> TagObjetivo = new BlackboardVariable<string>(BuscadorObjetivoPorTag.TagPorDefecto);
    [SerializeReference] public BlackboardVariable<float> PausaPrevia = new BlackboardVariable<float>(0.2f);
    [SerializeReference] public BlackboardVariable<float> Cooldown = new BlackboardVariable<float>(2.0f);
    [SerializeReference] public BlackboardVariable<string> ClaveCooldown = new BlackboardVariable<string>(ClaveCooldownPorDefecto);
    [SerializeReference] public BlackboardVariable<bool> ActivarGrito = new BlackboardVariable<bool>(true);
    [SerializeReference] public BlackboardVariable<AudioClip> SonidoDisparoOpcional;

    private ControladorEnemigo2D controlador;
    private LanzadorProyectiles lanzador;
    private GameObject objetivoActual;
    private float temporizador;
    private float cooldownLocalFin;

    protected override Status OnStart()
    {
        temporizador = 0f;

        if (Self == null || Self.Value == null)
        {
            return Status.Failure;
        }

        controlador = Self.Value.GetComponent<ControladorEnemigo2D>();
        if (controlador != null && !controlador.EstaActivo)
        {
            return Status.Failure;
        }

        string clave = ObtenerClaveCooldown();
        if (controlador != null ? controlador.EstaEnCooldown(clave) : Time.time < cooldownLocalFin)
        {
            return Status.Failure;
        }

        lanzador = controlador != null && controlador.LanzadorProyectiles != null
            ? controlador.LanzadorProyectiles
            : Self.Value.GetComponent<LanzadorProyectiles>();

        if (lanzador == null || !lanzador.isActiveAndEnabled)
        {
            Debug.LogWarning("DispararProyectilAction requiere un LanzadorProyectiles activo en el enemigo.", Self.Value);
            return Status.Failure;
        }

        string tag = TagObjetivo != null ? TagObjetivo.Value : BuscadorObjetivoPorTag.TagPorDefecto;
        objetivoActual = BuscadorObjetivoPorTag.ResolverObjetivo(objetivoActual, tag);
        if (objetivoActual == null)
        {
            return Status.Failure;
        }

        controlador?.DetenerMovimiento();
        controlador?.MirarHacia(objetivoActual.transform.position);

        if (ActivarGrito == null || ActivarGrito.Value)
        {
            controlador?.DispararGrito();
        }

        if (SonidoDisparoOpcional != null && SonidoDisparoOpcional.Value != null)
        {
            controlador?.ReproducirSFX(SonidoDisparoOpcional.Value);
        }

        float pausa = PausaPrevia != null ? Mathf.Max(0f, PausaPrevia.Value) : 0.2f;
        if (pausa <= 0f)
        {
            return EjecutarDisparo();
        }

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Self == null || Self.Value == null || lanzador == null)
        {
            return Status.Failure;
        }

        if (controlador != null && !controlador.EstaActivo)
        {
            return Status.Failure;
        }

        string tag = TagObjetivo != null ? TagObjetivo.Value : BuscadorObjetivoPorTag.TagPorDefecto;
        objetivoActual = BuscadorObjetivoPorTag.ResolverObjetivo(objetivoActual, tag);
        if (objetivoActual == null)
        {
            return Status.Failure;
        }

        controlador?.MirarHacia(objetivoActual.transform.position);

        temporizador += Time.deltaTime;
        float pausa = PausaPrevia != null ? Mathf.Max(0f, PausaPrevia.Value) : 0.2f;
        if (temporizador < pausa)
        {
            return Status.Running;
        }

        return EjecutarDisparo();
    }

    private Status EjecutarDisparo()
    {
        Vector2 posPropia = controlador != null ? controlador.PosicionActual : (Vector2)Self.Value.transform.position;
        int dirX;
        if (controlador != null)
        {
            controlador.MirarHacia(objetivoActual.transform.position);
            dirX = controlador.DireccionHorizontal;
        }
        else
        {
            dirX = objetivoActual.transform.position.x >= posPropia.x ? 1 : -1;
        }

        bool lanzado = lanzador.Lanzar(new Vector2(dirX, 0f));
        if (!lanzado)
        {
            return Status.Failure;
        }

        float cd = Cooldown != null ? Mathf.Max(0f, Cooldown.Value) : 2.0f;
        if (controlador != null)
        {
            controlador.IniciarCooldown(ObtenerClaveCooldown(), cd);
        }
        else
        {
            cooldownLocalFin = Time.time + cd;
        }

        return Status.Success;
    }

    private string ObtenerClaveCooldown()
    {
        return ClaveCooldown != null && !string.IsNullOrWhiteSpace(ClaveCooldown.Value)
            ? ClaveCooldown.Value
            : ClaveCooldownPorDefecto;
    }
}
