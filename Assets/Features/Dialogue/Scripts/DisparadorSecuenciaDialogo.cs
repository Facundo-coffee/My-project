using UnityEngine;

/// <summary>
/// Disparador reutilizable para lanzar una secuencia de diálogo en un orquestador existente.
/// </summary>
public class DisparadorSecuenciaDialogo : MonoBehaviour
{
    [Header("Destino y Secuencia")]
    [SerializeField] private OrquestadorDialogoJRPG orquestador;
    [SerializeField] private SecuenciaDialogo secuencia = new SecuenciaDialogo();

    [Header("Activación")]
    [Tooltip("Si está activo, dispara esta secuencia automáticamente en Start().")]
    [SerializeField] private bool dispararAlIniciar = false;

    public OrquestadorDialogoJRPG Orquestador => orquestador;
    public SecuenciaDialogo Secuencia => secuencia;

    private void Start()
    {
        if (dispararAlIniciar)
        {
            Disparar();
        }
    }

    /// <summary>
    /// Inicia la secuencia configurada en el orquestador asignado.
    /// </summary>
    public void Disparar()
    {
        if (orquestador == null)
        {
            Debug.LogWarning("[DisparadorSecuenciaDialogo] No hay un OrquestadorDialogoJRPG asignado.", this);
            return;
        }

        orquestador.IniciarDialogo(secuencia);
    }

    /// <summary>
    /// Configura referencias desde código o validadores.
    /// </summary>
    public void Configurar(OrquestadorDialogoJRPG destino, SecuenciaDialogo nuevaSecuencia)
    {
        orquestador = destino;
        secuencia = nuevaSecuencia;
    }
}
