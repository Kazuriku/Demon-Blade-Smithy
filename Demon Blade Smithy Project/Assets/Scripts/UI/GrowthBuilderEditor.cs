#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GrowthBuilderEditor : Editor
{
    [MenuItem("YodoSmithy/Setup Growth System")]
    public static void SetupGrowth()
    {
        const int maxLv = 50;

        int[] furnaceCosts = new int[maxLv];
        float[] furnaceVals = new float[maxLv + 1];
        int[] charCosts = new int[maxLv];
        float[] charVals = new float[maxLv + 1];
        int[] soulCosts = new int[maxLv];
        float[] soulVals = new float[maxLv + 1];

        furnaceVals[0] = 0f;
        charVals[0] = 0f;
        soulVals[0] = 1.0f;

        for (int i = 0; i < maxLv; i++)
        {
            furnaceCosts[i] = Mathf.RoundToInt(45f * Mathf.Pow(1.24f, i));
            furnaceVals[i + 1] = (i + 1) * 2f;

            charCosts[i] = Mathf.RoundToInt(40f * Mathf.Pow(1.24f, i));
            charVals[i + 1] = Mathf.Round(12f * Mathf.Pow(1.24f, i + 1));

            soulCosts[i] = Mathf.RoundToInt(10f + i * 10f + Mathf.Pow(i, 1.85f));
            soulVals[i + 1] = Mathf.Round((1f + (i + 1) * 0.22f + (Mathf.Pow(1.065f, i + 1) - 1f)) * 10f) / 10f;
        }

        // 1. Create Upgrade Data (Max Lv.50)
        UpgradeData furnaceData = CreateUpgradeData("FurnaceUpgrade", "화로 강화 (Furnace)", furnaceCosts, furnaceVals, false);
        UpgradeData charData = CreateUpgradeData("CharacterUpgrade", "신체 단련 (Body & Blade)", charCosts, charVals, false);
        UpgradeData soulData = CreateUpgradeData("SoulUpgrade", "요도 공명 (Soul Resonance)", soulCosts, soulVals, true);

        AssetDatabase.SaveAssets();

        // 2. Assign to UpgradeManager
        GameObject managers = GameObject.Find("Managers");
        if (managers != null)
        {
            UpgradeManager um = managers.GetComponent<UpgradeManager>();
            if (um == null) um = managers.AddComponent<UpgradeManager>();
            um.furnaceUpgradeData = furnaceData;
            um.characterUpgradeData = charData;
            um.soulUpgradeData = soulData;
            EditorUtility.SetDirty(um);
        }

        // 3. Build Growth UI & Crafting Info UI
        TMP_FontAsset suitFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/SUIT-Regular SDF.asset");
        Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Transform growthPanel = null;
        Transform craftingPanel = null;
        foreach (Canvas c in canvases)
        {
            Transform[] allTransforms = c.GetComponentsInChildren<Transform>(true);
            foreach (Transform t in allTransforms)
            {
                if (t.name == "GrowthPanel") growthPanel = t;
                else if (t.name == "CraftingPanel") craftingPanel = t;
            }
        }

        if (craftingPanel != null)
        {
            Transform infoTrans = craftingPanel.Find("CraftingInfoText");
            TextMeshProUGUI infoTmp = null;
            if (infoTrans == null)
            {
                GameObject infoObj = new GameObject("CraftingInfoText", typeof(RectTransform));
                infoObj.transform.SetParent(craftingPanel, false);
                infoTmp = infoObj.AddComponent<TextMeshProUGUI>();
            }
            else
            {
                infoTmp = infoTrans.GetComponent<TextMeshProUGUI>();
                if (infoTmp == null) infoTmp = infoTrans.gameObject.AddComponent<TextMeshProUGUI>();
            }

            RectTransform infoRect = infoTmp.rectTransform;
            infoRect.anchorMin = new Vector2(0.05f, 0.45f);
            infoRect.anchorMax = new Vector2(0.95f, 0.95f);
            infoRect.offsetMin = Vector2.zero;
            infoRect.offsetMax = Vector2.zero;

            if (infoTmp != null)
            {
                if (suitFont != null) infoTmp.font = suitFont;
                infoTmp.fontSize = 22;
                infoTmp.color = Color.white;
                infoTmp.alignment = TextAlignmentOptions.Center;
                infoTmp.text = "<b>[Chapter 1 | 화로 Lv.0] 단조 확률</b>";
            }

            Button forgeBtn = craftingPanel.GetComponentInChildren<Button>();
            TextMeshProUGUI forgeBtnTmp = null;
            if (forgeBtn != null)
            {
                RectTransform btnRect = forgeBtn.GetComponent<RectTransform>();
                btnRect.anchorMin = new Vector2(0.2f, 0.08f);
                btnRect.anchorMax = new Vector2(0.8f, 0.40f);
                btnRect.offsetMin = Vector2.zero;
                btnRect.offsetMax = Vector2.zero;
                forgeBtnTmp = forgeBtn.GetComponentInChildren<TextMeshProUGUI>();
                if (forgeBtnTmp != null && suitFont != null) forgeBtnTmp.font = suitFont;
            }

            UIManager uiMgr = Object.FindFirstObjectByType<UIManager>(FindObjectsInactive.Include);
            if (uiMgr != null)
            {
                uiMgr.craftingInfoText = infoTmp;
                uiMgr.forgeButtonText = forgeBtnTmp;
                EditorUtility.SetDirty(uiMgr);
            }
            EditorUtility.SetDirty(craftingPanel.gameObject);
        }

        if (growthPanel != null)
        {
            // Clean up old UI
            for (int i = growthPanel.childCount - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(growthPanel.GetChild(i).gameObject);
            }

            GrowthUIManager ui = growthPanel.gameObject.GetComponent<GrowthUIManager>();
            if (ui == null) ui = growthPanel.gameObject.AddComponent<GrowthUIManager>();

            VerticalLayoutGroup vlg = growthPanel.gameObject.GetComponent<VerticalLayoutGroup>();
            if (vlg == null) vlg = growthPanel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(16, 16, 12, 12);
            vlg.spacing = 12;
            vlg.childControlHeight = true;
            vlg.childControlWidth = true;
            vlg.childForceExpandHeight = false;

            ui.furnaceRow = CreateUpgradeRow(growthPanel, "FurnaceRow", suitFont);
            ui.characterRow = CreateUpgradeRow(growthPanel, "CharacterRow", suitFont);
            ui.soulRow = CreateUpgradeRow(growthPanel, "SoulRow", suitFont);

            EditorUtility.SetDirty(growthPanel.gameObject);
            Debug.Log("Growth System (Lv.50 Furnace / Character / Soul Resonance) & Crafting Info UI Setup Complete!");
        }
        else
        {
            Debug.LogError("GrowthPanel not found! Make sure UI is set up correctly.");
        }
    }

    private static UpgradeData CreateUpgradeData(string fileName, string name, int[] costs, float[] values, bool usesFragments)
    {
        string path = $"Assets/ScriptableObjects/{fileName}.asset";
        UpgradeData data = AssetDatabase.LoadAssetAtPath<UpgradeData>(path);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<UpgradeData>();
            AssetDatabase.CreateAsset(data, path);
        }
        data.upgradeName = name;
        data.maxLevel = costs.Length;
        data.goldCostPerLevel = costs;
        data.valuePerLevel = values;
        data.usesFragments = usesFragments;
        EditorUtility.SetDirty(data);
        return data;
    }

    private static UpgradeRowUI CreateUpgradeRow(Transform parent, string name, TMP_FontAsset font)
    {
        GameObject row = new GameObject(name);
        row.transform.SetParent(parent, false);
        Image bg = row.AddComponent<Image>();
        bg.color = new Color(0.18f, 0.18f, 0.22f, 0.95f);
        LayoutElement le = row.AddComponent<LayoutElement>();
        le.minHeight = 90;
        le.preferredHeight = 95;

        UpgradeRowUI rowUI = row.AddComponent<UpgradeRowUI>();

        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(row.transform, false);
        RectTransform txtRect = txtObj.AddComponent<RectTransform>();
        txtRect.anchorMin = new Vector2(0.04f, 0f);
        txtRect.anchorMax = new Vector2(0.64f, 1f);
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        tmp.fontSize = 22;
        rowUI.infoText = tmp;

        GameObject btnObj = new GameObject("Button");
        btnObj.transform.SetParent(row.transform, false);
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.66f, 0.15f);
        btnRect.anchorMax = new Vector2(0.96f, 0.85f);
        btnRect.offsetMin = Vector2.zero;
        btnRect.offsetMax = Vector2.zero;
        btnObj.AddComponent<Image>().color = new Color(0.9f, 0.8f, 0.5f, 1f);
        Button btn = btnObj.AddComponent<Button>();
        rowUI.upgradeBtn = btn;
        
        GameObject btnTxtObj = new GameObject("BtnText");
        btnTxtObj.transform.SetParent(btnObj.transform, false);
        RectTransform btRect = btnTxtObj.AddComponent<RectTransform>();
        btRect.anchorMin = Vector2.zero;
        btRect.anchorMax = Vector2.one;
        btRect.offsetMin = Vector2.zero;
        btRect.offsetMax = Vector2.zero;
        TextMeshProUGUI btmp = btnTxtObj.AddComponent<TextMeshProUGUI>();
        if (font != null) btmp.font = font;
        btmp.color = Color.black;
        btmp.alignment = TextAlignmentOptions.Center;
        btmp.fontSize = 22;
        btmp.fontStyle = FontStyles.Bold;
        rowUI.costText = btmp;

        return rowUI;
    }
}
#endif
