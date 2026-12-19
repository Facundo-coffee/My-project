using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Administra la UI del cuadro de diálogo JRPG, los retratos simultáneos y el indicador de avance.
/// </summary>
public class VistaDialogoJRPG : MonoBehaviour
{
    [Header("Panel y Canvas")]
    [SerializeField] private GameObject panelRaiz;
    [SerializeField] private Canvas canvasRaiz;

    [Header("Cuadro de Texto")]
    [SerializeField] private GameObject contenedorNombre;
    [SerializeField] private TMP_Text textoNombre;
    [SerializeField] private TMP_Text textoCuerpo;

    [Header("Indicador de Continuar")]
    [SerializeField] private RectTransform indicadorContinuar;
    [SerializeField] private bool animarIndicadorContinuar = true;
    [SerializeField, Min(0.1f)] private float velocidadPulsoIndicador = 4f;
    [SerializeField, Min(0f)] private float amplitudPulsoIndicador = 4f;

    [Header("Contenedores de Retratos")]
    [SerializeField] private Transform contenedorIzquierda;
    [SerializeField] private Transform contenedorDerecha;
    [SerializeField] private SlotRetratoDialogo prefabSlotRetrato;

    private readonly Dictionary<int, SlotRetratoDialogo> slotsActivosPorParticipante = new Dictionary<int, SlotRetratoDialogo>();
    private Vector2 posicionBaseIndicador;
    private bool posicionIndicadorCapturada;

    public bool PanelVisible => panelRaiz != null && panelRaiz.activeSelf;
    public bool NombreVisible => contenedorNombre != null && contenedorNombre.activeSelf;
    public string NombreActual => textoNombre != null ? (textoNombre.text ?? string.Empty) : string.Empty;
    public string TextoActual => textoCuerpo != null ? (textoCuerpo.text ?? string.Empty) : string.Empty;
    public int CaracteresVisiblesActuales => textoCuerpo != null ? textoCuerpo.maxVisibleCharacters : 0;
    public bool IndicadorContinuarVisible => indicadorContinuar != null && indicadorContinuar.gameObject.activeSelf;
    public int CantidadRetratosVisibles => slotsActivosPorParticipante.Count;
    public Transform ContenedorIzquierda => contenedorIzquierda;
    public Transform ContenedorDerecha => contenedorDerecha;

    private void Awake()
    {
        CapturarPosicionIndicador();
    }

    private void Update()
    {
        if (!animarIndicadorContinuar || indicadorContinuar == null || !indicadorContinuar.gameObject.activeSelf)
        {
            return;
        }

        CapturarPosicionIndicador();
        float desplazamiento = Mathf.Sin(Time.unscaledTime * velocidadPulsoIndicador) * amplitudPulsoIndicador;
        indicadorContinuar.anchoredPosition = posicionBaseIndicador + new Vector2(0f, desplazamiento);
    }

    /// <summary>
    /// Muestra el panel principal del sistema de diálogo.
    /// </summary>
    public void MostrarVista()
    {
        if (panelRaiz != null)
        {
            panelRaiz.SetActive(true);
        }
    }

    /// <summary>
    /// Oculta el panel principal y el indicador de continuación.
    /// </summary>
    public void OcultarVista()
    {
        MostrarIndicadorContinuar(false);

        if (panelRaiz != null)
        {
            panelRaiz.SetActive(false);
        }
    }

    /// <summary>
    /// Actualiza la etiqueta de nombre y la oculta automáticamente cuando el hablante no tiene nombre.
    /// </summary>
    public void ActualizarNombre(string nombre)
    {
        bool tieneNombre = !string.IsNullOrWhiteSpace(nombre);

        if (contenedorNombre != null)
        {
            contenedorNombre.SetActive(tieneNombre);
        }

        if (textoNombre != null)
        {
            textoNombre.text = tieneNombre ? nombre : string.Empty;
        }
    }

    /// <summary>
    /// Carga el texto en TMP, fuerza la actualización de malla y devuelve el total de caracteres visibles.
    /// </summary>
    public int PrepararTexto(string texto)
    {
        if (textoCuerpo == null)
        {
            return 0;
        }

        textoCuerpo.text = texto ?? string.Empty;
        textoCuerpo.ForceMeshUpdate();
        int totalCaracteres = textoCuerpo.textInfo != null ? textoCuerpo.textInfo.characterCount : 0;
        textoCuerpo.maxVisibleCharacters = 0;
        return totalCaracteres;
    }

    /// <summary>
    /// Ajusta la cantidad de caracteres visibles del texto actual.
    /// </summary>
    public void EstablecerCaracteresVisibles(int cantidad)
    {
        if (textoCuerpo != null)
        {
            textoCuerpo.maxVisibleCharacters = Mathf.Max(0, cantidad);
        }
    }

    /// <summary>
    /// Muestra u oculta el indicador visual de avance al terminar una línea.
    /// </summary>
    public void MostrarIndicadorContinuar(bool visible)
    {
        if (indicadorContinuar == null)
        {
            return;
        }

        CapturarPosicionIndicador();
        indicadorContinuar.anchoredPosition = posicionBaseIndicador;
        indicadorContinuar.gameObject.SetActive(visible);
    }

