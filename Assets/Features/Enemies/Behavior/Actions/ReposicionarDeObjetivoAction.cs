using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Reposicionar de Objetivo",
    description: "Realiza una pausa breve y aleja al enemigo del objetivo hasta una distancia segura, duración máxima u obstáculo.",
    story: "[Self] se reposiciona lejos de [TagObjetivo] hasta [DistanciaSegura]",
    category: "Action/Enemies",
    id: "a1e4c9107b2f4d8e9a11000000000002")]
public partial class ReposicionarDeObjetivoAction : Action
{
    public const string ClaveCooldownPorDefecto = "Reposicionamiento";

    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<string> TagObjetivo = new BlackboardVariable<string>(BuscadorObjetivoPorTag.TagPorDefecto);
    [SerializeReference] public BlackboardVariable<float> DistanciaSegura = new BlackboardVariable<float>(4.5f);
    [SerializeReference] public BlackboardVariable<float> PausaPrevia = new BlackboardVariable<float>(0.25f);
    [SerializeReference] public BlackboardVariable<float> DuracionMaxima = new BlackboardVariable<float>(1.2f);
    [SerializeReference] public BlackboardVariable<float> Velocidad = new BlackboardVariable<float>(4.5f);
    [SerializeReference] public BlackboardVariable<float> Cooldown = new BlackboardVariable<float>(2.5f);
    [SerializeReference] public BlackboardVariable<string> ClaveCooldown = new BlackboardVariable<string>(ClaveCooldownPorDefecto);

    private ControladorEnemigo2D controlador;
    private GameObject objetivoActual;
    private float tiempoFase;
    private bool enRetirada;
    private bool iniciada;
    private float cooldownLocalFin;

    protected override Status OnStart()
    {
        iniciada = false;
        enRetirada = false;
        tiempoFase = 0f;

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

        string tag = TagObjetivo != null ? TagObjetivo.Value : BuscadorObjetivoPorTag.TagPorDefecto;
        objetivoActual = BuscadorObjetivoPorTag.ResolverObjetivo(objetivoActual, tag);
        if (objetivoActual == null)
        {
            return Status.Failure;
        }

        iniciada = true;
        controlador?.DetenerMovimiento();
        controlador?.MirarHacia(objetivoActual.transform.position);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Self == null || Self.Value == null)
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

        float pausa = PausaPrevia != null ? Mathf.Max(0f, PausaPrevia.Value) : 0.25f;
        if (!enRetirada)
        {
            tiempoFase += Time.deltaTime;
            controlador?.MirarHacia(objetivoActual.transform.position);
            if (tiempoFase < pausa)
            {
                return Status.Running;
            }

            enRetirada = true;
            tiempoFase = 0f;
        }

        Vector2 posPropia = controlador != null ? controlador.PosicionActual : (Vector2)Self.Value.transform.position;
        Vector2 posObjetivo = objetivoActual.transform.position;
        float distSegura = DistanciaSegura != null ? Mathf.Max(0.5f, DistanciaSegura.Value) : 4.5f;
        float durMax = DuracionMaxima != null ? Mathf.Max(0.1f, DuracionMaxima.Value) : 1.2f;
        float vel = Velocidad != null ? Mathf.Max(0.1f, Velocidad.Value) : 4.5f;

        if (Vector2.Distance(posPropia, posObjetivo) >= distSegura)
        {
            return Status.Success;
        }

        tiempoFase += Time.deltaTime;
        if (tiempoFase >= durMax)
        {
            return Status.Success;
        }

        Vector2 dirOpuesta = posPropia - posObjetivo;
        if (dirOpuesta.sqrMagnitude <= 0.0001f)
        {
            int dirH = controlador != null ? controlador.DireccionHorizontal : 1;
            dirOpuesta = new Vector2(-dirH, 0f);
        }
        else
        {
            dirOpuesta.Normalize();
        }

        controlador?.MirarHacia(posObjetivo);
        Vector2 paso = dirOpuesta * (vel * Time.deltaTime);

        if (controlador != null)
        {
            bool movio = controlador.IntentarMover(paso);
            controlador.SetCaminando(movio);
            if (!movio)
            {
                return Status.Success;
            }
        }
        else
        {
            Self.Value.transform.position += new Vector3(paso.x, paso.y, 0f);
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        controlador?.DetenerMovimiento();

        if (iniciada)
        {
            float cd = Cooldown != null ? Mathf.Max(0f, Cooldown.Value) : 2.5f;
            if (controlador != null)
            {
                controlador.IniciarCooldown(ObtenerClaveCooldown(), cd);
            }
            else
            {
                cooldownLocalFin = Time.time + cd;
            }
        }

        iniciada = false;
        enRetirada = false;
    }

    private string ObtenerClaveCooldown()
    {
        return ClaveCooldown != null && !string.IsNullOrWhiteSpace(ClaveCooldown.Value)
            ? ClaveCooldown.Value
            : ClaveCooldownPorDefecto;
    }
}
