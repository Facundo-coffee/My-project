using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class AparicionEspectro : MonoBehaviour
{
    [Header("Aparición")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField, Min(0f)] private float duracion = 0.4f;
    [SerializeField] private AudioClip sonidoAparicion;

    private SpriteRenderer rendererRegistrado;
    private float alphaObjetivo;
    private float alphaActual;
    private bool protegerAlpha;
    private Coroutine rutina;

    private void OnEnable()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer != null)
        {
            // Conservar el alpha original incluso si la activación anterior se canceló.
            if (rendererRegistrado != spriteRenderer)
            {
                rendererRegistrado = spriteRenderer;
                alphaObjetivo = spriteRenderer.color.a;
            }

            alphaActual = duracion <= 0f ? alphaObjetivo : 0f;
            protegerAlpha = true;
            AplicarAlpha();
            Coroutine iniciada = StartCoroutine(Aparecer());
            // Con duración cero puede haber terminado antes de devolver la referencia.
            if (protegerAlpha) rutina = iniciada;
        }

        if (sonidoAparicion != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(sonidoAparicion);
        }
    }

    private IEnumerator Aparecer()
    {
        float tiempo = 0f;
        while (tiempo < duracion && spriteRenderer != null)
        {
            yield return null;
            tiempo += Time.deltaTime;
            alphaActual = Mathf.Lerp(0f, alphaObjetivo, tiempo / duracion);
        }

        alphaActual = alphaObjetivo;
        AplicarAlpha();
        protegerAlpha = false;
        rutina = null;
    }

    private void LateUpdate()
    {
        // Solo sustituir alpha; el RGB, incluido el flash, pertenece a su dueño.
        if (protegerAlpha)
        {
            AplicarAlpha();
        }
    }

    private void AplicarAlpha()
    {
        if (spriteRenderer == null) return;
        Color color = spriteRenderer.color;
        color.a = alphaActual;
        spriteRenderer.color = color;
    }

    private void OnDisable()
    {
        if (rutina != null)
        {
            StopCoroutine(rutina);
            rutina = null;
        }

        protegerAlpha = false;
        // No restaurar alpha: SaludEnemigo desactiva este componente al morir.
    }
}
