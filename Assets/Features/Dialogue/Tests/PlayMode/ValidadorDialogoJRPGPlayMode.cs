#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Validador automatizado PlayMode para la Spec 007 (Sistema de Diálogo JRPG Orquestable).
/// </summary>
public class ValidadorDialogoJRPGPlayMode : MonoBehaviour
{
    private const string RutaPrefabSistema = "Assets/Features/Dialogue/Prefabs/SistemaDialogoJRPG.prefab";
    private const string RutaPrefabSlot = "Assets/Features/Dialogue/Prefabs/SlotRetratoDialogo.prefab";
    private const string CarpetaRetratosF19 = "Assets/Features/Dialogue/Portraits/";
    private const string RutaRetratoJuanchi = "Assets/Features/Dialogue/Portraits/Retrato_Juanchi.aseprite";
    private const string RutaRetratoGachi = "Assets/Features/Dialogue/Portraits/Retrato_Gachi.aseprite";
    private const string RutaRetratoPachi = "Assets/Features/Dialogue/Portraits/Retrato_Pachi.aseprite";
    private const string RutaPerfilJuanchi = "Assets/Features/Dialogue/Data/Perfiles/Perfil_Juanchi.asset";
    private const string RutaPerfilGachi = "Assets/Features/Dialogue/Data/Perfiles/Perfil_Gachi.asset";
    private const string RutaPerfilPachi = "Assets/Features/Dialogue/Data/Perfiles/Perfil_Pachi.asset";

    private readonly List<string> resultados = new List<string>();
    private readonly List<UnityEngine.Object> recursosTemporales = new List<UnityEngine.Object>();
    private int casosPasados;

    private void Start()
    {
        StartCoroutine(EjecutarValidacion());
    }

    private IEnumerator EjecutarValidacion()
    {
        yield return null;

        List<GameObject> objetosEscenaPausados = PausarDemoEscena();
        yield return null;

        yield return ValidarCaso("AvanceEnDosTiemposEIndicador", ValidarAvanceEnDosTiemposEIndicador);
        yield return ValidarCaso("MultiplesRetratosSimultaneos3Personajes", ValidarMultiplesRetratosSimultaneos3Personajes);
        yield return ValidarCaso("ModoGameObjectTurnoEstricto", ValidarModoGameObjectTurnoEstricto);
        yield return ValidarCaso("ModoNarradorYNombreCondicional", ValidarModoNarradorYNombreCondicional);
        yield return ValidarCaso("OverrideRetratoPorIntervencion", ValidarOverrideRetratoPorIntervencion);
        yield return ValidarCaso("CierreLimpioYReinicioConsecutivo", ValidarCierreLimpioYReinicioConsecutivo);
        yield return ValidarCaso("ToleranciaErroresYReferenciasNulas", ValidarToleranciaErroresYReferenciasNulas);
        yield return ValidarCaso("RetratosF19PerfilesYExpresiones", ValidarRetratosF19PerfilesYExpresiones);

        LimpiarRecursosTemporales();
        RestaurarDemoEscena(objetosEscenaPausados);

        Debug.Log($"[DialogoJRPG] RESULTADO FINAL: {casosPasados}/{resultados.Count} casos PASS");
        foreach (string resultado in resultados)
        {
            Debug.Log($"[DialogoJRPG] {resultado}");
        }
    }

    private IEnumerator ValidarCaso(string nombre, Func<IEnumerator> prueba)
    {
        bool paso = false;
        IEnumerator rutina = prueba();

        while (true)
        {
            bool siguiente;
            try
            {
                siguiente = rutina.MoveNext();
            }
            catch (Exception ex)
            {
                paso = false;
                Debug.LogException(ex, this);
                break;
            }

            if (!siguiente)
            {
                break;
            }

            if (rutina.Current is bool resultado)
            {
                paso = resultado;
            }
            else
            {
                yield return rutina.Current;
            }
        }

        if (paso)
        {
            casosPasados++;
            resultados.Add($"PASS {nombre}");
        }
        else
        {
            resultados.Add($"FAIL {nombre}: verificacion de aserciones no cumplida");
        }
    }

