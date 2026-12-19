using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BarraRecursoUI : MonoBehaviour
{
    [SerializeField] private Slider barra;
    [SerializeField] private TMP_Text textoNombre;
    [SerializeField] private TMP_Text textoValor;
    [SerializeField] private TMP_Text textoFeedback;
    [SerializeField] private float duracionFeedback = 0.8f;

    private RecursoJugador recursoActivo;
    private Coroutine feedbackCoroutine;

    private void Start()
    {
        ValidarReferencias();
    }

    private void OnDestroy()
    {
        Desvincular();
    }

    public void ConfigurarReferencias(
        Slider barraRecurso,
        TMP_Text nombreRecurso,
        TMP_Text valorRecurso,
        TMP_Text feedbackRecurso)
    {
        barra = barraRecurso;
        textoNombre = nombreRecurso;
        textoValor = valorRecurso;
        textoFeedback = feedbackRecurso;

        ValidarReferencias();

        if (recursoActivo != null)
        {
            ActualizarRecurso(recursoActivo.Tipo, recursoActivo.ValorActual, recursoActivo.ValorMaximo);
        }
        else
        {
            LimpiarUI();
        }
    }

    public void Vincular(RecursoJugador recurso)
    {
        Desvincular();

        if (recurso == null)
        {
            Debug.LogError("BarraRecursoUI: no se puede vincular un recurso nulo.", this);
            return;
        }

        recursoActivo = recurso;
        recursoActivo.CambioRecurso += ActualizarRecurso;
        recursoActivo.RecursoInsuficiente += MostrarFeedback;
        ActualizarRecurso(recursoActivo.Tipo, recursoActivo.ValorActual, recursoActivo.ValorMaximo);
    }

    public void Desvincular()
    {
        if (recursoActivo != null)
        {
            recursoActivo.CambioRecurso -= ActualizarRecurso;
            recursoActivo.RecursoInsuficiente -= MostrarFeedback;
            recursoActivo = null;
        }

        if (feedbackCoroutine != null)
        {
            StopCoroutine(feedbackCoroutine);
            feedbackCoroutine = null;
        }

        LimpiarUI();
    }

    private void ActualizarRecurso(TipoRecurso tipo, float actual, float maximo)
    {
        if (barra != null)
        {
            barra.maxValue = maximo;
            barra.value = actual;
        }

        if (textoNombre != null)
        {
            textoNombre.text = ObtenerNombre(tipo);
        }

        if (textoValor != null)
        {
            textoValor.text = $"{actual:0}/{maximo:0}";
        }
    }

    private void MostrarFeedback(TipoRecurso tipo, float requerido, float actual)
    {
        if (textoFeedback == null)
        {
            Debug.LogError("BarraRecursoUI: falta textoFeedback.", this);
            return;
        }

        if (feedbackCoroutine != null)
        {
            StopCoroutine(feedbackCoroutine);
        }

        textoFeedback.text = $"{ObtenerNombre(tipo)} insuficiente";
        textoFeedback.gameObject.SetActive(true);
        feedbackCoroutine = StartCoroutine(OcultarFeedback());
    }

    private IEnumerator OcultarFeedback()
    {
        yield return new WaitForSeconds(duracionFeedback);

        if (textoFeedback != null)
        {
            textoFeedback.gameObject.SetActive(false);
        }

        feedbackCoroutine = null;
    }

    private void LimpiarUI()
    {
        if (barra != null)
        {
            barra.maxValue = 1f;
            barra.value = 0f;
        }

        if (textoNombre != null)
        {
            textoNombre.text = string.Empty;
        }

        if (textoValor != null)
        {
            textoValor.text = string.Empty;
        }

        if (textoFeedback != null)
        {
            textoFeedback.text = string.Empty;
            textoFeedback.gameObject.SetActive(false);
        }
    }

    private void ValidarReferencias()
    {
        if (barra == null)
        {
            Debug.LogError("BarraRecursoUI: falta la referencia a Slider.", this);
        }

        if (textoNombre == null)
        {
            Debug.LogError("BarraRecursoUI: falta la referencia a textoNombre.", this);
        }

        if (textoValor == null)
        {
            Debug.LogError("BarraRecursoUI: falta la referencia a textoValor.", this);
        }

        if (textoFeedback == null)
        {
            Debug.LogError("BarraRecursoUI: falta la referencia a textoFeedback.", this);
        }
    }

    private static string ObtenerNombre(TipoRecurso tipo)
    {
        switch (tipo)
        {
            case TipoRecurso.Ira:
                return "Ira";
            case TipoRecurso.Espiritu:
                return "Espíritu";
            case TipoRecurso.Estamina:
                return "Estamina";
            default:
                return tipo.ToString();
        }
    }
}
