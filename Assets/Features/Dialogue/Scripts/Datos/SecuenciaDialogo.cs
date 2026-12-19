using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Secuencia completa de diálogo con N participantes e intervenciones ordenadas.
/// </summary>
[Serializable]
public class SecuenciaDialogo
{
    [Header("Participantes e Intervenciones")]
    [Tooltip("Lista de dialogadores participantes en esta conversación.")]
    [SerializeField] private List<ParticipanteDialogo> participantes = new List<ParticipanteDialogo>();

    [Tooltip("Líneas ordenadas que conforman la conversación.")]
    [SerializeField] private List<IntervencionDialogo> intervenciones = new List<IntervencionDialogo>();

    [Header("Ritmo de Lectura")]
    [Tooltip("Velocidad del efecto máquina de escribir en caracteres por segundo.")]
    [SerializeField, Min(0.1f)] private float caracteresPorSegundo = 35f;

    [Tooltip("Permite completar la línea actual al pulsar avanzar mientras se está escribiendo.")]
    [SerializeField] private bool permitirCompletadoRapido = true;

    public SecuenciaDialogo()
    {
    }

    public SecuenciaDialogo(
        List<ParticipanteDialogo> listaParticipantes,
        List<IntervencionDialogo> listaIntervenciones,
        float velocidadCaracteres = 35f,
        bool completadoRapido = true)
    {
        participantes = listaParticipantes ?? new List<ParticipanteDialogo>();
        intervenciones = listaIntervenciones ?? new List<IntervencionDialogo>();
        caracteresPorSegundo = Mathf.Max(0.1f, velocidadCaracteres);
        permitirCompletadoRapido = completadoRapido;
    }

    public IReadOnlyList<ParticipanteDialogo> Participantes => participantes;
    public IReadOnlyList<IntervencionDialogo> Intervenciones => intervenciones;
    public float CaracteresPorSegundo => Mathf.Max(0.1f, caracteresPorSegundo);
    public bool PermitirCompletadoRapido => permitirCompletadoRapido;

    /// <summary>
    /// Obtiene un participante de forma segura por índice, tolerando índices inválidos o entradas nulas.
    /// </summary>
    public bool TryObtenerParticipante(int indice, out ParticipanteDialogo participante)
    {
        if (participantes != null && indice >= 0 && indice < participantes.Count && participantes[indice] != null)
        {
            participante = participantes[indice];
            return true;
        }

        participante = null;
        return false;
    }
}
