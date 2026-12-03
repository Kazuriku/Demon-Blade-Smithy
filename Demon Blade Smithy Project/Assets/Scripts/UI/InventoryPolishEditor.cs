#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryPolishEditor
{
    private const string ThemeRoot = "Assets/Sprites/UI_DarkOriental";

    [MenuItem("YodoSmithy/Polish Inventory & High-Tier Banner UI")]
    public static void PolishInventory()
    {
        TMP_FontAsset suitFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/SUIT-Regular SDF.asset");
        Sprite btnCyan = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/Button_AmberForge.png");
        Sprite btnPurple = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/Button_CrimsonGold.png");
        Sprite containerBlue = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/Header_CrimsonLacquer.png");
        Sprite containerDark = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeRoot}/Panel_ObsidianGold.png");

        GameObject mainGameCanvas = GameObject.Find("MainGameCanvas");
        if (mainGameCanvas == null) mainGameCanvas = GameObject.Find("Canvas");

        if (mainGameCanvas != null)
        {
            // 1. Setup EquipBestButton & DismantleAllButton in EquipmentPanel
            Transform equipPanel = mainGameCanvas.transform.Find("InteractionView/EquipmentPanel");
            if (equipPanel != null)
            {
                Transform scrollView = equipPanel.Find("Scroll View");
                if (scrollView != null)
                {
                    RectTransform svRect = scrollView.GetComponent<RectTransform>();
                    svRect.anchorMin = new Vector2(0.04f, 0.04f);
                    svRect.anchorMax = new Vector2(0.96f, 0.78f);
                    svRect.offsetMin = Vector2.zero;
                    svRect.offsetMax = Vector2.zero;
                }

                Button equipBestBtn = CreateOrUpdateActionButton(
                    equipPanel, "EquipBestButton",
                    new Vector2(0.04f, 0.81f), new Vector2(0.48f, 0.96f),
                    "최강 무기 장착", btnCyan, suitFont, out TextMeshProUGUI equipBestTmp);

                Button dismantleAllBtn = CreateOrUpdateActionButton(
                    equipPanel, "DismantleAllButton",
                    new Vector2(0.52f, 0.81f), new Vector2(0.96f, 0.96f),
                    "하위 일괄 분해", btnPurple, suitFont, out TextMeshProUGUI dismantleAllTmp);

                InventoryUIManager invUI = equipPanel.GetComponent<InventoryUIManager>();
                if (invUI == null) invUI = equipPanel.gameObject.AddComponent<InventoryUIManager>();

                invUI.equipBestButton = equipBestBtn;
                invUI.equipBestButtonText = equipBestTmp;
                invUI.dismantleAllButton = dismantleAllBtn;
                invUI.dismantleAllButtonText = dismantleAllTmp;

                EditorUtility.SetDirty(invUI);
                EditorUtility.SetDirty(equipPanel.gameObject);
            }

            // 2. Setup HighTierBanner on MainGameCanvas
            Transform existingBanner = mainGameCanvas.transform.Find("HighTierBanner");
            if (existingBanner != null)
            {
                Object.DestroyImmediate(existingBanner.gameObject);
            }

            GameObject bannerObj = new GameObject("HighTierBanner", typeof(RectTransform));
            bannerObj.transform.SetParent(mainGameCanvas.transform, false);

            // Place just before DialogOverlay so DialogOverlay stays on top if active
            Transform dialogOverlay = mainGameCanvas.transform.Find("DialogOverlay");
            if (dialogOverlay != null)
            {
                bannerObj.transform.SetSiblingIndex(dialogOverlay.GetSiblingIndex());
            }

            RectTransform bRect = bannerObj.GetComponent<RectTransform>();
            bRect.anchorMin = new Vector2(0.05f, 0.50f);
            bRect.anchorMax = new Vector2(0.95f, 0.63f);
            bRect.offsetMin = Vector2.zero;
            bRect.offsetMax = Vector2.zero;

            Image bImg = bannerObj.AddComponent<Image>();
            bImg.sprite = containerBlue != null ? containerBlue : containerDark;
            bImg.type = Image.Type.Sliced;
            bImg.color = new Color(1f, 1f, 1f, 0.96f);
            bImg.raycastTarget = false;

            bannerObj.AddComponent<CanvasGroup>();

            GameObject titleObj = new GameObject("TitleText", typeof(RectTransform));
            titleObj.transform.SetParent(bannerObj.transform, false);
            RectTransform tRect = titleObj.GetComponent<RectTransform>();
            tRect.anchorMin = new Vector2(0.04f, 0.48f);
            tRect.anchorMax = new Vector2(0.96f, 0.94f);
            tRect.offsetMin = Vector2.zero;
            tRect.offsetMax = Vector2.zero;

            TextMeshProUGUI titleTmp = titleObj.AddComponent<TextMeshProUGUI>();
            if (suitFont != null) titleTmp.font = suitFont;
            titleTmp.text = "★ 전설(LEGENDARY) 명검 탄생! ★";
            titleTmp.fontSize = 30;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.color = new Color(1f, 0.85f, 0.2f, 1f);
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.raycastTarget = false;

            GameObject descObj = new GameObject("DescText", typeof(RectTransform));
            descObj.transform.SetParent(bannerObj.transform, false);
            RectTransform dRect = descObj.GetComponent<RectTransform>();
            dRect.anchorMin = new Vector2(0.04f, 0.08f);
            dRect.anchorMax = new Vector2(0.96f, 0.50f);
            dRect.offsetMin = Vector2.zero;
            dRect.offsetMax = Vector2.zero;

            TextMeshProUGUI descTmp = descObj.AddComponent<TextMeshProUGUI>();
            if (suitFont != null) descTmp.font = suitFont;
            descTmp.text = "요도 무라마사 (ATK 480,000 / SPD 1.65x)";
            descTmp.fontSize = 24;
            descTmp.fontStyle = FontStyles.Bold;
            descTmp.color = Color.white;
            descTmp.alignment = TextAlignmentOptions.Center;
            descTmp.raycastTarget = false;

            bannerObj.SetActive(false);

            EffectManager em = Object.FindFirstObjectByType<EffectManager>(FindObjectsInactive.Include);
            if (em != null)
            {
                em.highTierBannerObj = bannerObj;
                em.highTierTitleText = titleTmp;
                em.highTierDescText = descTmp;
                EditorUtility.SetDirty(em);
            }

            EditorUtility.SetDirty(mainGameCanvas);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(mainGameCanvas.scene);
        }

        // 3. Ensure KatanaSlot.prefab is styled cleanly
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/KatanaSlot.prefab");
        if (prefab != null)
        {
            Image bg = prefab.GetComponent<Image>();
            if (bg != null && containerDark != null)
            {
                bg.sprite = containerDark;
                bg.type = Image.Type.Sliced;
                bg.color = Color.white;
            }
            PrefabUtility.SavePrefabAsset(prefab);
        }

        Debug.Log("Inventory Action Bar (Equip Best & Dismantle All Lower) and High-Tier Katana Banner Setup Complete!");
    }

    private static Button CreateOrUpdateActionButton(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, string label, Sprite sprite, TMP_FontAsset font, out TextMeshProUGUI btnTmp)
    {
        Transform existing = parent.Find(name);
        GameObject btnObj;
        if (existing != null)
        {
            btnObj = existing.gameObject;
        }
        else
        {
            btnObj = new GameObject(name, typeof(RectTransform));
            btnObj.transform.SetParent(parent, false);
        }

        RectTransform rect = btnObj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image img = btnObj.GetComponent<Image>();
        if (img == null) img = btnObj.AddComponent<Image>();
        if (sprite != null)
        {
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
        }

        Button btn = btnObj.GetComponent<Button>();
        if (btn == null) btn = btnObj.AddComponent<Button>();

        Transform txtTrans = btnObj.transform.Find("Text");
        GameObject txtObj;
        if (txtTrans != null)
        {
            txtObj = txtTrans.gameObject;
        }
        else
        {
            txtObj = new GameObject("Text", typeof(RectTransform));
            txtObj.transform.SetParent(btnObj.transform, false);
        }

        RectTransform txtRect = txtObj.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = new Vector2(8f, 0f);
        txtRect.offsetMax = new Vector2(-8f, 0f);

        btnTmp = txtObj.GetComponent<TextMeshProUGUI>();
        if (btnTmp == null) btnTmp = txtObj.AddComponent<TextMeshProUGUI>();
        if (font != null) btnTmp.font = font;
        btnTmp.text = label;
        btnTmp.fontSize = 22;
        btnTmp.fontStyle = FontStyles.Bold;
        btnTmp.color = Color.white;
        btnTmp.alignment = TextAlignmentOptions.Center;

        return btn;
    }
}
#endif
