#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// En Play Mode: Herramientas > Validar aparición de espectro.
// No necesita escena de prueba, sprite, clip ni NUnit.
public class ValidadorAparicionEspectroPlayMode : MonoBehaviour
{
    private readonly List<Object> creados = new List<Object>();
    private int ejecutados;
    private int pasados;
    private int erroresCaso;

    [MenuItem("Herramientas/Validar aparición de espectro")]
    private static void Iniciar()
    {
        if (!EditorApplication.isPlaying)
        {
            Debug.LogWarning("[AparicionEspectro] Entrar en Play Mode antes de ejecutar el validador.");
            return;
        }

        new GameObject("ValidadorAparicionEspectroPlayMode")
            .AddComponent<ValidadorAparicionEspectroPlayMode>();
    }

    private IEnumerator Start()
    {
        yield return Caso("Fade, RGB, referencias y actividad", FadeYReferencias);
        yield return Caso("Cancelación y reactivación", CancelacionYReactivacion);
        yield return Caso("Duración cero", DuracionCero);
        yield return Caso("Renderer automático y duración predeterminada", RendererAutomatico);
        yield return Caso("Sin SpriteRenderer ni clip", SinRenderer);
        if (AudioManager.Instance == null)
        {
            yield return Caso("Clip sin AudioManager", ClipSinAudioManager);
        }
        else
        {
            Debug.Log("[AparicionEspectro] SKIP clip sin AudioManager: ya existe uno en la escena.");
        }
        yield return Caso("Flash de SaludEnemigo durante aparición", FlashDuranteFade);
        yield return Caso("Flash termina antes que la aparición", FlashTerminaDuranteFade);
        yield return Caso("Desactivación por muerte", MuerteDuranteFade);
        yield return Caso("Enemigo normal con alpha 1", () => EnemigoNormal(1f));
        yield return Caso("Enemigo normal con alpha personalizado", () => EnemigoNormal(0.45f));
        yield return Caso("Daño y muerte sin SpriteRenderer", SaludSinRenderer);
        yield return Caso("Muerte instantánea con y sin SpriteRenderer", MuerteInstantanea);

        Debug.Log($"[AparicionEspectro] RESULTADO: {pasados}/{ejecutados} casos PASS.");
        Destroy(gameObject);
    }

    private IEnumerator Caso(string nombre, Func<IEnumerator> prueba)
    {
        bool paso = false;
        IEnumerator iterador = null;
        erroresCaso = 0;
        Application.logMessageReceived += RegistrarError;
        try
        {
            iterador = prueba();
        }
        catch (Exception excepcion)
        {
            Debug.LogException(excepcion, this);
        }

        while (iterador != null)
        {
            bool siguiente;
            try
            {
                siguiente = iterador.MoveNext();
            }
            catch (Exception excepcion)
            {
                Debug.LogException(excepcion, this);
                break;
            }

            if (!siguiente) break;
            if (iterador.Current is bool resultado)
            {
                paso = resultado;
            }
            else
            {
                yield return iterador.Current;
            }
        }

        Application.logMessageReceived -= RegistrarError;
        LimpiarObjetos();
        ejecutados++;
        if (paso && erroresCaso == 0)
        {
            pasados++;
            Debug.Log($"[AparicionEspectro] PASS {nombre}");
        }
        else
        {
            Debug.LogError($"[AparicionEspectro] FAIL {nombre}", this);
        }
        yield return null;
    }

    private void RegistrarError(string mensaje, string traza, LogType tipo)
    {
        if (tipo == LogType.Error || tipo == LogType.Exception || tipo == LogType.Assert)
        {
            erroresCaso++;
        }
    }

    private void OnDisable()
    {
        Application.logMessageReceived -= RegistrarError;
        LimpiarObjetos();
    }

    private void LimpiarObjetos()
    {
        foreach (Object creado in creados)
        {
            if (creado != null) Destroy(creado);
        }
        creados.Clear();
    }

