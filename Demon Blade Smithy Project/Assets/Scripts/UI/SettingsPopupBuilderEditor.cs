#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsPopupBuilderEditor : Editor
{
    private const string ThemeRoot = "Assets/Sprites/UI_DarkOriental";
    private const string GearIconPath = "Assets/Sprites/UI_DarkOriental/GearIcon_DarkOriental.png";

    [MenuItem("YodoSmithy/Setup Settings Popup UI")]
    public static void SetupSettingsPopup()
    {
        // 1. Ensure Gear Icon is imported as a Single Sprite
        TextureImporter gearTi = AssetImporter.GetAtPath(GearIconPath) as TextureImporter;
        if (gearTi != null && (gearTi.textureType != TextureImporterType.Sprite || gearTi.spriteImportMode != SpriteImportMode.Single))
        {
            gearTi.textureType = TextureImporterType.Sprite;
            gearTi.spriteImportMode = SpriteImportMode.Single;
            gearTi.alphaIsTransparency = true;
            gearTi.SaveAndReimport();
        }

        TMP_FontAsset suitFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/SUIT-Regular SDF.asset");
        Sprite gearSprite = AssetDatabase.LoadAssetAtPath<Sprite>(GearIconPath);
        Sprite sqBtnSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/SquareButton_DarkIron.png");
        Sprite modalSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/Modal_DarkOriental.png");
        Sprite headerSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/Header_CrimsonLacquer.png");
        Sprite pbBgSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/BarBg_DarkIron.png");
        Sprite pbFillBlue = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/BarFill_Light.png");
        Sprite pbFillYellow = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/BarFill_Light.png");
        Sprite btnGreen = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/Button_AmberForge.png");
        Sprite btnPurple = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/Button_CrimsonGold.png");
        Sprite btnCyan = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/Button_ObsidianGold.png");

        // 2. Setup Top-Right Settings Gear Button on MainGameCanvas
        Button openSettingsBtn = null;
        GameObject mainGameCanvas = GameObject.Find("MainGameCanvas");
        if (mainGameCanvas != null)
        {
            Transform resArea = mainGameCanvas.transform.Find("ResourceArea");
            if (resArea != null)
            {
                RectTransform resRect = resArea.GetComponent<RectTransform>();
                if (resRect != null)
                {
                    resRect.anchorMin = new Vector2(0.02f, 0.935f);
                    resRect.anchorMax = new Vector2(0.865f, 0.995f);
                    resRect.offsetMin = Vector2.zero;
                    resRect.offsetMax = Vector2.zero;
                }
            }

            Transform settingsBtnTrans = mainGameCanvas.transform.Find("SettingsButton");
            GameObject settingsBtnObj;
            if (settingsBtnTrans == null)
            {
                settingsBtnObj = new GameObject("SettingsButton", typeof(RectTransform));
                settingsBtnObj.transform.SetParent(mainGameCanvas.transform, false);
            }
            else
            {
                settingsBtnObj = settingsBtnTrans.gameObject;
            }

            RectTransform sbRect = settingsBtnObj.GetComponent<RectTransform>();
            sbRect.anchorMin = new Vector2(0.875f, 0.935f);
            sbRect.anchorMax = new Vector2(0.98f, 0.995f);
            sbRect.offsetMin = Vector2.zero;
            sbRect.offsetMax = Vector2.zero;

            Image sbImg = settingsBtnObj.GetComponent<Image>();
            if (sbImg == null) sbImg = settingsBtnObj.AddComponent<Image>();
            if (sqBtnSprite != null)
            {
                sbImg.sprite = sqBtnSprite;
                sbImg.type = Image.Type.Sliced;
                sbImg.color = Color.white;
            }
            else
            {
                sbImg.color = new Color(0.22f, 0.28f, 0.42f, 0.95f);
            }

            openSettingsBtn = settingsBtnObj.GetComponent<Button>();
            if (openSettingsBtn == null) openSettingsBtn = settingsBtnObj.AddComponent<Button>();
            openSettingsBtn.targetGraphic = sbImg;

            Transform iconTrans = settingsBtnObj.transform.Find("GearIcon");
            GameObject iconObj;
            if (iconTrans == null)
            {
                iconObj = new GameObject("GearIcon", typeof(RectTransform));
                iconObj.transform.SetParent(settingsBtnObj.transform, false);
            }
            else
            {
                iconObj = iconTrans.gameObject;
            }

            RectTransform iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.16f, 0.16f);
            iconRect.anchorMax = new Vector2(0.84f, 0.84f);
            iconRect.offsetMin = Vector2.zero;
            iconRect.offsetMax = Vector2.zero;

            Image iconImg = iconObj.GetComponent<Image>();
            if (iconImg == null) iconImg = iconObj.AddComponent<Image>();
            iconImg.sprite = gearSprite;
            iconImg.preserveAspect = true;
            iconImg.color = Color.white;
            iconImg.raycastTarget = false;

            // Keep DialogOverlay and HighTierBanner above SettingsButton if present
            Transform highTierBanner = mainGameCanvas.transform.Find("HighTierBanner");
            if (highTierBanner != null) highTierBanner.SetAsLastSibling();
            Transform dialogOverlay = mainGameCanvas.transform.Find("DialogOverlay");
            if (dialogOverlay != null) dialogOverlay.SetAsLastSibling();
        }

        // 3. Remove existing SettingsPopupCanvas if rebuilding
        Canvas[] allCanvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Canvas c in allCanvases)
        {
            if (c.gameObject.name == "SettingsPopupCanvas")
            {
                Object.DestroyImmediate(c.gameObject);
            }
        }

        // 4. Create SettingsPopupCanvas (sortingOrder = 95)
        GameObject canvasObj = new GameObject("SettingsPopupCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 95;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // Fullscreen Dimmer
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

        // Center Popup Window
        GameObject windowObj = new GameObject("PopupWindow", typeof(RectTransform));
        windowObj.transform.SetParent(canvasObj.transform, false);
        RectTransform winRect = windowObj.GetComponent<RectTransform>();
        winRect.anchorMin = new Vector2(0.08f, 0.22f);
        winRect.anchorMax = new Vector2(0.92f, 0.78f);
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

        // Header Banner
        GameObject headerObj = new GameObject("HeaderBanner", typeof(RectTransform));
        headerObj.transform.SetParent(windowObj.transform, false);
        RectTransform headerRect = headerObj.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0.12f, 0.85f);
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

        CreateLabel("HeaderText", headerObj.transform, Vector2.zero, Vector2.one, "환경 설정 (Settings)", 30, new Color(1f, 0.92f, 0.68f, 1f), TextAlignmentOptions.Center, suitFont);

        // BGM Volume Section
        CreateLabel("BGMLabel", windowObj.transform, new Vector2(0.10f, 0.73f), new Vector2(0.68f, 0.81f), "배경음 (BGM) 볼륨", 28, Color.white, TextAlignmentOptions.Left, suitFont);
        TextMeshProUGUI bgmValTmp = CreateLabel("BGMValueText", windowObj.transform, new Vector2(0.70f, 0.73f), new Vector2(0.90f, 0.81f), "45%", 28, new Color(0.55f, 0.85f, 1f, 1f), TextAlignmentOptions.Right, suitFont);
        Slider bgmSlider = CreateVolumeSlider("BGMSlider", windowObj.transform, new Vector2(0.10f, 0.64f), new Vector2(0.90f, 0.72f), pbBgSprite, pbFillBlue, sqBtnSprite, 0.45f);

        // SFX Volume Section
        CreateLabel("SFXLabel", windowObj.transform, new Vector2(0.10f, 0.52f), new Vector2(0.68f, 0.60f), "효과음 (SFX) 볼륨", 28, Color.white, TextAlignmentOptions.Left, suitFont);
        TextMeshProUGUI sfxValTmp = CreateLabel("SFXValueText", windowObj.transform, new Vector2(0.70f, 0.52f), new Vector2(0.90f, 0.60f), "80%", 28, new Color(1f, 0.88f, 0.45f, 1f), TextAlignmentOptions.Right, suitFont);
        Slider sfxSlider = CreateVolumeSlider("SFXSlider", windowObj.transform, new Vector2(0.10f, 0.43f), new Vector2(0.90f, 0.51f), pbBgSprite, pbFillYellow, sqBtnSprite, 0.80f);

        // Action Buttons: Manual Save, Return to Title, Close
        Button manualSaveBtn = CreatePopupButton("ManualSaveButton", windowObj.transform, new Vector2(0.10f, 0.26f), new Vector2(0.48f, 0.37f), "수동 저장", btnGreen, suitFont);
        Button returnTitleBtn = CreatePopupButton("ReturnToTitleButton", windowObj.transform, new Vector2(0.52f, 0.26f), new Vector2(0.90f, 0.37f), "타이틀로 복귀", btnPurple, suitFont);
        Button closeBtn = CreatePopupButton("CloseButton", windowObj.transform, new Vector2(0.25f, 0.08f), new Vector2(0.75f, 0.20f), "닫기", btnCyan, suitFont);

        // 5. Wire SettingsPopupManager on Managers
        GameObject managers = GameObject.Find("Managers");
        if (managers == null) managers = new GameObject("Managers");

        SettingsPopupManager spm = managers.GetComponent<SettingsPopupManager>();
        if (spm == null) spm = managers.AddComponent<SettingsPopupManager>();

        spm.openSettingsButton = openSettingsBtn;
        spm.settingsPopupCanvas = canvasObj;
        spm.bgmSlider = bgmSlider;
        spm.bgmValueText = bgmValTmp;
        spm.sfxSlider = sfxSlider;
        spm.sfxValueText = sfxValTmp;
        spm.manualSaveButton = manualSaveBtn;
        spm.returnToTitleButton = returnTitleBtn;
        spm.closeButton = closeBtn;

        canvasObj.SetActive(false);

        EditorUtility.SetDirty(spm);
        EditorUtility.SetDirty(managers);
        EditorUtility.SetDirty(canvasObj);
        if (mainGameCanvas != null) EditorUtility.SetDirty(mainGameCanvas);
        DarkOrientalUIBuilderEditor.ApplyDarkOrientalTheme();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("Settings Popup UI (Gear Icon, BGM/SFX Volume Sliders, Manual Save, Return to Title) Setup Complete!");
    }

    private static TextMeshProUGUI CreateLabel(
        string name,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        string text,
        int fontSize,
        Color color,
        TextAlignmentOptions align,
        TMP_FontAsset font)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = color;
        tmp.alignment = align;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Slider CreateVolumeSlider(
        string name,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Sprite bgSprite,
        Sprite fillSprite,
        Sprite handleSprite,
        float initialVal)
    {
        GameObject sliderObj = new GameObject(name, typeof(RectTransform));
        sliderObj.transform.SetParent(parent, false);
        RectTransform sRect = sliderObj.GetComponent<RectTransform>();
        sRect.anchorMin = anchorMin;
        sRect.anchorMax = anchorMax;
        sRect.offsetMin = Vector2.zero;
        sRect.offsetMax = Vector2.zero;

        // Background
        GameObject bgObj = new GameObject("Background", typeof(RectTransform));
        bgObj.transform.SetParent(sliderObj.transform, false);
        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0f, 0.2f);
        bgRect.anchorMax = new Vector2(1f, 0.8f);
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        Image bgImg = bgObj.AddComponent<Image>();
        if (bgSprite != null)
        {
            bgImg.sprite = bgSprite;
            bgImg.type = Image.Type.Sliced;
            bgImg.color = Color.white;
        }
        else
        {
            bgImg.color = new Color(0.1f, 0.1f, 0.15f, 1f);
        }

        // Fill Area
        GameObject fillAreaObj = new GameObject("Fill Area", typeof(RectTransform));
        fillAreaObj.transform.SetParent(sliderObj.transform, false);
        RectTransform faRect = fillAreaObj.GetComponent<RectTransform>();
        faRect.anchorMin = new Vector2(0.02f, 0.25f);
        faRect.anchorMax = new Vector2(0.98f, 0.75f);
        faRect.offsetMin = Vector2.zero;
        faRect.offsetMax = Vector2.zero;

        GameObject fillObj = new GameObject("Fill", typeof(RectTransform));
        fillObj.transform.SetParent(fillAreaObj.transform, false);
        RectTransform fillRect = fillObj.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        Image fillImg = fillObj.AddComponent<Image>();
        if (fillSprite != null)
        {
            fillImg.sprite = fillSprite;
            fillImg.type = Image.Type.Sliced;
            fillImg.color = Color.white;
        }
        else
        {
            fillImg.color = new Color(0.3f, 0.75f, 1f, 1f);
        }

        // Handle Slide Area
        GameObject handleAreaObj = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleAreaObj.transform.SetParent(sliderObj.transform, false);
        RectTransform haRect = handleAreaObj.GetComponent<RectTransform>();
        haRect.anchorMin = new Vector2(0.03f, 0f);
        haRect.anchorMax = new Vector2(0.97f, 1f);
        haRect.offsetMin = Vector2.zero;
        haRect.offsetMax = Vector2.zero;

        GameObject handleObj = new GameObject("Handle", typeof(RectTransform));
        handleObj.transform.SetParent(handleAreaObj.transform, false);
        RectTransform hRect = handleObj.GetComponent<RectTransform>();
        hRect.sizeDelta = new Vector2(54f, 0f);
        Image handleImg = handleObj.AddComponent<Image>();
        if (handleSprite != null)
        {
            handleImg.sprite = handleSprite;
            handleImg.type = Image.Type.Sliced;
            handleImg.color = Color.white;
        }
        else
        {
            handleImg.color = Color.white;
        }

        Slider slider = sliderObj.AddComponent<Slider>();
        slider.fillRect = fillRect;
        slider.handleRect = hRect;
        slider.targetGraphic = handleImg;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.value = initialVal;

        return slider;
    }

    private static Button CreatePopupButton(
        string name,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        string label,
        Sprite sprite,
        TMP_FontAsset font)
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
        btn.targetGraphic = img;

        CreateLabel("Text", btnObj.transform, Vector2.zero, Vector2.one, label, 28, Color.white, TextAlignmentOptions.Center, font);
        return btn;
    }
}
#endif
