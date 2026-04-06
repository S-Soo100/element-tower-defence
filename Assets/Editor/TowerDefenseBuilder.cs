using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class TowerDefenseBuilder
{
    private const string AssetsRoot = "Assets";
    private const string SpritesPath = "Assets/Sprites/Placeholders";
    private const string SOPath = "Assets/ScriptableObjects";
    private const string PrefabPath = "Assets/Prefabs";
    private const string ScenesPath = "Assets/Scenes";
    private const string FontsPath = "Assets/Fonts";

    private static TMP_FontAsset s_koreanFont;

    // =====================================================================
    // MAIN ENTRY POINT
    // =====================================================================

    [MenuItem("TowerDefense/Build All")]
    public static void BuildAll()
    {
        try
        {
            EditorUtility.DisplayProgressBar("Building Tower Defense", "Creating directories...", 0.0f);
            CreateDirectories();

            EditorUtility.DisplayProgressBar("Building Tower Defense", "Creating Korean font...", 0.05f);
            s_koreanFont = CreateKoreanFontAsset();

            EditorUtility.DisplayProgressBar("Building Tower Defense", "Creating sprites...", 0.1f);
            var sprites = CreateSprites();

            EditorUtility.DisplayProgressBar("Building Tower Defense", "Creating ScriptableObjects...", 0.3f);
            var sos = CreateScriptableObjects(sprites);

            EditorUtility.DisplayProgressBar("Building Tower Defense", "Creating prefabs...", 0.5f);
            var prefabs = CreatePrefabs(sprites, sos);

            EditorUtility.DisplayProgressBar("Building Tower Defense", "Setting up scenes...", 0.7f);
            SetupTitleScene();
            SetupGameScene(sprites, sos, prefabs);
            SetupVictoryScene();
            SetupDefeatScene();

            EditorUtility.DisplayProgressBar("Building Tower Defense", "Registering build settings...", 0.95f);
            RegisterBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        Debug.Log("[TowerDefense] Build All completed successfully!");
    }

    // =====================================================================
    // DIRECTORIES
    // =====================================================================

    private static void CreateDirectories()
    {
        EnsureDir("Assets/Sprites");
        EnsureDir(SpritesPath);
        EnsureDir(SOPath);
        EnsureDir(PrefabPath);
        EnsureDir(FontsPath);
    }

    // =====================================================================
    // KOREAN FONT
    // =====================================================================

    private static TMP_FontAsset CreateKoreanFontAsset()
    {
        // Korean font disabled — UI uses English text with default LiberationSans SDF
        return null;
    }

    private static void EnsureDir(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = path.Substring(0, path.LastIndexOf('/'));
            string folder = path.Substring(path.LastIndexOf('/') + 1);
            AssetDatabase.CreateFolder(parent, folder);
        }
    }

    // =====================================================================
    // SPRITES
    // =====================================================================

    private static Dictionary<string, Sprite> CreateSprites()
    {
        var sprites = new Dictionary<string, Sprite>();

        // Tiles — solid squares
        sprites["tile_path"]       = MakeSolidSprite("tile_path",       32, 32, HexColor("8B4513"));
        sprites["tile_placeable"]  = MakeSolidSprite("tile_placeable",  32, 32, HexColor("228B22"));
        sprites["tile_background"] = MakeSolidSprite("tile_background", 32, 32, HexColor("006400"));

        // Towers — solid squares
        sprites["tower_archer"] = MakeSolidSprite("tower_archer", 32, 32, HexColor("4169E1"));
        sprites["tower_cannon"] = MakeSolidSprite("tower_cannon", 32, 32, HexColor("DC143C"));
        sprites["tower_ice"]    = MakeSolidSprite("tower_ice",    32, 32, HexColor("00BFFF"));

        // Enemies
        sprites["enemy_goblin"]   = MakeCircleSprite("enemy_goblin",   24, 24, HexColor("ADFF2F"));
        sprites["enemy_orc"]      = MakeCircleSprite("enemy_orc",      28, 28, HexColor("FF8C00"));
        sprites["enemy_gargoyle"] = MakeDiamondSprite("enemy_gargoyle",24, 24, HexColor("9400D3"));
        sprites["enemy_dragon"]   = MakeDragonSprite("enemy_dragon",   48, 48);

        // Base & spawn
        sprites["base"]        = MakeBaseSprite("base",        64, 64);
        sprites["spawn_point"] = MakeXMarkSprite("spawn_point",32, 32, HexColor("FF0000"));

        // Projectiles
        sprites["proj_arrow"]      = MakeSolidSprite("proj_arrow",      8,  8,  HexColor("FFD700"));
        sprites["proj_cannonball"] = MakeCircleSprite("proj_cannonball",12, 12, HexColor("FF4500"));
        sprites["proj_ice"]        = MakeSolidSprite("proj_ice",         8,  8,  HexColor("87CEEB"));

        // Highlights
        sprites["highlight_green"] = MakeSemiTransparentSprite("highlight_green", 32, 32, new Color(0f, 1f, 0f, 0.4f));
        sprites["highlight_red"]   = MakeSemiTransparentSprite("highlight_red",   32, 32, new Color(1f, 0f, 0f, 0.4f));

        return sprites;
    }

    private static Sprite MakeSolidSprite(string name, int w, int h, Color color)
    {
        var tex = new Texture2D(w, h);
        var pixels = new Color[w * h];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
        tex.SetPixels(pixels);
        tex.Apply();
        return SaveSprite(name, tex, w, h);
    }

    private static Sprite MakeSemiTransparentSprite(string name, int w, int h, Color color)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var pixels = new Color[w * h];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
        tex.SetPixels(pixels);
        tex.Apply();
        return SaveSprite(name, tex, w, h);
    }

    private static Sprite MakeCircleSprite(string name, int w, int h, Color color)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        float cx = w / 2f, cy = h / 2f, r = Mathf.Min(w, h) / 2f - 1f;
        var pixels = new Color[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = x - cx, dy = y - cy;
                pixels[y * w + x] = (dx * dx + dy * dy <= r * r) ? color : Color.clear;
            }
        tex.SetPixels(pixels);
        tex.Apply();
        return SaveSprite(name, tex, w, h);
    }

    private static Sprite MakeDiamondSprite(string name, int w, int h, Color color)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        float cx = w / 2f, cy = h / 2f;
        var pixels = new Color[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = Mathf.Abs(x - cx) / (w / 2f);
                float dy = Mathf.Abs(y - cy) / (h / 2f);
                pixels[y * w + x] = (dx + dy <= 1f) ? color : Color.clear;
            }
        tex.SetPixels(pixels);
        tex.Apply();
        return SaveSprite(name, tex, w, h);
    }

    private static Sprite MakeDragonSprite(string name, int w, int h)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color inner = HexColor("1C1C1C");
        Color border = Color.red;
        float cx = w / 2f, cy = h / 2f;
        float outerR = Mathf.Min(w, h) / 2f - 1f;
        float innerR = outerR - 3f;
        var pixels = new Color[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = x - cx, dy = y - cy;
                float dist2 = dx * dx + dy * dy;
                if (dist2 <= innerR * innerR)      pixels[y * w + x] = inner;
                else if (dist2 <= outerR * outerR) pixels[y * w + x] = border;
                else                               pixels[y * w + x] = Color.clear;
            }
        tex.SetPixels(pixels);
        tex.Apply();
        return SaveSprite(name, tex, w, h);
    }

    private static Sprite MakeBaseSprite(string name, int w, int h)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color fill = Color.white;
        Color border = new Color(0.5f, 0.5f, 0.5f);
        int bw = 3;
        var pixels = new Color[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                pixels[y * w + x] = (x < bw || x >= w - bw || y < bw || y >= h - bw) ? border : fill;
        tex.SetPixels(pixels);
        tex.Apply();
        return SaveSprite(name, tex, w, h);
    }

    private static Sprite MakeXMarkSprite(string name, int w, int h, Color color)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var pixels = new Color[w * h];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;
        int thickness = 3;
        for (int i = 0; i < Mathf.Min(w, h); i++)
        {
            for (int t = -thickness; t <= thickness; t++)
            {
                // Diagonal \
                int x1 = Mathf.Clamp(i + t, 0, w - 1);
                int y1 = Mathf.Clamp(i, 0, h - 1);
                pixels[y1 * w + x1] = color;
                // Diagonal /
                int x2 = Mathf.Clamp(w - 1 - i + t, 0, w - 1);
                int y2 = Mathf.Clamp(i, 0, h - 1);
                pixels[y2 * w + x2] = color;
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return SaveSprite(name, tex, w, h);
    }

    private static Sprite SaveSprite(string name, Texture2D tex, int w, int h)
    {
        string pngPath = Path.Combine(Application.dataPath, "Sprites", "Placeholders", name + ".png");
        File.WriteAllBytes(pngPath, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);

        string assetPath = $"{SpritesPath}/{name}.png";
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

        var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = 32;
        importer.alphaIsTransparency = true;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        EditorUtility.SetDirty(importer);
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    private static Color HexColor(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }

    // =====================================================================
    // SCRIPTABLE OBJECTS
    // =====================================================================

    private static Dictionary<string, ScriptableObject> CreateScriptableObjects(Dictionary<string, Sprite> sprites)
    {
        var sos = new Dictionary<string, ScriptableObject>();

        // EnemyData
        sos["EnemyData_Goblin"]   = CreateEnemyData("EnemyData_Goblin",   "Goblin",   30,  2.0f, 5,  false, 1, sprites["enemy_goblin"]);
        sos["EnemyData_Orc"]      = CreateEnemyData("EnemyData_Orc",      "Orc",      120, 0.8f, 15, false, 1, sprites["enemy_orc"]);
        sos["EnemyData_Gargoyle"] = CreateEnemyData("EnemyData_Gargoyle", "Gargoyle", 50,  1.5f, 10, true,  1, sprites["enemy_gargoyle"]);
        sos["EnemyData_Dragon"]   = CreateEnemyData("EnemyData_Dragon",   "Dragon",   500, 0.6f, 100,true,  3, sprites["enemy_dragon"]);

        // TowerData — projectile prefabs assigned later after prefab creation
        sos["TowerData_Archer"] = CreateTowerData("TowerData_Archer", "Archer", 25, 10f, 0.8f, 3.5f, false, 0f, true,  0f, 0f, sprites["tower_archer"]);
        sos["TowerData_Cannon"] = CreateTowerData("TowerData_Cannon", "Cannon", 40, 25f, 1.5f, 2.5f, true,  1.0f,false, 0f, 0f, sprites["tower_cannon"]);
        sos["TowerData_Ice"]    = CreateTowerData("TowerData_Ice",    "Ice",    30, 5f,  1.0f, 3.0f, false, 0f, true,  0.5f,2.0f, sprites["tower_ice"]);

        // WaveData
        sos["WaveData_Wave1"] = CreateWaveData1(
            (EnemyData)sos["EnemyData_Goblin"],
            (EnemyData)sos["EnemyData_Orc"]);

        sos["WaveData_Wave2"] = CreateWaveData2(
            (EnemyData)sos["EnemyData_Goblin"],
            (EnemyData)sos["EnemyData_Orc"],
            (EnemyData)sos["EnemyData_Gargoyle"],
            (EnemyData)sos["EnemyData_Dragon"]);

        return sos;
    }

    private static EnemyData CreateEnemyData(string assetName, string displayName, float hp, float speed,
        int gold, bool flying, int lifeDmg, Sprite sprite)
    {
        var data = ScriptableObject.CreateInstance<EnemyData>();
        data.enemyName = displayName;
        data.hp = hp;
        data.moveSpeed = speed;
        data.goldReward = gold;
        data.isFlying = flying;
        data.lifeDamage = lifeDmg;
        data.sprite = sprite;
        string path = $"{SOPath}/{assetName}.asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(data, path);
        return data;
    }

    private static TowerData CreateTowerData(string assetName, string displayName, int cost, float dmg,
        float atkSpeed, float range, bool isAOE, float aoeRadius, bool canFly,
        float slow, float slowDur, Sprite sprite)
    {
        var data = ScriptableObject.CreateInstance<TowerData>();
        data.towerName = displayName;
        data.cost = cost;
        data.damage = dmg;
        data.attackSpeed = atkSpeed;
        data.range = range;
        data.isAOE = isAOE;
        data.aoeRadius = aoeRadius;
        data.canTargetFlying = canFly;
        data.slowPercent = slow;
        data.slowDuration = slowDur;
        data.sprite = sprite;
        string path = $"{SOPath}/{assetName}.asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(data, path);
        return data;
    }

    private static WaveData CreateWaveData1(EnemyData goblin, EnemyData orc)
    {
        var data = ScriptableObject.CreateInstance<WaveData>();
        data.bonusGold = 30;
        data.spawnEntries = new SpawnEntry[]
        {
            new SpawnEntry { enemyData = goblin, count = 5, interval = 1.5f },
            new SpawnEntry { enemyData = null,   count = 0, interval = 0f, waitTime = 3f },
            new SpawnEntry { enemyData = orc,    count = 2, interval = 2.0f },
            new SpawnEntry { enemyData = goblin, count = 3, interval = 1.5f },
        };
        string path = $"{SOPath}/WaveData_Wave1.asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(data, path);
        return data;
    }

    private static WaveData CreateWaveData2(EnemyData goblin, EnemyData orc, EnemyData gargoyle, EnemyData dragon)
    {
        var data = ScriptableObject.CreateInstance<WaveData>();
        data.bonusGold = 0;
        data.spawnEntries = new SpawnEntry[]
        {
            new SpawnEntry { enemyData = goblin,   count = 4, interval = 1.0f },
            new SpawnEntry { enemyData = gargoyle, count = 3, interval = 1.5f },
            new SpawnEntry { enemyData = null,     count = 0, interval = 0f, waitTime = 3f },
            new SpawnEntry { enemyData = orc,      count = 3, interval = 2.0f },
            new SpawnEntry { enemyData = goblin,   count = 4, interval = 1.0f },
            new SpawnEntry { enemyData = gargoyle, count = 2, interval = 1.5f },
            new SpawnEntry { enemyData = null,     count = 0, interval = 0f, waitTime = 5f },
            new SpawnEntry { enemyData = dragon,   count = 1, interval = 0f },
        };
        string path = $"{SOPath}/WaveData_Wave2.asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(data, path);
        return data;
    }

    // =====================================================================
    // PREFABS
    // =====================================================================

    private static Dictionary<string, GameObject> CreatePrefabs(
        Dictionary<string, Sprite> sprites,
        Dictionary<string, ScriptableObject> sos)
    {
        var prefabs = new Dictionary<string, GameObject>();

        prefabs["ProjArrow"]      = CreateProjectilePrefab("ProjArrow",      sprites["proj_arrow"]);
        prefabs["ProjCannonball"] = CreateProjectilePrefab("ProjCannonball", sprites["proj_cannonball"]);
        prefabs["ProjIce"]        = CreateProjectilePrefab("ProjIce",        sprites["proj_ice"]);

        // Assign projectile prefabs to TowerData SOs
        var archer = (TowerData)sos["TowerData_Archer"];
        var cannon = (TowerData)sos["TowerData_Cannon"];
        var ice    = (TowerData)sos["TowerData_Ice"];
        archer.projectilePrefab = prefabs["ProjArrow"];
        cannon.projectilePrefab = prefabs["ProjCannonball"];
        ice.projectilePrefab    = prefabs["ProjIce"];
        EditorUtility.SetDirty(archer);
        EditorUtility.SetDirty(cannon);
        EditorUtility.SetDirty(ice);

        prefabs["Enemy"]  = CreateEnemyPrefab();
        prefabs["Tower"]  = CreateTowerPrefab();

        prefabs["HighlightGreen"] = CreateHighlightPrefab("HighlightGreen", sprites["highlight_green"], 5);
        prefabs["HighlightRed"]   = CreateHighlightPrefab("HighlightRed",   sprites["highlight_red"],   5);

        return prefabs;
    }

    private static GameObject CreateProjectilePrefab(string prefabName, Sprite sprite)
    {
        var go = new GameObject(prefabName);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 3;
        go.AddComponent<Projectile>();
        return SavePrefab(go, prefabName);
    }

    private static GameObject CreateEnemyPrefab()
    {
        var go = new GameObject("Enemy");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 1;
        go.AddComponent<Enemy>();
        return SavePrefab(go, "Enemy");
    }

    private static GameObject CreateTowerPrefab()
    {
        var go = new GameObject("Tower");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 0;
        go.AddComponent<Tower>();
        return SavePrefab(go, "Tower");
    }

    private static GameObject CreateHighlightPrefab(string prefabName, Sprite sprite, int sortOrder)
    {
        var go = new GameObject(prefabName);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortOrder;
        return SavePrefab(go, prefabName);
    }

    private static GameObject SavePrefab(GameObject go, string name)
    {
        string path = $"{PrefabPath}/{name}.prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        UnityEngine.Object.DestroyImmediate(go);
        return prefab;
    }

    // =====================================================================
    // SCENE SETUP
    // =====================================================================

    private static void SetupTitleScene()
    {
        var scene = EditorSceneManager.OpenScene($"{ScenesPath}/TitleScene.unity", OpenSceneMode.Single);
        ClearScene();

        // Camera
        var cam = CreateCamera("MainCamera", new Vector3(7.5f, 4.5f, -10f), 5f);

        // Canvas
        var canvas = CreateCanvas("Canvas");
        var canvasGo = canvas.gameObject;

        // Title text
        var titleGo = CreateTMPText(canvasGo, "TitleText", "Medieval Fantasy\nTower Defense",
            new Vector2(0f, 100f), new Vector2(600f, 120f), 40, TextAlignmentOptions.Center);

        // Start button
        var startBtn = CreateButton(canvasGo, "StartButton", "Start Game",
            new Vector2(0f, -30f), new Vector2(200f, 60f));
        var loader = startBtn.AddComponent<SceneLoader>();
        UnityEventTools.AddVoidPersistentListener(startBtn.GetComponent<Button>().onClick, loader.LoadGameScene);

        // EventSystem
        CreateEventSystem();

        EditorSceneManager.SaveScene(scene);
        Debug.Log("[TowerDefense] TitleScene setup complete.");
    }

    private static void SetupGameScene(
        Dictionary<string, Sprite> sprites,
        Dictionary<string, ScriptableObject> sos,
        Dictionary<string, GameObject> prefabs)
    {
        var scene = EditorSceneManager.OpenScene($"{ScenesPath}/GameScene.unity", OpenSceneMode.Single);
        ClearScene();

        // --- Camera ---
        var camGo = CreateCamera("MainCamera", new Vector3(7.5f, 4.5f, -10f), 5f);

        // --- Game Systems ---
        var gmGo = new GameObject("GameManager");
        var gm = gmGo.AddComponent<GameManager>();
        gmGo.AddComponent<GameOverHandler>();

        var gridGo = new GameObject("GridManager");
        gridGo.AddComponent<GridManager>();
        var gridRenderer = gridGo.AddComponent<GridRenderer>();

        // Assign sprites to GridRenderer
        SetSerializedField(gridRenderer, "pathSprite",       sprites["tile_path"]);
        SetSerializedField(gridRenderer, "placeableSprite",  sprites["tile_placeable"]);
        SetSerializedField(gridRenderer, "backgroundSprite", sprites["tile_background"]);

        // --- Hierarchy parents ---
        var towerParentGo = new GameObject("TowerParent");
        var enemyParentGo = new GameObject("EnemyParent");
        var projParentGo  = new GameObject("ProjectileParent");

        // --- WaveManager ---
        var wmGo = new GameObject("WaveManager");
        var wm = wmGo.AddComponent<WaveManager>();
        SetSerializedField(wm, "waves", new WaveData[]
        {
            (WaveData)sos["WaveData_Wave1"],
            (WaveData)sos["WaveData_Wave2"]
        });
        SetSerializedField(wm, "enemyPrefab", prefabs["Enemy"]);
        SetSerializedField(wm, "enemyParent", enemyParentGo.transform);

        // --- SpawnPoint ---
        var spawnGo = new GameObject("SpawnPoint");
        spawnGo.transform.position = new Vector3(-1f, 8f, 0f);
        var spawnSR = spawnGo.AddComponent<SpriteRenderer>();
        spawnSR.sprite = sprites["spawn_point"];
        spawnSR.sortingOrder = 2;

        // --- Base ---
        var baseGo = new GameObject("Base");
        baseGo.transform.position = new Vector3(15f, 2f, 0f);
        var baseSR = baseGo.AddComponent<SpriteRenderer>();
        baseSR.sprite = sprites["base"];
        baseSR.sortingOrder = 2;
        baseGo.AddComponent<BoxCollider2D>();

        // --- Canvas ---
        var canvas = CreateCanvas("Canvas");
        var canvasGo = canvas.gameObject;

        // HUD panel (top)
        var hudGo = new GameObject("HUD");
        hudGo.transform.SetParent(canvasGo.transform, false);
        var hudRT = hudGo.AddComponent<RectTransform>();
        hudRT.anchorMin = new Vector2(0f, 1f);
        hudRT.anchorMax = new Vector2(1f, 1f);
        hudRT.pivot = new Vector2(0.5f, 1f);
        hudRT.offsetMin = new Vector2(0f, -60f);
        hudRT.offsetMax = new Vector2(0f, 0f);
        var hudImg = hudGo.AddComponent<Image>();
        hudImg.color = new Color(0f, 0f, 0f, 0.6f);
        var hud = hudGo.AddComponent<HUDManager>();

        // Gold text
        var goldGo = CreateTMPText(hudGo, "GoldText", "Gold: 100",
            new Vector2(-300f, 0f), new Vector2(200f, 40f), 22, TextAlignmentOptions.Left);

        // Life text
        var lifeGo = CreateTMPText(hudGo, "LifeText", "Life: 10",
            new Vector2(-100f, 0f), new Vector2(180f, 40f), 22, TextAlignmentOptions.Left);

        // Wave text
        var waveGo = CreateTMPText(hudGo, "WaveText", "Wave: 0",
            new Vector2(80f, 0f), new Vector2(180f, 40f), 22, TextAlignmentOptions.Left);

        // Wave start button
        var waveBtn = CreateButton(hudGo, "WaveStartButton", "Start Wave",
            new Vector2(280f, 0f), new Vector2(160f, 44f));
        UnityEventTools.AddVoidPersistentListener(waveBtn.GetComponent<Button>().onClick, hud.OnStartWaveButton);

        // Assign HUD fields
        SetSerializedField(hud, "goldText",       goldGo.GetComponent<TextMeshProUGUI>());
        SetSerializedField(hud, "lifeText",       lifeGo.GetComponent<TextMeshProUGUI>());
        SetSerializedField(hud, "waveText",       waveGo.GetComponent<TextMeshProUGUI>());
        SetSerializedField(hud, "waveStartButton",waveBtn.GetComponent<Button>());

        // Tower panel (bottom)
        var towerPanelGo = new GameObject("TowerPanel");
        towerPanelGo.transform.SetParent(canvasGo.transform, false);
        var tpRT = towerPanelGo.AddComponent<RectTransform>();
        tpRT.anchorMin = new Vector2(0f, 0f);
        tpRT.anchorMax = new Vector2(1f, 0f);
        tpRT.pivot = new Vector2(0.5f, 0f);
        tpRT.offsetMin = new Vector2(0f, 0f);
        tpRT.offsetMax = new Vector2(0f, 80f);
        var tpImg = towerPanelGo.AddComponent<Image>();
        tpImg.color = new Color(0f, 0f, 0f, 0.7f);

        var placement = towerPanelGo.AddComponent<TowerPlacementUI>();

        var towerDatas = new TowerData[]
        {
            (TowerData)sos["TowerData_Archer"],
            (TowerData)sos["TowerData_Cannon"],
            (TowerData)sos["TowerData_Ice"],
        };

        SetSerializedField(placement, "towerDataList",       towerDatas);
        SetSerializedField(placement, "towerParent",         towerParentGo.transform);
        SetSerializedField(placement, "towerPrefab",         prefabs["Tower"]);
        SetSerializedField(placement, "projectileParent",    projParentGo.transform);
        SetSerializedField(placement, "highlightGreenPrefab",prefabs["HighlightGreen"]);
        SetSerializedField(placement, "highlightRedPrefab",  prefabs["HighlightRed"]);

        // Tower buttons
        string[] towerNames = { "Archer\n25G", "Cannon\n40G", "Ice\n30G" };
        for (int i = 0; i < 3; i++)
        {
            var btn = CreateButton(towerPanelGo, $"TowerButton_{i}", towerNames[i],
                new Vector2(-200f + i * 200f, 0f), new Vector2(160f, 60f));
            var tb = btn.AddComponent<TowerButton>();
            SetSerializedField(tb, "placementUI", placement);
            SetSerializedField(tb, "towerIndex",  i);
            SetSerializedField(tb, "towerData",   towerDatas[i]);
        }

        // Tutorial text (center)
        var tutTextGo = CreateTMPText(canvasGo, "TutorialText",
            "Click a tower below, then place on a green tile",
            new Vector2(0f, 0f), new Vector2(700f, 80f), 24, TextAlignmentOptions.Center);
        var tutTMP = tutTextGo.GetComponent<TextMeshProUGUI>();
        tutTMP.color = Color.yellow;

        var tutorial = tutTextGo.AddComponent<TutorialManager>();
        SetSerializedField(tutorial, "tutorialText", tutTMP);
        SetSerializedField(tutorial, "placementUI",  placement);
        SetSerializedField(tutorial, "waveManager",  wm);

        // EventSystem
        CreateEventSystem();

        EditorSceneManager.SaveScene(scene);
        Debug.Log("[TowerDefense] GameScene setup complete.");
    }

    private static void SetupVictoryScene()
    {
        var scene = EditorSceneManager.OpenScene($"{ScenesPath}/VictoryScene.unity", OpenSceneMode.Single);
        ClearScene();
        CreateCamera("MainCamera", new Vector3(0f, 0f, -10f), 5f);
        var canvas = CreateCanvas("Canvas");
        var canvasGo = canvas.gameObject;

        CreateTMPText(canvasGo, "VictoryText", "Victory!",
            new Vector2(0f, 60f), new Vector2(500f, 100f), 60, TextAlignmentOptions.Center);

        var retryBtn = CreateButton(canvasGo, "RetryButton", "Retry",
            new Vector2(0f, -40f), new Vector2(200f, 60f));
        var loader = retryBtn.AddComponent<SceneLoader>();
        UnityEventTools.AddVoidPersistentListener(retryBtn.GetComponent<Button>().onClick, loader.LoadGameScene);

        CreateEventSystem();
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[TowerDefense] VictoryScene setup complete.");
    }

    private static void SetupDefeatScene()
    {
        var scene = EditorSceneManager.OpenScene($"{ScenesPath}/DefeatScene.unity", OpenSceneMode.Single);
        ClearScene();
        CreateCamera("MainCamera", new Vector3(0f, 0f, -10f), 5f);
        var canvas = CreateCanvas("Canvas");
        var canvasGo = canvas.gameObject;

        CreateTMPText(canvasGo, "DefeatText", "Defeat...",
            new Vector2(0f, 60f), new Vector2(500f, 100f), 60, TextAlignmentOptions.Center);

        var retryBtn = CreateButton(canvasGo, "RetryButton", "Retry",
            new Vector2(0f, -40f), new Vector2(200f, 60f));
        var loader = retryBtn.AddComponent<SceneLoader>();
        UnityEventTools.AddVoidPersistentListener(retryBtn.GetComponent<Button>().onClick, loader.LoadGameScene);

        CreateEventSystem();
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[TowerDefense] DefeatScene setup complete.");
    }

    // =====================================================================
    // BUILD SETTINGS
    // =====================================================================

    private static void RegisterBuildSettings()
    {
        var scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene($"{ScenesPath}/TitleScene.unity",   true),
            new EditorBuildSettingsScene($"{ScenesPath}/GameScene.unity",     true),
            new EditorBuildSettingsScene($"{ScenesPath}/VictoryScene.unity",  true),
            new EditorBuildSettingsScene($"{ScenesPath}/DefeatScene.unity",   true),
        };
        EditorBuildSettings.scenes = scenes;
        Debug.Log("[TowerDefense] Build settings registered.");
    }

    // =====================================================================
    // UI HELPERS
    // =====================================================================

    private static GameObject CreateCamera(string name, Vector3 pos, float orthoSize)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        var cam = go.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = orthoSize;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.1f, 0.15f, 0.1f);
        go.tag = "MainCamera";
        return go;
    }

    private static Canvas CreateCanvas(string name)
    {
        var go = new GameObject(name);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private static void CreateEventSystem()
    {
        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        // Use InputSystemUIInputModule if new Input System is active, else StandaloneInputModule
        var inputModuleType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputModuleType != null)
            es.AddComponent(inputModuleType);
        else
            es.AddComponent<StandaloneInputModule>();
    }

    private static void ApplyDefaultFont(TextMeshProUGUI tmp)
    {
        // Use TMP default font (LiberationSans SDF)
        var defaultFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (defaultFont == null)
            defaultFont = TMP_Settings.defaultFontAsset;
        if (defaultFont != null)
            tmp.font = defaultFont;
    }

    private static GameObject CreateTMPText(GameObject parent, string name, string text,
        Vector2 anchoredPos, Vector2 sizeDelta, float fontSize, TextAlignmentOptions alignment)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = alignment;
        tmp.color = Color.white;
        ApplyDefaultFont(tmp);
        return go;
    }

    private static GameObject CreateButton(GameObject parent, string name, string label,
        Vector2 anchoredPos, Vector2 sizeDelta)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;
        var img = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.4f, 0.8f);
        var btn = go.AddComponent<Button>();

        // Label child
        var labelGo = new GameObject("Label");
        labelGo.transform.SetParent(go.transform, false);
        var labelRT = labelGo.AddComponent<RectTransform>();
        labelRT.anchorMin = Vector2.zero;
        labelRT.anchorMax = Vector2.one;
        labelRT.offsetMin = Vector2.zero;
        labelRT.offsetMax = Vector2.zero;
        var tmp = labelGo.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 18;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        ApplyDefaultFont(tmp);

        return go;
    }

    private static void ClearScene()
    {
        var scene = EditorSceneManager.GetActiveScene();
        var roots = scene.GetRootGameObjects();
        foreach (var go in roots)
            UnityEngine.Object.DestroyImmediate(go);
    }

    // =====================================================================
    // SERIALIZED FIELD ASSIGNMENT
    // =====================================================================

    private static void SetSerializedField(UnityEngine.Object target, string fieldName, UnityEngine.Object value)
    {
        var so = new SerializedObject(target);
        var prop = so.FindProperty(fieldName);
        if (prop != null)
        {
            prop.objectReferenceValue = value;
            so.ApplyModifiedProperties();
        }
        else
        {
            Debug.LogWarning($"[Builder] Field '{fieldName}' not found on {target.GetType().Name}");
        }
    }

    private static void SetSerializedField(UnityEngine.Object target, string fieldName, int value)
    {
        var so = new SerializedObject(target);
        var prop = so.FindProperty(fieldName);
        if (prop != null) { prop.intValue = value; so.ApplyModifiedProperties(); }
    }

    private static void SetSerializedField(UnityEngine.Object target, string fieldName, WaveData[] value)
    {
        var so = new SerializedObject(target);
        var prop = so.FindProperty(fieldName);
        if (prop == null) { Debug.LogWarning($"[Builder] Field '{fieldName}' not found"); return; }
        prop.arraySize = value.Length;
        for (int i = 0; i < value.Length; i++)
            prop.GetArrayElementAtIndex(i).objectReferenceValue = value[i];
        so.ApplyModifiedProperties();
    }

    private static void SetSerializedField(UnityEngine.Object target, string fieldName, TowerData[] value)
    {
        var so = new SerializedObject(target);
        var prop = so.FindProperty(fieldName);
        if (prop == null) { Debug.LogWarning($"[Builder] Field '{fieldName}' not found"); return; }
        prop.arraySize = value.Length;
        for (int i = 0; i < value.Length; i++)
            prop.GetArrayElementAtIndex(i).objectReferenceValue = value[i];
        so.ApplyModifiedProperties();
    }
}
