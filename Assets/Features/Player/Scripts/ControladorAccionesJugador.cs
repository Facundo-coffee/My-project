using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum MotivoRechazoAccion
{
    ProveedorNulo,
    RecursoNulo,
    CostoInvalido,
    RecursoInsuficiente,
    TransicionInvalida,
    AccionEnCurso
}

public class ControladorAccionesJugador : MonoBehaviour
{
    [SerializeField] private float ventanaCombo = 0.6f;

    public event Action<TipoAccion> AccionIniciada;
    public event Action<TipoAccion, MotivoRechazoAccion> AccionRechazada;

    private enum EstadoCombo
    {
        SinAccion,
        Ligero
    }

    private IAccionesJugador proveedorActivo;
    private RecursoJugador recursoActivo;
    private InputSystem_Actions inputActions;
    private InputAction attackAction;
    private InputAction heavyAttackAction;
    private InputAction defensiveAction;
    private EstadoCombo estadoCombo;
    private float tiempoLimiteCombo;
    private bool accionEnCurso;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        attackAction = inputActions.Player.Attack;
        heavyAttackAction = inputActions.Player.HeavyAttack;
        defensiveAction = inputActions.Player.Defensive;
    }

    private void OnEnable()
    {
        inputActions?.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions?.Player.Disable();
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }

    private void Update()
    {
        if (attackAction != null && attackAction.WasPressedThisFrame())
        {
            SolicitarAccion(TipoAccion.Ligero);
        }

        if (heavyAttackAction != null && heavyAttackAction.WasPressedThisFrame())
        {
            SolicitarAccion(TipoAccion.Pesado);
        }

        if (defensiveAction != null && defensiveAction.WasPressedThisFrame())
        {
            SolicitarAccion(TipoAccion.Defensivo);
        }
    }

    public void Configurar(IAccionesJugador proveedor, RecursoJugador recurso)
    {
        proveedorActivo = proveedor;
        recursoActivo = recurso;
        ReiniciarCombo();
    }

    public bool SolicitarAccion(TipoAccion accion)
    {
        if (accionEnCurso)
        {
            Rechazar(accion, MotivoRechazoAccion.AccionEnCurso);
            return false;
        }

        if (proveedorActivo == null)
        {
            Debug.LogError("ControladorAccionesJugador: proveedor activo nulo.", this);
            Rechazar(accion, MotivoRechazoAccion.ProveedorNulo);
            return false;
        }

        if (!EsTransicionValida(accion))
        {
            Rechazar(accion, MotivoRechazoAccion.TransicionInvalida);
            return false;
        }

        float costo = proveedorActivo.ObtenerCosto(accion);
        if (!EsCostoValido(costo))
        {
            Debug.LogError($"ControladorAccionesJugador: costo inválido ({costo}) para {accion}.", this);
            Rechazar(accion, MotivoRechazoAccion.CostoInvalido);
            return false;
        }

        if (costo > 0f)
        {
            if (recursoActivo == null)
            {
                Debug.LogError($"ControladorAccionesJugador: recurso activo nulo para {accion}.", this);
                Rechazar(accion, MotivoRechazoAccion.RecursoNulo);
                return false;
            }

            if (!recursoActivo.IntentarConsumir(costo))
            {
                Rechazar(accion, MotivoRechazoAccion.RecursoInsuficiente);
                return false;
            }
        }

        accionEnCurso = true;
        AccionIniciada?.Invoke(accion);
        proveedorActivo.Ejecutar(accion);
        return true;
    }

    public void FinalizarAccion(TipoAccion accion)
    {
        accionEnCurso = false;

        if (accion == TipoAccion.Ligero)
        {
            estadoCombo = EstadoCombo.Ligero;
            tiempoLimiteCombo = Time.time + ventanaCombo;
            return;
        }

        ReiniciarCombo();
    }

    private bool EsTransicionValida(TipoAccion accion)
    {
        if (accion == TipoAccion.Defensivo)
        {
            return true;
        }

        if (estadoCombo != EstadoCombo.Ligero)
        {
            return true;
        }

        if (Time.time >= tiempoLimiteCombo)
        {
            ReiniciarCombo();
            return true;
        }

        return accion == TipoAccion.Ligero || accion == TipoAccion.Pesado;
    }

    private void Rechazar(TipoAccion accion, MotivoRechazoAccion motivo)
    {
        AccionRechazada?.Invoke(accion, motivo);
    }

    private void ReiniciarCombo()
    {
        estadoCombo = EstadoCombo.SinAccion;
        tiempoLimiteCombo = 0f;
        accionEnCurso = false;
    }

    private static bool EsCostoValido(float costo)
    {
        return !float.IsNaN(costo) &&
               !float.IsInfinity(costo) &&
               costo >= 0f;
    }
}