    private IEnumerator FadeYReferencias()
    {
        GameObject go = CrearObjeto("Fade");
        SpriteRenderer sprite = go.AddComponent<SpriteRenderer>();
        Color inicial = new Color(0.2f, 0.4f, 0.6f, 0.7f);
        sprite.color = inicial;
        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        AudioSource otroBehaviour = go.AddComponent<AudioSource>();
        otroBehaviour.playOnAwake = false;
        AparicionEspectro aparicion = go.AddComponent<AparicionEspectro>();
        Configurar(aparicion, sprite, 1.2f);

        go.SetActive(true);
        bool inicio = Cerca(sprite.color.a, 0f) && IgualRGB(sprite.color, inicial);
        yield return new WaitForSeconds(0.45f);
        yield return new WaitForEndOfFrame();
        float medio = sprite.color.a;
        bool intermedio = medio > 0f && medio < inicial.a && IgualRGB(sprite.color, inicial);

        // El helper debe respetar cambios RGB ajenos mientras controla alpha.
        Color nuevo = new Color(0.7f, 0.3f, 0.1f, medio);
        sprite.color = nuevo;
        yield return new WaitForSeconds(1.1f);
        yield return new WaitForEndOfFrame();
        bool final = Cerca(sprite.color.a, inicial.a) && IgualRGB(sprite.color, nuevo);
        bool referencias = Campo(aparicion, "spriteRenderer").GetValue(aparicion) == sprite
            && go.activeSelf && sprite.enabled && collider.enabled && otroBehaviour.enabled;
        yield return inicio && intermedio && final && referencias;
    }

    private IEnumerator CancelacionYReactivacion()
    {
        GameObject go = CrearObjeto("Reactivacion");
        SpriteRenderer sprite = go.AddComponent<SpriteRenderer>();
        Color inicial = new Color(0.3f, 0.5f, 0.8f, 0.8f);
        sprite.color = inicial;
        AparicionEspectro aparicion = go.AddComponent<AparicionEspectro>();
        Configurar(aparicion, sprite, 1.2f);
        go.SetActive(true);

        yield return new WaitForSeconds(0.3f);
        yield return new WaitForEndOfFrame();
        float antes = sprite.color.a;
        aparicion.enabled = false;
        bool sinRestaurar = Cerca(sprite.color.a, antes);
        yield return new WaitForSeconds(0.2f);
        bool detenido = Cerca(sprite.color.a, antes);

        aparicion.enabled = true;
        bool reinicio = Cerca(sprite.color.a, 0f);
        yield return new WaitForSeconds(0.25f);
        yield return new WaitForEndOfFrame();
        float segundo = sprite.color.a;
        bool unaRutina = segundo > 0f && segundo < 0.45f;
        // La rutina cancelada ya habría terminado aquí; la nueva todavía no.
        yield return new WaitForSeconds(0.5f);
        yield return new WaitForEndOfFrame();
        float tercero = sprite.color.a;
        bool sinFinalPrematuro = tercero > segundo && tercero < inicial.a - 0.05f;
        go.SetActive(false);
        bool sinRestaurarAlDesactivarObjeto = Cerca(sprite.color.a, tercero);
        go.SetActive(true);
        bool reinicioObjeto = Cerca(sprite.color.a, 0f);
        yield return new WaitForSeconds(1.45f);
        yield return new WaitForEndOfFrame();
        bool final = Cerca(sprite.color.a, inicial.a) && IgualRGB(sprite.color, inicial);
        yield return antes > 0f && sinRestaurar && detenido && reinicio && unaRutina && sinFinalPrematuro
            && sinRestaurarAlDesactivarObjeto && reinicioObjeto && final;
    }

    private IEnumerator DuracionCero()
    {
        GameObject go = CrearObjeto("DuracionCero");
        SpriteRenderer sprite = go.AddComponent<SpriteRenderer>();
        sprite.color = new Color(0.2f, 0.3f, 0.4f, 0.6f);
        AparicionEspectro aparicion = go.AddComponent<AparicionEspectro>();
        Configurar(aparicion, sprite, 0f);
        go.SetActive(true);
        bool inmediato = Cerca(sprite.color.a, 0.6f);
        yield return null;
        yield return inmediato && Cerca(sprite.color.a, 0.6f);
    }

