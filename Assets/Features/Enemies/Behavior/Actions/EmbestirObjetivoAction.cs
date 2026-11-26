using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Embestir Objetivo",
    description: "Ejecuta telegrafía breve, embestida recta horizontal con daño único por entidad vía IDamageable y recuperación.",
    story: "[Self] embiste hacia [TagObjetivo] con daño [Dano]",
    category: "Action/Enemies",
    id: "a1e4c9107b2f4d8e9a11000000000004")]
public partial class EmbestirObjetivoAction : Action
{
    public const string ClaveCooldownPorDefecto = "Embestida";

    private enum FaseEmbestida
    {
        Telegrafia,
        Carga,
        Recuperacion
    }

    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<string> TagObjetivo = new BlackboardVariable<string>(BuscadorObjetivoPorTag.TagPorDefecto);
    [SerializeReference] public BlackboardVariable<float> DuracionTelegrafia = new BlackboardVariable<float>(0.45f);
    [SerializeReference] public BlackboardVariable<float> VelocidadEmbestida = new BlackboardVariable<float>(10.0f);
    [SerializeReference] public BlackboardVariable<float> DistanciaMaxima = new BlackboardVariable<float>(6.0f);
    [SerializeReference] public BlackboardVariable<float> DuracionMaxima = new BlackboardVariable<float>(0.8f);
    [SerializeReference] public BlackboardVariable<float> Dano = new BlackboardVariable<float>(15.0f);
    [SerializeReference] public BlackboardVariable<float> RadioImpacto = new BlackboardVariable<float>(0.6f);
    [SerializeReference] public BlackboardVariable<float> DuracionRecuperacion = new BlackboardVariable<float>(0.5f);
    [SerializeReference] public BlackboardVariable<float> Cooldown = new BlackboardVariable<float>(3.5f);
    [SerializeReference] public BlackboardVariable<string> ClaveCooldown = new BlackboardVariable<string>(ClaveCooldownPorDefecto);
    [SerializeReference] public BlackboardVariable<AudioClip> SonidoTelegrafia;
    [SerializeReference] public BlackboardVariable<AudioClip> SonidoEmbestida;

    private readonly HashSet<IDamageable> receptoresDanados = new HashSet<IDamageable>();
    private ControladorEnemigo2D controlador;
    private GameObject objetivoActual;
    private FaseEmbestida fase;
    private float temporizadorFase;
    private float distanciaRecorrida;
    private Vector2 direccionCarga;
    private bool iniciada;
    private float cooldownLocalFin;

