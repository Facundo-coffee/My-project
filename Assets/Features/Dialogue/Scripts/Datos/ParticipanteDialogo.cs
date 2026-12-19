using System;
using UnityEngine;

/// <summary>
/// Configuración de un participante dentro de una secuencia de diálogo en escena.
/// </summary>
[Serializable]
public class ParticipanteDialogo
{
    [Header("Identidad")]
    [Tooltip("Perfil reutilizable opcional (ej. Juanchi, Gachi, Pachi).")]
    [SerializeField] private PerfilDialogador perfil;

    [Tooltip("Nombre alternativo para esta conversación. Si está vacío, usa el del perfil.")]
    [SerializeField] private string nombreOverride;

    [Tooltip("Sprite alternativo para esta conversación. Si es nulo, usa el del perfil.")]
    [SerializeField] private Sprite retratoOverride;

    [Header("Presentación en Escena")]
    [Tooltip("Define si aparece a izquierda/derecha, activa un GameObject o actúa como narrador.")]
    [SerializeField] private ModoPresenciaDialogador modoPresencia = ModoPresenciaDialogador.RetratoIzquierdo;

    [Tooltip("GameObject que se enciende en el turno de este dialogador y se apaga al salir de turno.")]
    [SerializeField] private GameObject objetoTurno;

    public ParticipanteDialogo()
    {
    }

    public ParticipanteDialogo(
        PerfilDialogador perfilBase,
        ModoPresenciaDialogador modo,
        string nombreAlternativo = "",
        Sprite retratoAlternativo = null,
        GameObject objetoDeTurno = null)
    {
        perfil = perfilBase;
        modoPresencia = modo;
        nombreOverride = nombreAlternativo;
        retratoOverride = retratoAlternativo;
        objetoTurno = objetoDeTurno;
    }

    public PerfilDialogador Perfil => perfil;
    public ModoPresenciaDialogador ModoPresencia => modoPresencia;
    public GameObject ObjetoTurno => objetoTurno;

    /// <summary>
    /// Resuelve el nombre a mostrar dando prioridad al override local y luego al perfil.
    /// </summary>
    public string ResolverNombre()
    {
        if (!string.IsNullOrWhiteSpace(nombreOverride))
        {
            return nombreOverride;
        }

        return perfil != null ? (perfil.NombreVisible ?? string.Empty) : string.Empty;
    }

    /// <summary>
    /// Resuelve el sprite de retrato dando prioridad al override local y luego al perfil.
    /// </summary>
    public Sprite ResolverRetrato()
    {
        if (retratoOverride != null)
        {
            return retratoOverride;
        }

        return perfil != null ? perfil.RetratoPorDefecto : null;
    }

    /// <summary>
    /// Indica si el retrato debe voltearse horizontalmente al ubicarse del lado derecho.
    /// </summary>
    public bool DebeVoltearEnDerecha()
    {
        return perfil != null && perfil.VoltearEnDerecha;
    }
}
