using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private string escenaMenu = "MainMenu";

    private bool juegoPausado;

    private void Update()
    {
        Keyboard teclado = Keyboard.current;

        if (teclado == null)
        {
            return;
        }

        if (teclado.pKey.wasPressedThisFrame || teclado.escapeKey.wasPressedThisFrame)
        {
            AlternarPausa();
        }

        if (teclado.f8Key.wasPressedThisFrame)
        {
            VolverAlMenuPrincipal();
        }
    }

    public void AlternarPausa()
    {
        juegoPausado = !juegoPausado;
        Time.timeScale = juegoPausado ? 0f : 1f;
    }

    public void VolverAlMenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMenu);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
