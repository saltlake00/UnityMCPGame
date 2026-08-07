using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class CrossyRoadSetup
{
    const string SetupDoneKey = "CrossyRoadSetupDone";

    // 스크립트 컴파일 후 자동으로 씬을 구성합니다 (최초 1회).
    [InitializeOnLoadMethod]
    static void AutoSetup()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorPrefs.GetBool(SetupDoneKey, false)) return;
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (Object.FindObjectOfType<GameManager>() != null)
            {
                EditorPrefs.SetBool(SetupDoneKey, true);
                return;
            }
            Setup();
            EditorPrefs.SetBool(SetupDoneKey, true);
        };
    }

    [MenuItem("CrossyRoad/Setup Scene")]
    public static void Setup()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        EnsureFolder("Assets/Prefabs");

        var grassMat = CreateMaterial("GrassMat", new Color(0.45f, 0.78f, 0.35f));
        var roadMat = CreateMaterial("RoadMat", new Color(0.35f, 0.36f, 0.4f));
        var riverMat = CreateMaterial("RiverMat", new Color(0.25f, 0.55f, 0.85f));
        var carMat = CreateMaterial("CarMat", new Color(0.9f, 0.3f, 0.25f));
        var logMat = CreateMaterial("LogMat", new Color(0.6f, 0.45f, 0.25f));
        var playerMat = CreateMaterial("PlayerMat", new Color(1f, 0.6f, 0.1f));

        var grassPrefab = CreateTilePrefab("GrassTile", grassMat);
        var roadPrefab = CreateTilePrefab("RoadTile", roadMat);
        var riverPrefab = CreateTilePrefab("RiverTile", riverMat);
        var carPrefab = CreateObstaclePrefab("Car", carMat, new Vector3(1.2f, 0.5f, 0.8f));
        var logPrefab = CreateObstaclePrefab("Log", logMat, new Vector3(2.2f, 0.3f, 0.8f));

        // 조명
        var lightGO = new GameObject("Directional Light");
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // 카메라
        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var cam = camGO.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.55f, 0.8f, 1f);
        camGO.AddComponent<AudioListener>();
        var camFollow = camGO.AddComponent<CameraFollow>();
        camGO.transform.position = new Vector3(0f, 9f, -5f);

        // GameManager
        var gmGO = new GameObject("GameManager");
        var gm = gmGO.AddComponent<GameManager>();

        // LaneManager
        var lmGO = new GameObject("LaneManager");
        var lm = lmGO.AddComponent<LaneManager>();
        lm.grassTilePrefab = grassPrefab;
        lm.roadTilePrefab = roadPrefab;
        lm.riverTilePrefab = riverPrefab;
        lm.carPrefab = carPrefab;
        lm.logPrefab = logPrefab;

        // 플레이어
        var playerGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
        playerGO.name = "Player";
        playerGO.transform.position = new Vector3(0f, 0.5f, 0f);
        playerGO.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
        playerGO.GetComponent<Renderer>().sharedMaterial = playerMat;
        var player = playerGO.AddComponent<PlayerController>();

        gm.Player = player;
        camFollow.target = playerGO.transform;

        var ui = CreateUI();
        gm.UI = ui;

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/CrossyRoad.unity");

        // Build Settings에 추가 (재시작 시 씬 로드가 가능하도록)
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(s => s.path == "Assets/Scenes/CrossyRoad.unity");
        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/CrossyRoad.unity", true));
        EditorBuildSettings.scenes = scenes.ToArray();

        AssetDatabase.SaveAssets();
        Debug.Log("Crossy Road 씬 생성 완료: Assets/Scenes/CrossyRoad.unity");
    }

    static UIManager CreateUI()
    {
        var canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGO.AddComponent<GraphicRaycaster>();

        var esGO = new GameObject("EventSystem");
        esGO.AddComponent<EventSystem>();
        esGO.AddComponent<InputSystemUIInputModule>();

        var scoreText = CreateText(canvasGO.transform, "ScoreText", "점수: 0", new Vector2(20f, -20f), TextAnchor.UpperLeft, 28, Color.white);
        var bestText = CreateText(canvasGO.transform, "BestText", "최고: 0", new Vector2(20f, -55f), TextAnchor.UpperLeft, 22, new Color(1f, 0.85f, 0.4f));

        var panel = new GameObject("GameOverPanel");
        panel.transform.SetParent(canvasGO.transform, false);
        var img = panel.AddComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0.75f);
        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        CreateText(panel.transform, "Title", "GAME OVER", new Vector2(0f, 60f), TextAnchor.MiddleCenter, 48, Color.white);
        var finalScore = CreateText(panel.transform, "FinalScore", "최종 점수: 0", new Vector2(0f, 0f), TextAnchor.MiddleCenter, 30, Color.white);
        var finalBest = CreateText(panel.transform, "FinalBest", "최고 기록: 0", new Vector2(0f, -45f), TextAnchor.MiddleCenter, 24, new Color(1f, 0.85f, 0.4f));

        var btnGO = new GameObject("RestartButton");
        btnGO.transform.SetParent(panel.transform, false);
        var btnImg = btnGO.AddComponent<Image>();
        btnImg.color = new Color(0.2f, 0.5f, 1f);
        var btnRect = btnGO.GetComponent<RectTransform>();
        btnRect.sizeDelta = new Vector2(200f, 60f);
        btnRect.anchoredPosition = new Vector2(0f, -120f);
        var btn = btnGO.AddComponent<Button>();
        CreateText(btnGO.transform, "Text", "재시작", Vector2.zero, TextAnchor.MiddleCenter, 28, Color.white);

        var ui = canvasGO.AddComponent<UIManager>();
        ui.scoreText = scoreText;
        ui.bestText = bestText;
        ui.gameOverPanel = panel;
        ui.finalScoreText = finalScore;
        ui.finalBestText = finalBest;
        ui.restartButton = btn;
        return ui;
    }

    static Text CreateText(Transform parent, string name, string content, Vector2 pos, TextAnchor anchor, int size, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<Text>();
        text.text = content;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.color = color;
        text.alignment = anchor;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        var rect = go.GetComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(400f, 60f);
        return text;
    }

    static Material CreateMaterial(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var mat = new Material(shader);
        mat.color = color;
        AssetDatabase.CreateAsset(mat, $"Assets/Prefabs/{name}.mat");
        return mat;
    }

    static GameObject CreateTilePrefab(string name, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, $"Assets/Prefabs/{name}.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    static GameObject CreateObstaclePrefab(string name, Material mat, Vector3 scale)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        go.transform.localScale = scale;
        go.AddComponent<Obstacle>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, $"Assets/Prefabs/{name}.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = path.Substring(0, path.LastIndexOf('/'));
        string name = path.Substring(path.LastIndexOf('/') + 1);
        AssetDatabase.CreateFolder(parent, name);
    }
}
