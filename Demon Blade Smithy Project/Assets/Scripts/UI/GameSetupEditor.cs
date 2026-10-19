#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class GameSetupEditor
{
    [MenuItem("YodoSmithy/Setup Main Scene")]
    public static void SetupScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        
        // Setup Camera
        GameObject cameraObj = new GameObject("Main Camera");
        Camera cam = cameraObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.1f, 0.1f, 0.1f);
        cam.orthographic = true;
        cameraObj.tag = "MainCamera";

        // Setup Managers
        GameObject managersObj = new GameObject("Managers");
        managersObj.AddComponent<GameManager>();
        managersObj.AddComponent<DataManager>();
        managersObj.AddComponent<ResourceManager>();
        managersObj.AddComponent<CombatManager>();
        managersObj.AddComponent<CraftingManager>();
        managersObj.AddComponent<InventoryManager>();

        // Setup EventSystem
        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();

        // Setup Canvas
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        // Create 3-Split Layout
        CreatePanel(canvasObj.transform, "CombatView", new Vector2(0, 0.66f), new Vector2(1, 1), Color.red * 0.3f);
        CreatePanel(canvasObj.transform, "MainView", new Vector2(0, 0.33f), new Vector2(1, 0.66f), Color.green * 0.3f);
        CreatePanel(canvasObj.transform, "InteractionView", new Vector2(0, 0), new Vector2(1, 0.33f), Color.blue * 0.3f);

        // Save Scene
        string scenePath = "Assets/Scenes/MainScene.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        Debug.Log("MainScene setup complete!");
    }

    private static void CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image img = panel.AddComponent<Image>();
        img.color = color;
    }
}
#endif
