using System;
using UnityEngine;
using System.Collections;

public class CombateJugador : MonoBehaviour
{
    [Header("Configuración de Ataque")]
    public Transform controladorAtaque; 
    public float radioAtaque = 0.5f;     
    public float danoAtaque = 25f;       
    public LayerMask capaEnemigo;        

    [Header("Efecto visual de ataque")]
    [Tooltip("GameObject del efecto, asignado previamente y desactivado al iniciar")]
    public GameObject efectoAtaque;
    [Tooltip("Tiempo en segundos antes de desactivar el efecto")]
    public float duracionEfecto = 0.6f;
    private Coroutine desactivarEfectoCoroutine;

    [Header("Tiempo entre Ataques")]
    public float tiempoEntreAtaques = 0.5f;
    private float tiempoSiguienteAtaque = 0f;
    public event Action AtaqueIniciado;

    public void Atacar()
    {
        if (Time.time < tiempoSiguienteAtaque)
        {
            return;
        }

        tiempoSiguienteAtaque = Time.time + tiempoEntreAtaques;
        AtaqueIniciado?.Invoke();

        if (efectoAtaque != null && controladorAtaque != null)
        {
            efectoAtaque.transform.position = controladorAtaque.position;
            efectoAtaque.SetActive(true);

            if (desactivarEfectoCoroutine != null)
            {
                StopCoroutine(desactivarEfectoCoroutine);
            }

            desactivarEfectoCoroutine = StartCoroutine(DesactivarEfectoAtaque());
        }

        if (controladorAtaque == null) return;

        Collider2D[] objetosDetectados = Physics2D.OverlapCircleAll(controladorAtaque.position, radioAtaque, capaEnemigo);

        foreach (Collider2D enemigo in objetosDetectados)
        {
            SaludEnemigo saludEnemigo = enemigo.GetComponent<SaludEnemigo>();
            if (saludEnemigo != null)
            {
                saludEnemigo.RecibirDano(danoAtaque);
            }
        }
    }

    private IEnumerator DesactivarEfectoAtaque()
    {
        yield return new WaitForSeconds(duracionEfecto);
        efectoAtaque.SetActive(false);
        desactivarEfectoCoroutine = null;
    }

    private void OnDrawGizmosSelected()
    {
        if (controladorAtaque == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(controladorAtaque.position, radioAtaque);
    }
}