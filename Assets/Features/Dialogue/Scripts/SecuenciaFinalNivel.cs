using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// Orquesta el cierre del nivel: reproduce un diálogo final, hace fade a negro,
/// muestra un epílogo en modo narrador y vuelve a la escena de menú.
/// </summary>
public class SecuenciaFinalNivel : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private OrquestadorDialogoJRPG orquestadorDialogo;
    [Tooltip("CanvasGroup del panel negro a pantalla completa (debe estar en un Canvas con sortingOrder menor al de SistemaDialogoJRPG).")]
    [SerializeField] private CanvasGroup overlayFadeNegro;

    [Header("Secuencias de Diálogo")]
    [SerializeField] private SecuenciaDialogo secuenciaDespedida = new SecuenciaDialogo();
    [SerializeField] private SecuenciaDialogo secuenciaNarrador = new SecuenciaDialogo();

    [Header("Tiempos y Destino")]
    [SerializeField, Min(0f)] private float duracionFadeNegro = 1.5f;
    [SerializeField, Min(0f)] private float pausaEnNegro = 0.6f;
    [SerializeField, Min(0f)] private float pausaAntesDeMenu = 0.8f;
    [SerializeField] private string escenaMenu = "MainMenu";
    [SerializeField] private bool cargarEscenaAlFinalizar = true;

    [Header("Eventos")]
    [SerializeField] private UnityEvent alIniciarFinal = new UnityEvent();
    [SerializeField] private UnityEvent alCompletarFadeNegro = new UnityEvent();
    [SerializeField] private UnityEvent alFinalizarCierre = new UnityEvent();

    [Header("Depuración")]
    [SerializeField] private bool debugMode = false;

    private Coroutine rutinaFinal;
    private bool finalIniciado;
    private bool dialogoEnCurso;

    private void Awake()
    {
        if (overlayFadeNegro != null)
        {
            overlayFadeNegro.alpha = 0f;
            overlayFadeNegro.blocksRaycasts = false;
            overlayFadeNegro.interactable = false;
            overlayFadeNegro.gameObject.SetActive(false);
        }
    }

    private void OnDisable()
    {
        DesuscribirDialogo();
        if (rutinaFinal != null)
        {
            StopCoroutine(rutinaFinal);
            rutinaFinal = null;
        }
    }

    /// <summary>
    /// Inicia la secuencia de cierre una sola vez.
    /// </summary>
    public void IniciarFinal()
    {
        if (finalIniciado)
        {
            return;
        }

        finalIniciado = true;
        rutinaFinal = StartCoroutine(EjecutarFinal());
    }

    private IEnumerator EjecutarFinal()
    {
        alIniciarFinal?.Invoke();

        // 1. Diálogo final del trío
        yield return EjecutarBloqueDialogo(secuenciaDespedida);

        // 2. Fade a negro
        yield return HacerFadeNegro();
        alCompletarFadeNegro?.Invoke();

        if (pausaEnNegro > 0f)
        {
            yield return new WaitForSeconds(pausaEnNegro);
        }

        // 3. Epílogo en modo narrador sobre pantalla negra
        yield return EjecutarBloqueDialogo(secuenciaNarrador);

        if (pausaAntesDeMenu > 0f)
        {
            yield return new WaitForSeconds(pausaAntesDeMenu);
        }

        rutinaFinal = null;
        alFinalizarCierre?.Invoke();

        if (debugMode)
        {
            Debug.Log($"[SecuenciaFinalNivel] Cierre completado. Destino='{escenaMenu}'", this);
        }

        if (cargarEscenaAlFinalizar && !string.IsNullOrWhiteSpace(escenaMenu))
        {
            SceneManager.LoadScene(escenaMenu);
        }
    }

    private IEnumerator HacerFadeNegro()
    {
        if (overlayFadeNegro == null)
        {
            yield break;
        }

        overlayFadeNegro.gameObject.SetActive(true);
        overlayFadeNegro.blocksRaycasts = false;
        overlayFadeNegro.interactable = false;

        if (duracionFadeNegro <= 0f)
        {
            overlayFadeNegro.alpha = 1f;
            yield break;
        }

        float tiempo = 0f;
        float alphaInicial = overlayFadeNegro.alpha;
        while (tiempo < duracionFadeNegro)
        {
            tiempo += Time.deltaTime;
            overlayFadeNegro.alpha = Mathf.Lerp(alphaInicial, 1f, Mathf.Clamp01(tiempo / duracionFadeNegro));
            yield return null;
        }

        overlayFadeNegro.alpha = 1f;
    }

    private IEnumerator EjecutarBloqueDialogo(SecuenciaDialogo secuencia)
    {
        if (orquestadorDialogo == null || secuencia == null || secuencia.Intervenciones == null || secuencia.Intervenciones.Count == 0)
        {
            yield break;
        }

        dialogoEnCurso = true;
        orquestadorDialogo.DialogoFinalizado += AlFinalizarBloque;
        orquestadorDialogo.IniciarDialogo(secuencia);

        while (dialogoEnCurso)
        {
            yield return null;
        }

        DesuscribirDialogo();
    }

    private void AlFinalizarBloque()
    {
        dialogoEnCurso = false;
    }

    private void DesuscribirDialogo()
    {
        if (orquestadorDialogo != null)
        {
            orquestadorDialogo.DialogoFinalizado -= AlFinalizarBloque;
        }
    }
}