    private IEnumerator RendererAutomatico()
    {
        GameObject go = CrearObjeto("RendererAutomatico");
        SpriteRenderer sprite = go.AddComponent<SpriteRenderer>();
        sprite.color = new Color(0.4f, 0.5f, 0.6f, 0.9f);
        AparicionEspectro aparicion = go.AddComponent<AparicionEspectro>();
        bool duracionPredeterminada = Cerca((float)Campo(aparicion, "duracion").GetValue(aparicion), 0.4f);
        go.SetActive(true);
        bool encontrado = Campo(aparicion, "spriteRenderer").GetValue(aparicion) == sprite
            && Cerca(sprite.color.a, 0f);
        yield return new WaitForSeconds(0.6f);
        yield return new WaitForEndOfFrame();
        yield return duracionPredeterminada && encontrado && Cerca(sprite.color.a, 0.9f);
    }

    private IEnumerator SinRenderer()
    {
        GameObject go = CrearObjeto("SinRenderer");
        AparicionEspectro aparicion = go.AddComponent<AparicionEspectro>();
        go.SetActive(true);
        yield return null;
        bool activo = aparicion.enabled && go.activeSelf && go.GetComponent<SpriteRenderer>() == null;
        go.SetActive(false);
        go.SetActive(true);
        yield return null;
        yield return activo && aparicion.enabled;
    }

    private IEnumerator ClipSinAudioManager()
    {
        GameObject go = CrearObjeto("SinAudioManager");
        AudioClip clip = AudioClip.Create("ClipTemporal", 128, 1, 44100, false);
        creados.Add(clip);
        AparicionEspectro aparicion = go.AddComponent<AparicionEspectro>();
        Campo(aparicion, "sonidoAparicion").SetValue(aparicion, clip);
        go.SetActive(true);
        yield return null;
        yield return AudioManager.Instance == null && aparicion.enabled;
    }

    private IEnumerator FlashDuranteFade()
    {
        GameObject go = CrearObjeto("Flash");
        SpriteRenderer sprite = go.AddComponent<SpriteRenderer>();
        Color inicial = new Color(0.2f, 0.4f, 0.6f, 0.8f);
        sprite.color = inicial;
        SaludEnemigo salud = go.AddComponent<SaludEnemigo>();
        salud.duracionTambaleo = 1.1f;
        salud.fuerzaTambaleo = 0f;
        AparicionEspectro aparicion = go.AddComponent<AparicionEspectro>();
        Configurar(aparicion, sprite, 1.2f);
        go.SetActive(true);

        yield return new WaitForSeconds(0.65f);
        yield return new WaitForEndOfFrame();
        float alphaAntes = sprite.color.a;
        salud.RecibirDano(1f);
        bool flashSinRevelar = IgualRGB(sprite.color, Color.red) && Cerca(sprite.color.a, alphaAntes)
            && alphaAntes > 0f && alphaAntes < inicial.a && Cerca(salud.vidaActual, salud.vidaMaxima - 1f);

        // La aparición termina antes del flash y deja libre el alpha.
        yield return new WaitForSeconds(0.7f);
        yield return new WaitForEndOfFrame();
        bool flashTrasAparicion = Cerca(sprite.color.a, inicial.a) && IgualRGB(sprite.color, Color.red);
        Color modificado = sprite.color;
        modificado.a = 0.35f;
        sprite.color = modificado;
        yield return new WaitForSeconds(0.55f);
        yield return new WaitForEndOfFrame();
        bool sinAlphaObsoleto = Cerca(sprite.color.a, 0.35f) && IgualRGB(sprite.color, inicial);
        yield return flashSinRevelar && flashTrasAparicion && sinAlphaObsoleto
            && aparicion.enabled && !salud.EstaMuerto;
    }

