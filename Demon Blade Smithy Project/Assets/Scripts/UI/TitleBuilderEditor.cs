#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TitleBuilderEditor : Editor
{
    [MenuItem("YodoSmithy/Setup Title Screen")]
    public static void SetupTitleScreen()
    {
        // 1. Rename existing Canvas to MainGameCanvas
        Canvas oldCanvas = Object.FindFirstObjectByType<Canvas>();
        if (oldCanvas != null && oldCanvas.gameObject.name == "Canvas")
        {
            oldCanvas.gameObject.name = "MainGameCanvas";
        }

        GameObject mainGameCanvas = GameObject.Find("MainGameCanvas");
        if (mainGameCanvas == null)
        {
            Debug.LogError("Could not find MainGameCanvas!");
            return;
        }

        // 2. Create TitleCanvas
        GameObject titleCanvasObj = new GameObject("TitleCanvas");
        Canvas titleCanvas = titleCanvasObj.AddComponent<Canvas>();
        titleCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        titleCanvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        titleCanvasObj.AddComponent<GraphicRaycaster>();
        titleCanvas.sortingOrder = 10; // Ensure it renders on top initially

        // Background (White)
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(titleCanvasObj.transform, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        Image bgImg = bgObj.AddComponent<Image>();
        bgImg.color = Color.white;

        // Logo text (Classic Final Fantasy style)
        GameObject logoObj = new GameObject("LogoText");
        logoObj.transform.SetParent(titleCanvasObj.transform, false);
        RectTransform logoRect = logoObj.AddComponent<RectTransform>();
        logoRect.anchorMin = new Vector2(0.1f, 0.6f);
        logoRect.anchorMax = new Vector2(0.9f, 0.9f);
        logoRect.offsetMin = Vector2.zero;
        logoRect.offsetMax = Vector2.zero;
        TextMeshProUGUI logoTmp = logoObj.AddComponent<TextMeshProUGUI>();
        logoTmp.text = "DEMON BLADE\n<size=40>SMITHY</size>";
        logoTmp.color = Color.black;
        logoTmp.alignment = TextAlignmentOptions.Center;
        logoTmp.fontSize = 80;
        logoTmp.fontStyle = FontStyles.Bold;

        // Center Menu Container
        GameObject menuContainer = new GameObject("MenuContainer");
        menuContainer.transform.SetParent(titleCanvasObj.transform, false);
        RectTransform menuRect = menuContainer.AddComponent<RectTransform>();
        menuRect.anchorMin = new Vector2(0.3f, 0.2f);
        menuRect.anchorMax = new Vector2(0.7f, 0.5f);
        menuRect.offsetMin = Vector2.zero;
        menuRect.offsetMax = Vector2.zero;
        
        VerticalLayoutGroup vlg = menuContainer.AddComponent<VerticalLayoutGroup>();
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.spacing = 30;
        vlg.childControlHeight = true;
        vlg.childControlWidth = true;

        // Create Buttons
        Button newGameBtn = CreateMenuButton(menuContainer.transform, "New Game");
        Button loadGameBtn = CreateMenuButton(menuContainer.transform, "Load Game");
        Button closeBtn = CreateMenuButton(menuContainer.transform, "Close");

        // 3. Attach TitleUIManager
        GameObject managers = GameObject.Find("Managers");
        if (managers == null)
        {
            managers = new GameObject("Managers");
        }

        TitleUIManager titleManager = managers.GetComponent<TitleUIManager>();
        if (titleManager == null) titleManager = managers.AddComponent<TitleUIManager>();

        titleManager.titleCanvas = titleCanvasObj;
        titleManager.mainGameCanvas = mainGameCanvas;
        titleManager.newGameBtn = newGameBtn;
        titleManager.loadGameBtn = loadGameBtn;
        titleManager.closeBtn = closeBtn;

        EditorUtility.SetDirty(titleManager);
        Debug.Log("Title Screen Setup Complete!");
    }

    private static Button CreateMenuButton(Transform parent, string text)
    {
        GameObject btnObj = new GameObject(text + "Btn");
        btnObj.transform.SetParent(parent, false);
        
        RectTransform rect = btnObj.AddComponent<RectTransform>();
        LayoutElement le = btnObj.AddComponent<LayoutElement>();
        le.minHeight = 60;
        
        // Transparent background, only text shows
        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0); 

        Button btn = btnObj.AddComponent<Button>();

        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform txtRect = txtObj.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.color = Color.black;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = 36;
        
        return btn;
    }
}
#endif