    private IEnumerator ValidarAvanceEnDosTiemposEIndicador()
    {
        OrquestadorDialogoJRPG orquestador = InstanciarSistemaPrueba("Validador_DosTiempos");
        if (orquestador == null)
        {
            yield return false;
            yield break;
        }

        PerfilDialogador juanchi = CargarPerfilOPlaceholder(RutaPerfilJuanchi, "Juanchi", Color.blue);
        string linea1 = "Primera linea de prueba JRPG.";
        string linea2 = "Segunda linea de prueba JRPG.";

        SecuenciaDialogo secuencia = new SecuenciaDialogo(
            new List<ParticipanteDialogo>
            {
                new ParticipanteDialogo(juanchi, ModoPresenciaDialogador.RetratoIzquierdo)
            },
            new List<IntervencionDialogo>
            {
                new IntervencionDialogo(0, linea1),
                new IntervencionDialogo(0, linea2)
            },
            5f,
            true);

        orquestador.IniciarDialogo(secuencia);
        yield return null;

        bool inicioEscribiendo = orquestador.EstaActivo &&
                                 orquestador.EstadoActual == EstadoDialogo.Escribiendo &&
                                 orquestador.IndiceIntervencionActual == 0 &&
                                 orquestador.Vista.PanelVisible &&
                                 !orquestador.Vista.IndicadorContinuarVisible &&
                                 orquestador.Vista.CaracteresVisiblesActuales < linea1.Length;

        orquestador.ProcesarAvance();
        bool completoSinSaltar = orquestador.EstadoActual == EstadoDialogo.EsperandoAvance &&
                                 orquestador.IndiceIntervencionActual == 0 &&
                                 orquestador.Vista.IndicadorContinuarVisible &&
                                 orquestador.Vista.CaracteresVisiblesActuales == linea1.Length;

        orquestador.ProcesarAvance();
        bool avanzoASegunda = orquestador.EstadoActual == EstadoDialogo.Escribiendo &&
                              orquestador.IndiceIntervencionActual == 1 &&
                              !orquestador.Vista.IndicadorContinuarVisible;

        orquestador.ProcesarAvance();
        orquestador.ProcesarAvance();
        bool cerroAlFinal = !orquestador.EstaActivo &&
                            orquestador.EstadoActual == EstadoDialogo.Inactivo &&
                            !orquestador.Vista.PanelVisible;

        Destroy(orquestador.gameObject);
        yield return inicioEscribiendo && completoSinSaltar && avanzoASegunda && cerroAlFinal;
    }

