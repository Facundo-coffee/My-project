#if UNITY_EDITOR
using System.Collections;
using UnityEngine;

// Solo prueba lógica: no valida grafos, prefabs ni escenas de juego.
public class ValidadorEspectroPlayMode : MonoBehaviour
{
    private const float TiempoMaximoPorValidador = 60f;
    private GameObject validadorActivo;

    private IEnumerator Start()
    {
        yield return Ejecutar<ValidadorAtaqueMeleePlayMode>("ValidadorAtaqueMeleePlayMode");
        yield return Ejecutar<ValidadorAparicionEspectroPlayMode>("ValidadorAparicionEspectroPlayMode");
        yield return Ejecutar<ValidadorDistanciaEspectroPlayMode>("ValidadorDistanciaEspectroPlayMode");

        // La destrucción no demuestra éxito: revisar los resultados individuales en consola.
        Debug.Log("[Espectro] Validadores finalizados; revisar resultados individuales. Los nodos no validan grafo, selector ni guardas.");
    }

    private IEnumerator Ejecutar<T>(string nombre) where T : MonoBehaviour
    {
        validadorActivo = new GameObject(nombre);
        validadorActivo.AddComponent<T>();
        float limite = Time.realtimeSinceStartup + TiempoMaximoPorValidador;
        while (validadorActivo != null && Time.realtimeSinceStartup < limite)
            yield return null;

        if (validadorActivo != null)
        {
            Debug.LogError($"[Espectro] {nombre} excedió {TiempoMaximoPorValidador} segundos.");
            Destroy(validadorActivo);
            yield return null;
        }

        validadorActivo = null;
    }

    private void OnDestroy()
    {
        if (validadorActivo != null)
            Destroy(validadorActivo);
    }
}
#endif
