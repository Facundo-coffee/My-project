using System;
using UnityEngine;

/// <summary>
/// Permite bloquear y desbloquear el movimiento y las acciones de combate del jugador
/// desde UnityEvents (por ejemplo, durante cinemáticas o diálogos de introducción)
/// sin acoplar el sistema de diálogo al jugador.
/// </summary>
public class BloqueoControlJugador : MonoBehaviour
{
    [Header("Referencias del Jugador")]
    [SerializeField] private Movimiento2D movimiento;
    [SerializeField] private ControladorAccionesJugador controladorAcciones;
    [SerializeField] private CombateJugador combate;

    private IDisposable tokenBloqueoMovimiento;
    private bool estaBloqueado;
    private bool accionesEstabanHabilitadas = true;
    private bool combateEstabaHabilitado = true;

    public bool EstaBloqueado => estaBloqueado;

    private void Awake()
    {
        if (movimiento == null)
        {
            movimiento = GetComponent<Movimiento2D>();
        }

        if (controladorAcciones == null)
        {
            controladorAcciones = GetComponent<ControladorAccionesJugador>();
        }

        if (combate == null)
        {
            combate = GetComponent<CombateJugador>();
        }
    }

    private void OnDisable()
    {
        Desbloquear();
    }

    private void OnDestroy()
    {
        Desbloquear();
    }

    /// <summary>
    /// Bloquea el desplazamiento y deshabilita los componentes de acciones/combate del jugador.
    /// </summary>
    public void Bloquear()
    {
        if (estaBloqueado)
        {
            return;
        }

        estaBloqueado = true;

        if (movimiento != null)
        {
            tokenBloqueoMovimiento = movimiento.SolicitarBloqueoMovimiento();
        }

        if (controladorAcciones != null)
        {
            accionesEstabanHabilitadas = controladorAcciones.enabled;
            controladorAcciones.enabled = false;
        }

        if (combate != null)
        {
            combateEstabaHabilitado = combate.enabled;
            combate.enabled = false;
        }
    }

    /// <summary>
    /// Libera el bloqueo de movimiento y restaura los componentes de acciones/combate.
    /// </summary>
    public void Desbloquear()
    {
        if (!estaBloqueado)
        {
            return;
        }

        estaBloqueado = false;

        tokenBloqueoMovimiento?.Dispose();
        tokenBloqueoMovimiento = null;

        if (controladorAcciones != null)
        {
            controladorAcciones.enabled = accionesEstabanHabilitadas;
        }

        if (combate != null)
        {
            combate.enabled = combateEstabaHabilitado;
        }
    }
}