    private IEnumerator ValidarMultiplesRetratosSimultaneos3Personajes()
    {
        OrquestadorDialogoJRPG orquestador = InstanciarSistemaPrueba("Validador_MultiRetratos");
        if (orquestador == null)
        {
            yield return false;
            yield break;
        }

        PerfilDialogador juanchi = CargarPerfilOPlaceholder(RutaPerfilJuanchi, "Juanchi", Color.blue);
        PerfilDialogador gachi = CargarPerfilOPlaceholder(RutaPerfilGachi, "Gachi", Color.magenta);
        PerfilDialogador pachi = CargarPerfilOPlaceholder(RutaPerfilPachi, "Pachi", Color.green);

        SecuenciaDialogo secuencia = new SecuenciaDialogo(
            new List<ParticipanteDialogo>
            {
                new ParticipanteDialogo(juanchi, ModoPresenciaDialogador.RetratoIzquierdo),
                new ParticipanteDialogo(gachi, ModoPresenciaDialogador.RetratoIzquierdo),
                new ParticipanteDialogo(pachi, ModoPresenciaDialogador.RetratoDerecho)
            },
            new List<IntervencionDialogo>
            {
                new IntervencionDialogo(0, "Hola, soy Juanchi."),
                new IntervencionDialogo(1, "Aca Gachi desde la izquierda."),
                new IntervencionDialogo(2, "Y yo Pachi desde la derecha."),
                new IntervencionDialogo(0, "Volvemos a hablar sin mover el orden.")
            },
            60f,
            true);

        orquestador.IniciarDialogo(secuencia);
        yield return null;

        SlotRetratoDialogo slot0 = null;
        bool turno0 = orquestador.Vista.CantidadRetratosVisibles == 1 &&
                      orquestador.Vista.ContenedorIzquierda.childCount == 1 &&
                      orquestador.Vista.ContenedorDerecha.childCount == 0 &&
                      orquestador.Vista.TryObtenerSlotParticipante(0, out slot0) &&
                      slot0.EstaActivoVisualmente;

        AvanzarLineaCompleta(orquestador);
        yield return null;

        SlotRetratoDialogo slot1 = null;
        bool turno1 = orquestador.Vista.CantidadRetratosVisibles == 2 &&
                      orquestador.Vista.ContenedorIzquierda.childCount == 2 &&
                      orquestador.Vista.ContenedorDerecha.childCount == 0 &&
                      orquestador.Vista.TryObtenerSlotParticipante(1, out slot1) &&
                      slot0 != null &&
                      slot1.EstaActivoVisualmente &&
                      !slot0.EstaActivoVisualmente &&
                      slot1.OrdenRenderizado > slot0.OrdenRenderizado &&
                      slot0.transform.GetSiblingIndex() == 0 &&
                      slot1.transform.GetSiblingIndex() == 1;

        AvanzarLineaCompleta(orquestador);
        yield return null;

        SlotRetratoDialogo slot2 = null;
        bool turno2 = orquestador.Vista.CantidadRetratosVisibles == 3 &&
                      orquestador.Vista.ContenedorIzquierda.childCount == 2 &&
                      orquestador.Vista.ContenedorDerecha.childCount == 1 &&
                      orquestador.Vista.TryObtenerSlotParticipante(2, out slot2) &&
                      slot0 != null &&
                      slot1 != null &&
                      slot2.EstaActivoVisualmente &&
                      !slot0.EstaActivoVisualmente &&
                      !slot1.EstaActivoVisualmente &&
                      slot2.OrdenRenderizado > slot1.OrdenRenderizado;

        AvanzarLineaCompleta(orquestador);
        yield return null;

        bool turno3 = slot0 != null &&
                      slot1 != null &&
                      slot2 != null &&
                      slot0.EstaActivoVisualmente &&
                      !slot1.EstaActivoVisualmente &&
                      !slot2.EstaActivoVisualmente &&
                      slot0.OrdenRenderizado > slot1.OrdenRenderizado &&
                      slot0.transform.GetSiblingIndex() == 0 &&
                      slot1.transform.GetSiblingIndex() == 1;

        Destroy(orquestador.gameObject);
        yield return turno0 && turno1 && turno2 && turno3;
    }

    private IEnumerator ValidarModoGameObjectTurnoEstricto()
    {
        OrquestadorDialogoJRPG orquestador = InstanciarSistemaPrueba("Validador_GameObjectTurno");
        if (orquestador == null)
        {
            yield return false;
            yield break;
        }

        GameObject goTurno = new GameObject("ObjetoTurnoTest");
        goTurno.SetActive(true);

        PerfilDialogador juanchi = CargarPerfilOPlaceholder(RutaPerfilJuanchi, "Juanchi", Color.blue);

        SecuenciaDialogo secuencia = new SecuenciaDialogo(
            new List<ParticipanteDialogo>
            {
                new ParticipanteDialogo(juanchi, ModoPresenciaDialogador.RetratoIzquierdo),
                new ParticipanteDialogo(null, ModoPresenciaDialogador.GameObjectTurno, "Cartel", null, goTurno)
            },
            new List<IntervencionDialogo>
            {
                new IntervencionDialogo(0, "Primero habla Juanchi."),
                new IntervencionDialogo(1, "Ahora se enciende el GameObject."),
                new IntervencionDialogo(1, "Turno consecutivo: sigue encendido."),
                new IntervencionDialogo(0, "Vuelve Juanchi y el objeto se apaga.")
            },
            60f,
            true);

        orquestador.IniciarDialogo(secuencia);
        yield return null;

        SlotRetratoDialogo slot0 = null;
        bool t0 = !goTurno.activeSelf &&
                  orquestador.Vista.TryObtenerSlotParticipante(0, out slot0) &&
                  slot0.EstaActivoVisualmente;

        AvanzarLineaCompleta(orquestador);
        bool t1 = goTurno.activeSelf &&
                  slot0 != null &&
                  !slot0.EstaActivoVisualmente &&
                  orquestador.Vista.NombreActual == "Cartel";

        AvanzarLineaCompleta(orquestador);
        bool t2 = goTurno.activeSelf;

        AvanzarLineaCompleta(orquestador);
        bool t3 = !goTurno.activeSelf && slot0 != null && slot0.EstaActivoVisualmente;

        AvanzarLineaCompleta(orquestador);
        bool fin = !goTurno.activeSelf && !orquestador.EstaActivo;

        Destroy(goTurno);
        Destroy(orquestador.gameObject);
        yield return t0 && t1 && t2 && t3 && fin;
    }

