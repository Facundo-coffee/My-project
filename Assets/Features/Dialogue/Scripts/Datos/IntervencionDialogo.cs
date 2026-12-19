using System;
using UnityEngine;

/// <summary>
/// Representa una línea o turno individual dentro de una conversación JRPG.
/// </summary>
[Serializable]
public class IntervencionDialogo
{
    [Tooltip("Índice dentro de la lista de participantes de la secuencia.")]
    [SerializeField, Min(0)] private int indiceParticipante;

    [Tooltip("Texto mostrado en el cuadro de diálogo (admite etiquetas Rich Text de TMP).")]
    [SerializeField, TextArea(2, 5)] private string texto = string.Empty;

    [Tooltip("Retrato opcional solo para esta intervención (ej. cambio de expresión o pose).")]
    [SerializeField] private Sprite retratoOverride;

    public IntervencionDialogo()
    {
    }

    public IntervencionDialogo(int participanteIndex, string contenido, Sprite retratoPuntual = null)
    {
        indiceParticipante = participanteIndex;
        texto = contenido ?? string.Empty;
        retratoOverride = retratoPuntual;
    }

    public int IndiceParticipante => indiceParticipante;
    public string Texto => texto ?? string.Empty;
    public Sprite RetratoOverride => retratoOverride;
}
