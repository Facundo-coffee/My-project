using System;
using UnityEngine;

public class AnimacionJugador : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Movimiento2D movimiento;
    [SerializeField] private ControladorAccionesJugador controlador;
    [SerializeField] private Animator animator;

    [Header("Parámetros de Animator")]
    [SerializeField] private string parametroEstaCaminando = "EstaCaminando";
    [SerializeField] private string triggerAtaque = "Ataque";
    [SerializeField] private string triggerAtaquePesado = "AtaquePesado";
    [SerializeField] private string triggerDefensivo = "Defensivo";

    private IDisposable bloqueoMovimiento;

    private void OnEnable()
    {
        if (movimiento != null)
        {
            movimiento.EstadoCaminandoCambiado += ActualizarEstadoCaminando;
            ActualizarEstadoCaminando(movimiento.EstaCaminando);
        }

        if (controlador != null)
        {
            controlador.AccionIniciada += ActivarTriggerAccion;
        }
    }

    private void OnDisable()
    {
        if (movimiento != null)
        {
            movimiento.EstadoCaminandoCambiado -= ActualizarEstadoCaminando;
        }

        if (controlador != null)
        {
            controlador.AccionIniciada -= ActivarTriggerAccion;
        }

        FinalizarAtaque();
    }

    private void ActualizarEstadoCaminando(bool estaCaminando)
    {
        if (animator != null && !string.IsNullOrEmpty(parametroEstaCaminando))
        {
            animator.SetBool(parametroEstaCaminando, estaCaminando);
        }
    }

    private void ActivarTriggerAccion(TipoAccion accion)
    {
        string trigger = accion == TipoAccion.Pesado
            ? triggerAtaquePesado
            : accion == TipoAccion.Defensivo
                ? triggerDefensivo
                : triggerAtaque;

        if (animator != null && !string.IsNullOrEmpty(trigger))
        {
            if (bloqueoMovimiento == null && movimiento != null)
            {
                bloqueoMovimiento = movimiento.SolicitarBloqueoMovimiento();
            }

            animator.SetTrigger(trigger);
        }
    }

    public void FinalizarAtaque()
    {
        FinalizarAccion(TipoAccion.Ligero);
    }

    public void FinalizarAccion(TipoAccion accion)
    {
        bloqueoMovimiento?.Dispose();
        bloqueoMovimiento = null;

        if (controlador != null)
        {
            controlador.FinalizarAccion(accion);
        }
    }
}