    private IEnumerator ValidarModoNarradorYNombreCondicional()
    {
        OrquestadorDialogoJRPG orquestador = InstanciarSistemaPrueba("Validador_Narrador");
        if (orquestador == null)
        {
            yield return false;
            yield break;
        }

        PerfilDialogador juanchi = CargarPerfilOPlaceholder(RutaPerfilJuanchi, "Juanchi", Color.blue);

        SecuenciaDialogo secuencia = new SecuenciaDialogo(
            new List<ParticipanteDialogo>
            {
                new ParticipanteDialogo(juanchi, ModoPresenciaDialogador.RetratoIzquierdo),
                new ParticipanteDialogo(null, ModoPresenciaDialogador.Narrador, string.Empty)
            },
            new List<IntervencionDialogo>
            {
                new IntervencionDialogo(0, "Con nombre visible."),
                new IntervencionDialogo(1, "Texto de narrador sin nombre ni retrato nuevo.")
            },
            60f,
            true);

        orquestador.IniciarDialogo(secuencia);
        yield return null;

        SlotRetratoDialogo slot0 = null;
        bool conNombre = orquestador.Vista.NombreVisible &&
                         orquestador.Vista.NombreActual == "Juanchi" &&
                         orquestador.Vista.CantidadRetratosVisibles == 1 &&
                         orquestador.Vista.TryObtenerSlotParticipante(0, out slot0) &&
                         slot0.EstaActivoVisualmente;

        AvanzarLineaCompleta(orquestador);
        bool narrador = !orquestador.Vista.NombreVisible &&
                        orquestador.Vista.CantidadRetratosVisibles == 1 &&
                        slot0 != null &&
                        !slot0.EstaActivoVisualmente;

        Destroy(orquestador.gameObject);
        yield return conNombre && narrador;
    }

    private IEnumerator ValidarOverrideRetratoPorIntervencion()
    {
        OrquestadorDialogoJRPG orquestador = InstanciarSistemaPrueba("Validador_OverrideSprite");
        if (orquestador == null)
        {
            yield return false;
            yield break;
        }

        Sprite spriteA = CrearSpritePrueba(Color.cyan);
        Sprite spriteB = CrearSpritePrueba(Color.yellow);

        SecuenciaDialogo secuencia = new SecuenciaDialogo(
            new List<ParticipanteDialogo>
            {
                new ParticipanteDialogo(null, ModoPresenciaDialogador.RetratoIzquierdo, "Juanchi", spriteA)
            },
            new List<IntervencionDialogo>
            {
                new IntervencionDialogo(0, "Expresion inicial."),
                new IntervencionDialogo(0, "Expresion sorprendida.", spriteB)
            },
            60f,
            true);

        orquestador.IniciarDialogo(secuencia);
        yield return null;

        SlotRetratoDialogo slot0 = null;
        bool inicialOk = orquestador.Vista.TryObtenerSlotParticipante(0, out slot0) &&
                         slot0.SpriteActual == spriteA;

        AvanzarLineaCompleta(orquestador);
        bool overrideOk = slot0 != null &&
                          slot0.SpriteActual == spriteB &&
                          orquestador.Vista.CantidadRetratosVisibles == 1;

        Destroy(orquestador.gameObject);
        yield return inicialOk && overrideOk;
    }

