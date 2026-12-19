using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Estados posibles del flujo de reproducción de un diálogo JRPG.
/// </summary>
public enum EstadoDialogo
{
    Inactivo = 0,
    Escribiendo = 1,
    EsperandoAvance = 2
}

/// <summary>
/// Orquesta secuencias de diálogo estilo JRPG con N dialogadores, múltiples retratos simultáneos,
/// encendido/apagado de GameObjects por turno y avance en dos tiempos.
/// </summary>
public class OrquestadorDialogoJRPG : MonoBehaviour
{
    [Header("Dependencias UI")]
    [SerializeField] private VistaDialogoJRPG vista;

    [Header("Configuración Inicial")]
    [Tooltip("Si está activo, inicia automáticamente la secuencia por defecto al arrancar la escena.")]
    [SerializeField] private bool iniciarAlComenzar = false;
    [SerializeField] private SecuenciaDialogo secuenciaPorDefecto = new SecuenciaDialogo();

    [Header("Eventos")]
    [SerializeField] private UnityEvent alIniciarDialogo = new UnityEvent();
    [SerializeField] private UnityEvent alFinalizarDialogo = new UnityEvent();

    [Header("Depuración")]
    [Tooltip("Muestra trazas de estado y advertencias de configuración en la consola.")]
    [SerializeField] private bool debugMode = false;

    private InputSystem_Actions inputActions;
    private EstadoDialogo estadoActual = EstadoDialogo.Inactivo;
    private SecuenciaDialogo secuenciaActual;
    private int indiceIntervencionActual = -1;
    private int totalCaracteresLinea;
    private float caracteresMostrados;
    private int frameInicioDialogo = -1;
    private GameObject objetoTurnoActivo;

    public bool EstaActivo => estadoActual != EstadoDialogo.Inactivo;
    public EstadoDialogo EstadoActual => estadoActual;
    public int IndiceIntervencionActual => indiceIntervencionActual;
    public VistaDialogoJRPG Vista => vista;

