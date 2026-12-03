#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EndingBuilderEditor
{
    [MenuItem("YodoSmithy/Setup Ending System")]
    public static void SetupEndingScreen()
    {
        // 1. Create EndingCanvas
        GameObject endingCanvasObj = new GameObject("EndingCanvas");
        Canvas endingCanvas = endingCanvasObj.AddComponent<Canvas>();
        endingCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        endingCanvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        endingCanvasObj.AddComponent<GraphicRaycaster>();
        endingCanvas.sortingOrder = 50; // Highest priority, covers everything

        // Background (Black)
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(endingCanvasObj.transform, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        Image bgImg = bgObj.AddComponent<Image>();
        bgImg.color = Color.black;

        // Credits Container
        GameObject creditsObj = new GameObject("CreditsContainer");
        creditsObj.transform.SetParent(endingCanvasObj.transform, false);
        RectTransform creditsRect = creditsObj.AddComponent<RectTransform>();
        creditsRect.anchorMin = new Vector2(0.1f, 0f);
        creditsRect.anchorMax = new Vector2(0.9f, 1f);
        creditsRect.offsetMin = new Vector2(0, -1000f);
        creditsRect.offsetMax = new Vector2(0, -1000f);
        
        VerticalLayoutGroup vlg = creditsObj.AddComponent<VerticalLayoutGroup>();
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.spacing = 50;
        
        ContentSizeFitter csf = creditsObj.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Credits Text
        GameObject textObj = new GameObject("CreditsText");
        textObj.transform.SetParent(creditsObj.transform, false);
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = "DEMON BLADE SMITHY\n\n\n\n" +
                   "Director\nNaimoru\n\n\n\n" +
                   "Development & AI Tools\nGemini\nChatGPT\n\n\n\n" +
                   "Music & Sound\nComposed by Momiziba\n(Free BGM / Momizizm Music)\nLicensed under CC BY 4.0\n\n\n\n" +
                   "Special Thanks\nTo You, for playing!\n\n\n\n" +
                   "THE END";
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = 40;

        // Return to Title Button
        GameObject btnObj = new GameObject("ReturnTitleBtn");
        btnObj.transform.SetParent(endingCanvasObj.transform, false);
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.3f, 0.1f);
        btnRect.anchorMax = new Vector2(0.7f, 0.2f);
        btnRect.offsetMin = Vector2.zero;
        btnRect.offsetMax = Vector2.zero;
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.2f, 0.2f, 0.2f);
        Button returnBtn = btnObj.AddComponent<Button>();

        GameObject btnTxtObj = new GameObject("Text");
        btnTxtObj.transform.SetParent(btnObj.transform, false);
        RectTransform btnTxtRect = btnTxtObj.AddComponent<RectTransform>();
        btnTxtRect.anchorMin = Vector2.zero;
        btnTxtRect.anchorMax = Vector2.one;
        btnTxtRect.offsetMin = Vector2.zero;
        btnTxtRect.offsetMax = Vector2.zero;
        TextMeshProUGUI btnTmp = btnTxtObj.AddComponent<TextMeshProUGUI>();
        btnTmp.text = "Return to Title";
        btnTmp.color = Color.white;
        btnTmp.alignment = TextAlignmentOptions.Center;
        btnTmp.fontSize = 32;

        // 2. Attach EndingUIManager
        GameObject managers = GameObject.Find("Managers");
        if (managers == null) managers = new GameObject("Managers");

        EndingUIManager endingManager = managers.GetComponent<EndingUIManager>();
        if (endingManager == null) endingManager = managers.AddComponent<EndingUIManager>();

        endingManager.endingCanvas = endingCanvasObj;
        endingManager.creditsTransform = creditsRect;
        endingManager.returnToTitleBtn = returnBtn;

        EditorUtility.SetDirty(endingManager);
        Debug.Log("Ending Screen Setup Complete!");
    }
}
#endif