    private IEnumerator FlashTerminaDuranteFade()
    {
        GameObject go = CrearObjeto("FlashTerminaDuranteFade");
        SpriteRenderer sprite = go.AddComponent<SpriteRenderer>();
        Color inicial = new Color(0.2f, 0.4f, 0.6f, 0.8f);
        sprite.color = inicial;
        SaludEnemigo salud = go.AddComponent<SaludEnemigo>();
        salud.duracionTambaleo = 0.2f;
        salud.fuerzaTambaleo = 0f;
        AparicionEspectro aparicion = go.AddComponent<AparicionEspectro>();
        Configurar(aparicion, sprite, 1.5f);
        go.SetActive(true);
        yield return new WaitForSeconds(0.35f);
        yield return new WaitForEndOfFrame();
        float alphaAntes = sprite.color.a;
        salud.RecibirDano(1f);
        bool conservado = Cerca(sprite.color.a, alphaAntes) && IgualRGB(sprite.color, Color.red);
        yield return new WaitForSeconds(0.35f);
        yield return new WaitForEndOfFrame();
        float alphaDespues = sprite.color.a;
        bool continuaFade = alphaDespues > alphaAntes && alphaDespues < inicial.a
            && IgualRGB(sprite.color, inicial);
        yield return new WaitForSeconds(1f);
        yield return new WaitForEndOfFrame();
        yield return conservado && continuaFade && Cerca(sprite.color.a, inicial.a)
            && IgualRGB(sprite.color, inicial);
    }

    private IEnumerator MuerteDuranteFade()
    {
        GameObject go = CrearObjeto("Muerte");
        SpriteRenderer sprite = go.AddComponent<SpriteRenderer>();
        Color inicial = new Color(0.2f, 0.4f, 0.6f, 0.8f);
        sprite.color = inicial;
        Vector3 posicionInicial = new Vector3(2f, 3f, 0f);
        go.transform.localPosition = posicionInicial;
        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        Rigidbody2D cuerpo = go.AddComponent<Rigidbody2D>();
        cuerpo.gravityScale = 0f;
        AudioSource otroBehaviour = go.AddComponent<AudioSource>();
        otroBehaviour.playOnAwake = false;
        SaludEnemigo salud = go.AddComponent<SaludEnemigo>();
        salud.duracionTambaleo = 0.3f;
        salud.fuerzaTambaleo = 0.1f;
        salud.tiempoDesvanecimiento = 1.8f;
        AparicionEspectro aparicion = go.AddComponent<AparicionEspectro>();
        Configurar(aparicion, sprite, 1.2f);
        int muertes = 0;
        salud.AlMorir += _ => muertes++;
        go.SetActive(true);

        yield return new WaitForSeconds(0.4f); // Start ya inicializó salud.
        yield return new WaitForEndOfFrame();
        salud.RecibirDano(1f);
        yield return new WaitForSeconds(0.1f);
        yield return new WaitForEndOfFrame();
        float alphaAntes = sprite.color.a;
        salud.RecibirDano(salud.vidaMaxima + 1f);
        float alphaMuerte = sprite.color.a; // Ambas corrutinas ya avanzaron hasta su primer yield.
        salud.RecibirDano(1f);
        bool desactivado = salud.EstaMuerto && !aparicion.enabled && !collider.enabled
            && !cuerpo.simulated && !otroBehaviour.enabled && muertes == 1 && Cerca(salud.vidaActual, 0f);
        bool sinSaltoInicial = alphaAntes > 0f && alphaAntes < inicial.a && alphaMuerte <= alphaAntes;
        bool monotono = true;
        float previo = alphaMuerte;
        float fin = Time.time + 0.6f;
        while (Time.time < fin)
        {
            yield return null;
            yield return new WaitForEndOfFrame();
            if (sprite.color.a > previo + 0.001f) monotono = false;
            previo = sprite.color.a;
        }
        bool flashTerminado = IgualRGB(sprite.color, inicial)
            && Vector3.Distance(go.transform.localPosition, posicionInicial) < 0.001f;
        yield return desactivado && sinSaltoInicial && monotono && previo < alphaMuerte && flashTerminado;
    }