    /// <summary>
    /// Actualiza los retratos simultáneos en pantalla aplicando entrada progresiva y foco del hablante actual.
    /// </summary>
    public void ActualizarRetratosTurno(
        int indiceParticipante,
        ModoPresenciaDialogador modo,
        Sprite spriteResuelto,
        bool voltearEnDerecha)
    {
        bool usaRetrato = modo == ModoPresenciaDialogador.RetratoIzquierdo || modo == ModoPresenciaDialogador.RetratoDerecho;

        if (usaRetrato)
        {
            if (slotsActivosPorParticipante.TryGetValue(indiceParticipante, out SlotRetratoDialogo slotExistente) && slotExistente != null)
            {
                if (spriteResuelto != null)
                {
                    slotExistente.ActualizarSprite(spriteResuelto);
                }
            }
            else if (spriteResuelto != null && prefabSlotRetrato != null)
            {
                Transform contenedor = modo == ModoPresenciaDialogador.RetratoIzquierdo
                    ? contenedorIzquierda
                    : contenedorDerecha;

                if (contenedor != null)
                {
                    SlotRetratoDialogo nuevoSlot = Instantiate(prefabSlotRetrato, contenedor, false);
                    nuevoSlot.gameObject.name = $"SlotRetrato_{indiceParticipante}";
                    nuevoSlot.Configurar(
                        spriteResuelto,
                        modo == ModoPresenciaDialogador.RetratoDerecho && voltearEnDerecha,
                        ObtenerOrdenBaseCanvas());
                    slotsActivosPorParticipante[indiceParticipante] = nuevoSlot;
                }
            }
        }

        foreach (KeyValuePair<int, SlotRetratoDialogo> par in slotsActivosPorParticipante)
        {
            if (par.Value != null)
            {
                bool esHablanteActual = usaRetrato && par.Key == indiceParticipante;
                par.Value.AplicarFoco(esHablanteActual);
            }
        }
    }

    /// <summary>
    /// Elimina todos los slots de retrato visibles de la conversación actual.
    /// </summary>
    public void LimpiarRetratos()
    {
        foreach (KeyValuePair<int, SlotRetratoDialogo> par in slotsActivosPorParticipante)
        {
            if (par.Value != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(par.Value.gameObject);
                }
                else
                {
                    DestroyImmediate(par.Value.gameObject);
                }
            }
        }

        slotsActivosPorParticipante.Clear();
    }

    /// <summary>
    /// Muestra o actualiza el retrato de un participante en estado atenuado sin alterar el foco del hablante actual.
    /// </summary>
    public void PrecargarRetratoAtenuado(
        int indiceParticipante,
        ModoPresenciaDialogador modo,
        Sprite spriteResuelto,
        bool voltearEnDerecha)
    {
        bool usaRetrato = modo == ModoPresenciaDialogador.RetratoIzquierdo || modo == ModoPresenciaDialogador.RetratoDerecho;
        if (!usaRetrato)
        {
            return;
        }

        if (slotsActivosPorParticipante.TryGetValue(indiceParticipante, out SlotRetratoDialogo slotExistente) && slotExistente != null)
        {
            if (spriteResuelto != null)
            {
                slotExistente.ActualizarSprite(spriteResuelto);
            }

            slotExistente.AplicarFoco(false);
            return;
        }

        if (spriteResuelto == null || prefabSlotRetrato == null)
        {
            return;
        }

        Transform contenedor = modo == ModoPresenciaDialogador.RetratoIzquierdo
            ? contenedorIzquierda
            : contenedorDerecha;

        if (contenedor == null)
        {
            return;
        }

        SlotRetratoDialogo nuevoSlot = Instantiate(prefabSlotRetrato, contenedor, false);
        nuevoSlot.gameObject.name = $"SlotRetrato_{indiceParticipante}";
        nuevoSlot.Configurar(
            spriteResuelto,
            modo == ModoPresenciaDialogador.RetratoDerecho && voltearEnDerecha,
            ObtenerOrdenBaseCanvas());
        nuevoSlot.AplicarFoco(false);
        slotsActivosPorParticipante[indiceParticipante] = nuevoSlot;
    }

    /// <summary>
    /// Permite consultar el slot instanciado de un participante para verificación o extensiones.
    /// </summary>
    public bool TryObtenerSlotParticipante(int indiceParticipante, out SlotRetratoDialogo slot)
    {
        if (slotsActivosPorParticipante.TryGetValue(indiceParticipante, out slot) && slot != null)
        {
            return true;
        }

        slot = null;
        return false;
    }

    private int ObtenerOrdenBaseCanvas()
    {
        return canvasRaiz != null ? canvasRaiz.sortingOrder : 0;
    }

    private void CapturarPosicionIndicador()
    {
        if (!posicionIndicadorCapturada && indicadorContinuar != null)
        {
            posicionBaseIndicador = indicadorContinuar.anchoredPosition;
            posicionIndicadorCapturada = true;
        }
    }

    private void OnValidate()
    {
        if (panelRaiz == null)
        {
            Debug.LogWarning("[VistaDialogoJRPG] Falta asignar 'panelRaiz'.", this);
        }

        if (textoCuerpo == null)
        {
            Debug.LogWarning("[VistaDialogoJRPG] Falta asignar 'textoCuerpo'.", this);
        }

        if (contenedorIzquierda == null || contenedorDerecha == null)
        {
            Debug.LogWarning("[VistaDialogoJRPG] Faltan asignar los contenedores de retratos.", this);
        }

        if (prefabSlotRetrato == null)
        {
            Debug.LogWarning("[VistaDialogoJRPG] Falta asignar 'prefabSlotRetrato'.", this);
        }
    }
}