    private IEnumerator ValidarCierreLimpioYReinicioConsecutivo()
    {
        OrquestadorDialogoJRPG orquestador = InstanciarSistemaPrueba("Validador_Reinicio");
        if (orquestador == null)
        {
            yield return false;
            yield break;
        }

        int finalizaciones = 0;
        orquestador.DialogoFinalizado += () => finalizaciones++;

        GameObject goTurno = new GameObject("ObjetoTurnoReinicio");
        goTurno.SetActive(false);

        PerfilDialogador juanchi = CargarPerfilOPlaceholder(RutaPerfilJuanchi, "Juanchi", Color.blue);
        PerfilDialogador pachi = CargarPerfilOPlaceholder(RutaPerfilPachi, "Pachi", Color.green);

        SecuenciaDialogo seq1 = new SecuenciaDialogo(
            new List<ParticipanteDialogo>
            {
                new ParticipanteDialogo(juanchi, ModoPresenciaDialogador.RetratoIzquierdo),
                new ParticipanteDialogo(null, ModoPresenciaDialogador.GameObjectTurno, "Objeto", null, goTurno)
            },
            new List<IntervencionDialogo>
            {
                new IntervencionDialogo(0, "Charla uno."),
                new IntervencionDialogo(1, "Objeto activo al final de charla uno.")
            },
            60f,
            true);

        orquestador.IniciarDialogo(seq1);
        yield return null;

        AvanzarLineaCompleta(orquestador);
        AvanzarLineaCompleta(orquestador);

        bool trasCierre1 = finalizaciones == 1 &&
                           !orquestador.EstaActivo &&
                           !orquestador.Vista.PanelVisible &&
                           orquestador.Vista.CantidadRetratosVisibles == 0 &&
                           !goTurno.activeSelf;

        SecuenciaDialogo seq2 = new SecuenciaDialogo(
            new List<ParticipanteDialogo>
            {
                new ParticipanteDialogo(pachi, ModoPresenciaDialogador.RetratoDerecho)
            },
            new List<IntervencionDialogo>
            {
                new IntervencionDialogo(0, "Segunda charla completamente limpia.")
            },
            60f,
            true);

        orquestador.IniciarDialogo(seq2);
        yield return null;

        bool inicio2 = orquestador.EstaActivo &&
                       orquestador.Vista.PanelVisible &&
                       orquestador.Vista.NombreActual == "Pachi" &&
                       orquestador.Vista.CantidadRetratosVisibles == 1 &&
                       orquestador.Vista.ContenedorIzquierda.childCount == 0 &&
                       orquestador.Vista.ContenedorDerecha.childCount == 1;

        AvanzarLineaCompleta(orquestador);
        bool trasCierre2 = finalizaciones == 2 && !orquestador.EstaActivo && !orquestador.Vista.PanelVisible;

        Destroy(goTurno);
        Destroy(orquestador.gameObject);
        yield return trasCierre1 && inicio2 && trasCierre2;
    }

    private IEnumerator ValidarToleranciaErroresYReferenciasNulas()
    {
        OrquestadorDialogoJRPG orquestador = InstanciarSistemaPrueba("Validador_Nulos");
        if (orquestador == null)
        {
            yield return false;
            yield break;
        }

        int finalizaciones = 0;
        orquestador.DialogoFinalizado += () => finalizaciones++;

        orquestador.IniciarDialogo(null);
        bool nulaOk = !orquestador.EstaActivo && finalizaciones == 1;

        orquestador.IniciarDialogo(new SecuenciaDialogo());
        bool vaciaOk = !orquestador.EstaActivo && finalizaciones == 2;

        SecuenciaDialogo seqConNulos = new SecuenciaDialogo(
            new List<ParticipanteDialogo>
            {
                new ParticipanteDialogo(null, ModoPresenciaDialogador.GameObjectTurno, "ObjetoNulo", null, null),
                new ParticipanteDialogo(null, ModoPresenciaDialogador.RetratoIzquierdo, "SinSprite", null, null)
            },
            new List<IntervencionDialogo>
            {
                new IntervencionDialogo(99, "Indice fuera de rango tratado como narrador."),
                new IntervencionDialogo(0, "GameObject nulo seguro."),
                new IntervencionDialogo(1, string.Empty)
            },
            60f,
            true);

        orquestador.IniciarDialogo(seqConNulos);
        yield return null;

        bool sinSlotsVacios = orquestador.Vista.CantidadRetratosVisibles == 0 && !orquestador.Vista.NombreVisible;

        AvanzarLineaCompleta(orquestador);
        bool pasoObjetoNulo = orquestador.Vista.NombreActual == "ObjetoNulo" && orquestador.Vista.CantidadRetratosVisibles == 0;

        AvanzarLineaCompleta(orquestador);
        bool textoVacioEnEspera = orquestador.EstadoActual == EstadoDialogo.EsperandoAvance &&
                                  orquestador.Vista.IndicadorContinuarVisible &&
                                  orquestador.Vista.CantidadRetratosVisibles == 0;

        orquestador.ProcesarAvance();
        bool finSeguro = !orquestador.EstaActivo && finalizaciones == 3;

        Destroy(orquestador.gameObject);
        yield return nulaOk && vaciaOk && sinSlotsVacios && pasoObjetoNulo && textoVacioEnEspera && finSeguro;
    }

