#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuitPopupBuilderEditor : Editor
{
    private const string ThemeRoot = "Assets/Sprites/UI_DarkOriental";

    [MenuItem("YodoSmithy/Setup Quit Confirmation Popup")]
    public static void SetupQuitPopup()
    {
        // Remove existing QuitPopupCanvas if rebuilding
        Canvas[] allCanvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Canvas c in allCanvases)
        {
            if (c.gameObject.name == "QuitPopupCanvas")
            {
                Object.DestroyImmediate(c.gameObject);
            }
        }

        TMP_FontAsset suitFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/SUIT-Regular SDF.asset");
        Sprite modalSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/Modal_DarkOriental.png");
        Sprite headerSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/Header_CrimsonLacquer.png");
        Sprite yesBtnSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/Button_CrimsonGold.png");
        Sprite noBtnSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/Button_ObsidianGold.png");

        // 1. Create QuitPopupCanvas (Highest sorting order = 100)
        GameObject canvasObj = new GameObject("QuitPopupCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // 2. Fullscreen Dimmer
        GameObject dimmerObj = new GameObject("Dimmer", typeof(RectTransform));
        dimmerObj.transform.SetParent(canvasObj.transform, false);
        RectTransform dimmerRect = dimmerObj.GetComponent<RectTransform>();
        dimmerRect.anchorMin = Vector2.zero;
        dimmerRect.anchorMax = Vector2.one;
        dimmerRect.offsetMin = Vector2.zero;
        dimmerRect.offsetMax = Vector2.zero;

        Image dimmerImg = dimmerObj.AddComponent<Image>();
        dimmerImg.color = new Color(0f, 0f, 0f, 0.72f);
        dimmerImg.raycastTarget = true;

        // 3. Center Popup Window
        GameObject windowObj = new GameObject("PopupWindow", typeof(RectTransform));
        windowObj.transform.SetParent(canvasObj.transform, false);
        RectTransform winRect = windowObj.GetComponent<RectTransform>();
        winRect.anchorMin = new Vector2(0.10f, 0.36f);
        winRect.anchorMax = new Vector2(0.90f, 0.64f);
        winRect.offsetMin = Vector2.zero;
        winRect.offsetMax = Vector2.zero;

        Image winImg = windowObj.AddComponent<Image>();
        if (modalSprite != null)
        {
            winImg.sprite = modalSprite;
            winImg.type = Image.Type.Sliced;
            winImg.color = Color.white;
        }
        else
        {
            winImg.color = new Color(0.12f, 0.14f, 0.22f, 0.98f);
        }

        // 4. Header Banner
        GameObject headerObj = new GameObject("HeaderBanner", typeof(RectTransform));
        headerObj.transform.SetParent(windowObj.transform, false);
        RectTransform headerRect = headerObj.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0.12f, 0.78f);
        headerRect.anchorMax = new Vector2(0.88f, 0.96f);
        headerRect.offsetMin = Vector2.zero;
        headerRect.offsetMax = Vector2.zero;

        Image headerImg = headerObj.AddComponent<Image>();
        if (headerSprite != null)
        {
            headerImg.sprite = headerSprite;
            headerImg.type = Image.Type.Simple;
            headerImg.color = Color.white;
        }
        else
        {
            headerImg.color = new Color(0.2f, 0.25f, 0.4f, 1f);
        }
        headerImg.raycastTarget = false;

        GameObject headerTxtObj = new GameObject("HeaderText", typeof(RectTransform));
        headerTxtObj.transform.SetParent(headerObj.transform, false);
        RectTransform htRect = headerTxtObj.GetComponent<RectTransform>();
        htRect.anchorMin = Vector2.zero;
        htRect.anchorMax = Vector2.one;
        htRect.offsetMin = Vector2.zero;
        htRect.offsetMax = Vector2.zero;

        TextMeshProUGUI headerTmp = headerTxtObj.AddComponent<TextMeshProUGUI>();
        if (suitFont != null) headerTmp.font = suitFont;
        headerTmp.text = "게임 종료";
        headerTmp.fontSize = 28;
        headerTmp.fontStyle = FontStyles.Bold;
        headerTmp.color = new Color(1f, 0.92f, 0.68f, 1f);
        headerTmp.alignment = TextAlignmentOptions.Center;

        // 5. Prompt Text ("게임을 종료하시겠습니까?")
        GameObject promptObj = new GameObject("PromptText", typeof(RectTransform));
        promptObj.transform.SetParent(windowObj.transform, false);
        RectTransform promptRect = promptObj.GetComponent<RectTransform>();
        promptRect.anchorMin = new Vector2(0.08f, 0.40f);
        promptRect.anchorMax = new Vector2(0.92f, 0.74f);
        promptRect.offsetMin = Vector2.zero;
        promptRect.offsetMax = Vector2.zero;

        TextMeshProUGUI promptTmp = promptObj.AddComponent<TextMeshProUGUI>();
        if (suitFont != null) promptTmp.font = suitFont;
        promptTmp.text = "게임을 종료하시겠습니까?";
        promptTmp.fontSize = 38;
        promptTmp.fontStyle = FontStyles.Bold;
        promptTmp.color = Color.white;
        promptTmp.alignment = TextAlignmentOptions.Center;

        // 6. Yes / No Buttons
        Button yesBtn = CreatePopupButton("YesButton", windowObj.transform, new Vector2(0.08f, 0.10f), new Vector2(0.46f, 0.32f), "예", yesBtnSprite, suitFont);
        Button noBtn = CreatePopupButton("NoButton", windowObj.transform, new Vector2(0.54f, 0.10f), new Vector2(0.92f, 0.32f), "아니오", noBtnSprite, suitFont);

        // 7. Wire QuitPopupManager on Managers
        GameObject managers = GameObject.Find("Managers");
        if (managers == null) managers = new GameObject("Managers");

        QuitPopupManager qpm = managers.GetComponent<QuitPopupManager>();
        if (qpm == null) qpm = managers.AddComponent<QuitPopupManager>();

        qpm.quitPopupCanvas = canvasObj;
        qpm.yesButton = yesBtn;
        qpm.noButton = noBtn;

        canvasObj.SetActive(false);

        EditorUtility.SetDirty(qpm);
        EditorUtility.SetDirty(managers);
        EditorUtility.SetDirty(canvasObj);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("Quit Confirmation Popup ('게임을 종료하시겠습니까?' - 예 / 아니오) Setup Complete!");
    }

    private static Button CreatePopupButton(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, string label, Sprite sprite, TMP_FontAsset font)
    {
        GameObject btnObj = new GameObject(name, typeof(RectTransform));
        btnObj.transform.SetParent(parent, false);
        RectTransform rect = btnObj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image img = btnObj.AddComponent<Image>();
        if (sprite != null)
        {
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
        }
        else
        {
            img.color = new Color(0.3f, 0.4f, 0.6f, 1f);
        }

        Button btn = btnObj.AddComponent<Button>();

        GameObject txtObj = new GameObject("Text", typeof(RectTransform));
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform txtRect = txtObj.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = label;
        tmp.fontSize = 32;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        return btn;
    }
}
#endif
