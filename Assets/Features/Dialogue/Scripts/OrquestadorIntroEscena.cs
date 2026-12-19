using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Entrada opcional para precargar un retrato atenuado al iniciar un bloque de diálogo.
/// </summary>
[Serializable]
public class ParticipanteAtenuadoInicial
{
    [Tooltip("Índice dentro de la lista de participantes de la secuencia correspondiente.")]
    [SerializeField, Min(0)] private int indiceParticipante;

    [Tooltip("Sprite opcional para este retrato atenuado. Si es nulo, usa el retrato por defecto del participante.")]
    [SerializeField] private Sprite retratoOverride;

    public int IndiceParticipante => indiceParticipante;
    public Sprite RetratoOverride => retratoOverride;
}

/// <summary>
/// Coordina la secuencia de introducción de una escena: espera una animación inicial (ej. partida del tren),
/// reproduce el primer bloque de diálogo, ejecuta el beat dramático (Luz Mala e invocación de enemigos),
/// reproduce el segundo bloque y finalmente libera el escenario mediante UnityEvents desacoplados.
/// </summary>
public class OrquestadorIntroEscena : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private OrquestadorDialogoJRPG orquestadorDialogo;
    [Tooltip("Animator opcional cuya transición al estado indicado habilita el inicio del diálogo.")]
    [SerializeField] private Animator animatorInicial;
    [SerializeField] private string nombreEstadoFinalizado = "Fin_izquierda";

    [Header("Configuración de Tiempos")]
    [SerializeField] private bool iniciarAlComenzar = true;
    [Tooltip("Tiempo máximo de espera de la animación inicial antes de continuar de forma segura.")]
    [SerializeField, Min(0f)] private float timeoutEsperaAnimacion = 5.5f;
    [Tooltip("Breve pausa tras finalizar la animación inicial antes de abrir el cuadro de diálogo.")]
    [SerializeField, Min(0f)] private float pausaPostAnimacion = 0.25f;
    [Tooltip("Pausa desde el cierre de la Parte 1 hasta la aparición de la Luz Mala.")]
    [SerializeField, Min(0f)] private float pausaAntesDeLuzMala = 0.3f;
    [Tooltip("Pausa desde la aparición de la Luz Mala hasta la invocación de enemigos.")]
    [SerializeField, Min(0f)] private float pausaAntesDeInvocarEnemigos = 1.0f;
    [Tooltip("Pausa desde la invocación de enemigos hasta que la Luz Mala comienza a desvanecerse.")]
    [SerializeField, Min(0f)] private float retardoDesaparicionLuzMala = 0.5f;
    [Tooltip("Duración del fade-out de la Luz Mala al retirarse tras invocar a los enemigos.")]
    [SerializeField, Min(0f)] private float duracionDesaparicionLuzMala = 0.7f;
    [Tooltip("Pausa total desde la invocación de enemigos hasta abrir la Parte 2.")]
    [SerializeField, Min(0f)] private float pausaAntesDeParte2 = 1.7f;

    [Header("Secuencias de Diálogo")]
    [SerializeField] private SecuenciaDialogo secuenciaParte1 = new SecuenciaDialogo();
    [SerializeField] private SecuenciaDialogo secuenciaParte2 = new SecuenciaDialogo();
    [Tooltip("Retratos que deben aparecer atenuados desde la primera línea de la Parte 2 (en orden de aparición).")]
    [SerializeField] private List<ParticipanteAtenuadoInicial> retratosAtenuadosParte2 = new List<ParticipanteAtenuadoInicial>();

    [Header("Beat Dramático (Slots Opcionales)")]
    [Tooltip("Objeto de la Luz Mala que permanece desactivado hasta el beat dramático.")]
    [SerializeField] private GameObject objetoLuzMala;
    [Tooltip("Enemigos que permanecen desactivados hasta ser invocados por la Luz Mala.")]
    [SerializeField] private List<GameObject> enemigosInvocados = new List<GameObject>();
    [Tooltip("Componentes (ej. IA de enemigos) que permanecen pausados durante la intro y se habilitan al comenzar el escenario.")]
    [SerializeField] private List<Behaviour> comportamientosPausadosHastaEscenario = new List<Behaviour>();

    [Header("Eventos")]
    [SerializeField] private UnityEvent alIniciarIntro = new UnityEvent();
    [SerializeField] private UnityEvent alAparecerLuzMala = new UnityEvent();
    [SerializeField] private UnityEvent alInvocarEnemigos = new UnityEvent();
    [SerializeField] private UnityEvent alDesaparecerLuzMala = new UnityEvent();
    [SerializeField] private UnityEvent alComenzarEscenario = new UnityEvent();

    [Header("Depuración")]
    [SerializeField] private bool debugMode = false;

    private Coroutine rutinaIntro;
    private bool dialogoEnCurso;
    private bool introFinalizada;

    private void Awake()
    {
        OcultarElementosBeatDramatico();
    }

    private void Start()
    {
        if (iniciarAlComenzar)
        {
            IniciarIntro();
        }
    }

    private void OnDisable()
    {
        DesuscribirDialogo();
        if (rutinaIntro != null)
        {
            StopCoroutine(rutinaIntro);
            rutinaIntro = null;
        }
    }

    /// <summary>
    /// Inicia la secuencia completa de introducción una sola vez.
    /// </summary>
    public void IniciarIntro()
    {
        if (rutinaIntro != null || introFinalizada)
        {
            return;
        }

        rutinaIntro = StartCoroutine(EjecutarSecuenciaIntro());
    }

    private IEnumerator EjecutarSecuenciaIntro()
    {
        alIniciarIntro?.Invoke();

        yield return EsperarAnimacionInicial();

        if (pausaPostAnimacion > 0f)
        {
            yield return new WaitForSeconds(pausaPostAnimacion);
        }

        // Parte 1 del diálogo
        yield return EjecutarBloqueDialogo(secuenciaParte1, null);

        // Beat dramático (total por defecto: 0.3 + 1.0 + 1.7 = 3.0 s)
        if (pausaAntesDeLuzMala > 0f)
        {
            yield return new WaitForSeconds(pausaAntesDeLuzMala);
        }

        if (objetoLuzMala != null)
        {
            objetoLuzMala.SetActive(true);
        }

        if (debugMode)
        {
            Debug.Log("[OrquestadorIntroEscena] Aparece la Luz Mala.", this);
        }

        alAparecerLuzMala?.Invoke();

        if (pausaAntesDeInvocarEnemigos > 0f)
        {
            yield return new WaitForSeconds(pausaAntesDeInvocarEnemigos);
        }

        ActivarEnemigosInvocados();

        if (debugMode)
        {
            Debug.Log("[OrquestadorIntroEscena] Enemigos invocados.", this);
        }

        alInvocarEnemigos?.Invoke();

        float tiempoUsadoEnDesaparicion = 0f;
        if (objetoLuzMala != null && objetoLuzMala.activeSelf)
        {
            if (retardoDesaparicionLuzMala > 0f)
            {
                yield return new WaitForSeconds(retardoDesaparicionLuzMala);
                tiempoUsadoEnDesaparicion += retardoDesaparicionLuzMala;
            }

            yield return DesvanecerYOcultarLuzMala();
            tiempoUsadoEnDesaparicion += duracionDesaparicionLuzMala;

            if (debugMode)
            {
                Debug.Log("[OrquestadorIntroEscena] Luz Mala desapareció tras invocar a los enemigos.", this);
            }

            alDesaparecerLuzMala?.Invoke();
        }

        float pausaRestante = pausaAntesDeParte2 - tiempoUsadoEnDesaparicion;
        if (pausaRestante > 0f)
        {
            yield return new WaitForSeconds(pausaRestante);
        }

        // Parte 2 del diálogo (con retratos atenuados precargados para mantener presencia y orden)
        yield return EjecutarBloqueDialogo(secuenciaParte2, retratosAtenuadosParte2);

        HabilitarComportamientosEscenario();

        introFinalizada = true;
        rutinaIntro = null;

        if (debugMode)
        {
            Debug.Log("[OrquestadorIntroEscena] Intro finalizada; comienza el escenario.", this);
        }

        alComenzarEscenario?.Invoke();
    }

    private IEnumerator EsperarAnimacionInicial()
    {
        if (animatorInicial == null || string.IsNullOrWhiteSpace(nombreEstadoFinalizado))
        {
            yield break;
        }

        float tiempoTranscurrido = 0f;
        int hashEstadoFinal = Animator.StringToHash(nombreEstadoFinalizado);

        while (tiempoTranscurrido < timeoutEsperaAnimacion)
        {
            if (animatorInicial == null)
            {
                yield break;
            }

            AnimatorStateInfo estado = animatorInicial.GetCurrentAnimatorStateInfo(0);
            if (estado.shortNameHash == hashEstadoFinal || estado.IsName(nombreEstadoFinalizado))
            {
                if (debugMode)
                {
                    Debug.Log($"[OrquestadorIntroEscena] Estado '{nombreEstadoFinalizado}' alcanzado en {tiempoTranscurrido:F2}s.", this);
                }

                yield break;
            }

            tiempoTranscurrido += Time.deltaTime;
            yield return null;
        }

        if (debugMode)
        {
            Debug.LogWarning($"[OrquestadorIntroEscena] Timeout ({timeoutEsperaAnimacion:F2}s) esperando estado '{nombreEstadoFinalizado}'. Continuando.", this);
        }
    }

    private IEnumerator EjecutarBloqueDialogo(
        SecuenciaDialogo secuencia,
        List<ParticipanteAtenuadoInicial> retratosAtenuados)
    {
        if (orquestadorDialogo == null || secuencia == null || secuencia.Intervenciones == null || secuencia.Intervenciones.Count == 0)
        {
            if (debugMode)
            {
                Debug.LogWarning("[OrquestadorIntroEscena] Bloque de diálogo omitido por falta de orquestador o intervenciones.", this);
            }

            yield break;
        }

        dialogoEnCurso = true;
        orquestadorDialogo.DialogoFinalizado += AlFinalizarBloqueDialogo;
        orquestadorDialogo.IniciarDialogo(secuencia);

        if (dialogoEnCurso)
        {
            PrecargarRetratosAtenuados(secuencia, retratosAtenuados);
        }

        while (dialogoEnCurso)
        {
            yield return null;
        }

        DesuscribirDialogo();
    }

    private void PrecargarRetratosAtenuados(
        SecuenciaDialogo secuencia,
        List<ParticipanteAtenuadoInicial> retratosAtenuados)
    {
        if (orquestadorDialogo == null || orquestadorDialogo.Vista == null || secuencia == null || retratosAtenuados == null || retratosAtenuados.Count == 0)
        {
            return;
        }

        VistaDialogoJRPG vista = orquestadorDialogo.Vista;
        for (int i = 0; i < retratosAtenuados.Count; i++)
        {
            ParticipanteAtenuadoInicial entrada = retratosAtenuados[i];
            if (entrada == null)
            {
                continue;
            }

            if (!secuencia.TryObtenerParticipante(entrada.IndiceParticipante, out ParticipanteDialogo participante))
            {
                continue;
            }

            Sprite sprite = entrada.RetratoOverride != null
                ? entrada.RetratoOverride
                : participante.ResolverRetrato();

            bool yaTieneSlot = vista.TryObtenerSlotParticipante(entrada.IndiceParticipante, out _);
            if (!yaTieneSlot)
            {
                vista.PrecargarRetratoAtenuado(
                    entrada.IndiceParticipante,
                    participante.ModoPresencia,
                    sprite,
                    participante.DebeVoltearEnDerecha());
            }
        }
    }

    private void AlFinalizarBloqueDialogo()
    {
        dialogoEnCurso = false;
    }

    private void DesuscribirDialogo()
    {
        if (orquestadorDialogo != null)
        {
            orquestadorDialogo.DialogoFinalizado -= AlFinalizarBloqueDialogo;
        }
    }

    private void OcultarElementosBeatDramatico()
    {
        if (objetoLuzMala != null)
        {
            objetoLuzMala.SetActive(false);
        }

        if (comportamientosPausadosHastaEscenario != null)
        {
            for (int i = 0; i < comportamientosPausadosHastaEscenario.Count; i++)
            {
                if (comportamientosPausadosHastaEscenario[i] != null)
                {
                    comportamientosPausadosHastaEscenario[i].enabled = false;
                }
            }
        }

        if (enemigosInvocados == null)
        {
            return;
        }

        for (int i = 0; i < enemigosInvocados.Count; i++)
        {
            if (enemigosInvocados[i] != null)
            {
                enemigosInvocados[i].SetActive(false);
            }
        }
    }

    private void HabilitarComportamientosEscenario()
    {
        if (comportamientosPausadosHastaEscenario == null)
        {
            return;
        }

        for (int i = 0; i < comportamientosPausadosHastaEscenario.Count; i++)
        {
            if (comportamientosPausadosHastaEscenario[i] != null)
            {
                comportamientosPausadosHastaEscenario[i].enabled = true;
            }
        }
    }

    private IEnumerator DesvanecerYOcultarLuzMala()
    {
        if (objetoLuzMala == null)
        {
            yield break;
        }

        SpriteRenderer sr = objetoLuzMala.GetComponent<SpriteRenderer>();
        if (sr == null || duracionDesaparicionLuzMala <= 0f)
        {
            objetoLuzMala.SetActive(false);
            yield break;
        }

        // Evita que un componente de fade-in siga sobrescribiendo el alpha en LateUpdate.
        Behaviour aparicion = objetoLuzMala.GetComponent("AparicionEspectro") as Behaviour;
        if (aparicion != null)
        {
            aparicion.enabled = false;
        }

        Color colorBase = sr.color;
        float alphaInicial = colorBase.a;
        float tiempo = 0f;

        while (tiempo < duracionDesaparicionLuzMala && sr != null && objetoLuzMala != null)
        {
            tiempo += Time.deltaTime;
            float alpha = Mathf.Lerp(alphaInicial, 0f, Mathf.Clamp01(tiempo / duracionDesaparicionLuzMala));
            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
            yield return null;
        }

        if (objetoLuzMala != null)
        {
            objetoLuzMala.SetActive(false);
        }

        if (sr != null)
        {
            Color c = sr.color;
            c.a = alphaInicial;
            sr.color = c;
        }
    }

    private void ActivarEnemigosInvocados()
    {
        if (enemigosInvocados == null)
        {
            return;
        }

        for (int i = 0; i < enemigosInvocados.Count; i++)
        {
            if (enemigosInvocados[i] != null)
            {
                enemigosInvocados[i].SetActive(true);
            }
        }
    }

    private void OnValidate()
    {
        if (orquestadorDialogo == null)
        {
            Debug.LogWarning("[OrquestadorIntroEscena] Falta asignar 'orquestadorDialogo'.", this);
        }
    }
}
