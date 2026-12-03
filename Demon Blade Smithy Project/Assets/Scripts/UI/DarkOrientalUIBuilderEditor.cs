#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DarkOrientalUIBuilderEditor : Editor
{
    private const string ThemeFolder = "Assets/Sprites/UI_DarkOriental";
    private const string ArtifactGearSrc = @"C:\Users\JeongUKim\.gemini\antigravity\brain\66912f68-d3fb-48e4-83da-ace358ce7d84\gearicon_darkoriental_1793691537916.jpg";
    private const string ArtifactAppIconSrc = @"C:\Users\JeongUKim\.gemini\antigravity\brain\66912f68-d3fb-48e4-83da-ace358ce7d84\appicon_yodosmithy_fullbleed_1793691580774.jpg";

    [MenuItem("YodoSmithy/Apply Dark Oriental UI Theme & Icons")]
    public static void ApplyDarkOrientalTheme()
    {
        if (!Directory.Exists(ThemeFolder))
        {
            Directory.CreateDirectory(ThemeFolder);
        }

        // 1. Process AI-generated Gear Icon (remove black outer background via corner flood-fill) & App Icon
        string gearPath = $"{ThemeFolder}/GearIcon_DarkOriental.png";
        string appIconPath = $"{ThemeFolder}/AppIcon_YodoSmithy.png";
        CreateTransparentGearIcon(ArtifactGearSrc, gearPath);
        CopyAndConvertAppIcon(ArtifactAppIconSrc, appIconPath);

        // 2. Generate 9-slice Dark Oriental / Demon-Blade Smithy UI Textures
        string panelPath = $"{ThemeFolder}/Panel_ObsidianGold.png";
        string modalPath = $"{ThemeFolder}/Modal_DarkOriental.png";
        string headerPath = $"{ThemeFolder}/Header_CrimsonLacquer.png";
        string btnCrimsonPath = $"{ThemeFolder}/Button_CrimsonGold.png";
        string btnObsidianPath = $"{ThemeFolder}/Button_ObsidianGold.png";
        string btnAmberPath = $"{ThemeFolder}/Button_AmberForge.png";
        string sqBtnPath = $"{ThemeFolder}/SquareButton_DarkIron.png";
        string barBgPath = $"{ThemeFolder}/BarBg_DarkIron.png";
        string barFillPath = $"{ThemeFolder}/BarFill_Light.png";

        GenerateOrientalFrameTexture(
            panelPath, 256, 256,
            new Color(0.08f, 0.065f, 0.075f, 0.96f), // Deep charred wood / obsidian top
            new Color(0.045f, 0.035f, 0.045f, 0.98f), // Deep obsidian bottom
            new Color(0.76f, 0.60f, 0.28f, 1f),       // Tarnished antique gold border
            new Color(0.48f, 0.14f, 0.14f, 0.95f),    // Dark crimson inner accent
            true
        );

        GenerateOrientalFrameTexture(
            modalPath, 256, 256,
            new Color(0.11f, 0.08f, 0.09f, 0.98f),
            new Color(0.05f, 0.04f, 0.05f, 0.99f),
            new Color(0.85f, 0.68f, 0.32f, 1f),
            new Color(0.62f, 0.16f, 0.16f, 1f),
            true
        );

        GenerateOrientalButtonTexture(
            headerPath, 256, 80,
            new Color(0.38f, 0.08f, 0.10f, 0.98f),
            new Color(0.20f, 0.04f, 0.05f, 0.98f),
            new Color(0.84f, 0.67f, 0.30f, 1f),
            new Color(0.55f, 0.20f, 0.16f, 1f)
        );

        GenerateOrientalButtonTexture(
            btnCrimsonPath, 256, 96,
            new Color(0.46f, 0.10f, 0.12f, 0.98f),
            new Color(0.24f, 0.05f, 0.06f, 0.98f),
            new Color(0.86f, 0.68f, 0.32f, 1f),
            new Color(0.68f, 0.22f, 0.18f, 1f)
        );

        GenerateOrientalButtonTexture(
            btnObsidianPath, 256, 96,
            new Color(0.16f, 0.14f, 0.16f, 0.98f),
            new Color(0.08f, 0.07f, 0.09f, 0.98f),
            new Color(0.68f, 0.54f, 0.28f, 1f),
            new Color(0.32f, 0.26f, 0.22f, 1f)
        );

        GenerateOrientalButtonTexture(
            btnAmberPath, 256, 96,
            new Color(0.34f, 0.20f, 0.09f, 0.98f),
            new Color(0.18f, 0.10f, 0.05f, 0.98f),
            new Color(0.88f, 0.72f, 0.34f, 1f),
            new Color(0.58f, 0.38f, 0.16f, 1f)
        );

        GenerateOrientalFrameTexture(
            sqBtnPath, 128, 128,
            new Color(0.17f, 0.14f, 0.15f, 0.98f),
            new Color(0.08f, 0.06f, 0.07f, 0.98f),
            new Color(0.80f, 0.64f, 0.30f, 1f),
            new Color(0.50f, 0.16f, 0.16f, 1f),
            true
        );

        GenerateOrientalButtonTexture(
            barBgPath, 256, 64,
            new Color(0.06f, 0.05f, 0.06f, 0.96f),
            new Color(0.10f, 0.08f, 0.09f, 0.96f),
            new Color(0.66f, 0.52f, 0.26f, 1f),
            new Color(0.25f, 0.18f, 0.14f, 1f)
        );

        GenerateBarFillTexture(barFillPath, 128, 48);

        AssetDatabase.Refresh();

        // 3. Configure Import Settings & 9-Slice Borders
        ConfigureSpriteImport(gearPath, Vector4.zero, false);
        ConfigureSpriteImport(appIconPath, Vector4.zero, true);
        ConfigureSpriteImport(panelPath, new Vector4(28, 28, 28, 28), false);
        ConfigureSpriteImport(modalPath, new Vector4(32, 32, 32, 32), false);
        ConfigureSpriteImport(headerPath, new Vector4(28, 20, 28, 20), false);
        ConfigureSpriteImport(btnCrimsonPath, new Vector4(28, 22, 28, 22), false);
        ConfigureSpriteImport(btnObsidianPath, new Vector4(28, 22, 28, 22), false);
        ConfigureSpriteImport(btnAmberPath, new Vector4(28, 22, 28, 22), false);
        ConfigureSpriteImport(sqBtnPath, new Vector4(22, 22, 22, 22), false);
        ConfigureSpriteImport(barBgPath, new Vector4(18, 14, 18, 14), false);
        ConfigureSpriteImport(barFillPath, new Vector4(10, 8, 10, 8), false);

        // Set App Icon in PlayerSettings
        Texture2D appIconTex = AssetDatabase.LoadAssetAtPath<Texture2D>(appIconPath);
        if (appIconTex != null)
        {
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new Texture2D[] { appIconTex }, IconKind.Any);
        }

        // 4. Load Sprites
        Sprite gearSprite = AssetDatabase.LoadAssetAtPath<Sprite>(gearPath);
        Sprite panelSprite = AssetDatabase.LoadAssetAtPath<Sprite>(panelPath);
        Sprite modalSprite = AssetDatabase.LoadAssetAtPath<Sprite>(modalPath);
        Sprite headerSprite = AssetDatabase.LoadAssetAtPath<Sprite>(headerPath);
        Sprite btnCrimson = AssetDatabase.LoadAssetAtPath<Sprite>(btnCrimsonPath);
        Sprite btnObsidian = AssetDatabase.LoadAssetAtPath<Sprite>(btnObsidianPath);
        Sprite btnAmber = AssetDatabase.LoadAssetAtPath<Sprite>(btnAmberPath);
        Sprite sqBtn = AssetDatabase.LoadAssetAtPath<Sprite>(sqBtnPath);
        Sprite barBg = AssetDatabase.LoadAssetAtPath<Sprite>(barBgPath);
        Sprite barFill = AssetDatabase.LoadAssetAtPath<Sprite>(barFillPath);

        // 5. Apply across MainGameCanvas
        GameObject mainCanvasObj = GameObject.Find("MainGameCanvas");
        if (mainCanvasObj != null)
        {
            Transform ct = mainCanvasObj.transform;

            // Top ResourceArea
            Transform resArea = ct.Find("ResourceArea");
            if (resArea != null)
            {
                SetSlicedImage(resArea, panelSprite, Color.white);
                StyleTextColor(resArea.Find("GoldText"), new Color(0.96f, 0.82f, 0.42f, 1f));
                StyleTextColor(resArea.Find("OresText"), new Color(0.82f, 0.86f, 0.90f, 1f));
                StyleTextColor(resArea.Find("FragsText"), new Color(0.95f, 0.52f, 0.55f, 1f));
            }

            // Top-Right SettingsButton & GearIcon
            Transform settingsBtn = ct.Find("SettingsButton");
            if (settingsBtn != null)
            {
                SetSlicedImage(settingsBtn, sqBtn, Color.white);
                Transform gearIcon = settingsBtn.Find("GearIcon");
                if (gearIcon != null && gearSprite != null)
                {
                    Image gImg = gearIcon.GetComponent<Image>();
                    if (gImg != null)
                    {
                        gImg.sprite = gearSprite;
                        gImg.color = Color.white;
                        gImg.preserveAspect = true;
                    }
                    RectTransform gRect = gearIcon.GetComponent<RectTransform>();
                    if (gRect != null)
                    {
                        gRect.anchorMin = new Vector2(0.10f, 0.10f);
                        gRect.anchorMax = new Vector2(0.90f, 0.90f);
                        gRect.offsetMin = Vector2.zero;
                        gRect.offsetMax = Vector2.zero;
                    }
                }
            }

            // CombatView
            Transform combatView = ct.Find("CombatView");
            if (combatView != null)
            {
                SetSlicedImage(combatView.Find("StageBannerBg"), panelSprite, Color.white);
                SetSlicedImage(combatView.Find("PrevStageButton"), sqBtn, Color.white);
                SetSlicedImage(combatView.Find("NextStageButton"), sqBtn, Color.white);
                SetSlicedImage(combatView.Find("BossModeButton"), btnCrimson, Color.white);
                SkinBar(combatView.Find("MonsterHPBar"), barBg, barFill, new Color(0.82f, 0.16f, 0.18f, 1f));
            }

            // MainView
            Transform mainView = ct.Find("MainView");
            if (mainView != null)
            {
                SkinBar(mainView.Find("PlayerHPBar"), barBg, barFill, new Color(0.24f, 0.68f, 0.36f, 1f));
                SetSlicedImage(mainView.Find("EquippedKatanaBanner"), panelSprite, Color.white);
            }

            // InteractionView
            Transform interactionView = ct.Find("InteractionView");
            if (interactionView != null)
            {
                SetSlicedImage(interactionView, modalSprite, Color.white);

                Transform tabArea = interactionView.Find("TabArea");
                if (tabArea != null)
                {
                    SetSlicedImage(tabArea.Find("CraftTab"), btnCrimson, Color.white);
                    SetSlicedImage(tabArea.Find("EquipTab"), btnAmber, Color.white);
                    SetSlicedImage(tabArea.Find("GrowthTab"), btnObsidian, Color.white);
                }

                Transform craftingPanel = interactionView.Find("CraftingPanel");
                if (craftingPanel != null)
                {
                    SetSlicedImage(craftingPanel, panelSprite, new Color(1f, 1f, 1f, 0.94f));
                    SetSlicedImage(craftingPanel.Find("ForgeButton"), btnCrimson, Color.white);
                    SetSlicedImage(craftingPanel.Find("CraftingInfoBg"), panelSprite, new Color(0.85f, 0.85f, 0.85f, 0.92f));
                }

                Transform equipPanel = interactionView.Find("EquipmentPanel");
                if (equipPanel != null)
                {
                    SetSlicedImage(equipPanel, panelSprite, new Color(1f, 1f, 1f, 0.94f));
                    SetSlicedImage(equipPanel.Find("Scroll View"), panelSprite, new Color(1f, 1f, 1f, 0.75f));
                    SetSlicedImage(equipPanel.Find("EquipBestButton"), btnAmber, Color.white);
                    SetSlicedImage(equipPanel.Find("DismantleAllButton"), btnCrimson, Color.white);
                }

                Transform growthPanel = interactionView.Find("GrowthPanel");
                if (growthPanel != null)
                {
                    SetSlicedImage(growthPanel, panelSprite, new Color(1f, 1f, 1f, 0.94f));
                    SkinGrowthRow(growthPanel.Find("FurnaceRow"), panelSprite, btnCrimson);
                    SkinGrowthRow(growthPanel.Find("CharacterRow"), panelSprite, btnAmber);
                    SkinGrowthRow(growthPanel.Find("SoulRow"), panelSprite, btnObsidian);
                    SkinGrowthRow(growthPanel.Find("FurnaceUpgrade"), panelSprite, btnCrimson);
                    SkinGrowthRow(growthPanel.Find("CharUpgrade"), panelSprite, btnAmber);
                    SkinGrowthRow(growthPanel.Find("SoulUpgrade"), panelSprite, btnObsidian);
                }
            }

            // HighTierBanner & DialogOverlay
            Transform highTierBanner = ct.Find("HighTierBanner");
            if (highTierBanner != null)
            {
                SetSlicedImage(highTierBanner, headerSprite, Color.white);
            }

            Transform dialogOverlay = ct.Find("DialogOverlay");
            if (dialogOverlay != null)
            {
                SetSlicedImage(dialogOverlay.Find("ChapterBanner"), headerSprite, Color.white);
                Transform boxBorder = dialogOverlay.Find("DialogBoxBorder");
                if (boxBorder != null)
                {
                    SetSlicedImage(boxBorder, modalSprite, Color.white);
                    SetSlicedImage(boxBorder.Find("SpeakerPlate"), headerSprite, Color.white);
                    SetSlicedImage(boxBorder.Find("SkipButton"), btnObsidian, Color.white);
                }
                Transform dialogBox = dialogOverlay.Find("DialogBox");
                if (dialogBox != null)
                {
                    SetSlicedImage(dialogBox, modalSprite, Color.white);
                    SetSlicedImage(dialogBox.Find("SpeakerPlate"), headerSprite, Color.white);
                }
            }

            EditorUtility.SetDirty(mainCanvasObj);
        }

        // 6. Skin KatanaSlot.prefab
        string slotPrefabPath = "Assets/Prefabs/KatanaSlot.prefab";
        GameObject slotRoot = PrefabUtility.LoadPrefabContents(slotPrefabPath);
        if (slotRoot != null)
        {
            SetSlicedImage(slotRoot.transform, panelSprite, Color.white);
            SetSlicedImage(slotRoot.transform.Find("EquipBtn"), btnAmber, Color.white);
            SetSlicedImage(slotRoot.transform.Find("DismantleBtn"), btnCrimson, Color.white);
            SetSlicedImage(slotRoot.transform.Find("EquipButton"), btnAmber, Color.white);
            SetSlicedImage(slotRoot.transform.Find("DismantleButton"), btnCrimson, Color.white);
            ReplaceDobouiSpritesInHierarchy(slotRoot.transform, panelSprite, modalSprite, headerSprite, btnCrimson, btnObsidian, btnAmber, sqBtn, barBg, barFill, gearSprite);
            PrefabUtility.SaveAsPrefabAsset(slotRoot, slotPrefabPath);
            PrefabUtility.UnloadPrefabContents(slotRoot);
        }

        // 7. Apply across TitleCanvas, SettingsPopupCanvas, QuitPopupCanvas, EndingCanvas
        Canvas[] allCanvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Canvas c in allCanvases)
        {
            if (c.gameObject.name == "TitleCanvas")
            {
                SetSlicedImage(c.transform.Find("TitleBannerFrame"), headerSprite, Color.white);
                SetSlicedImage(c.transform.Find("NewGameButton"), btnCrimson, Color.white);
                SetSlicedImage(c.transform.Find("LoadGameButton"), btnAmber, Color.white);
                SetSlicedImage(c.transform.Find("CloseButton"), btnObsidian, Color.white);
                Transform menuContainer = c.transform.Find("MenuContainer");
                if (menuContainer != null)
                {
                    SetSlicedImage(menuContainer.Find("New GameBtn"), btnCrimson, Color.white);
                    SetSlicedImage(menuContainer.Find("Load GameBtn"), btnAmber, Color.white);
                    SetSlicedImage(menuContainer.Find("CloseBtn"), btnObsidian, Color.white);
                }
                EditorUtility.SetDirty(c.gameObject);
            }
            else if (c.gameObject.name == "SettingsPopupCanvas")
            {
                Transform win = c.transform.Find("PopupWindow");
                if (win != null)
                {
                    SetSlicedImage(win, modalSprite, Color.white);
                    SetSlicedImage(win.Find("HeaderBanner"), headerSprite, Color.white);
                    SkinSlider(win.Find("BGMSlider"), barBg, barFill, sqBtn, new Color(0.78f, 0.22f, 0.24f, 1f));
                    SkinSlider(win.Find("SFXSlider"), barBg, barFill, sqBtn, new Color(0.85f, 0.64f, 0.24f, 1f));
                    SetSlicedImage(win.Find("ManualSaveButton"), btnAmber, Color.white);
                    SetSlicedImage(win.Find("ReturnToTitleButton"), btnCrimson, Color.white);
                    SetSlicedImage(win.Find("CloseButton"), btnObsidian, Color.white);
                }
                EditorUtility.SetDirty(c.gameObject);
            }
            else if (c.gameObject.name == "QuitPopupCanvas")
            {
                Transform win = c.transform.Find("PopupWindow");
                if (win != null)
                {
                    SetSlicedImage(win, modalSprite, Color.white);
                    SetSlicedImage(win.Find("HeaderBanner"), headerSprite, Color.white);
                    SetSlicedImage(win.Find("YesButton"), btnCrimson, Color.white);
                    SetSlicedImage(win.Find("NoButton"), btnObsidian, Color.white);
                }
                EditorUtility.SetDirty(c.gameObject);
            }
            else if (c.gameObject.name == "EndingCanvas")
            {
                SetSlicedImage(c.transform.Find("EndingCard"), modalSprite, Color.white);
                SetSlicedImage(c.transform.Find("CloseEndingButton"), btnCrimson, Color.white);
                SetSlicedImage(c.transform.Find("ReturnTitleBtn"), btnCrimson, Color.white);
                EditorUtility.SetDirty(c.gameObject);
            }

            // 8. Universal sweep on every Canvas hierarchy to replace any remaining DEMO_Fantasy_RPG_UI_doboui sprites
            ReplaceDobouiSpritesInHierarchy(c.transform, panelSprite, modalSprite, headerSprite, btnCrimson, btnObsidian, btnAmber, sqBtn, barBg, barFill, gearSprite);
            EditorUtility.SetDirty(c.gameObject);
        }

        AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("Applied Dark Oriental (Demon-Blade Smithy) UI Theme & Icons to all canvases and prefabs!");
    }

    private static void ReplaceDobouiSpritesInHierarchy(
        Transform root,
        Sprite panelSprite,
        Sprite modalSprite,
        Sprite headerSprite,
        Sprite btnCrimson,
        Sprite btnObsidian,
        Sprite btnAmber,
        Sprite sqBtn,
        Sprite barBg,
        Sprite barFill,
        Sprite gearSprite)
    {
        if (root == null) return;
        Image[] images = root.GetComponentsInChildren<Image>(true);
        foreach (Image img in images)
        {
            if (img == null || img.sprite == null) continue;
            string path = AssetDatabase.GetAssetPath(img.sprite);
            if (string.IsNullOrEmpty(path) || !path.Contains("DEMO_Fantasy_RPG_UI_doboui")) continue;

            if (path.Contains("/Icons/"))
            {
                img.sprite = gearSprite;
                img.type = Image.Type.Simple;
                img.preserveAspect = true;
            }
            else if (path.Contains("/Modals/"))
            {
                img.sprite = modalSprite;
                img.type = Image.Type.Sliced;
            }
            else if (path.Contains("/Containers/"))
            {
                img.sprite = panelSprite;
                img.type = Image.Type.Sliced;
            }
            else if (path.Contains("/Headers/") || path.Contains("/Dialogues/"))
            {
                img.sprite = headerSprite;
                img.type = Image.Type.Sliced;
            }
            else if (path.Contains("/SquareButtons/"))
            {
                img.sprite = sqBtn;
                img.type = Image.Type.Sliced;
            }
            else if (path.Contains("/Progress_bars/"))
            {
                if (path.Contains("Background"))
                {
                    img.sprite = barBg;
                    img.type = Image.Type.Sliced;
                }
                else
                {
                    img.sprite = barFill;
                    img.type = Image.Type.Sliced;
                }
            }
            else if (path.Contains("cyan") || path.Contains("green"))
            {
                img.sprite = btnAmber;
                img.type = Image.Type.Sliced;
            }
            else if (path.Contains("purple") || path.Contains("red"))
            {
                img.sprite = btnCrimson;
                img.type = Image.Type.Sliced;
            }
            else
            {
                img.sprite = btnObsidian;
                img.type = Image.Type.Sliced;
            }
            EditorUtility.SetDirty(img);
        }
    }

    private static void SetSlicedImage(Transform target, Sprite sprite, Color color)
    {
        if (target == null || sprite == null) return;
        Image img = target.GetComponent<Image>();
        if (img == null) img = target.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.color = color;
    }

    private static void StyleTextColor(Transform target, Color color)
    {
        if (target == null) return;
        TextMeshProUGUI tmp = target.GetComponent<TextMeshProUGUI>();
        if (tmp != null) tmp.color = color;
    }

    private static void SkinBar(Transform barTrans, Sprite bgSprite, Sprite fillSprite, Color fillColor)
    {
        if (barTrans == null) return;
        Transform bg = barTrans.Find("Background");
        if (bg != null) SetSlicedImage(bg, bgSprite, Color.white);
        Transform fill = barTrans.Find("Fill Area/Fill");
        if (fill != null) SetSlicedImage(fill, fillSprite, fillColor);
    }

    private static void SkinSlider(Transform sliderTrans, Sprite bgSprite, Sprite fillSprite, Sprite handleSprite, Color fillColor)
    {
        if (sliderTrans == null) return;
        SkinBar(sliderTrans, bgSprite, fillSprite, fillColor);
        Transform handle = sliderTrans.Find("Handle Slide Area/Handle");
        if (handle != null) SetSlicedImage(handle, handleSprite, Color.white);
    }

    private static void SkinGrowthRow(Transform rowTrans, Sprite cardSprite, Sprite btnSprite)
    {
        if (rowTrans == null) return;
        SetSlicedImage(rowTrans, cardSprite, Color.white);
        Button btn = rowTrans.GetComponentInChildren<Button>(true);
        if (btn != null) SetSlicedImage(btn.transform, btnSprite, Color.white);
    }

    private static void CreateTransparentGearIcon(string srcFile, string dstAssetPath)
    {
        if (!File.Exists(srcFile)) return;
        byte[] bytes = File.ReadAllBytes(srcFile);
        Texture2D srcTex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        srcTex.LoadImage(bytes);

        int w = srcTex.width;
        int h = srcTex.height;
        Color32[] pixels = srcTex.GetPixels32();
        bool[] visited = new bool[w * h];
        Queue<int> q = new Queue<int>();

        // Seed flood fill from all border pixels that are dark background
        for (int x = 0; x < w; x++)
        {
            TryEnqueueBg(x, 0, w, pixels, visited, q);
            TryEnqueueBg(x, h - 1, w, pixels, visited, q);
        }
        for (int y = 0; y < h; y++)
        {
            TryEnqueueBg(0, y, w, pixels, visited, q);
            TryEnqueueBg(w - 1, y, w, pixels, visited, q);
        }

        int[] dx = { -1, 1, 0, 0 };
        int[] dy = { 0, 0, -1, 1 };

        while (q.Count > 0)
        {
            int idx = q.Dequeue();
            pixels[idx].a = 0;
            int cx = idx % w;
            int cy = idx / w;

            for (int d = 0; d < 4; d++)
            {
                int nx = cx + dx[d];
                int ny = cy + dy[d];
                if (nx >= 0 && nx < w && ny >= 0 && ny < h)
                {
                    TryEnqueueBg(nx, ny, w, pixels, visited, q);
                }
            }
        }

        // Soft feather on 1-pixel edge adjacent to transparent pixels
        for (int y = 1; y < h - 1; y++)
        {
            for (int x = 1; x < w - 1; x++)
            {
                int i = y * w + x;
                if (pixels[i].a == 0) continue;
                int transNeighbors = 0;
                if (pixels[i - 1].a == 0) transNeighbors++;
                if (pixels[i + 1].a == 0) transNeighbors++;
                if (pixels[i - w].a == 0) transNeighbors++;
                if (pixels[i + w].a == 0) transNeighbors++;
                if (transNeighbors > 0)
                {
                    int maxCh = Mathf.Max(pixels[i].r, Mathf.Max(pixels[i].g, pixels[i].b));
                    if (maxCh < 45)
                    {
                        pixels[i].a = (byte)Mathf.Clamp(maxCh * 4, 0, 180);
                    }
                }
            }
        }

        srcTex.SetPixels32(pixels);
        srcTex.Apply();
        File.WriteAllBytes(dstAssetPath, srcTex.EncodeToPNG());
        Object.DestroyImmediate(srcTex);
    }

    private static void TryEnqueueBg(int x, int y, int w, Color32[] pixels, bool[] visited, Queue<int> q)
    {
        int idx = y * w + x;
        if (visited[idx]) return;
        Color32 c = pixels[idx];
        if (c.r <= 24 && c.g <= 24 && c.b <= 24)
        {
            visited[idx] = true;
            q.Enqueue(idx);
        }
    }

    private static void CopyAndConvertAppIcon(string srcFile, string dstAssetPath)
    {
        if (!File.Exists(srcFile)) return;
        byte[] bytes = File.ReadAllBytes(srcFile);
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(bytes);
        File.WriteAllBytes(dstAssetPath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static void GenerateOrientalFrameTexture(
        string path, int w, int h,
        Color bgTop, Color bgBottom,
        Color outerMetal, Color innerAccent,
        bool cornerBrackets)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color[] cols = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            float ty = (float)y / (h - 1);
            Color baseBg = Color.Lerp(bgBottom, bgTop, ty);

            // Subtle horizontal wood/iron grain
            float grain = Mathf.Sin(y * 0.45f) * 0.012f + Mathf.Sin(y * 1.3f) * 0.008f;
            baseBg.r = Mathf.Clamp01(baseBg.r + grain);
            baseBg.g = Mathf.Clamp01(baseBg.g + grain * 0.8f);
            baseBg.b = Mathf.Clamp01(baseBg.b + grain * 0.6f);

            for (int x = 0; x < w; x++)
            {
                int dx = Mathf.Min(x, w - 1 - x);
                int dy = Mathf.Min(y, h - 1 - y);
                int dist = Mathf.Min(dx, dy);

                Color c = baseBg;

                // Cut 2px outer corner for octagonal oriental plaque silhouette
                if (dx + dy < 4)
                {
                    c = Color.clear;
                }
                else if (dist < 2)
                {
                    c = new Color(0.03f, 0.02f, 0.03f, 1f); // Outer dark iron rim
                }
                else if (dist < 6)
                {
                    float bevel = (y > h / 2 || x < w / 2) ? 1.12f : 0.82f;
                    c = new Color(
                        Mathf.Clamp01(outerMetal.r * bevel),
                        Mathf.Clamp01(outerMetal.g * bevel),
                        Mathf.Clamp01(outerMetal.b * bevel),
                        1f);
                }
                else if (dist < 9)
                {
                    c = new Color(0.05f, 0.04f, 0.05f, 1f); // Dark groove
                }
                else if (dist < 12)
                {
                    c = innerAccent; // Crimson lacquer / bronze inner border
                }
                else if (cornerBrackets && dx < 24 && dy < 24 && (dx < 15 || dy < 15))
                {
                    // Traditional sumikanagu corner ornament
                    c = Color.Lerp(outerMetal, innerAccent, 0.25f);
                }

                cols[y * w + x] = c;
            }
        }

        tex.SetPixels(cols);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static void GenerateOrientalButtonTexture(
        string path, int w, int h,
        Color bgTop, Color bgBottom,
        Color borderGold, Color innerTrim)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color[] cols = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            float ty = (float)y / (h - 1);
            // Slight glossy highlight near top third, rich shadow at bottom
            float curve = ty < 0.5f ? Mathf.Lerp(0f, 0.55f, ty * 2f) : Mathf.Lerp(0.55f, 1f, (ty - 0.5f) * 2f);
            Color rowBg = Color.Lerp(bgBottom, bgTop, curve);

            for (int x = 0; x < w; x++)
            {
                int dx = Mathf.Min(x, w - 1 - x);
                int dy = Mathf.Min(y, h - 1 - y);
                int dist = Mathf.Min(dx, dy);

                Color c = rowBg;
                if (dx + dy < 5)
                {
                    c = Color.clear;
                }
                else if (dist < 2)
                {
                    c = new Color(0.03f, 0.02f, 0.03f, 1f);
                }
                else if (dist < 5)
                {
                    float bevel = (y > h / 2) ? 1.15f : 0.80f;
                    c = new Color(
                        Mathf.Clamp01(borderGold.r * bevel),
                        Mathf.Clamp01(borderGold.g * bevel),
                        Mathf.Clamp01(borderGold.b * bevel),
                        1f);
                }
                else if (dist < 7)
                {
                    c = new Color(0.05f, 0.03f, 0.04f, 1f);
                }
                else if (dist < 9)
                {
                    c = innerTrim;
                }
                else if (dx < 20 && dy < 20 && (dx < 12 || dy < 12))
                {
                    c = borderGold * 0.92f;
                    c.a = 1f;
                }

                cols[y * w + x] = c;
            }
        }

        tex.SetPixels(cols);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static void GenerateBarFillTexture(string path, int w, int h)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color[] cols = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            float ty = (float)y / (h - 1);
            float brightness = 0.72f + 0.28f * Mathf.Sin(ty * Mathf.PI);
            if (ty > 0.65f && ty < 0.82f) brightness = Mathf.Min(1f, brightness + 0.12f);

            for (int x = 0; x < w; x++)
            {
                cols[y * w + x] = new Color(brightness, brightness, brightness, 1f);
            }
        }

        tex.SetPixels(cols);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static void ConfigureSpriteImport(string assetPath, Vector4 border, bool alsoDefaultTex)
    {
        TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (ti == null) return;

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.spriteBorder = border;
        ti.SaveAndReimport();
    }
}
#endif
