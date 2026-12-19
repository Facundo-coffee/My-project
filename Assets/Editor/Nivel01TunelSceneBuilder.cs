#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Juanchi.EditorTools
{
    /// <summary>
    /// Construye los 58 assets Tile repetibles del túnel (regla §5 Tileset vs Setpieces),
    /// limpia tiles obsoletos y arma <c>Assets/Scenes/Nivel_01/Nivel_01_Tunel.unity</c>
    /// combinando Grid (3 Tilemaps) + Setpieces_Tunel + Props_Tunel a escala 1:1.
    /// </summary>
    [InitializeOnLoad]
    public static class Nivel01TunelSceneBuilder
    {
        private const string TilesetPath = "Assets/Environment/EstacionAdrogue/Tunel/EstacionAdrogue_Tunel_Tileset.aseprite";
        private const string TileSetAssetPath = "Assets/Environment/EstacionAdrogue/Tunel/Tunel.tileset";
        private const string TilesFolder = "Assets/Environment/EstacionAdrogue/Tunel/Tiles";
        private const string SetpiecesFolder = "Assets/Environment/EstacionAdrogue/Tunel/Setpieces";
        private const string PropsFolder = "Assets/Environment/EstacionAdrogue/Tunel/Props";
        private const string SceneFolder = "Assets/Scenes/Nivel_01";
        private const string ScenePath = SceneFolder + "/Nivel_01_Tunel.unity";
        private const string SpriteLitMaterialGuid = "a97c105638bdf8b4a8650670310a4cd3";
        private const string SessionAutoBuildKey = "Juanchi.Nivel01TunelSceneBuilder.V9PaintFromTileSet";

        private static readonly string[][] TileLogicalNames =
        {
            // Fila 0 (y=0..15, 6 tiles _0.._5): Bóveda limpia repetible
            new[]
            {
                "boveda_clave_t", "boveda_media_y", "boveda_baja_w", "boveda_reflejo_h",
                "boveda_cornisa", "boveda_sombra_ext"
            },
            // Fila 1 (y=16..31, 8 tiles _6.._13): Bóveda lateral + canaleta metálica
            new[]
            {
                "boveda_lat_y", "boveda_lat_p", "canaleta_tramo_a", "canaleta_tramo_b",
                "canaleta_soporte_techo", "canaleta_soporte_lum", "canaleta_union_izq", "canaleta_union_der"
            },
            // Fila 2 (y=32..47, 6 tiles _14.._19): Muro yeso blanco limpio
            new[]
            {
                "muro_yeso_a", "muro_yeso_b", "muro_yeso_c", "muro_yeso_humedad",
                "muro_yeso_top", "muro_yeso_junta"
            },
            // Fila 3 (y=48..63, 9 tiles _20.._28): Zócalo negro + cañería
            new[]
            {
                "zocalo_dado_a", "zocalo_dado_b", "zocalo_dado_c", "zocalo_linea_divisoria",
                "zocalo_divisoria_ao", "caneria_horiz_a", "caneria_horiz_zocalo", "caneria_soporte", "caneria_vertical"
            },
            // Fila 4 (y=64..79, 9 tiles _29.._37): Piso hormigón limpio (juntas V/H)
            new[]
            {
                "piso_base_s", "piso_junta_horiz", "piso_junta_vert", "piso_junta_cruz",
                "piso_sombra_zocalo_a", "piso_sombra_zocalo_b", "piso_sutil_desgaste",
                "piso_borde_anden", "piso_frente_oscuro"
            },
            // Fila 5 (y=80..95, 4 tiles _38.._41): Barandas rectas repetibles
            new[]
            {
                "baranda_poste", "baranda_horiz", "baranda_remate_izq", "baranda_remate_der"
            },
            // Fila 6 (y=96..111, 5 tiles _42.._46): Luminarias modulares
            new[]
            {
                "luminaria_enc_izq", "luminaria_enc_centro", "luminaria_enc_der", "luminaria_apagada", "luminaria_halo"
            },
            // Fila 7 (y=112..127, 6 tiles _47.._52): Cartelería frontal modular
            new[]
            {
                "cartel_panel_vacio", "cartel_flecha_der", "cartel_flecha_izq",
                "cartel_anden_txt", "cartel_salida_txt", "cartel_placa_num"
            },
            // Fila 8 (y=128..143, 5 tiles _53.._57): Transiciones rectas
            new[]
            {
                "transicion_muro_boveda", "transicion_pilastra_muro", "transicion_base_pilastra",
                "transicion_umbral_piso", "transicion_sombra_acceso"
            },
        };

        private static readonly int ExpectedTileCount = TileLogicalNames.Sum(r => r.Length); // 58

        static Nivel01TunelSceneBuilder()
        {
            EditorApplication.delayCall += TryAutoBuildOnce;
        }

        private static void TryAutoBuildOnce()
        {
            if (Application.isPlaying || Application.isBatchMode)
                return;

            if (SessionState.GetBool(SessionAutoBuildKey, false))
                return;

            SessionState.SetBool(SessionAutoBuildKey, true);

            if (File.Exists(ScenePath) && File.Exists(TileSetAssetPath))
            {
                bool isAlreadyActive = SceneManager.GetActiveScene().path == ScenePath;
                PaintExistingSceneFromTileSetInternal(keepOpen: isAlreadyActive, onlyIfEmpty: true);
                return;
            }

            int currentTiles = AssetDatabase.IsValidFolder(TilesFolder)
                ? AssetDatabase.FindAssets("t:TileBase", new[] { TilesFolder }).Length
                : 0;
            bool needsRebuild = !File.Exists(ScenePath) || currentTiles != ExpectedTileCount;
            if (!needsRebuild)
                return;

            bool openInEditor = SceneManager.GetActiveScene().path == ScenePath;
            BuildAllInternal(openInEditor: openInEditor);
        }

        [MenuItem("Tools/Juanchi/Pintar Tiles en Nivel_01_Tunel (desde Tunel.tileset)")]
        public static void PaintExistingSceneFromTileSet()
        {
            if (!File.Exists(ScenePath))
            {
                BuildAll();
                return;
            }

            bool isAlreadyActive = SceneManager.GetActiveScene().path == ScenePath;
            if (!isAlreadyActive && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            PaintExistingSceneFromTileSetInternal(keepOpen: true, onlyIfEmpty: false);
        }

        [MenuItem("Tools/Juanchi/Construir Escena Nivel_01_Tunel")]
        public static void BuildAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            BuildAllInternal(openInEditor: true);
        }

        private static void PaintExistingSceneFromTileSetInternal(bool keepOpen, bool onlyIfEmpty)
        {
            var tiles = LoadTilesFromTileSet();
            if (tiles.Count == 0)
            {
                Debug.LogError($"[Nivel01TunelSceneBuilder] No se pudieron cargar Tiles desde {TileSetAssetPath} ni desde {TilesFolder}.");
                return;
            }

            var previousActive = SceneManager.GetActiveScene();
            bool wasAlreadyOpen = previousActive.path == ScenePath;
            Scene scene = wasAlreadyOpen
                ? previousActive
                : EditorSceneManager.OpenScene(ScenePath, keepOpen ? OpenSceneMode.Single : OpenSceneMode.Additive);

            var tilemaps = new Dictionary<string, Tilemap>(StringComparer.Ordinal);
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var tm in root.GetComponentsInChildren<Tilemap>(true))
                    tilemaps[tm.gameObject.name] = tm;
            }

            tilemaps.TryGetValue("Tilemap_Fondo", out var tmFondo);
            tilemaps.TryGetValue("Tilemap_Piso", out var tmPiso);
            tilemaps.TryGetValue("Tilemap_Estructura", out var tmEstructura);

            if (onlyIfEmpty)
            {
                int totalUsed = (tmFondo != null ? tmFondo.GetUsedTilesCount() : 0)
                              + (tmPiso != null ? tmPiso.GetUsedTilesCount() : 0)
                              + (tmEstructura != null ? tmEstructura.GetUsedTilesCount() : 0);
                if (totalUsed > 0)
                {
                    if (!wasAlreadyOpen && !keepOpen)
                    {
                        if (previousActive.IsValid())
                            SceneManager.SetActiveScene(previousActive);
                        EditorSceneManager.CloseScene(scene, true);
                    }
                    return;
                }
            }

            if (tmFondo != null)
            {
                tmFondo.ClearAllTiles();
                PaintFondo(tmFondo, tiles);
                tmFondo.RefreshAllTiles();
                EditorUtility.SetDirty(tmFondo);
            }
            if (tmPiso != null)
            {
                tmPiso.ClearAllTiles();
                PaintPiso(tmPiso, tiles);
                tmPiso.RefreshAllTiles();
                EditorUtility.SetDirty(tmPiso);
            }
            if (tmEstructura != null)
            {
                tmEstructura.ClearAllTiles();
                PaintEstructura(tmEstructura, tiles);
                tmEstructura.RefreshAllTiles();
                EditorUtility.SetDirty(tmEstructura);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            if (!wasAlreadyOpen && !keepOpen)
            {
                if (previousActive.IsValid())
                    SceneManager.SetActiveScene(previousActive);
                EditorSceneManager.CloseScene(scene, true);
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[Nivel01TunelSceneBuilder] Tilemaps pintados en {ScenePath} usando {tiles.Count} tiles (desde {TileSetAssetPath}).");
        }

        private static Dictionary<(int row, int col), Tile> LoadTilesFromTileSet()
        {
            var result = new Dictionary<(int row, int col), Tile>();
            var indexToCoord = BuildIndexToCoordMap();

            if (File.Exists(TileSetAssetPath))
            {
                var subTiles = AssetDatabase.LoadAllAssetsAtPath(TileSetAssetPath).OfType<Tile>().ToList();
                if (subTiles.Count < ExpectedTileCount)
                {
                    AssetDatabase.ImportAsset(TileSetAssetPath, ImportAssetOptions.ForceUpdate);
                    subTiles = AssetDatabase.LoadAllAssetsAtPath(TileSetAssetPath).OfType<Tile>().ToList();
                }

                foreach (var tile in subTiles)
                {
                    string lookupName = tile.sprite != null ? tile.sprite.name : tile.name;
                    if (TryResolveTileCoord(lookupName, tile.sprite, indexToCoord, out var coord))
                        result[coord] = tile;
                }

                Debug.Log($"[Nivel01TunelSceneBuilder] Sub-assets cargados desde {TileSetAssetPath}: {subTiles.Count}, mapeados: {result.Count}.");
            }

            // Fallback a assets individuales en Tiles/ para cualquier celda faltante
            for (int row = 0; row < TileLogicalNames.Length; row++)
            {
                for (int col = 0; col < TileLogicalNames[row].Length; col++)
                {
                    if (result.ContainsKey((row, col)))
                        continue;

                    string path = $"{TilesFolder}/Tunel_r{row}_c{col}_{TileLogicalNames[row][col]}.asset";
                    var fallback = AssetDatabase.LoadAssetAtPath<Tile>(path);
                    if (fallback != null)
                        result[(row, col)] = fallback;
                }
            }

            return result;
        }

        private static Dictionary<int, (int row, int col)> BuildIndexToCoordMap()
        {
            var indexToCoord = new Dictionary<int, (int row, int col)>();
            int flatIdx = 0;
            for (int r = 0; r < TileLogicalNames.Length; r++)
            {
                for (int c = 0; c < TileLogicalNames[r].Length; c++)
                {
                    indexToCoord[flatIdx] = (r, c);
                    flatIdx++;
                }
            }
            return indexToCoord;
        }

        private static bool TryResolveTileCoord(
            string name,
            Sprite sprite,
            Dictionary<int, (int row, int col)> indexToCoord,
            out (int row, int col) coord)
        {
            if (!string.IsNullOrEmpty(name))
            {
                int underscore = name.LastIndexOf('_');
                if (underscore >= 0
                    && int.TryParse(name.Substring(underscore + 1), out int parsedIdx)
                    && indexToCoord.TryGetValue(parsedIdx, out coord))
                {
                    return true;
                }
            }

            if (sprite != null)
            {
                float texHeight = sprite.texture != null ? sprite.texture.height : 160f;
                int col = Mathf.RoundToInt(sprite.rect.x / 16f);
                int row = Mathf.RoundToInt((texHeight - sprite.rect.y - 16f) / 16f);
                if (row >= 0 && row < TileLogicalNames.Length && col >= 0 && col < TileLogicalNames[row].Length)
                {
                    coord = (row, col);
                    return true;
                }
            }

            coord = default;
            return false;
        }

        private static void BuildAllInternal(bool openInEditor)
        {
            EnsureFolder(TilesFolder);
            EnsureFolder(SceneFolder);

            AssetDatabase.ImportAsset(TilesetPath, ImportAssetOptions.ForceUpdate);
            foreach (string sp in new[] { "Tunel_Setpiece_EscaleraIzq.aseprite", "Tunel_Setpiece_EscaleraDer.aseprite", "Tunel_Setpiece_ArcoBoveda.aseprite" })
            {
                string spPath = $"{SetpiecesFolder}/{sp}";
                if (File.Exists(spPath))
                    AssetDatabase.ImportAsset(spPath, ImportAssetOptions.ForceUpdate);
            }

            var sprites = LoadTilesetSprites();

            if (sprites.Count < ExpectedTileCount)
            {
                Debug.LogError($"[Nivel01TunelSceneBuilder] Se esperaban {ExpectedTileCount} sub-sprites en {TilesetPath}, pero se cargaron {sprites.Count}.");
                return;
            }

            var fallbackTiles = CreateOrUpdateTileAssets(sprites);
            var tiles = File.Exists(TileSetAssetPath) ? LoadTilesFromTileSet() : fallbackTiles;
            if (tiles.Count == 0)
                tiles = fallbackTiles;

            BuildAndSaveScene(tiles, openInEditor);
            Debug.Log($"[Nivel01TunelSceneBuilder] Escena actualizada en {ScenePath} con {tiles.Count} Tiles + 3 Setpieces.");
        }

        private static Dictionary<(int row, int col), Sprite> LoadTilesetSprites()
        {
            var result = new Dictionary<(int row, int col), Sprite>();
            var indexToCoord = BuildIndexToCoordMap();

            var subAssets = AssetDatabase.LoadAllAssetsAtPath(TilesetPath);
            foreach (var obj in subAssets)
            {
                if (obj is not Sprite sprite)
                    continue;

                if (Mathf.RoundToInt(sprite.rect.width) != 16 || Mathf.RoundToInt(sprite.rect.height) != 16)
                    continue;

                if (TryResolveTileCoord(sprite.name, sprite, indexToCoord, out var coord))
                    result[coord] = sprite;
            }
            return result;
        }

        private static Dictionary<(int row, int col), Tile> CreateOrUpdateTileAssets(Dictionary<(int row, int col), Sprite> sprites)
        {
            var tiles = new Dictionary<(int row, int col), Tile>();
            var expectedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int row = 0; row < TileLogicalNames.Length; row++)
            {
                for (int col = 0; col < TileLogicalNames[row].Length; col++)
                {
                    if (!sprites.TryGetValue((row, col), out var sprite))
                    {
                        Debug.LogWarning($"[Nivel01TunelSceneBuilder] Falta sprite en fila {row}, col {col}.");
                        continue;
                    }

                    string logicalName = TileLogicalNames[row][col];
                    string assetPath = $"{TilesFolder}/Tunel_r{row}_c{col}_{logicalName}.asset";
                    expectedPaths.Add(assetPath);

                    var tile = AssetDatabase.LoadAssetAtPath<Tile>(assetPath);
                    if (tile == null)
                    {
                        tile = ScriptableObject.CreateInstance<Tile>();
                        tile.name = Path.GetFileNameWithoutExtension(assetPath);
                        tile.sprite = sprite;
                        tile.color = Color.white;
                        tile.colliderType = Tile.ColliderType.None;
                        AssetDatabase.CreateAsset(tile, assetPath);
                    }
                    else
                    {
                        tile.sprite = sprite;
                        tile.color = Color.white;
                        tile.colliderType = Tile.ColliderType.None;
                        EditorUtility.SetDirty(tile);
                    }

                    tiles[(row, col)] = tile;
                }
            }

            // Eliminar assets Tile obsoletos de versiones anteriores
            foreach (string guid in AssetDatabase.FindAssets("t:TileBase", new[] { TilesFolder }))
            {
                string existing = AssetDatabase.GUIDToAssetPath(guid);
                if (!expectedPaths.Contains(existing))
                    AssetDatabase.DeleteAsset(existing);
            }

            AssetDatabase.SaveAssets();
            return tiles;
        }

        private static void BuildAndSaveScene(Dictionary<(int row, int col), Tile> tiles, bool openInEditor)
        {
            var previousActive = SceneManager.GetActiveScene();
            var scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                openInEditor ? NewSceneMode.Single : NewSceneMode.Additive
            );
            SceneManager.SetActiveScene(scene);

            // 1. Cámara 480x270 @ 16 PPU (30x17 tiles)
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.transform.position = new Vector3(15f, 8.5f, -10f);

            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 8.4375f;
            cam.backgroundColor = new Color32(0x11, 0x11, 0x14, 0xFF);
            cam.clearFlags = CameraClearFlags.SolidColor;

            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UniversalAdditionalCameraData>();

            var ppc = camGo.AddComponent<PixelPerfectCamera>();
            ppc.assetsPPU = 16;
            ppc.refResolutionX = 480;
            ppc.refResolutionY = 270;
            ppc.upscaleRT = true;

            // 2. Luz Global 2D URP
            var lightGo = new GameObject("Global Light 2D");
            var globalLight = lightGo.AddComponent<Light2D>();
            globalLight.lightType = Light2D.LightType.Global;
            globalLight.color = Color.white;
            globalLight.intensity = 1f;

            // 3. Grid (solo superficies repetibles simples según §5)
            var rootEnv = new GameObject("Tunel_Ejemplo");
            var gridGo = new GameObject("Grid");
            gridGo.transform.SetParent(rootEnv.transform, false);
            var grid = gridGo.AddComponent<Grid>();
            grid.cellSize = new Vector3(1f, 1f, 0f);
            grid.cellGap = Vector3.zero;
            grid.cellLayout = GridLayout.CellLayout.Rectangle;

            Material spriteLitMat = LoadSpriteLitMaterial();
            var tmFondo = CreateTilemapLayer(gridGo.transform, "Tilemap_Fondo", -30, spriteLitMat);
            var tmPiso = CreateTilemapLayer(gridGo.transform, "Tilemap_Piso", -20, spriteLitMat);
            var tmEstructura = CreateTilemapLayer(gridGo.transform, "Tilemap_Estructura", -10, spriteLitMat);

            PaintFondo(tmFondo, tiles);
            PaintPiso(tmPiso, tiles);
            PaintEstructura(tmEstructura, tiles);

            // 4. Setpieces continuos 1:1 (escaleras 2.5D y arcos completos, SIN tilear diagonales)
            var setpiecesGo = new GameObject("Setpieces_Tunel");
            setpiecesGo.transform.SetParent(rootEnv.transform, false);
            PlaceSetpieces(setpiecesGo.transform, spriteLitMat);

            // 5. Props 1:1 sueltos
            var propsGo = new GameObject("Props_Tunel");
            propsGo.transform.SetParent(rootEnv.transform, false);
            PlaceProps(propsGo.transform, spriteLitMat);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            if (!openInEditor)
            {
                if (previousActive.IsValid())
                    SceneManager.SetActiveScene(previousActive);
                EditorSceneManager.CloseScene(scene, true);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static Tilemap CreateTilemapLayer(Transform parent, string name, int sortingOrder, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var tilemap = go.AddComponent<Tilemap>();
            var renderer = go.AddComponent<TilemapRenderer>();
            renderer.sortingOrder = sortingOrder;
            if (mat != null)
                renderer.sharedMaterial = mat;
            return tilemap;
        }

        private static void PaintFondo(Tilemap tm, Dictionary<(int row, int col), Tile> tiles)
        {
            for (int x = 0; x < 30; x++)
            {
                bool isLampHalo = x is 5 or 6 or 11 or 12 or 18 or 19 or 24 or 25;

                // Bóveda limpia sin cortes diagonales (y=13..16)
                Set(tm, x, 16, tiles, 0, 0);
                Set(tm, x, 15, tiles, 0, 1);
                Set(tm, x, 14, tiles, 0, isLampHalo ? 3 : 2);
                Set(tm, x, 13, tiles, 0, 4); // cornisa

                // Muro yeso (y=11..12) + Zócalo negro (y=9..10)
                bool isJoint = x == 15;
                Set(tm, x, 12, tiles, 2, isJoint ? 5 : 4);
                Set(tm, x, 11, tiles, 2, isJoint ? 5 : (x == 9 ? 3 : 0));
                Set(tm, x, 10, tiles, 3, 4);
                Set(tm, x, 9, tiles, 3, (x is 8 or 20) ? 2 : 0);
            }
        }

        private static void PaintPiso(Tilemap tm, Dictionary<(int row, int col), Tile> tiles)
        {
            int[] seamCols = { 4, 10, 16, 22 };

            for (int x = 0; x < 30; x++)
            {
                // Borde primer plano (y=0..1)
                Set(tm, x, 0, tiles, 4, 8);
                Set(tm, x, 1, tiles, 4, 7);

                bool isSeamCol = seamCols.Contains(x);

                // Piso caminable limpio (y=2..7) con juntas V/H repetibles
                for (int y = 2; y <= 7; y++)
                {
                    int col = 0;
                    if (y == 5 && isSeamCol) col = 3;
                    else if (y == 5) col = 1;
                    else if (isSeamCol) col = 2;
                    Set(tm, x, y, tiles, 4, col);
                }

                // Sombra AO bajo zócalo (y=8)
                Set(tm, x, 8, tiles, 4, isSeamCol ? 5 : 4);
            }
        }

        private static void PaintEstructura(Tilemap tm, Dictionary<(int row, int col), Tile> tiles)
        {
            // Soportes y bandeja metálica superior
            foreach (int hx in new[] { 2, 8, 15, 21, 27 })
                Set(tm, hx, 16, tiles, 1, 4);

            for (int x = 0; x < 30; x++)
            {
                int col = 2;
                if (x is 8 or 21) col = 3;
                else if (x is 5 or 11 or 18 or 24) col = 5;
                Set(tm, x, 15, tiles, 1, col);
            }

            // Cañerías horizontales sobre muro y zócalo
            for (int x = 0; x < 30; x++)
                Set(tm, x, 12, tiles, 3, (x is 7 or 13 or 19 or 25) ? 7 : 5);

            for (int x = 8; x <= 21; x++)
                Set(tm, x, 9, tiles, 3, 6);
        }

        private static void PlaceSetpieces(Transform parent, Material mat)
        {
            // 5 arcos continuos curvados hacia +X alineados sobre la cornisa (y=12.5)
            foreach (float ax in new[] { 5.5f, 11.5f, 17.5f, 23.5f, 29.5f })
                SpawnStandalone(parent, SetpiecesFolder, "Tunel_Setpiece_ArcoBoveda.aseprite", new Vector3(ax, 12.25f, 0f), -25, mat);

            // Escaleras continuas 2.5D con barandas estructurales y AO (PPU=16, 1:1 exacto)
            SpawnStandalone(parent, SetpiecesFolder, "Tunel_Setpiece_EscaleraIzq.aseprite", new Vector3(4.5f, 4.0f, 0f), -15, mat);
            SpawnStandalone(parent, SetpiecesFolder, "Tunel_Setpiece_EscaleraDer.aseprite", new Vector3(24.5f, 4.0f, 0f), -15, mat);
        }

        private static void PlaceProps(Transform parent, Material mat)
        {
            foreach (float lx in new[] { 6.5f, 12.5f, 18.5f, 24.5f })
                SpawnStandalone(parent, PropsFolder, "Tunel_Luminaria.aseprite", new Vector3(lx, 14.35f, 0f), -8, mat);

            SpawnStandalone(parent, PropsFolder, "Tunel_CartelAnden.aseprite", new Vector3(15.0f, 11.0f, 0f), -10, mat);
            SpawnStandalone(parent, PropsFolder, "Tunel_Graffiti.aseprite", new Vector3(10.5f, 10.8f, 0f), -25, mat);
            SpawnStandalone(parent, PropsFolder, "Tunel_Rejilla.aseprite", new Vector3(15.0f, 4.75f, 0f), -18, mat);
            SpawnStandalone(parent, PropsFolder, "Tunel_Baranda.aseprite", new Vector3(1.5f, 1.2f, 0f), 5, mat);
        }

        private static void SpawnStandalone(Transform parent, string folder, string fileName, Vector3 position, int sortingOrder, Material mat)
        {
            string path = $"{folder}/{fileName}";
            var sprite = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
            if (sprite == null)
            {
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                sprite = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
            }

            if (sprite == null)
            {
                Debug.LogWarning($"[Nivel01TunelSceneBuilder] No se encontró Sprite en {path}.");
                return;
            }

            var go = new GameObject(Path.GetFileNameWithoutExtension(fileName));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = Vector3.one;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortingOrder;
            if (mat != null)
                sr.sharedMaterial = mat;
        }

        private static Material LoadSpriteLitMaterial()
        {
            string matPath = AssetDatabase.GUIDToAssetPath(SpriteLitMaterialGuid);
            return string.IsNullOrEmpty(matPath) ? null : AssetDatabase.LoadAssetAtPath<Material>(matPath);
        }

        private static void Set(Tilemap tm, int x, int y, Dictionary<(int row, int col), Tile> tiles, int row, int col)
        {
            if (tiles.TryGetValue((row, col), out var tile))
                tm.SetTile(new Vector3Int(x, y, 0), tile);
        }

        private static void EnsureFolder(string assetFolderPath)
        {
            string[] parts = assetFolderPath.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
#endif
