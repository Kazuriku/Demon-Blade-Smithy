#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KatanaIconBuilderEditor : Editor
{
    private const string IconFolder = "Assets/Sprites/UI_DarkOriental/KatanaIcons";
    private const string ThemeFolder = "Assets/Sprites/UI_DarkOriental";

    [MenuItem("YodoSmithy/Setup Rarity Katana Icons & Slot UI")]
    public static void SetupKatanaIconsAndSlots()
    {
        if (!Directory.Exists(IconFolder))
        {
            Directory.CreateDirectory(IconFolder);
        }

        // 1. Generate 7 Rarity Katana Icons (256x256 transparent PNGs)
        string[] iconNames =
        {
            "KatanaIcon_0_Normal",
            "KatanaIcon_1_Advanced",
            "KatanaIcon_2_Rare",
            "KatanaIcon_3_Epic",
            "KatanaIcon_4_Legendary",
            "KatanaIcon_5_Mythic",
            "KatanaIcon_6_Yodo"
        };

        Color[] bladeSpineColors =
        {
            new Color(0.32f, 0.34f, 0.38f, 1f), // Normal: Weathered Iron
            new Color(0.28f, 0.44f, 0.36f, 1f), // Advanced: Jade-tempered Steel
            new Color(0.22f, 0.42f, 0.68f, 1f), // Rare: Cold Azure Steel
            new Color(0.36f, 0.20f, 0.56f, 1f), // Epic: Violet Demon Steel
            new Color(0.62f, 0.38f, 0.12f, 1f), // Legendary: Dragon-Bronze Gold
            new Color(0.55f, 0.08f, 0.18f, 1f), // Mythic: Blood-Moon Crimson
            new Color(0.18f, 0.05f, 0.08f, 1f)  // Yodo: Abyssal Obsidian-Blood
        };

        Color[] bladeEdgeColors =
        {
            new Color(0.82f, 0.84f, 0.88f, 1f), // Normal: Silver Edge
            new Color(0.62f, 0.96f, 0.75f, 1f), // Advanced: Wind-Jade Edge
            new Color(0.58f, 0.88f, 1.00f, 1f), // Rare: Frost-Blue Edge
            new Color(0.86f, 0.58f, 1.00f, 1f), // Epic: Spirit-Amethyst Edge
            new Color(1.00f, 0.86f, 0.38f, 1f), // Legendary: Solar-Gold Edge
            new Color(1.00f, 0.32f, 0.48f, 1f), // Mythic: Scarlet-Lightning Edge
            new Color(1.00f, 0.22f, 0.20f, 1f)  // Yodo: Cursed Hellfire Edge
        };

        Color[] auraColors =
        {
            new Color(0.65f, 0.68f, 0.72f, 1f), // Normal
            new Color(0.30f, 0.88f, 0.48f, 1f), // Advanced
            new Color(0.25f, 0.68f, 1.00f, 1f), // Rare
            new Color(0.75f, 0.32f, 1.00f, 1f), // Epic
            new Color(1.00f, 0.62f, 0.15f, 1f), // Legendary
            new Color(1.00f, 0.16f, 0.36f, 1f), // Mythic
            new Color(1.00f, 0.78f, 0.18f, 1f)  // Yodo (Golden-Crimson dual aura)
        };

        Color[] hiltWrapColors =
        {
            new Color(0.28f, 0.22f, 0.16f, 1f), // Normal: Brown Hemp
            new Color(0.16f, 0.38f, 0.24f, 1f), // Advanced: Dark Jade Silk
            new Color(0.14f, 0.26f, 0.46f, 1f), // Rare: Navy Silk
            new Color(0.32f, 0.14f, 0.42f, 1f), // Epic: Royal Purple Silk
            new Color(0.52f, 0.16f, 0.12f, 1f), // Legendary: Crimson & Gold Silk
            new Color(0.42f, 0.06f, 0.14f, 1f), // Mythic: Blood-Black Silk
            new Color(0.65f, 0.08f, 0.10f, 1f)  // Yodo: Cursed Scarlet & Gold
        };

        for (int r = 0; r < 7; r++)
        {
            string path = $"{IconFolder}/{iconNames[r]}.png";
            GenerateKatanaIconTexture(
                path, 256, 256, r,
                bladeSpineColors[r],
                bladeEdgeColors[r],
                auraColors[r],
                hiltWrapColors[r]
            );
        }

        AssetDatabase.Refresh();

        Sprite[] raritySprites = new Sprite[7];
        for (int r = 0; r < 7; r++)
        {
            string path = $"{IconFolder}/{iconNames[r]}.png";
            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.SaveAndReimport();
            }
            raritySprites[r] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // 2. Assign Rarity Icons to all KatanaData assets (including all 28 katanas)
        string[] katanaGuids = AssetDatabase.FindAssets("t:KatanaData", new[] { "Assets/ScriptableObjects" });
        int assignedCount = 0;
        foreach (string guid in katanaGuids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            KatanaData kd = AssetDatabase.LoadAssetAtPath<KatanaData>(assetPath);
            if (kd != null)
            {
                int rIdx = Mathf.Clamp((int)kd.rarity, 0, 6);
                kd.icon = raritySprites[rIdx];
                EditorUtility.SetDirty(kd);
                assignedCount++;
            }
        }

        // 3. Upgrade KatanaSlot.prefab with IconFrame & IconImage and Dark Oriental skin
        Sprite panelSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeFolder}/Panel_ObsidianGold.png");
        Sprite sqFrameSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeFolder}/SquareButton_DarkIron.png");
        Sprite btnAmber = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeFolder}/Button_AmberForge.png");
        Sprite btnCrimson = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeFolder}/Button_CrimsonGold.png");
        TMP_FontAsset suitFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/SUIT-Regular SDF.asset");

        string slotPrefabPath = "Assets/Prefabs/KatanaSlot.prefab";
        GameObject slotPrefab = PrefabUtility.LoadPrefabContents(slotPrefabPath);
        if (slotPrefab != null)
        {
            Image slotBg = slotPrefab.GetComponent<Image>();
            if (slotBg != null && panelSprite != null)
            {
                slotBg.sprite = panelSprite;
                slotBg.type = Image.Type.Sliced;
                slotBg.color = Color.white;
            }

            // IconFrame on the left of the slot
            Transform iconFrameTrans = slotPrefab.transform.Find("IconFrame");
            GameObject iconFrameObj;
            if (iconFrameTrans == null)
            {
                iconFrameObj = new GameObject("IconFrame", typeof(RectTransform));
                iconFrameObj.transform.SetParent(slotPrefab.transform, false);
                iconFrameObj.transform.SetAsFirstSibling();
            }
            else
            {
                iconFrameObj = iconFrameTrans.gameObject;
            }

            RectTransform ifRect = iconFrameObj.GetComponent<RectTransform>();
            ifRect.anchorMin = new Vector2(0.015f, 0.10f);
            ifRect.anchorMax = new Vector2(0.135f, 0.90f);
            ifRect.offsetMin = Vector2.zero;
            ifRect.offsetMax = Vector2.zero;

            Image ifImg = iconFrameObj.GetComponent<Image>();
            if (ifImg == null) ifImg = iconFrameObj.AddComponent<Image>();
            if (sqFrameSprite != null)
            {
                ifImg.sprite = sqFrameSprite;
                ifImg.type = Image.Type.Sliced;
                ifImg.color = Color.white;
            }
            ifImg.raycastTarget = false;

            Transform iconImgTrans = iconFrameObj.transform.Find("IconImage");
            GameObject iconImgObj;
            if (iconImgTrans == null)
            {
                iconImgObj = new GameObject("IconImage", typeof(RectTransform));
                iconImgObj.transform.SetParent(iconFrameObj.transform, false);
            }
            else
            {
                iconImgObj = iconImgTrans.gameObject;
            }

            RectTransform iiRect = iconImgObj.GetComponent<RectTransform>();
            iiRect.anchorMin = new Vector2(0.10f, 0.10f);
            iiRect.anchorMax = new Vector2(0.90f, 0.90f);
            iiRect.offsetMin = Vector2.zero;
            iiRect.offsetMax = Vector2.zero;

            Image iiImg = iconImgObj.GetComponent<Image>();
            if (iiImg == null) iiImg = iconImgObj.AddComponent<Image>();
            iiImg.sprite = raritySprites[0];
            iiImg.preserveAspect = true;
            iiImg.color = Color.white;
            iiImg.raycastTarget = false;

            // Reposition NameText, StatText, EquipBtn, DismantleBtn
            Transform nameTrans = slotPrefab.transform.Find("NameText");
            if (nameTrans != null)
            {
                RectTransform nr = nameTrans.GetComponent<RectTransform>();
                nr.anchorMin = new Vector2(0.15f, 0.08f);
                nr.anchorMax = new Vector2(0.45f, 0.92f);
                nr.offsetMin = Vector2.zero;
                nr.offsetMax = Vector2.zero;
                TextMeshProUGUI nt = nameTrans.GetComponent<TextMeshProUGUI>();
                if (nt != null && suitFont != null) nt.font = suitFont;
            }

            Transform statTrans = slotPrefab.transform.Find("StatText");
            if (statTrans != null)
            {
                RectTransform sr = statTrans.GetComponent<RectTransform>();
                sr.anchorMin = new Vector2(0.46f, 0.08f);
                sr.anchorMax = new Vector2(0.68f, 0.92f);
                sr.offsetMin = Vector2.zero;
                sr.offsetMax = Vector2.zero;
                TextMeshProUGUI st = statTrans.GetComponent<TextMeshProUGUI>();
                if (st != null && suitFont != null) st.font = suitFont;
            }

            Transform equipBtnTrans = slotPrefab.transform.Find("EquipBtn");
            if (equipBtnTrans != null)
            {
                RectTransform er = equipBtnTrans.GetComponent<RectTransform>();
                er.anchorMin = new Vector2(0.69f, 0.14f);
                er.anchorMax = new Vector2(0.835f, 0.86f);
                er.offsetMin = Vector2.zero;
                er.offsetMax = Vector2.zero;
                Image eImg = equipBtnTrans.GetComponent<Image>();
                if (eImg != null && btnAmber != null)
                {
                    eImg.sprite = btnAmber;
                    eImg.type = Image.Type.Sliced;
                    eImg.color = Color.white;
                }
            }

            Transform dismantleBtnTrans = slotPrefab.transform.Find("DismantleBtn");
            if (dismantleBtnTrans != null)
            {
                RectTransform dr = dismantleBtnTrans.GetComponent<RectTransform>();
                dr.anchorMin = new Vector2(0.845f, 0.14f);
                dr.anchorMax = new Vector2(0.985f, 0.86f);
                dr.offsetMin = Vector2.zero;
                dr.offsetMax = Vector2.zero;
                Image dImg = dismantleBtnTrans.GetComponent<Image>();
                if (dImg != null && btnCrimson != null)
                {
                    dImg.sprite = btnCrimson;
                    dImg.type = Image.Type.Sliced;
                    dImg.color = Color.white;
                }
            }

            KatanaSlotUI slotUI = slotPrefab.GetComponent<KatanaSlotUI>();
            if (slotUI != null)
            {
                slotUI.iconFrameImage = ifImg;
                slotUI.iconImage = iiImg;
            }

            PrefabUtility.SaveAsPrefabAsset(slotPrefab, slotPrefabPath);
            PrefabUtility.UnloadPrefabContents(slotPrefab);
        }

        // 4. Setup EquippedIconFrame & EquippedIcon inside MainGameCanvas/MainView
        GameObject mainGameCanvas = GameObject.Find("MainGameCanvas");
        if (mainGameCanvas != null)
        {
            Transform mainView = mainGameCanvas.transform.Find("MainView");
            if (mainView != null)
            {
                Transform equipTxtTrans = mainView.Find("EquippedKatanaText");
                Transform eqFrameTrans = mainView.Find("EquippedIconFrame");
                GameObject eqFrameObj;
                if (eqFrameTrans == null)
                {
                    eqFrameObj = new GameObject("EquippedIconFrame", typeof(RectTransform));
                    eqFrameObj.transform.SetParent(mainView, false);
                }
                else
                {
                    eqFrameObj = eqFrameTrans.gameObject;
                }

                RectTransform efRect = eqFrameObj.GetComponent<RectTransform>();
                efRect.anchorMin = new Vector2(0.10f, 0.075f);
                efRect.anchorMax = new Vector2(0.20f, 0.205f);
                efRect.offsetMin = Vector2.zero;
                efRect.offsetMax = Vector2.zero;

                Image efImg = eqFrameObj.GetComponent<Image>();
                if (efImg == null) efImg = eqFrameObj.AddComponent<Image>();
                if (sqFrameSprite != null)
                {
                    efImg.sprite = sqFrameSprite;
                    efImg.type = Image.Type.Sliced;
                    efImg.color = KatanaSlotUI.GetRarityFrameTint(Rarity.Normal);
                }
                efImg.raycastTarget = false;

                Transform eqIconTrans = eqFrameObj.transform.Find("EquippedIcon");
                GameObject eqIconObj;
                if (eqIconTrans == null)
                {
                    eqIconObj = new GameObject("EquippedIcon", typeof(RectTransform));
                    eqIconObj.transform.SetParent(eqFrameObj.transform, false);
                }
                else
                {
                    eqIconObj = eqIconTrans.gameObject;
                }

                RectTransform eiRect = eqIconObj.GetComponent<RectTransform>();
                eiRect.anchorMin = new Vector2(0.10f, 0.10f);
                eiRect.anchorMax = new Vector2(0.90f, 0.90f);
                eiRect.offsetMin = Vector2.zero;
                eiRect.offsetMax = Vector2.zero;

                Image eiImg = eqIconObj.GetComponent<Image>();
                if (eiImg == null) eiImg = eqIconObj.AddComponent<Image>();
                eiImg.sprite = raritySprites[0];
                eiImg.preserveAspect = true;
                eiImg.color = Color.white;
                eiImg.raycastTarget = false;

                if (equipTxtTrans != null)
                {
                    equipTxtTrans.SetAsLastSibling();
                    RectTransform eqTxtRect = equipTxtTrans.GetComponent<RectTransform>();
                    eqTxtRect.anchorMin = new Vector2(0.215f, 0.07f);
                    eqTxtRect.anchorMax = new Vector2(0.90f, 0.21f);
                    eqTxtRect.offsetMin = Vector2.zero;
                    eqTxtRect.offsetMax = Vector2.zero;

                    TextMeshProUGUI eqTmp = equipTxtTrans.GetComponent<TextMeshProUGUI>();
                    if (eqTmp != null)
                    {
                        eqTmp.alignment = TextAlignmentOptions.Center;
                        eqTmp.fontSize = 26;
                        eqTmp.textWrappingMode = TextWrappingModes.NoWrap;
                    }
                }

                UIManager uiManager = Object.FindFirstObjectByType<UIManager>(FindObjectsInactive.Include);
                if (uiManager != null)
                {
                    uiManager.equippedKatanaFrameImage = efImg;
                    uiManager.equippedKatanaIconImage = eiImg;
                    EditorUtility.SetDirty(uiManager);
                }
            }

            EditorUtility.SetDirty(mainGameCanvas);
        }

        AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log($"Generated 7 Rarity Katana Icons, assigned to {assignedCount} KatanaData assets, and updated KatanaSlot.prefab & EquippedKatanaBanner!");
    }

    private static void GenerateKatanaIconTexture(
        string path, int w, int h, int rarityTier,
        Color spineColor, Color edgeColor, Color auraColor, Color hiltColor)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color[] cols = new Color[w * h];

        // Diagonal axis u along (1,1)/sqrt(2), perpendicular v along (-1,1)/sqrt(2)
        // Normalized coordinates nx, ny in [0, 1]
        for (int y = 0; y < h; y++)
        {
            float ny = (y + 0.5f) / h;
            for (int x = 0; x < w; x++)
            {
                float nx = (x + 0.5f) / w;

                // Projection onto diagonal from bottom-left (0.12, 0.12) to top-right (0.88, 0.88)
                float dx = nx - 0.12f;
                float dy = ny - 0.12f;
                float s = (dx + dy) * 0.70710678f; // 0..1.07 along sword length
                float p = (dy - dx) * 0.70710678f; // perpendicular (+ is upper-left spine, - is lower-right cutting edge)

                // Slight Japanese katana curvature (sori): curves upward toward tip
                float normS = s / 1.07f; // 0 at pommel, ~0.22 at guard, 1.0 at kissaki tip
                float soriCurve = 0f;
                if (normS > 0.22f)
                {
                    float bt = (normS - 0.22f) / 0.78f;
                    soriCurve = -0.035f * Mathf.Sin(bt * Mathf.PI) + 0.025f * bt * bt;
                }
                float cp = p - soriCurve;

                Color pixel = Color.clear;

                // 1. Background Rarity Aura & Energy Swirl around blade
                if (normS > 0.15f && normS < 1.02f)
                {
                    float auraWidth = 0.08f + rarityTier * 0.018f;
                    float distFromBlade = Mathf.Abs(cp);
                    if (distFromBlade < auraWidth)
                    {
                        float wave = 0.5f + 0.5f * Mathf.Sin(normS * (18f + rarityTier * 3f) + cp * 25f);
                        float falloff = Mathf.Pow(1f - (distFromBlade / auraWidth), 2.2f);
                        float tierIntensity = 0.18f + rarityTier * 0.10f;
                        Color ac = auraColor;
                        if (rarityTier == 6)
                        {
                            // Yodo: Dual crimson & gold flame aura
                            ac = Color.Lerp(new Color(0.95f, 0.10f, 0.18f, 1f), new Color(1f, 0.85f, 0.25f, 1f), wave);
                        }
                        float alpha = Mathf.Clamp01(falloff * tierIntensity * (0.65f + 0.35f * wave));
                        pixel = new Color(ac.r, ac.g, ac.b, alpha);
                    }
                }

                // 2. Hilt / Tsuka (normS in [0.02, 0.23])
                if (normS >= 0.02f && normS <= 0.23f)
                {
                    float hiltHalfWidth = 0.026f;
                    if (Mathf.Abs(cp) <= hiltHalfWidth)
                    {
                        // Diamond tsuka-ito cord wrap pattern
                        float diamond = Mathf.Abs(Mathf.Sin(normS * 95f)) - Mathf.Abs(cp / hiltHalfWidth) * 0.85f;
                        Color hc = diamond > 0f ? hiltColor : new Color(0.12f, 0.10f, 0.12f, 1f);
                        // Gold kashira (pommel) & fuchi (collar)
                        if (normS < 0.045f || normS > 0.205f)
                        {
                            hc = new Color(0.82f, 0.66f, 0.28f, 1f);
                        }
                        // Dark outline
                        if (Mathf.Abs(cp) > hiltHalfWidth - 0.005f)
                        {
                            hc = new Color(0.05f, 0.04f, 0.05f, 1f);
                        }
                        pixel = hc;
                    }
                }

                // 3. Blade / Nagasa (normS in [0.24, 0.96])
                if (normS >= 0.24f && normS <= 0.96f)
                {
                    float bt = (normS - 0.24f) / 0.72f; // 0 at habaki, 1 at kissaki tip
                    // Kissaki taper near tip
                    float taper = bt < 0.85f ? 1f : Mathf.Clamp01((1f - bt) / 0.15f);
                    float upperSpine = 0.016f * (0.6f + 0.4f * taper);
                    float lowerEdge = -0.024f * taper;

                    if (cp <= upperSpine && cp >= lowerEdge)
                    {
                        float across = (cp - lowerEdge) / Mathf.Max(0.0001f, upperSpine - lowerEdge); // 0 at sharp edge, 1 at back spine
                        // Wavy hamon line around across = 0.38
                        float hamonWave = 0.38f + 0.08f * Mathf.Sin(bt * (22f + rarityTier * 4f));
                        Color bc;
                        if (across < hamonWave)
                        {
                            // Razor edge & hamon glow
                            float edgeDist = Mathf.Abs(across - hamonWave);
                            bc = Color.Lerp(edgeColor, Color.white, Mathf.Clamp01(1f - edgeDist * 6f) * 0.55f);
                        }
                        else
                        {
                            // Shinogi-ji / Spine
                            bc = Color.Lerp(spineColor, edgeColor * 0.7f, (1f - across) * 0.5f);
                        }

                        // Habaki (brass/gold blade collar right above guard)
                        if (bt < 0.06f)
                        {
                            bc = new Color(0.88f, 0.72f, 0.30f, 1f);
                        }

                        // Crisp dark metallic rim on spine and edge
                        if (across > 0.90f || across < 0.06f)
                        {
                            bc = Color.Lerp(bc, new Color(0.06f, 0.05f, 0.07f, 1f), 0.55f);
                        }

                        pixel = bc;
                    }
                }

                // 4. Tsuba / Handguard at normS ~ 0.235
                float guardDistS = Mathf.Abs(normS - 0.235f);
                float guardHalfSpan = 0.062f + rarityTier * 0.004f;
                if (guardDistS <= 0.016f && Mathf.Abs(cp) <= guardHalfSpan)
                {
                    Color gc = Color.Lerp(new Color(0.78f, 0.62f, 0.26f, 1f), edgeColor, rarityTier >= 4 ? 0.35f : 0.1f);
                    if (guardDistS > 0.011f || Mathf.Abs(cp) > guardHalfSpan - 0.007f)
                    {
                        gc = new Color(0.08f, 0.06f, 0.07f, 1f);
                    }
                    pixel = gc;
                }

                cols[y * w + x] = pixel;
            }
        }

        tex.SetPixels(cols);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }
}
#endif
