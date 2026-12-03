#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogBuilderEditor
{
    [MenuItem("YodoSmithy/Setup Story Dialog System")]
    public static void SetupDialogSystem()
    {
        GameObject mainGameCanvas = GameObject.Find("MainGameCanvas");
        if (mainGameCanvas == null) mainGameCanvas = GameObject.Find("Canvas");

        if (mainGameCanvas == null)
        {
            Debug.LogError("MainGameCanvas not found!");
            return;
        }

        // Remove existing DialogOverlay if rebuilding
        Transform existing = mainGameCanvas.transform.Find("DialogOverlay");
        if (existing != null)
        {
            Object.DestroyImmediate(existing.gameObject);
        }

        // 1. Fullscreen Overlay (Click anywhere to advance)
        GameObject overlayObj = new GameObject("DialogOverlay");
        overlayObj.transform.SetParent(mainGameCanvas.transform, false);
        overlayObj.transform.SetAsLastSibling();

        RectTransform overlayRect = overlayObj.AddComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        Image overlayImg = overlayObj.AddComponent<Image>();
        overlayImg.color = new Color(0f, 0f, 0f, 0.55f);
        Button nextBtn = overlayObj.AddComponent<Button>();
        nextBtn.transition = Selectable.Transition.None;

        // 2. Top Chapter Banner
        GameObject bannerObj = new GameObject("ChapterBanner");
        bannerObj.transform.SetParent(overlayObj.transform, false);
        RectTransform bannerRect = bannerObj.AddComponent<RectTransform>();
        bannerRect.anchorMin = new Vector2(0f, 0.78f);
        bannerRect.anchorMax = new Vector2(1f, 0.88f);
        bannerRect.offsetMin = Vector2.zero;
        bannerRect.offsetMax = Vector2.zero;

        Image bannerImg = bannerObj.AddComponent<Image>();
        bannerImg.color = new Color(0.08f, 0.08f, 0.12f, 0.92f);

        GameObject titleTxtObj = new GameObject("ChapterTitleText");
        titleTxtObj.transform.SetParent(bannerObj.transform, false);
        RectTransform titleTxtRect = titleTxtObj.AddComponent<RectTransform>();
        titleTxtRect.anchorMin = Vector2.zero;
        titleTxtRect.anchorMax = Vector2.one;
        titleTxtRect.offsetMin = Vector2.zero;
        titleTxtRect.offsetMax = Vector2.zero;

        TextMeshProUGUI chapterTitleTmp = titleTxtObj.AddComponent<TextMeshProUGUI>();
        chapterTitleTmp.text = "Chapter 1 : 요도(妖刀)와 소녀의 대장간";
        chapterTitleTmp.fontSize = 36;
        chapterTitleTmp.fontStyle = FontStyles.Bold;
        chapterTitleTmp.color = new Color(1f, 0.84f, 0.2f, 1f); // Gold
        chapterTitleTmp.alignment = TextAlignmentOptions.Center;

        // 3. Bottom Dialog Box
        GameObject boxBorderObj = new GameObject("DialogBoxBorder");
        boxBorderObj.transform.SetParent(overlayObj.transform, false);
        RectTransform boxBorderRect = boxBorderObj.AddComponent<RectTransform>();
        boxBorderRect.anchorMin = new Vector2(0.04f, 0.06f);
        boxBorderRect.anchorMax = new Vector2(0.96f, 0.34f);
        boxBorderRect.offsetMin = Vector2.zero;
        boxBorderRect.offsetMax = Vector2.zero;

        Image borderImg = boxBorderObj.AddComponent<Image>();
        borderImg.color = new Color(0.85f, 0.75f, 0.55f, 1f); // Classic RPG frame border

        GameObject boxObj = new GameObject("DialogBox");
        boxObj.transform.SetParent(boxBorderObj.transform, false);
        RectTransform boxRect = boxObj.AddComponent<RectTransform>();
        boxRect.anchorMin = Vector2.zero;
        boxRect.anchorMax = Vector2.one;
        boxRect.offsetMin = new Vector2(4f, 4f);
        boxRect.offsetMax = new Vector2(-4f, -4f);

        Image boxImg = boxObj.AddComponent<Image>();
        boxImg.color = new Color(0.1f, 0.1f, 0.14f, 0.96f);

        // 4. Speaker Name Plate
        GameObject speakerBgObj = new GameObject("SpeakerPlate");
        speakerBgObj.transform.SetParent(boxBorderObj.transform, false);
        RectTransform speakerBgRect = speakerBgObj.AddComponent<RectTransform>();
        speakerBgRect.anchorMin = new Vector2(0.03f, 0.82f);
        speakerBgRect.anchorMax = new Vector2(0.38f, 1.12f);
        speakerBgRect.offsetMin = Vector2.zero;
        speakerBgRect.offsetMax = Vector2.zero;

        Image speakerBgImg = speakerBgObj.AddComponent<Image>();
        speakerBgImg.color = new Color(0.2f, 0.15f, 0.15f, 1f);

        GameObject speakerTxtObj = new GameObject("SpeakerText");
        speakerTxtObj.transform.SetParent(speakerBgObj.transform, false);
        RectTransform speakerTxtRect = speakerTxtObj.AddComponent<RectTransform>();
        speakerTxtRect.anchorMin = Vector2.zero;
        speakerTxtRect.anchorMax = Vector2.one;
        speakerTxtRect.offsetMin = new Vector2(10f, 0f);
        speakerTxtRect.offsetMax = new Vector2(-10f, 0f);

        TextMeshProUGUI speakerTmp = speakerTxtObj.AddComponent<TextMeshProUGUI>();
        speakerTmp.text = "대장장이";
        speakerTmp.fontSize = 28;
        speakerTmp.fontStyle = FontStyles.Bold;
        speakerTmp.color = new Color(1f, 0.9f, 0.6f, 1f);
        speakerTmp.alignment = TextAlignmentOptions.Center;

        // 5. Message Text
        GameObject msgTxtObj = new GameObject("MessageText");
        msgTxtObj.transform.SetParent(boxObj.transform, false);
        RectTransform msgTxtRect = msgTxtObj.AddComponent<RectTransform>();
        msgTxtRect.anchorMin = new Vector2(0.05f, 0.18f);
        msgTxtRect.anchorMax = new Vector2(0.95f, 0.78f);
        msgTxtRect.offsetMin = Vector2.zero;
        msgTxtRect.offsetMax = Vector2.zero;

        TextMeshProUGUI msgTmp = msgTxtObj.AddComponent<TextMeshProUGUI>();
        msgTmp.text = "대사가 출력됩니다.";
        msgTmp.fontSize = 30;
        msgTmp.color = Color.white;
        msgTmp.alignment = TextAlignmentOptions.TopLeft;
        msgTmp.textWrappingMode = TextWrappingModes.Normal;

        // 6. Next Indicator Text
        GameObject promptObj = new GameObject("NextPrompt");
        promptObj.transform.SetParent(boxObj.transform, false);
        RectTransform promptRect = promptObj.AddComponent<RectTransform>();
        promptRect.anchorMin = new Vector2(0.75f, 0.04f);
        promptRect.anchorMax = new Vector2(0.96f, 0.18f);
        promptRect.offsetMin = Vector2.zero;
        promptRect.offsetMax = Vector2.zero;

        TextMeshProUGUI promptTmp = promptObj.AddComponent<TextMeshProUGUI>();
        promptTmp.text = "Touch / Click ▼";
        promptTmp.fontSize = 22;
        promptTmp.color = new Color(0.8f, 0.8f, 0.8f, 0.9f);
        promptTmp.alignment = TextAlignmentOptions.BottomRight;

        // 7. Skip Button
        GameObject skipBtnObj = new GameObject("SkipButton");
        skipBtnObj.transform.SetParent(boxBorderObj.transform, false);
        RectTransform skipBtnRect = skipBtnObj.AddComponent<RectTransform>();
        skipBtnRect.anchorMin = new Vector2(0.80f, 0.84f);
        skipBtnRect.anchorMax = new Vector2(0.97f, 1.10f);
        skipBtnRect.offsetMin = Vector2.zero;
        skipBtnRect.offsetMax = Vector2.zero;

        Image skipBtnImg = skipBtnObj.AddComponent<Image>();
        skipBtnImg.color = new Color(0.3f, 0.3f, 0.35f, 1f);
        Button skipBtn = skipBtnObj.AddComponent<Button>();

        GameObject skipTxtObj = new GameObject("Text");
        skipTxtObj.transform.SetParent(skipBtnObj.transform, false);
        RectTransform skipTxtRect = skipTxtObj.AddComponent<RectTransform>();
        skipTxtRect.anchorMin = Vector2.zero;
        skipTxtRect.anchorMax = Vector2.one;
        skipTxtRect.offsetMin = Vector2.zero;
        skipTxtRect.offsetMax = Vector2.zero;

        TextMeshProUGUI skipTmp = skipTxtObj.AddComponent<TextMeshProUGUI>();
        skipTmp.text = "SKIP >>";
        skipTmp.fontSize = 22;
        skipTmp.fontStyle = FontStyles.Bold;
        skipTmp.color = Color.white;
        skipTmp.alignment = TextAlignmentOptions.Center;

        // 8. Attach DialogManager to Managers
        GameObject managers = GameObject.Find("Managers");
        if (managers == null) managers = new GameObject("Managers");

        DialogManager dialogMgr = managers.GetComponent<DialogManager>();
        if (dialogMgr == null) dialogMgr = managers.AddComponent<DialogManager>();

        dialogMgr.dialogOverlay = overlayObj;
        dialogMgr.chapterBannerObj = bannerObj;
        dialogMgr.chapterTitleText = chapterTitleTmp;
        dialogMgr.speakerText = speakerTmp;
        dialogMgr.messageText = msgTmp;
        dialogMgr.nextButton = nextBtn;
        dialogMgr.skipButton = skipBtn;
        dialogMgr.InitializeDefaultStoriesIfEmpty();

        overlayObj.SetActive(false);

        ApplySuitFontToAllUI();

        EditorUtility.SetDirty(dialogMgr);
        EditorUtility.SetDirty(mainGameCanvas);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(mainGameCanvas.scene);

        Debug.Log("Story Dialog System & SUIT-Regular Font Setup Complete!");
    }

    [MenuItem("YodoSmithy/Apply SUIT-Regular Font to All UI")]
    public static void ApplySuitFontToAllUI()
    {
        TMP_FontAsset suitFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/SUIT-Regular SDF.asset");
        if (suitFont == null)
        {
            Debug.LogError("Could not find Assets/Fonts/SUIT-Regular SDF.asset!");
            return;
        }

        // 1. Apply to all TextMeshProUGUI in the active Scene (including inactive objects)
        TextMeshProUGUI[] sceneTexts = Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int count = 0;
        foreach (var tmp in sceneTexts)
        {
            tmp.font = suitFont;
            EditorUtility.SetDirty(tmp);
            count++;
        }

        // 2. Apply to Prefabs in Assets/Prefabs
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" });
        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null)
            {
                bool modified = false;
                TextMeshProUGUI[] prefabTexts = prefab.GetComponentsInChildren<TextMeshProUGUI>(true);
                foreach (var tmp in prefabTexts)
                {
                    if (tmp.font != suitFont)
                    {
                        tmp.font = suitFont;
                        modified = true;
                    }
                }
                if (modified)
                {
                    PrefabUtility.SavePrefabAsset(prefab);
                }
            }
        }

        // 3. Add to TMP Fallback Font Assets if not already present
        if (TMP_Settings.instance != null && TMP_Settings.fallbackFontAssets != null)
        {
            if (!TMP_Settings.fallbackFontAssets.Contains(suitFont))
            {
                TMP_Settings.fallbackFontAssets.Add(suitFont);
                EditorUtility.SetDirty(TMP_Settings.instance);
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"Applied SUIT-Regular SDF font to {count} scene TextMeshProUGUI components and prefabs.");
    }
}
#endif
