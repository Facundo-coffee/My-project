using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SaludJugador : MonoBehaviour, IDamageable
{
    [Header("Configuración de Salud")]
    public float vidaMaxima = 100f;
    public float vidaActual;
    public Slider barraDeVida;

    [Header("Configuración de UI")]
    public GameObject textoGameOver; // Arrastra tu texto de UI aquí desde la jerarquía

    [Header("Cooldown y Sacudida al recibir daño")]
    [Tooltip("Tiempo mínimo entre daños consecutivos")]
    public float cooldownRecibirDano = 0.5f;
    [Tooltip("Duración de la sacudida cuando recibe daño")]
    public float duracionSacudida = 0.12f;
    [Tooltip("Fuerza máxima del desplazamiento de la sacudida")]
    public float fuerzaSacudida = 0.08f;

    [Header("Revivir")]
    public bool revivirAutomaticamente = true;
    [Tooltip("Duración de la invulnerabilidad después de revivir")]
    public float duracionInvulnerabilidadRevivir = 2f;
    [Tooltip("Intervalo entre cambios de transparencia al revivir")]
    public float intervaloTitileoRevivir = 0.1f;
    [Tooltip("Alpha mínimo durante el titileo de revivir")]
    [Range(0f, 1f)]
    public float alfaTitileoRevivir = 0.25f;

    private float tiempoUltimoDano = -100f;
    private SpriteRenderer spriteRenderer;
    private Movimiento2D movimiento;
    private Coroutine corutinaRevivir;
    private Coroutine corutinaSacudida;
    private Vector3 posicionOriginalSacudida;
    private bool invulnerable;

    public bool EstaInvulnerable => invulnerable;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        movimiento = GetComponent<Movimiento2D>();
    }


    void Start()
    {
        if (barraDeVida != null)
        {
            barraDeVida.maxValue = vidaMaxima;
            barraDeVida.value = vidaActual;
        }

        // Asegurarse de que el texto esté oculto al inicio
        if (textoGameOver != null)
        {
            textoGameOver.SetActive(false);
        }
    }

    public void RecibirDano(float cantidad)
    {
        if (invulnerable || vidaActual <= 0f) return;

        // Aplicar cooldown para evitar recibir daño demasiado frecuentemente
        if (Time.time - tiempoUltimoDano < cooldownRecibirDano) return;
        tiempoUltimoDano = Time.time;

        // Iniciar sacudida visual
        posicionOriginalSacudida = transform.localPosition;
        corutinaSacudida = StartCoroutine(SacudirJugador(duracionSacudida, fuerzaSacudida));

        vidaActual -= cantidad;
        vidaActual = Mathf.Clamp(vidaActual, 0, vidaMaxima);

        if (barraDeVida != null)
        {
            barraDeVida.value = vidaActual;
        }

        if (vidaActual <= 0)
        {
            Morir();
        }
    }

    public void RevivirEnLugar()
    {
        if (corutinaSacudida != null)
        {
            StopCoroutine(corutinaSacudida);
            corutinaSacudida = null;
            transform.localPosition = posicionOriginalSacudida;
        }

        if (corutinaRevivir != null)
        {
            StopCoroutine(corutinaRevivir);
        }

        vidaActual = vidaMaxima;
        if (barraDeVida != null)
        {
            barraDeVida.maxValue = vidaMaxima;
            barraDeVida.value = vidaActual;
        }

        if (textoGameOver != null)
        {
            textoGameOver.SetActive(false);
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = true;
        }

        if (movimiento != null)
        {
            movimiento.enabled = true;
        }

        invulnerable = true;
        corutinaRevivir = StartCoroutine(AnimarRevivir());
    }

    // Método público para curar al jugador
    public void Curar(float cantidad)
    {
        vidaActual += cantidad;
        vidaActual = Mathf.Clamp(vidaActual, 0, vidaMaxima);

        if (barraDeVida != null)
        {
            barraDeVida.value = vidaActual;
        }
    }

    // Sacudida simple del transform local para dar feedback al recibir daño
    private IEnumerator SacudirJugador(float duracion, float fuerza)
    {
        float tiempoPasado = 0f;
        Color colorOriginal = spriteRenderer != null ? spriteRenderer.color : Color.white;
        Color colorDano = colorOriginal;
        colorDano.r = 1f;
        colorDano.g = 0f;
        colorDano.b = 0f;

        // Cambiar a rojo mientras sacude
        if (spriteRenderer != null) spriteRenderer.color = colorDano;

        while (tiempoPasado < duracion)
        {
            float offsetX = Random.Range(-1f, 1f) * fuerza;
            float offsetY = Random.Range(-1f, 1f) * (fuerza * 0.6f);
            transform.localPosition = posicionOriginalSacudida + new Vector3(offsetX, offsetY, 0f);

            tiempoPasado += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = posicionOriginalSacudida;

        // Restaurar color original
        if (spriteRenderer != null) spriteRenderer.color = colorOriginal;
        corutinaSacudida = null;
    }

    private void Morir()
    {
        Debug.Log("¡Juancito ha muerto!");

        // Muestra el texto "Te moriste"
        if (textoGameOver != null)
        {
            textoGameOver.SetActive(true);
        }

        if (revivirAutomaticamente)
        {
            RevivirEnLugar();
            return;
        }

        // Desactiva el Sprite y los controles para que no siga moviéndose,
        // sin destruir el objeto completo para evitar errores de referencias
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }
        
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (movimiento != null) movimiento.enabled = false;
    }

    private IEnumerator AnimarRevivir()
    {
        float duracion = Mathf.Max(0f, duracionInvulnerabilidadRevivir);
        float intervalo = Mathf.Max(0.02f, intervaloTitileoRevivir);

        if (spriteRenderer == null || duracion <= 0f)
        {
            invulnerable = false;
            corutinaRevivir = null;
            yield break;
        }

        Color color = spriteRenderer.color;
        float alphaOriginal = color.a;
        float alphaTitileo = Mathf.Clamp01(alfaTitileoRevivir);
        float tiempoPasado = 0f;
        bool transparente = true;

        while (tiempoPasado < duracion)
        {
            color.a = transparente ? alphaTitileo : alphaOriginal;
            spriteRenderer.color = color;
            transparente = !transparente;

            float espera = Mathf.Min(intervalo, duracion - tiempoPasado);
            yield return new WaitForSeconds(espera);
            tiempoPasado += espera;
        }

        color.a = alphaOriginal;
        spriteRenderer.color = color;
        invulnerable = false;
        corutinaRevivir = null;
    }
}