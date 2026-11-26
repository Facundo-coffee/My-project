using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Buscar y Posicionar Objetivo",
    description: "Mueve al enemigo hacia un objetivo por tag respetando un rango deseado y priorizando la alineación vertical.",
    story: "[Self] busca a [TagObjetivo] manteniendo rango [RangoDeseado]",
    category: "Action/Enemies",
    id: "a1e4c9107b2f4d8e9a11000000000001")]
public partial class BuscarYPosicionarObjetivoAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<string> TagObjetivo = new BlackboardVariable<string>(BuscadorObjetivoPorTag.TagPorDefecto);
    [SerializeReference] public BlackboardVariable<float> RangoDeseado = new BlackboardVariable<float>(5.0f);
    [SerializeReference] public BlackboardVariable<float> ToleranciaRango = new BlackboardVariable<float>(0.6f);
    [SerializeReference] public BlackboardVariable<float> ToleranciaVertical = new BlackboardVariable<float>(0.4f);
    [SerializeReference] public BlackboardVariable<bool> PriorizarAlineacionVertical = new BlackboardVariable<bool>(true);
    [SerializeReference] public BlackboardVariable<float> PesoVertical = new BlackboardVariable<float>(1.6f);
    [SerializeReference] public BlackboardVariable<float> Velocidad = new BlackboardVariable<float>(3.5f);

    private ControladorEnemigo2D controlador;
    private GameObject objetivoActual;

    protected override Status OnStart()
    {
        if (Self == null || Self.Value == null)
        {
            return Status.Failure;
        }

        controlador = Self.Value.GetComponent<ControladorEnemigo2D>();
        if (controlador != null && !controlador.EstaActivo)
        {
            return Status.Failure;
        }

        string tag = TagObjetivo != null ? TagObjetivo.Value : BuscadorObjetivoPorTag.TagPorDefecto;
        objetivoActual = BuscadorObjetivoPorTag.ResolverObjetivo(objetivoActual, tag);
        if (objetivoActual == null)
        {
            controlador?.DetenerMovimiento();
            return Status.Failure;
        }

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
            controlador?.DetenerMovimiento();
            return Status.Failure;
        }

        Vector2 posPropia = controlador != null ? controlador.PosicionActual : (Vector2)Self.Value.transform.position;
        Vector2 posObjetivo = objetivoActual.transform.position;

        controlador?.MirarHacia(posObjetivo);

        float rango = RangoDeseado != null ? Mathf.Max(0f, RangoDeseado.Value) : 5.0f;
        float tolRango = ToleranciaRango != null ? Mathf.Max(0.05f, ToleranciaRango.Value) : 0.6f;
        float tolY = ToleranciaVertical != null ? Mathf.Max(0.05f, ToleranciaVertical.Value) : 0.4f;
        bool priorizarY = PriorizarAlineacionVertical == null || PriorizarAlineacionVertical.Value;
        float pesoY = PesoVertical != null ? Mathf.Max(0.1f, PesoVertical.Value) : 1.6f;
        float vel = Velocidad != null ? Mathf.Max(0.1f, Velocidad.Value) : 3.5f;

        float deltaX = posObjetivo.x - posPropia.x;
        float deltaY = posObjetivo.y - posPropia.y;
        float distX = Mathf.Abs(deltaX);
        float distY = Mathf.Abs(deltaY);

        bool alineadoY = distY <= tolY;
        bool enRangoX = distX <= rango + tolRango;

        if (alineadoY && enRangoX)
        {
            controlador?.DetenerMovimiento();
            return Status.Success;
        }

        float movX = 0f;
        float movY = 0f;

        if (!alineadoY)
        {
            movY = Mathf.Sign(deltaY) * (priorizarY ? pesoY : 1f);
        }

        if (distX > rango + tolRango)
        {
            float factorX = (priorizarY && !alineadoY) ? 0.35f : 1f;
            movX = Mathf.Sign(deltaX) * factorX;
        }

        Vector2 direccion = new Vector2(movX, movY);
        if (direccion.sqrMagnitude <= Mathf.Epsilon)
        {
            controlador?.DetenerMovimiento();
            return Status.Success;
        }

        Vector2 paso = direccion.normalized * (vel * Time.deltaTime);

        if (!alineadoY && Mathf.Abs(paso.y) > distY)
        {
            paso.y = deltaY;
        }

        if (distX > rango && Mathf.Abs(paso.x) > distX - rango)
        {
            paso.x = Mathf.Sign(deltaX) * (distX - rango);
        }

        if (controlador != null)
        {
            bool movio = controlador.IntentarMover(paso);
            controlador.SetCaminando(movio);
            if (!movio)
            {
                return Status.Failure;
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
    }
}
