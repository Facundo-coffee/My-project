using UnityEngine;

/// <summary>
/// Identidad visual y narrativa reutilizable de un dialogador (ej. Juanchi, Gachi, Pachi).
/// </summary>
[CreateAssetMenu(fileName = "NuevoPerfilDialogador", menuName = "Juancito/Dialogo/Perfil Dialogador")]
public class PerfilDialogador : ScriptableObject
{
    [Header("Identidad")]
    [Tooltip("Nombre mostrado en el cuadro de diálogo.")]
    [SerializeField] private string nombreVisible;

    [Header("Retrato Close-Up")]
    [Tooltip("Sprite close-up pixel art por defecto cuando el personaje habla.")]
    [SerializeField] private Sprite retratoPorDefecto;

    [Tooltip("Si está activo, voltea horizontalmente el retrato cuando aparece del lado derecho.")]
    [SerializeField] private bool voltearEnDerecha = false;

    public string NombreVisible => nombreVisible;
    public Sprite RetratoPorDefecto => retratoPorDefecto;
    public bool VoltearEnDerecha => voltearEnDerecha;

    /// <summary>
    /// Inicializa valores en memoria para pruebas automatizadas o creación dinámica.
    /// </summary>
    public void ConfigurarEnRuntime(string nombre, Sprite retrato, bool voltearAlIrADerecha = false)
    {
        nombreVisible = nombre;
        retratoPorDefecto = retrato;
        voltearEnDerecha = voltearAlIrADerecha;
    }
}