    protected override Status OnStart()
    {
        receptoresDanados.Clear();
        iniciada = false;
        fase = FaseEmbestida.Telegrafia;
        temporizadorFase = 0f;
        distanciaRecorrida = 0f;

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

        Vector2 posPropia = controlador != null ? controlador.PosicionActual : (Vector2)Self.Value.transform.position;
        if (controlador != null)
        {
            controlador.MirarHacia(objetivoActual.transform.position);
            direccionCarga = new Vector2(controlador.DireccionHorizontal, 0f);
            controlador.DispararGrito();
            if (SonidoTelegrafia != null && SonidoTelegrafia.Value != null)
            {
                controlador.ReproducirSFX(SonidoTelegrafia.Value);
            }
        }
        else
        {
            float dirX = objetivoActual.transform.position.x >= posPropia.x ? 1f : -1f;
            direccionCarga = new Vector2(dirX, 0f);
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

        switch (fase)
        {
            case FaseEmbestida.Telegrafia:
                return ActualizarTelegrafia();
            case FaseEmbestida.Carga:
                return ActualizarCarga();
            case FaseEmbestida.Recuperacion:
                return ActualizarRecuperacion();
            default:
                return Status.Success;
        }
    }

    private Status ActualizarTelegrafia()
    {
        temporizadorFase += Time.deltaTime;
        float durTelegrafia = DuracionTelegrafia != null ? Mathf.Max(0f, DuracionTelegrafia.Value) : 0.45f;

        if (temporizadorFase < durTelegrafia)
        {
            return Status.Running;
        }

        fase = FaseEmbestida.Carga;
        temporizadorFase = 0f;
        distanciaRecorrida = 0f;

        if (SonidoEmbestida != null && SonidoEmbestida.Value != null)
        {
            controlador?.ReproducirSFX(SonidoEmbestida.Value);
        }

        controlador?.SetCaminando(true);
        return Status.Running;
    }

    private Status ActualizarCarga()
    {
        float vel = VelocidadEmbestida != null ? Mathf.Max(0.1f, VelocidadEmbestida.Value) : 10.0f;
        float distMax = DistanciaMaxima != null ? Mathf.Max(0.2f, DistanciaMaxima.Value) : 6.0f;
        float durMax = DuracionMaxima != null ? Mathf.Max(0.1f, DuracionMaxima.Value) : 0.8f;

        float pasoMagnitud = vel * Time.deltaTime;
        float restante = distMax - distanciaRecorrida;
        if (pasoMagnitud > restante)
        {
            pasoMagnitud = Mathf.Max(0f, restante);
        }

        Vector2 paso = direccionCarga * pasoMagnitud;
        bool bloqueado = false;

        if (controlador != null)
        {
            bloqueado = !controlador.IntentarMover(paso);
        }
        else
        {
            Self.Value.transform.position += new Vector3(paso.x, paso.y, 0f);
        }

        if (!bloqueado)
        {
            distanciaRecorrida += pasoMagnitud;
        }

        AplicarDanoPorContacto();

        temporizadorFase += Time.deltaTime;
        if (bloqueado || distanciaRecorrida >= distMax - 0.001f || temporizadorFase >= durMax)
        {
            controlador?.DetenerMovimiento();
            fase = FaseEmbestida.Recuperacion;
            temporizadorFase = 0f;
        }

        return Status.Running;
    }

    private Status ActualizarRecuperacion()
    {
        temporizadorFase += Time.deltaTime;
        float durRec = DuracionRecuperacion != null ? Mathf.Max(0f, DuracionRecuperacion.Value) : 0.5f;

        if (temporizadorFase < durRec)
        {
            return Status.Running;
        }

        return Status.Success;
    }

    private void AplicarDanoPorContacto()
    {
        float dano = Dano != null ? Mathf.Max(0f, Dano.Value) : 15.0f;
        if (dano <= 0f)
        {
            return;
        }

        float radio = RadioImpacto != null ? Mathf.Max(0.1f, RadioImpacto.Value) : 0.6f;
        Vector2 centro = controlador != null ? controlador.PosicionActual : (Vector2)Self.Value.transform.position;
        string tagPermitido = TagObjetivo != null ? TagObjetivo.Value : BuscadorObjetivoPorTag.TagPorDefecto;

        Collider2D[] colisiones = Physics2D.OverlapCircleAll(centro, radio);
        for (int i = 0; i < colisiones.Length; i++)
        {
            Collider2D col = colisiones[i];
            if (col == null)
            {
                continue;
            }

            if (col.transform.IsChildOf(Self.Value.transform))
            {
                continue;
            }

            IDamageable receptor = ResolverReceptor(col.transform);
            if (receptor == null)
            {
                continue;
            }

            Component componenteReceptor = receptor as Component;
            if (componenteReceptor == null || componenteReceptor.gameObject == null)
            {
                continue;
            }

            if (componenteReceptor.transform.IsChildOf(Self.Value.transform))
            {
                continue;
            }

            if (!BuscadorObjetivoPorTag.CompararTagSeguro(componenteReceptor.gameObject, tagPermitido))
            {
                continue;
            }

            if (receptoresDanados.Add(receptor))
            {
                receptor.RecibirDano(dano);
            }
        }
    }

    private static IDamageable ResolverReceptor(Transform actual)
    {
        Transform cursor = actual;
        while (cursor != null)
        {
            if (cursor.TryGetComponent<IDamageable>(out IDamageable receptor))
            {
                return receptor;
            }

            cursor = cursor.parent;
        }

        return null;
    }

    protected override void OnEnd()
    {
        receptoresDanados.Clear();
        controlador?.DetenerMovimiento();

        if (iniciada)
        {
            float cd = Cooldown != null ? Mathf.Max(0f, Cooldown.Value) : 3.5f;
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
    }

    private string ObtenerClaveCooldown()
    {
        return ClaveCooldown != null && !string.IsNullOrWhiteSpace(ClaveCooldown.Value)
            ? ClaveCooldown.Value
            : ClaveCooldownPorDefecto;
    }
}
