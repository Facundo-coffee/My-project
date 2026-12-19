using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Dispara un UnityEvent cuando un GameObject con el tag del jugador entra en su trigger 2D.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class TriggerEventoJugador2D : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private string tagJugador = "Player";
    [SerializeField] private bool dispararUnaSolaVez = true;

    [Header("Evento")]
    [SerializeField] private UnityEvent alEntrarJugador = new UnityEvent();

    private Collider2D triggerCollider;
    private bool yaDisparado;

    private void Awake()
    {
        triggerCollider = GetComponent<Collider2D>();
        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (dispararUnaSolaVez && yaDisparado)
        {
            return;
        }

        if (other == null || !other.CompareTag(tagJugador))
        {
            return;
        }

        yaDisparado = true;
        if (dispararUnaSolaVez && triggerCollider != null)
        {
            triggerCollider.enabled = false;
        }

        alEntrarJugador?.Invoke();
    }
}
