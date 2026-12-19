using System;
using UnityEngine;

public class RecursoJugador : MonoBehaviour
{
    [SerializeField] private TipoRecurso tipoRecurso;
    [SerializeField] private float valorActual;
    [SerializeField] private float valorMaximo = 100f;

    public event Action<TipoRecurso, float, float> CambioRecurso;
    public event Action<TipoRecurso, float, float> RecursoInsuficiente;

    public TipoRecurso Tipo => tipoRecurso;
    public float ValorActual => valorActual;
    public float ValorMaximo => valorMaximo;
    public bool EstaCompleto => valorMaximo > 0f && valorActual >= valorMaximo;

    private void Start()
    {
        InicializarDesdeInspector();
    }

    public void Configurar(TipoRecurso tipo, float maximo, float actual)
    {
        if (!EsValorValido(maximo) || maximo <= 0f)
        {
            Debug.LogError($"RecursoJugador: valor máximo inválido ({maximo}) para {tipo}.", this);
            return;
        }

        if (!EsValorValido(actual))
        {
            Debug.LogError($"RecursoJugador: valor actual inválido ({actual}) para {tipo}.", this);
            return;
        }

        tipoRecurso = tipo;
        valorMaximo = maximo;
        valorActual = Mathf.Clamp(actual, 0f, valorMaximo);
        CambioRecurso?.Invoke(tipoRecurso, valorActual, valorMaximo);
    }

    public bool IntentarConsumir(float cantidad)
    {
        if (!EsCantidadValida(cantidad))
        {
            Debug.LogError($"RecursoJugador: cantidad inválida ({cantidad}) para {tipoRecurso}.", this);
            return false;
        }

        if (cantidad > valorActual)
        {
            RecursoInsuficiente?.Invoke(tipoRecurso, cantidad, valorActual);
            return false;
        }

        float anterior = valorActual;
        valorActual = Mathf.Clamp(valorActual - cantidad, 0f, valorMaximo);

        if (valorActual != anterior)
        {
            CambioRecurso?.Invoke(tipoRecurso, valorActual, valorMaximo);
        }

        return true;
    }

    public void Agregar(float cantidad)
    {
        if (!EsCantidadValida(cantidad))
        {
            Debug.LogError($"RecursoJugador: cantidad inválida ({cantidad}) para {tipoRecurso}.", this);
            return;
        }

        float anterior = valorActual;
        valorActual = Mathf.Clamp(valorActual + cantidad, 0f, valorMaximo);

        if (valorActual != anterior)
        {
            CambioRecurso?.Invoke(tipoRecurso, valorActual, valorMaximo);
        }
    }

    private void InicializarDesdeInspector()
    {
        if (!EsValorValido(valorMaximo) || valorMaximo <= 0f)
        {
            Debug.LogError($"RecursoJugador: valor máximo inválido ({valorMaximo}) para {tipoRecurso}.", this);
            return;
        }

        if (!EsValorValido(valorActual))
        {
            Debug.LogError($"RecursoJugador: valor actual inválido ({valorActual}) para {tipoRecurso}.", this);
            return;
        }

        float anterior = valorActual;
        valorActual = Mathf.Clamp(valorActual, 0f, valorMaximo);

        if (valorActual != anterior)
        {
            CambioRecurso?.Invoke(tipoRecurso, valorActual, valorMaximo);
        }
    }

    private static bool EsCantidadValida(float cantidad)
    {
        return EsValorValido(cantidad) && cantidad >= 0f;
    }

    private static bool EsValorValido(float valor)
    {
        return !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