    private IEnumerator ValidarRetratosF19PerfilesYExpresiones()
    {
        PerfilDialogador juanchi = AssetDatabase.LoadAssetAtPath<PerfilDialogador>(RutaPerfilJuanchi);
        PerfilDialogador gachi = AssetDatabase.LoadAssetAtPath<PerfilDialogador>(RutaPerfilGachi);
        PerfilDialogador pachi = AssetDatabase.LoadAssetAtPath<PerfilDialogador>(RutaPerfilPachi);

        bool perfilesValidos = ValidarPerfilF19(juanchi, "Perfil_Juanchi") &&
                               ValidarPerfilF19(gachi, "Perfil_Gachi") &&
                               ValidarPerfilF19(pachi, "Perfil_Pachi");

        bool spritesValidos = ValidarAsepriteRetratosF19(RutaRetratoJuanchi, 3) &&
                              ValidarAsepriteRetratosF19(RutaRetratoGachi, 3) &&
                              ValidarAsepriteRetratosF19(RutaRetratoPachi, 3);

        bool prefabsValidos = ValidarPrefabsCalibradosF19();
        bool demoValida = ValidarDemoSecuenciaF19(juanchi, gachi, pachi);

        if (!(perfilesValidos && spritesValidos && prefabsValidos && demoValida))
        {
            Debug.LogError($"[DialogoJRPG][F19] Fallo en aserciones: perfiles={perfilesValidos}, sprites={spritesValidos}, prefabs={prefabsValidos}, demo={demoValida}", this);
        }

        yield return perfilesValidos && spritesValidos && prefabsValidos && demoValida;
    }

    private bool ValidarPerfilF19(PerfilDialogador perfil, string etiqueta)
    {
        if (perfil == null || perfil.RetratoPorDefecto == null || !perfil.VoltearEnDerecha)
        {
            Debug.LogError($"[DialogoJRPG][F19] {etiqueta} invalido (null, sin retratoPorDefecto o voltearEnDerecha=false).", this);
            return false;
        }

        Sprite sprite = perfil.RetratoPorDefecto;
        string ruta = AssetDatabase.GetAssetPath(sprite);
        if (string.IsNullOrEmpty(ruta) || !ruta.StartsWith(CarpetaRetratosF19, StringComparison.Ordinal))
        {
            Debug.LogError($"[DialogoJRPG][F19] {etiqueta} apunta fuera de {CarpetaRetratosF19}: '{ruta}'.", this);
            return false;
        }

        if (sprite.texture == null || sprite.texture.filterMode != FilterMode.Point || Mathf.RoundToInt(sprite.rect.height) != 384)
        {
            Debug.LogError($"[DialogoJRPG][F19] {etiqueta} sprite sin Point o altura != 384 (altura={sprite.rect.height}).", this);
            return false;
        }

        return true;
    }

