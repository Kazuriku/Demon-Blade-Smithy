#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class UISkinBuilderEditor : Editor
{
    private const string ThemeRoot = "Assets/Sprites/UI_DarkOriental";
    private const string BgFolder = "Assets/Sprites/Backgrounds";

    [MenuItem("YodoSmithy/Apply Fantasy RPG UI Skin & Backgrounds")]
    public static void ApplyUISkin()
    {
        EnsureBackgroundTextures();

        // 1. Load Background & UI_DarkOriental Sprites
        Sprite unifiedBgSprite = LoadSprite($"{BgFolder}/UnifiedBattleBackground.png");
        Sprite combatBgSprite = LoadSprite($"{BgFolder}/CombatBackground.png");
        Sprite smithyBgSprite = LoadSprite($"{BgFolder}/SmithyBackground.png");
        Sprite titleBgSprite = LoadSprite($"{BgFolder}/TitleBackground.png");

        Sprite modalSprite = LoadSprite($"{ThemeRoot}/Modal_DarkOriental.png");
        Sprite containerDark = LoadSprite($"{ThemeRoot}/Panel_ObsidianGold.png");
        Sprite containerBlue = LoadSprite($"{ThemeRoot}/Header_CrimsonLacquer.png");
        Sprite headerUltramarine = LoadSprite($"{ThemeRoot}/Header_CrimsonLacquer.png");
        Sprite headerCyan = LoadSprite($"{ThemeRoot}/Header_CrimsonLacquer.png");

        Sprite pbBg = LoadSprite($"{ThemeRoot}/BarBg_DarkIron.png");
        Sprite pbFillYellow = LoadSprite($"{ThemeRoot}/BarFill_Light.png");
        Sprite pbFillBlue = LoadSprite($"{ThemeRoot}/BarFill_Light.png");

        Sprite btnPatternCyan = LoadSprite($"{ThemeRoot}/Button_CrimsonGold.png");
        Sprite btnPatternGreen = LoadSprite($"{ThemeRoot}/Button_AmberForge.png");
        Sprite btnPatternPurple = LoadSprite($"{ThemeRoot}/Button_ObsidianGold.png");
        Sprite btnPatternUltra = LoadSprite($"{ThemeRoot}/Button_ObsidianGold.png");

        Sprite btnFantasyCyan = LoadSprite($"{ThemeRoot}/Button_CrimsonGold.png");
        Sprite btnFantasyGreen = LoadSprite($"{ThemeRoot}/Button_AmberForge.png");
        Sprite btnFantasyPurple = LoadSprite($"{ThemeRoot}/Button_CrimsonGold.png");
        Sprite btnFantasyUltra = LoadSprite($"{ThemeRoot}/Button_AmberForge.png");

        Sprite speakerPlateSprite = LoadSprite($"{ThemeRoot}/Header_CrimsonLacquer.png");

        // 3. Apply to MainGameCanvas
        GameObject mainGameCanvas = GameObject.Find("MainGameCanvas");
        if (mainGameCanvas == null) mainGameCanvas = GameObject.Find("Canvas");

        if (mainGameCanvas != null)
        {
            Transform canvasTrans = mainGameCanvas.transform;

            // Fix InteractionView hierarchy if nested inside ResourceArea
            Transform resourceArea = canvasTrans.Find("ResourceArea");
            Transform interactionView = canvasTrans.Find("InteractionView");
            if (interactionView == null && resourceArea != null)
            {
                interactionView = resourceArea.Find("InteractionView");
                if (interactionView != null)
                {
                    interactionView.SetParent(canvasTrans, false);
                }
            }

            if (interactionView != null)
            {
                RectTransform ivRect = interactionView.GetComponent<RectTransform>();
                ivRect.anchorMin = new Vector2(0f, 0f);
                ivRect.anchorMax = new Vector2(1f, 0.33f);
                ivRect.offsetMin = Vector2.zero;
                ivRect.offsetMax = Vector2.zero;
            }

            Transform dialogOverlay = canvasTrans.Find("DialogOverlay");
            if (dialogOverlay != null)
            {
                dialogOverlay.SetAsLastSibling();
            }

            // 3.0 Unified Background behind CombatView (0.66~1.0) & MainView (0.33~0.66)
            if (unifiedBgSprite != null)
            {
                Transform unifiedContainer = canvasTrans.Find("UnifiedBackgroundContainer");
                if (unifiedContainer == null)
                {
                    GameObject containerObj = new GameObject("UnifiedBackgroundContainer", typeof(RectTransform));
                    containerObj.transform.SetParent(canvasTrans, false);
                    unifiedContainer = containerObj.transform;
                }
                unifiedContainer.SetSiblingIndex(0);

                RectTransform cRect = unifiedContainer.GetComponent<RectTransform>();
                cRect.anchorMin = new Vector2(0f, 0.33f);
                cRect.anchorMax = new Vector2(1f, 1.0f);
                cRect.offsetMin = Vector2.zero;
                cRect.offsetMax = Vector2.zero;
                cRect.pivot = new Vector2(0.5f, 0.5f);

                if (unifiedContainer.GetComponent<RectMask2D>() == null)
                {
                    unifiedContainer.gameObject.AddComponent<RectMask2D>();
                }

                Transform bgImgTrans = unifiedContainer.Find("UnifiedBackgroundImage");
                if (bgImgTrans == null)
                {
                    GameObject imgObj = new GameObject("UnifiedBackgroundImage", typeof(RectTransform));
                    imgObj.transform.SetParent(unifiedContainer, false);
                    bgImgTrans = imgObj.transform;
                }

                RectTransform imgRect = bgImgTrans.GetComponent<RectTransform>();
                imgRect.anchorMin = Vector2.zero;
                imgRect.anchorMax = Vector2.one;
                imgRect.offsetMin = Vector2.zero;
                imgRect.offsetMax = Vector2.zero;
                imgRect.pivot = new Vector2(0.5f, 0.5f);

                Image bgImg = bgImgTrans.GetComponent<Image>();
                if (bgImg == null) bgImg = bgImgTrans.gameObject.AddComponent<Image>();
                bgImg.sprite = unifiedBgSprite;
                bgImg.color = Color.white;
                bgImg.type = Image.Type.Simple;
                bgImg.raycastTarget = false;

                AspectRatioFitter fitter = bgImgTrans.GetComponent<AspectRatioFitter>();
                if (fitter == null) fitter = bgImgTrans.gameObject.AddComponent<AspectRatioFitter>();
                fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fitter.aspectRatio = unifiedBgSprite.rect.width / unifiedBgSprite.rect.height;
            }

            // 3A. CombatView Background & MonsterHPBar
            Transform combatView = canvasTrans.Find("CombatView");
            if (combatView != null)
            {
                Image combatBgImg = combatView.GetComponent<Image>();
                if (combatBgImg != null)
                {
                    if (unifiedBgSprite != null)
                    {
                        combatBgImg.sprite = null;
                        combatBgImg.color = new Color(1f, 1f, 1f, 0f);
                        combatBgImg.raycastTarget = false;
                    }
                    else if (combatBgSprite != null)
                    {
                        combatBgImg.sprite = combatBgSprite;
                        combatBgImg.color = Color.white;
                        combatBgImg.type = Image.Type.Simple;
                        combatBgImg.raycastTarget = false;
                    }
                }

                SkinHPBar(combatView.Find("MonsterHPBar"), pbBg, pbFillYellow, new Color(1f, 0.25f, 0.25f, 1f));
            }

            // 3B. MainView Background, PlayerHPBar, and EquippedKatanaBanner
            Transform mainView = canvasTrans.Find("MainView");
            if (mainView != null)
            {
                Image mainBgImg = mainView.GetComponent<Image>();
                if (mainBgImg != null)
                {
                    if (unifiedBgSprite != null)
                    {
                        mainBgImg.sprite = null;
                        mainBgImg.color = new Color(1f, 1f, 1f, 0f);
                        mainBgImg.raycastTarget = false;
                    }
                    else if (smithyBgSprite != null)
                    {
                        mainBgImg.sprite = smithyBgSprite;
                        mainBgImg.color = Color.white;
                        mainBgImg.type = Image.Type.Simple;
                        mainBgImg.raycastTarget = false;
                    }
                }

                SkinHPBar(mainView.Find("PlayerHPBar"), pbBg, pbFillYellow, new Color(0.25f, 0.95f, 0.45f, 1f));

                Transform equipTxtTrans = mainView.Find("EquippedKatanaText");
                if (equipTxtTrans != null)
                {
                    Transform bannerTrans = mainView.Find("EquippedKatanaBanner");
                    if (bannerTrans == null)
                    {
                        GameObject bannerObj = new GameObject("EquippedKatanaBanner", typeof(RectTransform));
                        bannerObj.transform.SetParent(mainView, false);
                        bannerObj.transform.SetSiblingIndex(equipTxtTrans.GetSiblingIndex());
                        bannerTrans = bannerObj.transform;
                    }
                    RectTransform bRect = bannerTrans.GetComponent<RectTransform>();
                    bRect.anchorMin = new Vector2(0.08f, 0.06f);
                    bRect.anchorMax = new Vector2(0.92f, 0.22f);
                    bRect.offsetMin = Vector2.zero;
                    bRect.offsetMax = Vector2.zero;

                    Image bImg = bannerTrans.GetComponent<Image>();
                    if (bImg == null) bImg = bannerTrans.gameObject.AddComponent<Image>();
                    bImg.sprite = containerDark;
                    bImg.type = Image.Type.Sliced;
                    bImg.color = new Color(1f, 1f, 1f, 0.92f);
                    bImg.raycastTarget = false;

                    RectTransform eqRect = equipTxtTrans.GetComponent<RectTransform>();
                    eqRect.anchorMin = new Vector2(0.10f, 0.07f);
                    eqRect.anchorMax = new Vector2(0.90f, 0.21f);
                    eqRect.offsetMin = Vector2.zero;
                    eqRect.offsetMax = Vector2.zero;

                    TextMeshProUGUI eqTmp = equipTxtTrans.GetComponent<TextMeshProUGUI>();
                    if (eqTmp != null)
                    {
                        eqTmp.fontSize = 30;
                        eqTmp.fontStyle = FontStyles.Bold;
                        eqTmp.color = new Color(1f, 0.92f, 0.68f, 1f);
                    }
                }
            }

            // 3C. ResourceArea Top Bar
            if (resourceArea != null)
            {
                RectTransform resRect = resourceArea.GetComponent<RectTransform>();
                resRect.anchorMin = new Vector2(0.02f, 0.935f);
                resRect.anchorMax = new Vector2(0.865f, 0.995f);
                resRect.offsetMin = Vector2.zero;
                resRect.offsetMax = Vector2.zero;

                Image resImg = resourceArea.GetComponent<Image>();
                if (resImg == null) resImg = resourceArea.gameObject.AddComponent<Image>();
                resImg.sprite = containerDark;
                resImg.type = Image.Type.Sliced;
                resImg.color = new Color(1f, 1f, 1f, 0.92f);
                resImg.raycastTarget = false;

                StyleResourceText(resourceArea.Find("GoldText"), new Color(1f, 0.88f, 0.35f, 1f));
                StyleResourceText(resourceArea.Find("OresText"), new Color(0.65f, 0.88f, 1f, 1f));
                StyleResourceText(resourceArea.Find("FragsText"), new Color(0.95f, 0.65f, 1f, 1f));
            }

            // 3D. InteractionView (Bottom Smithy/Equipment/Growth UI)
            if (interactionView != null)
            {
                Image ivImg = interactionView.GetComponent<Image>();
                if (ivImg != null)
                {
                    ivImg.sprite = modalSprite;
                    ivImg.type = Image.Type.Sliced;
                    ivImg.color = Color.white;
                }

                Transform tabArea = interactionView.Find("TabArea");
                if (tabArea != null)
                {
                    SkinButton(tabArea.Find("CraftTab"), btnPatternCyan, "단조 (Craft)", 28);
                    SkinButton(tabArea.Find("EquipTab"), btnPatternGreen, "장비 (Equip)", 28);
                    SkinButton(tabArea.Find("GrowthTab"), btnPatternPurple, "성장 (Growth)", 28);
                }

                Transform craftingPanel = interactionView.Find("CraftingPanel");
                if (craftingPanel != null)
                {
                    Image cpImg = craftingPanel.GetComponent<Image>();
                    if (cpImg != null)
                    {
                        cpImg.sprite = modalSprite;
                        cpImg.type = Image.Type.Sliced;
                        cpImg.color = Color.white;
                    }
                    SkinButton(craftingPanel.Find("ForgeButton"), btnFantasyCyan, null, 30);
                }

                Transform equipmentPanel = interactionView.Find("EquipmentPanel");
                if (equipmentPanel != null)
                {
                    Image epImg = equipmentPanel.GetComponent<Image>();
                    if (epImg != null)
                    {
                        epImg.sprite = modalSprite;
                        epImg.type = Image.Type.Sliced;
                        epImg.color = Color.white;
                    }
                    Transform scrollView = equipmentPanel.Find("Scroll View");
                    if (scrollView != null)
                    {
                        Image svImg = scrollView.GetComponent<Image>();
                        if (svImg != null)
                        {
                            svImg.sprite = containerDark;
                            svImg.type = Image.Type.Sliced;
                            svImg.color = new Color(1f, 1f, 1f, 0.6f);
                        }
                    }
                }

                Transform growthPanel = interactionView.Find("GrowthPanel");
                if (growthPanel != null)
                {
                    Image gpImg = growthPanel.GetComponent<Image>();
                    if (gpImg != null)
                    {
                        gpImg.sprite = modalSprite;
                        gpImg.type = Image.Type.Sliced;
                        gpImg.color = Color.white;
                    }

                    SkinUpgradeRow(growthPanel.Find("FurnaceRow"), containerDark, btnPatternCyan);
                    SkinUpgradeRow(growthPanel.Find("CharacterRow"), containerDark, btnPatternGreen);
                    SkinUpgradeRow(growthPanel.Find("SoulRow"), containerDark, btnPatternPurple);
                }
            }

            // 3E. DialogOverlay
            if (dialogOverlay != null)
            {
                Transform chapterBanner = dialogOverlay.Find("ChapterBanner");
                if (chapterBanner != null)
                {
                    Image cbImg = chapterBanner.GetComponent<Image>();
                    if (cbImg != null)
                    {
                        cbImg.sprite = headerUltramarine;
                        cbImg.type = Image.Type.Simple;
                        cbImg.color = Color.white;
                    }
                }

                Transform boxBorder = dialogOverlay.Find("DialogBoxBorder");
                if (boxBorder != null)
                {
                    Image bbImg = boxBorder.GetComponent<Image>();
                    if (bbImg != null)
                    {
                        bbImg.sprite = containerDark;
                        bbImg.type = Image.Type.Sliced;
                        bbImg.color = Color.white;
                    }

                    Transform dialogBox = boxBorder.Find("DialogBox");
                    if (dialogBox != null)
                    {
                        Image dbImg = dialogBox.GetComponent<Image>();
                        if (dbImg != null)
                        {
                            dbImg.sprite = null;
                            dbImg.color = new Color(0f, 0f, 0f, 0f);
                        }
                    }

                    Transform speakerPlate = boxBorder.Find("SpeakerPlate");
                    if (speakerPlate != null)
                    {
                        Image spImg = speakerPlate.GetComponent<Image>();
                        if (spImg != null)
                        {
                            spImg.sprite = speakerPlateSprite;
                            spImg.type = Image.Type.Sliced;
                            spImg.color = Color.white;
                        }
                    }

                    SkinButton(boxBorder.Find("SkipButton"), btnPatternUltra, "SKIP >>", 22);
                }
            }

            EditorUtility.SetDirty(mainGameCanvas);
        }

        // 4. Skin KatanaSlot.prefab
        GameObject slotPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/KatanaSlot.prefab");
        if (slotPrefab != null)
        {
            Image slotBg = slotPrefab.GetComponent<Image>();
            if (slotBg != null)
            {
                slotBg.sprite = containerDark;
                slotBg.type = Image.Type.Sliced;
                slotBg.color = Color.white;
            }
            SkinButton(slotPrefab.transform.Find("EquipBtn"), btnPatternCyan, "장착 (Equip)", 22);
            SkinButton(slotPrefab.transform.Find("DismantleBtn"), btnPatternPurple, "분해 (Dismantle)", 20);
            PrefabUtility.SavePrefabAsset(slotPrefab);
        }

        // 5. Skin TitleCanvas
        GameObject titleCanvas = GameObject.Find("TitleCanvas");
        if (titleCanvas != null)
        {
            Transform bgTrans = titleCanvas.transform.Find("Background");
            if (bgTrans != null && titleBgSprite != null)
            {
                Image bgImg = bgTrans.GetComponent<Image>();
                if (bgImg != null)
                {
                    bgImg.sprite = titleBgSprite;
                    bgImg.color = Color.white;
                    bgImg.type = Image.Type.Simple;
                }
            }

            Transform logoTrans = titleCanvas.transform.Find("LogoText");
            if (logoTrans != null)
            {
                TextMeshProUGUI logoTmp = logoTrans.GetComponent<TextMeshProUGUI>();
                if (logoTmp != null)
                {
                    logoTmp.color = new Color(1f, 0.92f, 0.68f, 1f);
                }
            }

            Transform menuContainer = titleCanvas.transform.Find("MenuContainer");
            if (menuContainer != null)
            {
                SkinButton(menuContainer.Find("New GameBtn"), btnFantasyCyan, "새 게임 (New Game)", 32);
                SkinButton(menuContainer.Find("Load GameBtn"), btnFantasyUltra, "이어하기 (Load Game)", 32);
                SkinButton(menuContainer.Find("CloseBtn"), btnFantasyPurple, "종료 (Exit)", 32);
            }
            EditorUtility.SetDirty(titleCanvas);
        }

        // 6. Skin EndingCanvas
        GameObject endingCanvas = GameObject.Find("EndingCanvas");
        if (endingCanvas != null)
        {
            SkinButton(endingCanvas.transform.Find("ReturnTitleBtn"), btnFantasyUltra, "타이틀로 (Return)", 30);
            EditorUtility.SetDirty(endingCanvas);
        }

        DialogBuilderEditor.ApplySuitFontToAllUI();
        AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("Applied DEMO_Fantasy_RPG_UI_doboui skin and Combat/Smithy/Title backgrounds to all UI!");
    }

    private static void SkinHPBar(Transform hpBarTrans, Sprite bgSprite, Sprite fillSprite, Color fillColor)
    {
        if (hpBarTrans == null) return;

        Transform bgTrans = hpBarTrans.Find("Background");
        if (bgTrans != null)
        {
            Image bgImg = bgTrans.GetComponent<Image>();
            if (bgImg != null)
            {
                bgImg.sprite = bgSprite;
                bgImg.type = Image.Type.Sliced;
                bgImg.color = Color.white;
            }
        }

        Transform fillArea = hpBarTrans.Find("Fill Area");
        if (fillArea != null)
        {
            RectTransform faRect = fillArea.GetComponent<RectTransform>();
            faRect.anchorMin = Vector2.zero;
            faRect.anchorMax = Vector2.one;
            faRect.offsetMin = new Vector2(10f, 6f);
            faRect.offsetMax = new Vector2(-10f, -6f);

            Transform fillTrans = fillArea.Find("Fill");
            if (fillTrans != null)
            {
                RectTransform fRect = fillTrans.GetComponent<RectTransform>();
                fRect.offsetMin = Vector2.zero;
                fRect.offsetMax = Vector2.zero;

                Image fillImg = fillTrans.GetComponent<Image>();
                if (fillImg != null)
                {
                    fillImg.sprite = fillSprite;
                    fillImg.type = Image.Type.Sliced;
                    fillImg.color = fillColor;
                }
            }
        }

        Transform hpTxt = hpBarTrans.Find("HPText");
        if (hpTxt != null)
        {
            TextMeshProUGUI tmp = hpTxt.GetComponent<TextMeshProUGUI>();
            if (tmp != null)
            {
                tmp.fontSize = 28;
                tmp.fontStyle = FontStyles.Bold;
                tmp.color = Color.white;
            }
        }
    }

    private static void SkinButton(Transform btnTrans, Sprite btnSprite, string overrideText, float fontSize)
    {
        if (btnTrans == null) return;
        Image img = btnTrans.GetComponent<Image>();
        if (img != null && btnSprite != null)
        {
            img.sprite = btnSprite;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
        }

        TextMeshProUGUI tmp = btnTrans.GetComponentInChildren<TextMeshProUGUI>(true);
        if (tmp != null)
        {
            if (!string.IsNullOrEmpty(overrideText)) tmp.text = overrideText;
            tmp.color = Color.white;
            tmp.fontStyle = FontStyles.Bold;
            if (fontSize > 0) tmp.fontSize = fontSize;
        }
    }

    private static void SkinUpgradeRow(Transform rowTrans, Sprite rowBgSprite, Sprite btnSprite)
    {
        if (rowTrans == null) return;
        Image bg = rowTrans.GetComponent<Image>();
        if (bg != null && rowBgSprite != null)
        {
            bg.sprite = rowBgSprite;
            bg.type = Image.Type.Sliced;
            bg.color = Color.white;
        }
        SkinButton(rowTrans.Find("Button"), btnSprite, null, 22);
    }

    private static void StyleResourceText(Transform txtTrans, Color color)
    {
        if (txtTrans == null) return;
        TextMeshProUGUI tmp = txtTrans.GetComponent<TextMeshProUGUI>();
        if (tmp != null)
        {
            tmp.color = color;
            tmp.fontStyle = FontStyles.Bold;
            tmp.fontSize = 30;
        }
    }

    private static Sprite LoadSprite(string path)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void Configure9Slice(string assetPath, Vector4 border)
    {
        TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (ti == null) return;

        bool changed = false;
        if (ti.textureType != TextureImporterType.Sprite)
        {
            ti.textureType = TextureImporterType.Sprite;
            changed = true;
        }

        if (ti.spriteImportMode == SpriteImportMode.Multiple)
        {
            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var dataProvider = factory.GetSpriteEditorDataProviderFromObject(ti);
            if (dataProvider != null)
            {
                dataProvider.InitSpriteEditorDataProvider();
                var spriteRects = dataProvider.GetSpriteRects();
                if (spriteRects != null && spriteRects.Length > 0)
                {
                    if (spriteRects[0].border != border)
                    {
                        spriteRects[0].border = border;
                        dataProvider.SetSpriteRects(spriteRects);
                        dataProvider.Apply();
                        changed = true;
                    }
                }
            }
        }
        else
        {
            if (ti.spriteBorder != border)
            {
                ti.spriteBorder = border;
                changed = true;
            }
        }

        if (changed)
        {
            EditorUtility.SetDirty(ti);
            ti.SaveAndReimport();
        }
    }

    private static void EnsureBackgroundTextures()
    {
        if (!AssetDatabase.IsValidFolder(BgFolder))
        {
            AssetDatabase.CreateFolder("Assets/Sprites", "Backgrounds");
        }

        string combatPath = $"{BgFolder}/CombatBackground.png";
        string smithyPath = $"{BgFolder}/SmithyBackground.png";
        string titlePath = $"{BgFolder}/TitleBackground.png";

        if (!File.Exists(combatPath))
        {
            CreateStylizedBackgroundPng(combatPath,
                new Color(0.06f, 0.05f, 0.12f),
                new Color(0.28f, 0.06f, 0.12f),
                new Color(0.85f, 0.18f, 0.22f),
                true);
        }
        if (!File.Exists(smithyPath))
        {
            CreateStylizedBackgroundPng(smithyPath,
                new Color(0.08f, 0.05f, 0.04f),
                new Color(0.32f, 0.12f, 0.05f),
                new Color(1.0f, 0.48f, 0.12f),
                false);
        }
        if (!File.Exists(titlePath))
        {
            CreateStylizedBackgroundPng(titlePath,
                new Color(0.04f, 0.04f, 0.10f),
                new Color(0.22f, 0.05f, 0.14f),
                new Color(0.95f, 0.25f, 0.20f),
                true);
        }

        AssetDatabase.Refresh();

        EnsureSpriteImport(combatPath);
        EnsureSpriteImport(smithyPath);
        EnsureSpriteImport(titlePath);

        string unifiedPath = $"{BgFolder}/UnifiedBattleBackground.png";
        if (File.Exists(unifiedPath))
        {
            EnsureSpriteImport(unifiedPath);
        }
    }

    private static void EnsureSpriteImport(string assetPath)
    {
        TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (ti != null && (ti.textureType != TextureImporterType.Sprite || ti.spriteImportMode != SpriteImportMode.Single))
        {
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            EditorUtility.SetDirty(ti);
            ti.SaveAndReimport();
        }
    }

    private static void CreateStylizedBackgroundPng(string path, Color topCol, Color midCol, Color glowCol, bool isMoonlit)
    {
        int w = 1024;
        int h = 512;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[w * h];

        Vector2 glowCenter = isMoonlit ? new Vector2(w * 0.78f, h * 0.72f) : new Vector2(w * 0.18f, h * 0.35f);
        float glowRadius = isMoonlit ? h * 0.22f : h * 0.45f;

        for (int y = 0; y < h; y++)
        {
            float ty = (float)y / (h - 1);
            Color baseCol = ty > 0.35f
                ? Color.Lerp(midCol, topCol, (ty - 0.35f) / 0.65f)
                : Color.Lerp(new Color(0.04f, 0.03f, 0.05f), midCol, ty / 0.35f);

            for (int x = 0; x < w; x++)
            {
                Color c = baseCol;
                float dist = Vector2.Distance(new Vector2(x, y), glowCenter);
                if (isMoonlit && dist < glowRadius * 0.45f)
                {
                    c = Color.Lerp(c, new Color(1f, 0.85f, 0.75f), 0.85f);
                }
                else if (dist < glowRadius)
                {
                    float g = Mathf.Pow(1f - (dist / glowRadius), 2f);
                    c = Color.Lerp(c, glowCol, g * 0.65f);
                }

                // Horizon silhouette / ground line
                if (y < h * 0.18f)
                {
                    c = Color.Lerp(c, new Color(0.03f, 0.02f, 0.04f), 0.7f);
                }

                pixels[y * w + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }
}
#endif
