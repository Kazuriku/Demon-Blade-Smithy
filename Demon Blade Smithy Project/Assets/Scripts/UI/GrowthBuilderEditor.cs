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
        // 1. Create Default Upgrade Data
        UpgradeData furnaceData = CreateUpgradeData("FurnaceUpgrade", "Furnace Upgrade", 
            new int[] { 50, 100, 250, 500, 1000 }, 
            new float[] { 0f, 2f, 5f, 10f, 20f }); // Boosts epic/legendary chances by value

        UpgradeData charData = CreateUpgradeData("CharacterUpgrade", "Character Upgrade", 
            new int[] { 50, 100, 200, 400, 800 }, 
            new float[] { 0f, 10f, 25f, 50f, 100f }); // Adds base damage

        AssetDatabase.SaveAssets();

        // 2. Add UpgradeManager
        GameObject managers = GameObject.Find("Managers");
        if (managers != null)
        {
            UpgradeManager um = managers.GetComponent<UpgradeManager>();
            if (um == null) um = managers.AddComponent<UpgradeManager>();
            um.furnaceUpgradeData = furnaceData;
            um.characterUpgradeData = charData;
            EditorUtility.SetDirty(um);
        }

        // 3. Build Growth UI
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas != null)
        {
            Transform growthPanel = null;
            Transform[] allTransforms = canvas.GetComponentsInChildren<Transform>(true);
            foreach (Transform t in allTransforms)
            {
                if (t.name == "GrowthPanel")
                {
                    growthPanel = t;
                    break;
                }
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

                VerticalLayoutGroup vlg = growthPanel.gameObject.AddComponent<VerticalLayoutGroup>();
                vlg.padding = new RectOffset(20, 20, 20, 20);
                vlg.spacing = 20;
                vlg.childControlHeight = true;
                vlg.childControlWidth = true;

                // Furnace Row
                ui.furnaceRow = CreateUpgradeRow(growthPanel, "FurnaceRow", ui, true);
                
                // Character Row
                ui.characterRow = CreateUpgradeRow(growthPanel, "CharacterRow", ui, false);

                EditorUtility.SetDirty(growthPanel.gameObject);
                Debug.Log("Growth System Setup Complete!");
            }
            else
            {
                Debug.LogError("GrowthPanel not found! Make sure UI is set up correctly.");
            }
        }
    }

    private static UpgradeData CreateUpgradeData(string fileName, string name, int[] costs, float[] values)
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
        EditorUtility.SetDirty(data);
        return data;
    }

    private static UpgradeRowUI CreateUpgradeRow(Transform parent, string name, GrowthUIManager manager, bool isFurnace)
    {
        GameObject row = new GameObject(name);
        row.transform.SetParent(parent, false);
        Image bg = row.AddComponent<Image>();
        bg.color = new Color(0.2f, 0.2f, 0.2f, 1f);
        LayoutElement le = row.AddComponent<LayoutElement>();
        le.minHeight = 120;

        UpgradeRowUI rowUI = row.AddComponent<UpgradeRowUI>();

        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(row.transform, false);
        RectTransform txtRect = txtObj.AddComponent<RectTransform>();
        txtRect.anchorMin = new Vector2(0.05f, 0f);
        txtRect.anchorMax = new Vector2(0.6f, 1f);
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Left;
        tmp.fontSize = 24;
        rowUI.infoText = tmp;

        GameObject btnObj = new GameObject("Button");
        btnObj.transform.SetParent(row.transform, false);
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.65f, 0.2f);
        btnRect.anchorMax = new Vector2(0.95f, 0.8f);
        btnRect.offsetMin = Vector2.zero;
        btnRect.offsetMax = Vector2.zero;
        btnObj.AddComponent<Image>().color = Color.white;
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
        btmp.color = Color.black;
        btmp.alignment = TextAlignmentOptions.Center;
        btmp.fontSize = 24;
        rowUI.costText = btmp;

        return rowUI;
    }
}
#endif
