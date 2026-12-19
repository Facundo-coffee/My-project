using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controla un slot individual de retrato close-up dentro del sistema de diálogo JRPG.
/// </summary>
public class SlotRetratoDialogo : MonoBehaviour
{
    [Header("Referencias Visuales")]
    [SerializeField] private Image imagenRetrato;
    [SerializeField] private RectTransform contenedorVisual;
    [SerializeField] private Canvas canvasOrden;

    [Header("Estilos de Foco")]
    [Tooltip("Color aplicado cuando este dialogador tiene la palabra.")]
    [SerializeField] private Color colorActivo = Color.white;

    [Tooltip("Color aplicado cuando otro dialogador está hablando.")]
    [SerializeField] private Color colorAtenuado = new Color(0.45f, 0.45f, 0.45f, 1f);

    [Tooltip("Desplazamiento vertical en píxeles de UI al destacar al hablante activo.")]
    [SerializeField] private float offsetVerticalActivo = 12f;

    private int ordenBaseCanvas;
    private float posicionYBase;
    private bool posicionInicialCapturada;
    private bool estaActivoVisualmente;
    private bool volteadoHorizontal;

    public Image ImagenRetrato => imagenRetrato;
    public bool EstaActivoVisualmente => estaActivoVisualmente;
    public int OrdenRenderizado => canvasOrden != null ? canvasOrden.sortingOrder : 0;
    public Sprite SpriteActual => imagenRetrato != null ? imagenRetrato.sprite : null;
    public bool VolteadoHorizontal => volteadoHorizontal;

    private void Awake()
    {
        CapturarPosicionInicialSiHaceFalta();
    }

    /// <summary>
    /// Inicializa el slot con su sprite, orientación y orden base del Canvas padre.
    /// </summary>
    public void Configurar(Sprite sprite, bool voltearHorizontal, int ordenBase)
    {
        CapturarPosicionInicialSiHaceFalta();
        ordenBaseCanvas = ordenBase;
        volteadoHorizontal = voltearHorizontal;

        if (imagenRetrato != null)
        {
            imagenRetrato.preserveAspect = true;
            imagenRetrato.raycastTarget = false;
            if (sprite != null)
            {
                imagenRetrato.sprite = sprite;
            }

            Vector3 escala = imagenRetrato.rectTransform.localScale;
            escala.x = voltearHorizontal ? -Mathf.Abs(escala.x) : Mathf.Abs(escala.x);
            imagenRetrato.rectTransform.localScale = escala;
        }

        AplicarFoco(true);
    }

    /// <summary>
    /// Reemplaza el sprite del retrato si el nuevo sprite es válido.
    /// </summary>
    public void ActualizarSprite(Sprite sprite)
    {
        if (imagenRetrato != null && sprite != null)
        {
            imagenRetrato.sprite = sprite;
        }
    }

    /// <summary>
    /// Destaca visualmente al hablante activo o atenúa al oyente manteniendo su posición en el layout.
    /// </summary>
    public void AplicarFoco(bool activo)
    {
        CapturarPosicionInicialSiHaceFalta();
        estaActivoVisualmente = activo;

        if (imagenRetrato != null)
        {
            imagenRetrato.color = activo ? colorActivo : colorAtenuado;
        }

        if (contenedorVisual != null)
        {
            Vector2 pos = contenedorVisual.anchoredPosition;
            pos.y = activo ? posicionYBase + offsetVerticalActivo : posicionYBase;
            contenedorVisual.anchoredPosition = pos;
        }

        if (canvasOrden != null)
        {
            canvasOrden.overrideSorting = true;
            canvasOrden.sortingOrder = activo ? ordenBaseCanvas + 2 : ordenBaseCanvas + 1;
        }
    }

    private void CapturarPosicionInicialSiHaceFalta()
    {
        if (!posicionInicialCapturada && contenedorVisual != null)
        {
            posicionYBase = contenedorVisual.anchoredPosition.y;
            posicionInicialCapturada = true;
        }
    }
}
