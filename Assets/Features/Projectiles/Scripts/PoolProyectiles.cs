using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PoolProyectiles
{
    private readonly Proyectil prefab;
    private readonly ObjectPool<Proyectil> pool;
    private readonly HashSet<Proyectil> activos = new HashSet<Proyectil>();
    private bool cerrado;

    public PoolProyectiles(Proyectil prefab, int capacidadInactivos, int capacidadMaximaActivos)
    {
        this.prefab = prefab;
        int capacidadMaxima = Mathf.Max(1, capacidadMaximaActivos);
        int capacidadInicial = Mathf.Min(Mathf.Max(1, capacidadInactivos), capacidadMaxima);

        pool = new ObjectPool<Proyectil>(
            Crear,
            Obtener,
            LiberarAlPool,
            Destruir,
            true,
            capacidadInicial,
            capacidadMaxima);
    }

    public Proyectil Obtener()
    {
        if (cerrado)
        {
            return null;
        }

        Proyectil proyectil = pool.Get();
        activos.Add(proyectil);
        return proyectil;
    }

    public void Liberar(Proyectil proyectil)
    {
        if (proyectil == null)
        {
            return;
        }

        activos.Remove(proyectil);
        if (cerrado)
        {
            Object.Destroy(proyectil.gameObject);
            return;
        }

        pool.Release(proyectil);
    }

    public void Cerrar()
    {
        if (cerrado)
        {
            return;
        }

        cerrado = true;
        pool.Dispose();
    }

    private Proyectil Crear()
    {
        Proyectil creado = Object.Instantiate(prefab);
        creado.gameObject.SetActive(false);
        return creado;
    }

    private void Obtener(Proyectil proyectil)
    {
        if (proyectil != null)
        {
            proyectil.gameObject.SetActive(false);
        }
    }

    private void LiberarAlPool(Proyectil proyectil)
    {
        if (proyectil == null)
        {
            return;
        }

        activos.Remove(proyectil);
        proyectil.gameObject.SetActive(false);
    }

    private void Destruir(Proyectil proyectil)
    {
        if (proyectil != null)
        {
            activos.Remove(proyectil);
            Object.Destroy(proyectil.gameObject);
        }
    }
}
