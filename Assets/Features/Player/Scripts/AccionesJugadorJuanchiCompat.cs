using UnityEngine;

public class AccionesJugadorJuanchiCompat : MonoBehaviour, IAccionesJugador
{
    [SerializeField] private CombateJugador combate;
    [SerializeField] private ControladorAccionesJugador controlador;
    [SerializeField] private RecursoJugador recurso;

    private void Start()
    {
        if (controlador == null)
        {
            Debug.LogError("AccionesJugadorJuanchiCompat: falta ControladorAccionesJugador.", this);
            return;
        }

        if (recurso == null)
        {
            Debug.LogError("AccionesJugadorJuanchiCompat: falta RecursoJugador.", this);
            return;
        }

        controlador.Configurar(this, recurso);
    }

    public float ObtenerCosto(TipoAccion accion)
    {
        return 0f;
    }

    public void Ejecutar(TipoAccion accion)
    {
        if (accion != TipoAccion.Ligero)
        {
            return;
        }

        if (combate == null)
        {
            Debug.LogError("AccionesJugadorJuanchiCompat: falta CombateJugador.", this);
            return;
        }

        combate.Atacar();
    }
}
