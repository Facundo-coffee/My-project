using System.Collections.Generic;
using UnityEngine;

public static class BuscadorObjetivoPorTag
{
    public const string TagPorDefecto = "Player";

    private static readonly HashSet<string> TagsInvalidosReportados = new HashSet<string>();

    public static string NormalizarTag(string tagObjetivo)
    {
        return string.IsNullOrWhiteSpace(tagObjetivo) ? TagPorDefecto : tagObjetivo.Trim();
    }

    public static GameObject ResolverObjetivo(GameObject actual, string tagObjetivo)
    {
        string tag = NormalizarTag(tagObjetivo);

        if (actual != null && actual.activeInHierarchy && CompararTagSeguro(actual, tag))
        {
            return actual;
        }

        return BuscarPorTag(tag);
    }

    public static GameObject BuscarPorTag(string tagObjetivo)
    {
        string tag = NormalizarTag(tagObjetivo);

        try
        {
            GameObject encontrado = GameObject.FindGameObjectWithTag(tag);
            if (encontrado != null && encontrado.activeInHierarchy)
            {
                return encontrado;
            }
        }
        catch (UnityException)
        {
            if (TagsInvalidosReportados.Add(tag))
            {
                Debug.LogWarning($"El tag objetivo '{tag}' no está registrado en ProjectSettings/TagManager.");
            }
        }

        return null;
    }

    public static bool CompararTagSeguro(GameObject objeto, string tagObjetivo)
    {
        if (objeto == null)
        {
            return false;
        }

        string tag = NormalizarTag(tagObjetivo);
        try
        {
            return objeto.CompareTag(tag);
        }
        catch (UnityException)
        {
            if (TagsInvalidosReportados.Add(tag))
            {
                Debug.LogWarning($"El tag objetivo '{tag}' no está registrado en ProjectSettings/TagManager.");
            }

            return false;
        }
    }
}