    private bool ValidarAsepriteRetratosF19(string rutaAseprite, int cantidadEsperada)
    {
        UnityEngine.Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(rutaAseprite);
        if (subAssets == null || subAssets.Length == 0)
        {
            Debug.LogError($"[DialogoJRPG][F19] No se pudieron cargar sub-assets en '{rutaAseprite}'.", this);
            return false;
        }

        int spritesValidos = 0;
        for (int i = 0; i < subAssets.Length; i++)
        {
            if (subAssets[i] is Sprite sprite)
            {
                if (sprite.texture == null || sprite.texture.filterMode != FilterMode.Point || Mathf.RoundToInt(sprite.rect.height) != 384)
                {
                    Debug.LogError($"[DialogoJRPG][F19] Sub-sprite '{sprite.name}' en '{rutaAseprite}' incumple Point o altura 384 (altura={sprite.rect.height}).", this);
                    return false;
                }

                spritesValidos++;
            }
        }

        if (spritesValidos < cantidadEsperada)
        {
            Debug.LogError($"[DialogoJRPG][F19] '{rutaAseprite}' expone {spritesValidos} sprites (< {cantidadEsperada}).", this);
            return false;
        }

        return true;
    }

    private bool ValidarPrefabsCalibradosF19()
    {
        GameObject slotPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(RutaPrefabSlot);
        GameObject sistemaPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(RutaPrefabSistema);
        if (slotPrefab == null || sistemaPrefab == null)
        {
            Debug.LogError("[DialogoJRPG][F19] Falta SlotRetratoDialogo.prefab o SistemaDialogoJRPG.prefab.", this);
            return false;
        }

        RectTransform slotRect = slotPrefab.GetComponent<RectTransform>();
        if (slotRect == null || Mathf.Abs(slotRect.sizeDelta.x - 384f) > 0.01f || Mathf.Abs(slotRect.sizeDelta.y - 384f) > 0.01f)
        {
            Debug.LogError($"[DialogoJRPG][F19] SlotRetratoDialogo sizeDelta != (384, 384): {slotRect?.sizeDelta}.", this);
            return false;
        }

        VistaDialogoJRPG vista = sistemaPrefab.GetComponentInChildren<VistaDialogoJRPG>(true);
        RectTransform rectIzq = vista != null ? vista.ContenedorIzquierda as RectTransform : null;
        RectTransform rectDer = vista != null ? vista.ContenedorDerecha as RectTransform : null;
        if (vista == null || rectIzq == null || rectDer == null)
        {
            Debug.LogError("[DialogoJRPG][F19] VistaDialogoJRPG o RectTransform de contenedores nulos en SistemaDialogoJRPG.prefab.", this);
            return false;
        }

        if (rectIzq.sizeDelta.y < 400f || rectDer.sizeDelta.y < 400f)
        {
            Debug.LogError($"[DialogoJRPG][F19] Altura de contenedores < 400 (izq={rectIzq.sizeDelta.y}, der={rectDer.sizeDelta.y}).", this);
            return false;
        }

        return true;
    }

    private bool ValidarDemoSecuenciaF19(PerfilDialogador juanchi, PerfilDialogador gachi, PerfilDialogador pachi)
    {
        GameObject demoGo = GameObject.Find("DemoSecuenciaPrincipal");
        DisparadorSecuenciaDialogo demo = demoGo != null ? demoGo.GetComponent<DisparadorSecuenciaDialogo>() : null;
        if (demo == null || demo.Secuencia == null)
        {
            Debug.LogError("[DialogoJRPG][F19] No se encontro DemoSecuenciaPrincipal o su secuencia es nula.", this);
            return false;
        }

        bool tieneJuanchi = false;
        bool tieneGachi = false;
        bool tienePachi = false;
        IReadOnlyList<ParticipanteDialogo> participantes = demo.Secuencia.Participantes;
        for (int i = 0; i < participantes.Count; i++)
        {
            PerfilDialogador p = participantes[i] != null ? participantes[i].Perfil : null;
            if (p == juanchi) tieneJuanchi = true;
            else if (p == gachi) tieneGachi = true;
            else if (p == pachi) tienePachi = true;
        }

        HashSet<Sprite> defaults = new HashSet<Sprite>();
        if (juanchi != null && juanchi.RetratoPorDefecto != null) defaults.Add(juanchi.RetratoPorDefecto);
        if (gachi != null && gachi.RetratoPorDefecto != null) defaults.Add(gachi.RetratoPorDefecto);
        if (pachi != null && pachi.RetratoPorDefecto != null) defaults.Add(pachi.RetratoPorDefecto);

        HashSet<Sprite> overridesDistintos = new HashSet<Sprite>();
        IReadOnlyList<IntervencionDialogo> intervenciones = demo.Secuencia.Intervenciones;
        for (int i = 0; i < intervenciones.Count; i++)
        {
            Sprite ov = intervenciones[i] != null ? intervenciones[i].RetratoOverride : null;
            if (ov != null && !defaults.Contains(ov))
            {
                overridesDistintos.Add(ov);
            }
        }

        bool ok = tieneJuanchi && tieneGachi && tienePachi && defaults.Count == 3 && overridesDistintos.Count >= 6;
        if (!ok)
        {
            Debug.LogError($"[DialogoJRPG][F19] DemoSecuenciaPrincipal incompleta: J={tieneJuanchi}, G={tieneGachi}, P={tienePachi}, defaults={defaults.Count}, overrides={overridesDistintos.Count}.", this);
        }

        return ok;
    }

