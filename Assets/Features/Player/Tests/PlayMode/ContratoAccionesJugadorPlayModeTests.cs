#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ContratoAccionesJugadorPlayModeTests : MonoBehaviour
{
    private readonly List<string> resultados = new List<string>();
    private int casosPasados;

    private void Start()
    {
        ConfigurarEscenaPrueba();
        StartCoroutine(EjecutarValidacion());
    }

    private IEnumerator EjecutarValidacion()
    {
        yield return null;

        yield return ValidarCaso("ConsumoValidoYEvento", ValidarConsumoValidoYEvento);
        yield return ValidarCaso("InsuficienteConservaValor", ValidarInsuficienteConservaValor);
        yield return ValidarCaso("AgregarClampYNegativo", ValidarAgregarClampYNegativo);
        yield return ValidarCaso("RecursosSeparados", ValidarRecursosSeparados);
        yield return ValidarCaso("MaximoSinEstadoEspecial", ValidarMaximoSinEstadoEspecial);
        yield return ValidarCaso("LigeroLigeroPesado", ValidarLigeroLigeroPesado);
        yield return ValidarCaso("DefensivoUnico", ValidarDefensivoUnico);
        yield return ValidarCaso("RecursoInsuficienteNoEjecuta", ValidarRecursoInsuficienteNoEjecuta);
        yield return ValidarCaso("CostoValidoConsumeUnaVez", ValidarCostoValidoConsumeUnaVez);
        yield return ValidarCaso("ProveedorNuloRechaza", ValidarProveedorNuloRechaza);
        yield return ValidarCaso("BarraContextualCambiaRecurso", ValidarBarraContextualCambiaRecurso);
        yield return ValidarCaso("FeedbackInsuficienteVisible", ValidarFeedbackInsuficienteVisible);
        yield return ValidarCaso("DesvincularLimpiaBarra", ValidarDesvincularLimpiaBarra);
        yield return ValidarCaso("JuancitoContratoComun", ValidarJuancitoContratoComun);
        yield return ValidarCaso("CambioReferenciaConservaRecurso", ValidarCambioReferenciaConservaRecurso);
        yield return ValidarCaso("RevivirJuancitoFullVidaInvulnerable", ValidarRevivirJuancitoFullVidaInvulnerable);

        Debug.Log($"[ContratoCombate] RESULTADO FINAL: {casosPasados}/{resultados.Count} casos PASS");
        foreach (string resultado in resultados)
        {
            Debug.Log($"[ContratoCombate] {resultado}");
        }
    }

    private IEnumerator ValidarCaso(string nombre, Func<IEnumerator> prueba)
    {
        bool paso = false;
        IEnumerator pruebaActual = prueba();

        while (true)
        {
            bool tieneSiguiente;
            try
            {
                tieneSiguiente = pruebaActual.MoveNext();
            }
            catch (Exception excepcion)
            {
                paso = false;
                Debug.LogException(excepcion, this);
                break;
            }

            if (!tieneSiguiente)
            {
                break;
            }

            if (pruebaActual.Current is bool resultadoBooleano)
            {
                paso = resultadoBooleano;
            }
            else
            {
                yield return pruebaActual.Current;
            }
        }

        if (paso)
        {
            casosPasados++;
            resultados.Add($"PASS {nombre}");
        }
        else
        {
            resultados.Add($"FAIL {nombre}: verificacion de aserciones no cumplida");
        }
    }

    private IEnumerator ValidarConsumoValidoYEvento()
    {
        RecursoJugador recurso = CrearRecurso("ConsumoValido", TipoRecurso.Ira, 100f, 50f);
        int cambios = 0;
        recurso.CambioRecurso += (tipo, actual, maximo) => cambios++;

        bool consumido = recurso.IntentarConsumir(20f);
        bool paso = consumido &&
                   Mathf.Approximately(recurso.ValorActual, 30f) &&
                   cambios == 1;

        DestruirRecurso(recurso);
        yield return paso;
    }

    private IEnumerator ValidarInsuficienteConservaValor()
    {
        RecursoJugador recurso = CrearRecurso("Insuficiente", TipoRecurso.Espiritu, 100f, 10f);
        int insuficientes = 0;
        recurso.RecursoInsuficiente += (tipo, requerido, actual) => insuficientes++;

        bool consumido = recurso.IntentarConsumir(20f);
        bool paso = !consumido &&
                   Mathf.Approximately(recurso.ValorActual, 10f) &&
                   insuficientes == 1;

        DestruirRecurso(recurso);
        yield return paso;
    }

    private IEnumerator ValidarAgregarClampYNegativo()
    {
        RecursoJugador recurso = CrearRecurso("AgregarClamp", TipoRecurso.Estamina, 100f, 80f);

        recurso.Agregar(30f);
        bool llegoAlMaximo = Mathf.Approximately(recurso.ValorActual, 100f);

        bool logEnabled = Debug.unityLogger.logEnabled;
        Debug.unityLogger.logEnabled = false;
        try
        {
            recurso.Agregar(-10f);
        }
        finally
        {
            Debug.unityLogger.logEnabled = logEnabled;
        }

        bool negativoNoCambio = Mathf.Approximately(recurso.ValorActual, 100f);

        bool paso = llegoAlMaximo && negativoNoCambio && recurso.EstaCompleto;

        DestruirRecurso(recurso);
        yield return paso;
    }

    private IEnumerator ValidarRecursosSeparados()
    {
        RecursoJugador ira = CrearRecurso("IraSeparada", TipoRecurso.Ira, 100f, 70f);
        RecursoJugador estamina = CrearRecurso("EstaminaSeparada", TipoRecurso.Estamina, 100f, 40f);

        ira.IntentarConsumir(20f);
        bool paso = Mathf.Approximately(ira.ValorActual, 50f) &&
                   Mathf.Approximately(estamina.ValorActual, 40f);

        DestruirRecurso(ira);
        DestruirRecurso(estamina);
        yield return paso;
    }

    private IEnumerator ValidarMaximoSinEstadoEspecial()
    {
        RecursoJugador recurso = CrearRecurso("Maximo", TipoRecurso.Ira, 100f, 100f);
        int cambios = 0;
        recurso.CambioRecurso += (tipo, actual, maximo) => cambios++;

        recurso.Agregar(1f);
        bool paso = recurso.EstaCompleto &&
                   Mathf.Approximately(recurso.ValorActual, 100f) &&
                   cambios == 0;

        DestruirRecurso(recurso);
        yield return paso;
    }

    private IEnumerator ValidarLigeroLigeroPesado()
    {
        ProveedorPrueba proveedor = new ProveedorPrueba();
        RecursoJugador recurso = CrearRecurso("Combo", TipoRecurso.Ira, 100f, 100f);
        ControladorAccionesJugador controlador = CrearControlador("ControladorCombo", proveedor, recurso);

        bool primero = controlador.SolicitarAccion(TipoAccion.Ligero);
        controlador.FinalizarAccion(TipoAccion.Ligero);
        bool segundo = controlador.SolicitarAccion(TipoAccion.Ligero);
        controlador.FinalizarAccion(TipoAccion.Ligero);
        bool pesado = controlador.SolicitarAccion(TipoAccion.Pesado);
        controlador.FinalizarAccion(TipoAccion.Pesado);

        bool paso = primero &&
                   segundo &&
                   pesado &&
                   proveedor.AccionesEjecutadas.Count == 3 &&
                   proveedor.AccionesEjecutadas[0] == TipoAccion.Ligero &&
                   proveedor.AccionesEjecutadas[1] == TipoAccion.Ligero &&
                   proveedor.AccionesEjecutadas[2] == TipoAccion.Pesado;

        DestruirControlador(controlador);
        DestruirRecurso(recurso);
        yield return paso;
    }

    private IEnumerator ValidarDefensivoUnico()
    {
        ProveedorPrueba proveedor = new ProveedorPrueba();
        RecursoJugador recurso = CrearRecurso("Defensivo", TipoRecurso.Espiritu, 100f, 100f);
        ControladorAccionesJugador controlador = CrearControlador("ControladorDefensivo", proveedor, recurso);

        controlador.SolicitarAccion(TipoAccion.Ligero);
        controlador.FinalizarAccion(TipoAccion.Ligero);
        bool defensivo = controlador.SolicitarAccion(TipoAccion.Defensivo);
        bool pesadoDuranteDefensivo = controlador.SolicitarAccion(TipoAccion.Pesado);
        controlador.FinalizarAccion(TipoAccion.Defensivo);
        bool ligeroDespues = controlador.SolicitarAccion(TipoAccion.Ligero);

        bool paso = defensivo &&
                   !pesadoDuranteDefensivo &&
                   ligeroDespues &&
                   proveedor.AccionesEjecutadas.Count == 3 &&
                   proveedor.AccionesEjecutadas[1] == TipoAccion.Defensivo &&
                   proveedor.AccionesEjecutadas[2] == TipoAccion.Ligero;

        DestruirControlador(controlador);
        DestruirRecurso(recurso);
        yield return paso;
    }

    private IEnumerator ValidarRecursoInsuficienteNoEjecuta()
    {
        ProveedorPrueba proveedor = new ProveedorPrueba();
        proveedor.ConfigurarCosto(TipoAccion.Pesado, 20f);
        RecursoJugador recurso = CrearRecurso("InsuficienteControlador", TipoRecurso.Estamina, 100f, 10f);
        ControladorAccionesJugador controlador = CrearControlador("ControladorInsuficiente", proveedor, recurso);
        int rechazos = 0;
        controlador.AccionRechazada += (accion, motivo) => rechazos++;

        bool solicitado = controlador.SolicitarAccion(TipoAccion.Pesado);
        bool paso = !solicitado &&
                   proveedor.AccionesEjecutadas.Count == 0 &&
                   Mathf.Approximately(recurso.ValorActual, 10f) &&
                   rechazos == 1;

        DestruirControlador(controlador);
        DestruirRecurso(recurso);
        yield return paso;
    }

    private IEnumerator ValidarCostoValidoConsumeUnaVez()
    {
        ProveedorPrueba proveedor = new ProveedorPrueba();
        proveedor.ConfigurarCosto(TipoAccion.Ligero, 20f);
        RecursoJugador recurso = CrearRecurso("CostoValido", TipoRecurso.Ira, 100f, 100f);
        ControladorAccionesJugador controlador = CrearControlador("ControladorCosto", proveedor, recurso);

        bool solicitado = controlador.SolicitarAccion(TipoAccion.Ligero);
        bool paso = solicitado &&
                   proveedor.AccionesEjecutadas.Count == 1 &&
                   Mathf.Approximately(recurso.ValorActual, 80f);

        DestruirControlador(controlador);
        DestruirRecurso(recurso);
        yield return paso;
    }

    private IEnumerator ValidarProveedorNuloRechaza()
    {
        RecursoJugador recurso = CrearRecurso("ProveedorNulo", TipoRecurso.Ira, 100f, 100f);
        ControladorAccionesJugador controlador = CrearControlador("ControladorProveedorNulo", null, recurso);
        int rechazos = 0;
        controlador.AccionRechazada += (accion, motivo) => rechazos++;

        bool logEnabled = Debug.unityLogger.logEnabled;
        Debug.unityLogger.logEnabled = false;
        bool solicitado;
        try
        {
            solicitado = controlador.SolicitarAccion(TipoAccion.Ligero);
        }
        finally
        {
            Debug.unityLogger.logEnabled = logEnabled;
        }

        bool paso = !solicitado && rechazos == 1;

        DestruirControlador(controlador);
        DestruirRecurso(recurso);
        yield return paso;
    }

    private IEnumerator ValidarBarraContextualCambiaRecurso()
    {
        RecursoJugador ira = CrearRecurso("IraBarra", TipoRecurso.Ira, 100f, 70f);
        RecursoJugador espiritu = CrearRecurso("EspirituBarra", TipoRecurso.Espiritu, 100f, 40f);
        BarraPrueba barra = CrearBarra("BarraContextual");

        barra.Componente.Vincular(ira);
        bool iraVisible = Mathf.Approximately(barra.Slider.value, 70f) &&
                          barra.TextoNombre.text == "Ira";

        barra.Componente.Vincular(espiritu);
        bool espirituVisible = Mathf.Approximately(barra.Slider.value, 40f) &&
                               barra.TextoNombre.text == "Espíritu" &&
                               barra.TextoValor.text == "40/100";

        bool paso = iraVisible && espirituVisible;

        DestruirBarra(barra);
        DestruirRecurso(ira);
        DestruirRecurso(espiritu);
        yield return paso;
    }

    private IEnumerator ValidarFeedbackInsuficienteVisible()
    {
        RecursoJugador recurso = CrearRecurso("Feedback", TipoRecurso.Estamina, 100f, 10f);
        BarraPrueba barra = CrearBarra("BarraFeedback");
        barra.Componente.Vincular(recurso);

        bool consumido = recurso.IntentarConsumir(20f);
        bool paso = !consumido &&
                   barra.TextoFeedback.gameObject.activeSelf &&
                   barra.TextoFeedback.text.Contains("Estamina");

        DestruirBarra(barra);
        DestruirRecurso(recurso);
        yield return paso;
    }

    private IEnumerator ValidarDesvincularLimpiaBarra()
    {
        RecursoJugador recurso = CrearRecurso("Desvincular", TipoRecurso.Ira, 100f, 70f);
        BarraPrueba barra = CrearBarra("BarraDesvincular");
        barra.Componente.Vincular(recurso);

        barra.Componente.Desvincular();
        recurso.IntentarConsumir(20f);

        bool paso = Mathf.Approximately(barra.Slider.value, 0f) &&
                   barra.TextoNombre.text == string.Empty &&
                   barra.TextoValor.text == string.Empty;

        DestruirBarra(barra);
        DestruirRecurso(recurso);
        yield return paso;
    }

    private IEnumerator ValidarJuancitoContratoComun()
    {
        AccionesJugadorJuanchiCompat compat = FindAnyObjectByType<AccionesJugadorJuanchiCompat>();
        ControladorAccionesJugador controlador = FindAnyObjectByType<ControladorAccionesJugador>();
        RecursoJugador recurso = FindAnyObjectByType<RecursoJugador>();

        bool referencias = compat != null && controlador != null && recurso != null;
        bool solicitado = referencias && controlador.SolicitarAccion(TipoAccion.Ligero);
        if (solicitado)
        {
            controlador.FinalizarAccion(TipoAccion.Ligero);
        }

        bool paso = referencias &&
                    solicitado &&
                    recurso.Tipo == TipoRecurso.Ira &&
                    Mathf.Approximately(recurso.ValorActual, 100f);

        yield return paso;
    }

    private IEnumerator ValidarCambioReferenciaConservaRecurso()
    {
        AccionesJugadorJuanchiCompat compat = FindAnyObjectByType<AccionesJugadorJuanchiCompat>();
        ControladorAccionesJugador controlador = FindAnyObjectByType<ControladorAccionesJugador>();
        RecursoJugador recurso = FindAnyObjectByType<RecursoJugador>();

        if (compat == null || controlador == null || recurso == null)
        {
            yield return false;
            yield break;
        }

        float actualAntes = recurso.ValorActual;
        controlador.Configurar(new ProveedorPrueba(), recurso);
        bool conserva = Mathf.Approximately(recurso.ValorActual, actualAntes);
        controlador.Configurar(compat, recurso);

        yield return conserva;
    }

    private IEnumerator ValidarRevivirJuancitoFullVidaInvulnerable()
    {
        GameObject objeto = new GameObject(
            "JuancitoRevivirPrueba",
            typeof(SpriteRenderer),
            typeof(BoxCollider2D),
            typeof(Movimiento2D),
            typeof(SaludJugador));

        SaludJugador salud = objeto.GetComponent<SaludJugador>();
        salud.vidaMaxima = 100f;
        salud.vidaActual = 100f;
        salud.revivirAutomaticamente = true;
        salud.duracionInvulnerabilidadRevivir = 0.2f;
        salud.intervaloTitileoRevivir = 0.05f;
        salud.alfaTitileoRevivir = 0.25f;

        yield return null;

        salud.RecibirDano(100f);
        yield return null;

        SpriteRenderer sprite = objeto.GetComponent<SpriteRenderer>();
        Collider2D collider = objeto.GetComponent<Collider2D>();
        Movimiento2D movimiento = objeto.GetComponent<Movimiento2D>();
        bool revivio = Mathf.Approximately(salud.vidaActual, salud.vidaMaxima) &&
                       salud.EstaInvulnerable &&
                       sprite.enabled &&
                       collider.enabled &&
                       movimiento.enabled &&
                       sprite.color.a < 1f;

        salud.RecibirDano(100f);
        bool invulnerable = salud.EstaInvulnerable &&
                            Mathf.Approximately(salud.vidaActual, salud.vidaMaxima);

        yield return new WaitForSeconds(0.25f);

        bool terminoInvulnerabilidad = !salud.EstaInvulnerable &&
                                       Mathf.Approximately(sprite.color.a, 1f);

        Destroy(objeto);
        yield return revivio && invulnerable && terminoInvulnerabilidad;
    }

    private void ConfigurarEscenaPrueba()
    {
        CrearPlaceholderTecnico();
        CrearBarraContextual();
    }

    private void CrearPlaceholderTecnico()
    {
        GameObject placeholder = new GameObject("PlaceholderTecnico");
        placeholder.AddComponent<SpriteRenderer>();
        placeholder.transform.position = new Vector3(0f, 0f, 0f);
    }

    private void CrearBarraContextual()
    {
        RecursoJugador recurso = FindAnyObjectByType<RecursoJugador>();
        if (recurso == null)
        {
            Debug.LogError("ContratoAccionesJugadorPlayModeTests: falta RecursoJugador en la escena.", this);
            return;
        }

        GameObject canvasGo = new GameObject("CanvasContratoCombate");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>();
        canvasGo.AddComponent<GraphicRaycaster>();

        GameObject sliderGo = new GameObject(
            "SliderRecurso",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Slider));
        sliderGo.transform.SetParent(canvasGo.transform, false);
        Slider slider = sliderGo.GetComponent<Slider>();

        TextMeshProUGUI textoNombre = CrearTexto(canvasGo.transform, "NombreRecurso");
        TextMeshProUGUI textoValor = CrearTexto(canvasGo.transform, "ValorRecurso");
        TextMeshProUGUI textoFeedback = CrearTexto(canvasGo.transform, "FeedbackRecurso");

        GameObject barraGo = new GameObject("BarraRecursoUI");
        BarraRecursoUI barra = barraGo.AddComponent<BarraRecursoUI>();
        barra.ConfigurarReferencias(slider, textoNombre, textoValor, textoFeedback);
        barra.Vincular(recurso);
    }

    private static TextMeshProUGUI CrearTexto(Transform padre, string nombre)
    {
        GameObject textoGo = new GameObject(
            nombre,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        textoGo.transform.SetParent(padre, false);
        return textoGo.GetComponent<TextMeshProUGUI>();
    }

    private static RecursoJugador CrearRecurso(
        string nombre,
        TipoRecurso tipo,
        float maximo,
        float actual)
    {
        GameObject contenedor = new GameObject(nombre);
        RecursoJugador recurso = contenedor.AddComponent<RecursoJugador>();
        recurso.Configurar(tipo, maximo, actual);
        return recurso;
    }

    private static ControladorAccionesJugador CrearControlador(
        string nombre,
        IAccionesJugador proveedor,
        RecursoJugador recurso)
    {
        GameObject contenedor = new GameObject(nombre);
        ControladorAccionesJugador controlador = contenedor.AddComponent<ControladorAccionesJugador>();
        controlador.Configurar(proveedor, recurso);
        return controlador;
    }

    private static BarraPrueba CrearBarra(string nombre)
    {
        GameObject contenedor = new GameObject(nombre);
        BarraRecursoUI componente = contenedor.AddComponent<BarraRecursoUI>();
        Slider slider = contenedor.AddComponent<Slider>();
        TextMeshProUGUI textoNombre = contenedor.AddComponent<TextMeshProUGUI>();
        TextMeshProUGUI textoValor = contenedor.AddComponent<TextMeshProUGUI>();
        TextMeshProUGUI textoFeedback = contenedor.AddComponent<TextMeshProUGUI>();

        componente.ConfigurarReferencias(slider, textoNombre, textoValor, textoFeedback);
        return new BarraPrueba(componente, slider, textoNombre, textoValor, textoFeedback);
    }

    private static void DestruirRecurso(RecursoJugador recurso)
    {
        if (recurso == null)
        {
            return;
        }

        Destroy(recurso.gameObject);
    }

    private static void DestruirControlador(ControladorAccionesJugador controlador)
    {
        if (controlador == null)
        {
            return;
        }

        Destroy(controlador.gameObject);
    }

    private static void DestruirBarra(BarraPrueba barra)
    {
        if (barra == null || barra.Componente == null)
        {
            return;
        }

        Destroy(barra.Componente.gameObject);
    }

    private sealed class ProveedorPrueba : IAccionesJugador
    {
        private readonly Dictionary<TipoAccion, float> costos = new Dictionary<TipoAccion, float>();

        public readonly List<TipoAccion> AccionesEjecutadas = new List<TipoAccion>();

        public void ConfigurarCosto(TipoAccion accion, float costo)
        {
            costos[accion] = costo;
        }

        public float ObtenerCosto(TipoAccion accion)
        {
            return costos.TryGetValue(accion, out float costo) ? costo : 0f;
        }

        public void Ejecutar(TipoAccion accion)
        {
            AccionesEjecutadas.Add(accion);
        }
    }

    private sealed class BarraPrueba
    {
        public readonly BarraRecursoUI Componente;
        public readonly Slider Slider;
        public readonly TextMeshProUGUI TextoNombre;
        public readonly TextMeshProUGUI TextoValor;
        public readonly TextMeshProUGUI TextoFeedback;

        public BarraPrueba(
            BarraRecursoUI componente,
            Slider slider,
            TextMeshProUGUI textoNombre,
            TextMeshProUGUI textoValor,
            TextMeshProUGUI textoFeedback)
        {
            Componente = componente;
            Slider = slider;
            TextoNombre = textoNombre;
            TextoValor = textoValor;
            TextoFeedback = textoFeedback;
        }
    }
}
#endif