    public event Action DialogoIniciado;
    public event Action<int> IntervencionMostrada;
    public event Action DialogoFinalizado;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions?.UI.Enable();
    }

    private void Start()
    {
        if (iniciarAlComenzar)
        {
            IniciarDialogo();
        }
        else if (estadoActual == EstadoDialogo.Inactivo && vista != null)
        {
            vista.OcultarVista();
        }
    }

    private void OnDisable()
    {
        inputActions?.UI.Disable();
        ApagarObjetoTurnoActivo();
    }

    private void OnDestroy()
    {
        ApagarObjetoTurnoActivo();
        inputActions?.Dispose();
    }

    private void Update()
    {
        if (estadoActual == EstadoDialogo.Inactivo)
        {
            return;
        }

        if (Time.frameCount != frameInicioDialogo && HayInputAvanceEnEsteFrame())
        {
            ProcesarAvance();
            return;
        }

        if (estadoActual != EstadoDialogo.Escribiendo || secuenciaActual == null || vista == null)
        {
            return;
        }

        caracteresMostrados += secuenciaActual.CaracteresPorSegundo * Time.deltaTime;
        int visibles = Mathf.Min(Mathf.FloorToInt(caracteresMostrados), totalCaracteresLinea);
        vista.EstablecerCaracteresVisibles(visibles);

        if (visibles >= totalCaracteresLinea)
        {
            CompletarEscritura();
        }
    }

    /// <summary>
    /// Inicia la secuencia asignada en el Inspector.
    /// </summary>
    public void IniciarDialogo()
    {
        IniciarDialogo(secuenciaPorDefecto);
    }

    /// <summary>
    /// Inicia una secuencia específica limpiando cualquier estado previo de conversaciones anteriores.
    /// </summary>
    public void IniciarDialogo(SecuenciaDialogo secuencia)
    {
        if (estadoActual != EstadoDialogo.Inactivo)
        {
            LimpiarEstadoVisualYObjetos();
        }

        if (secuencia == null || secuencia.Intervenciones == null || secuencia.Intervenciones.Count == 0 || vista == null)
        {
            if (debugMode)
            {
                Debug.LogWarning("[OrquestadorDialogoJRPG] Secuencia vacía/nula o vista faltante; finalizando de forma segura.", this);
            }

            FinalizarDialogo();
            return;
        }

        secuenciaActual = secuencia;
        indiceIntervencionActual = -1;
        frameInicioDialogo = Time.frameCount;

        ApagarObjetosDeParticipantes(secuenciaActual);
        vista.LimpiarRetratos();
        vista.MostrarVista();

        estadoActual = EstadoDialogo.Escribiendo;
        alIniciarDialogo?.Invoke();
        DialogoIniciado?.Invoke();

        MostrarIntervencion(0);
    }

    /// <summary>
    /// Ejecuta el avance estándar JRPG en 2 tiempos: completa la línea si está escribiendo o avanza si terminó.
    /// </summary>
    public void ProcesarAvance()
    {
        if (estadoActual == EstadoDialogo.Inactivo)
        {
            return;
        }

        if (estadoActual == EstadoDialogo.Escribiendo)
        {
            if (secuenciaActual != null && secuenciaActual.PermitirCompletadoRapido)
            {
                CompletarEscritura();
            }

            return;
        }

        if (secuenciaActual == null || secuenciaActual.Intervenciones == null)
        {
            FinalizarDialogo();
            return;
        }

        int siguienteIndice = indiceIntervencionActual + 1;
        if (siguienteIndice >= secuenciaActual.Intervenciones.Count)
        {
            FinalizarDialogo();
            return;
        }

        MostrarIntervencion(siguienteIndice);
    }

    /// <summary>
    /// Cancela la conversación actual y limpia UI, retratos y objetos de turno sin errores.
    /// </summary>
    public void CancelarYLimpiar()
    {
        secuenciaActual = null;
        indiceIntervencionActual = -1;
        estadoActual = EstadoDialogo.Inactivo;
        LimpiarEstadoVisualYObjetos();
    }

    private bool HayInputAvanceEnEsteFrame()
    {
        if (inputActions == null)
        {
            return false;
        }

        return inputActions.UI.Submit.WasPressedThisFrame() ||
               inputActions.UI.Click.WasPressedThisFrame();
    }

    private void MostrarIntervencion(int indice)
    {
        if (secuenciaActual == null || secuenciaActual.Intervenciones == null || indice < 0 || indice >= secuenciaActual.Intervenciones.Count)
        {
            FinalizarDialogo();
            return;
        }

        indiceIntervencionActual = indice;
        IntervencionDialogo intervencion = secuenciaActual.Intervenciones[indice] ?? new IntervencionDialogo();

        ParticipanteDialogo participante = null;
        bool tieneParticipante = secuenciaActual.TryObtenerParticipante(intervencion.IndiceParticipante, out participante);

        ModoPresenciaDialogador modo = tieneParticipante ? participante.ModoPresencia : ModoPresenciaDialogador.Narrador;
        string nombre = tieneParticipante ? participante.ResolverNombre() : string.Empty;
        GameObject objetoTurnoSolicitado = (tieneParticipante && modo == ModoPresenciaDialogador.GameObjectTurno)
            ? participante.ObjetoTurno
            : null;
        Sprite spriteResuelto = intervencion.RetratoOverride != null
            ? intervencion.RetratoOverride
            : (tieneParticipante ? participante.ResolverRetrato() : null);
        bool voltearEnDerecha = tieneParticipante && participante.DebeVoltearEnDerecha();

        ActualizarObjetoTurno(objetoTurnoSolicitado);

        if (vista != null)
        {
            vista.ActualizarNombre(nombre);
            vista.ActualizarRetratosTurno(intervencion.IndiceParticipante, modo, spriteResuelto, voltearEnDerecha);
            vista.MostrarIndicadorContinuar(false);
            totalCaracteresLinea = vista.PrepararTexto(intervencion.Texto);
        }
        else
        {
            totalCaracteresLinea = 0;
        }

        caracteresMostrados = 0f;

        if (debugMode)
        {
            Debug.Log($"[OrquestadorDialogoJRPG] Turno {indice} | Modo: {modo} | Hablante: '{nombre}'", this);
        }

        if (totalCaracteresLinea <= 0)
        {
            CompletarEscritura();
        }
        else
        {
            estadoActual = EstadoDialogo.Escribiendo;
        }

        IntervencionMostrada?.Invoke(indice);
    }

    private void CompletarEscritura()
    {
        if (vista != null)
        {
            vista.EstablecerCaracteresVisibles(totalCaracteresLinea);
            vista.MostrarIndicadorContinuar(true);
        }

        estadoActual = EstadoDialogo.EsperandoAvance;
    }

    private void FinalizarDialogo()
    {
        secuenciaActual = null;
        indiceIntervencionActual = -1;
        estadoActual = EstadoDialogo.Inactivo;

        LimpiarEstadoVisualYObjetos();

        if (debugMode)
        {
            Debug.Log("[OrquestadorDialogoJRPG] Diálogo finalizado.", this);
        }

        alFinalizarDialogo?.Invoke();
        DialogoFinalizado?.Invoke();
    }

    private void LimpiarEstadoVisualYObjetos()
    {
        ApagarObjetoTurnoActivo();

        if (vista != null)
        {
            vista.LimpiarRetratos();
            vista.OcultarVista();
        }
    }

    private void ApagarObjetosDeParticipantes(SecuenciaDialogo secuencia)
    {
        if (secuencia == null || secuencia.Participantes == null)
        {
            return;
        }

        for (int i = 0; i < secuencia.Participantes.Count; i++)
        {
            ParticipanteDialogo participante = secuencia.Participantes[i];
            if (participante != null && participante.ModoPresencia == ModoPresenciaDialogador.GameObjectTurno && participante.ObjetoTurno != null)
            {
                participante.ObjetoTurno.SetActive(false);
            }
        }

        objetoTurnoActivo = null;
    }

    private void ActualizarObjetoTurno(GameObject nuevoObjeto)
    {
        if (objetoTurnoActivo != null && objetoTurnoActivo != nuevoObjeto)
        {
            objetoTurnoActivo.SetActive(false);
        }

        if (nuevoObjeto != null && !nuevoObjeto.activeSelf)
        {
            nuevoObjeto.SetActive(true);
        }

        objetoTurnoActivo = nuevoObjeto;
    }

    private void ApagarObjetoTurnoActivo()
    {
        if (objetoTurnoActivo != null)
        {
            objetoTurnoActivo.SetActive(false);
            objetoTurnoActivo = null;
        }
    }

    private void OnValidate()
    {
        if (vista == null)
        {
            Debug.LogWarning("[OrquestadorDialogoJRPG] Falta asignar 'vista'.", this);
        }
    }
}