    private OrquestadorDialogoJRPG InstanciarSistemaPrueba(string nombre)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(RutaPrefabSistema);
        if (prefab == null)
        {
            Debug.LogError($"[DialogoJRPG] No se encontró el prefab en {RutaPrefabSistema}", this);
            return null;
        }

        GameObject instancia = Instantiate(prefab);
        instancia.name = nombre;
        return instancia.GetComponent<OrquestadorDialogoJRPG>();
    }

    private PerfilDialogador CargarPerfilOPlaceholder(string rutaAsset, string nombreFallback, Color colorFallback)
    {
        PerfilDialogador perfil = AssetDatabase.LoadAssetAtPath<PerfilDialogador>(rutaAsset);
        if (perfil != null)
        {
            return perfil;
        }

        PerfilDialogador temporal = ScriptableObject.CreateInstance<PerfilDialogador>();
        temporal.ConfigurarEnRuntime(nombreFallback, CrearSpritePrueba(colorFallback));
        recursosTemporales.Add(temporal);
        return temporal;
    }

    private Sprite CrearSpritePrueba(Color color)
    {
        Texture2D tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color[] pixels = new Color[16 * 16];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = color;
        }

        tex.SetPixels(pixels);
        tex.Apply();
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
        recursosTemporales.Add(tex);
        recursosTemporales.Add(sprite);
        return sprite;
    }

    private static void AvanzarLineaCompleta(OrquestadorDialogoJRPG orquestador)
    {
        if (orquestador == null || !orquestador.EstaActivo)
        {
            return;
        }

        if (orquestador.EstadoActual == EstadoDialogo.Escribiendo)
        {
            orquestador.ProcesarAvance();
        }

        if (orquestador.EstadoActual == EstadoDialogo.EsperandoAvance)
        {
            orquestador.ProcesarAvance();
        }
    }

    private List<GameObject> PausarDemoEscena()
    {
        var pausados = new List<GameObject>();
        OrquestadorDialogoJRPG[] orquestadores = FindObjectsByType<OrquestadorDialogoJRPG>();
        for (int i = 0; i < orquestadores.Length; i++)
        {
            if (orquestadores[i] != null && orquestadores[i].gameObject.activeSelf)
            {
                orquestadores[i].CancelarYLimpiar();
                orquestadores[i].gameObject.SetActive(false);
                pausados.Add(orquestadores[i].gameObject);
            }
        }

        return pausados;
    }

    private static void RestaurarDemoEscena(List<GameObject> pausados)
    {
        for (int i = 0; i < pausados.Count; i++)
        {
            if (pausados[i] != null)
            {
                pausados[i].SetActive(true);
            }
        }

        DisparadorSecuenciaDialogo[] disparadores = FindObjectsByType<DisparadorSecuenciaDialogo>();
        for (int i = 0; i < disparadores.Length; i++)
        {
            if (disparadores[i] != null && disparadores[i].gameObject.name == "DemoSecuenciaPrincipal")
            {
                disparadores[i].Disparar();
                break;
            }
        }
    }

    private void LimpiarRecursosTemporales()
    {
        for (int i = 0; i < recursosTemporales.Count; i++)
        {
            if (recursosTemporales[i] != null)
            {
                Destroy(recursosTemporales[i]);
            }
        }

        recursosTemporales.Clear();
    }
}
#endif