    private IEnumerator EnemigoNormal(float alpha)
    {
        GameObject go = CrearObjeto("EnemigoNormal");
        SpriteRenderer sprite = go.AddComponent<SpriteRenderer>();
        Color inicial = new Color(0.25f, 0.5f, 0.75f, alpha);
        sprite.color = inicial;
        SaludEnemigo salud = go.AddComponent<SaludEnemigo>();
        salud.duracionTambaleo = 0.15f;
        salud.fuerzaTambaleo = 0f;
        salud.tiempoDesvanecimiento = 0.6f;
        go.SetActive(true);
        yield return null;
        salud.RecibirDano(7f);
        bool dano = Cerca(salud.vidaActual, salud.vidaMaxima - 7f)
            && IgualRGB(sprite.color, Color.red) && Cerca(sprite.color.a, alpha);
        yield return new WaitForSeconds(0.25f);
        yield return new WaitForEndOfFrame();
        bool restaurado = IgualRGB(sprite.color, inicial) && Cerca(sprite.color.a, alpha);
        salud.RecibirDano(salud.vidaMaxima);
        float alphaMuerte = sprite.color.a;
        bool muerte = salud.EstaMuerto && Cerca(salud.vidaActual, 0f) && alphaMuerte <= alpha;
        yield return new WaitForSeconds(0.3f);
        yield return new WaitForEndOfFrame();
        bool fade = sprite != null && sprite.color.a < alphaMuerte && IgualRGB(sprite.color, inicial);
        yield return new WaitForSeconds(0.5f);
        yield return null;
        yield return dano && restaurado && muerte && fade && go == null;
    }

    private IEnumerator SaludSinRenderer()
    {
        GameObject go = CrearObjeto("SaludSinRenderer");
        SaludEnemigo salud = go.AddComponent<SaludEnemigo>();
        salud.duracionTambaleo = 0.15f;
        salud.fuerzaTambaleo = 0f;
        salud.tiempoDesvanecimiento = 0.4f;
        go.SetActive(true);
        yield return null;
        salud.RecibirDano(5f);
        bool dano = Cerca(salud.vidaActual, salud.vidaMaxima - 5f);
        yield return new WaitForSeconds(0.2f);
        salud.RecibirDano(salud.vidaMaxima);
        bool muerte = salud.EstaMuerto && Cerca(salud.vidaActual, 0f);
        yield return new WaitForSeconds(0.2f);
        bool espera = go != null;
        yield return new WaitForSeconds(0.35f);
        yield return null;
        yield return dano && muerte && espera && go == null;
    }

    private IEnumerator MuerteInstantanea()
    {
        GameObject conRenderer = CrearObjeto("MuerteInstantaneaConRenderer");
        conRenderer.AddComponent<SpriteRenderer>();
        SaludEnemigo saludConRenderer = conRenderer.AddComponent<SaludEnemigo>();
        saludConRenderer.tiempoDesvanecimiento = 0f;
        conRenderer.SetActive(true);
        GameObject sinRenderer = CrearObjeto("MuerteInstantaneaSinRenderer");
        SaludEnemigo saludSinRenderer = sinRenderer.AddComponent<SaludEnemigo>();
        saludSinRenderer.tiempoDesvanecimiento = 0f;
        sinRenderer.SetActive(true);
        yield return null;
        saludConRenderer.RecibirDano(saludConRenderer.vidaMaxima);
        saludSinRenderer.RecibirDano(saludSinRenderer.vidaMaxima);
        bool muertos = saludConRenderer.EstaMuerto && saludSinRenderer.EstaMuerto;
        yield return null;
        yield return muertos && conRenderer == null && sinRenderer == null;
    }

    private GameObject CrearObjeto(string nombre)
    {
        GameObject go = new GameObject("PruebaAparicion_" + nombre);
        go.SetActive(false);
        creados.Add(go);
        return go;
    }

    private static void Configurar(AparicionEspectro aparicion, SpriteRenderer sprite, float duracion)
    {
        Campo(aparicion, "spriteRenderer").SetValue(aparicion, sprite);
        Campo(aparicion, "duracion").SetValue(aparicion, duracion);
    }

    private static FieldInfo Campo(object instancia, string nombre)
    {
        FieldInfo campo = instancia.GetType().GetField(nombre, BindingFlags.Instance | BindingFlags.NonPublic);
        if (campo == null) throw new MissingFieldException(instancia.GetType().Name, nombre);
        return campo;
    }

    private static bool Cerca(float a, float b)
    {
        return Mathf.Abs(a - b) < 0.01f;
    }

    private static bool IgualRGB(Color a, Color b)
    {
        return Cerca(a.r, b.r) && Cerca(a.g, b.g) && Cerca(a.b, b.b);
    }
}
#endif
