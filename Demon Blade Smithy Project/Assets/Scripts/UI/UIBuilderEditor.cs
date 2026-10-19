#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIBuilderEditor : Editor
{
    [MenuItem("YodoSmithy/Build Detailed UI")]
    public static void BuildUI()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("No Canvas found in the scene! Run Setup Main Scene first.");
            return;
        }

        UIManager uiManager = FindFirstObjectByType<UIManager>();
        if (uiManager == null)
        {
            GameObject managers = GameObject.Find("Managers");
            if (managers != null) uiManager = managers.AddComponent<UIManager>();
        }

        // Link Data to Managers
        CraftingManager craftingManager = FindFirstObjectByType<CraftingManager>();
        if (craftingManager != null)
        {
            craftingManager.allKatanaData = new System.Collections.Generic.List<KatanaData>();
            string[] guids = AssetDatabase.FindAssets("t:KatanaData");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                KatanaData kd = AssetDatabase.LoadAssetAtPath<KatanaData>(path);
                if (kd != null) craftingManager.allKatanaData.Add(kd);
            }
            EditorUtility.SetDirty(craftingManager);
        }

        CombatManager combatManager = FindFirstObjectByType<CombatManager>();
        if (combatManager != null)
        {
            string[] guids = AssetDatabase.FindAssets("t:MonsterData");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                combatManager.currentMonsterData = AssetDatabase.LoadAssetAtPath<MonsterData>(path);
                EditorUtility.SetDirty(combatManager);
            }
        }

        // --- Top View (Combat) ---
        Transform combatView = canvas.transform.Find("CombatView");
        if (combatView != null)
        {
            GameObject hpBarObj = CreateUIElement("MonsterHPBar", combatView, new Vector2(0.1f, 0.6f), new Vector2(0.9f, 0.75f));
            Slider hpSlider = hpBarObj.AddComponent<Slider>();
            hpSlider.interactable = false;
            
            GameObject bgObj = CreateUIElement("Background", hpBarObj.transform, Vector2.zero, Vector2.one);
            Image bgImg = bgObj.AddComponent<Image>();
            bgImg.color = Color.black;
            
            GameObject fillArea = CreateUIElement("Fill Area", hpBarObj.transform, Vector2.zero, Vector2.one);
            GameObject fillObj = CreateUIElement("Fill", fillArea.transform, Vector2.zero, Vector2.one);
            Image fillImg = fillObj.AddComponent<Image>();
            fillImg.color = Color.red;
            
            hpSlider.fillRect = fillObj.GetComponent<RectTransform>();
            
            GameObject hpTextObj = CreateUIElement("HPText", hpBarObj.transform, Vector2.zero, Vector2.one);
            TextMeshProUGUI hpText = hpTextObj.AddComponent<TextMeshProUGUI>();
            hpText.alignment = TextAlignmentOptions.Center;
            hpText.color = Color.white;
            hpText.text = "HP: 100/100";

            if (uiManager != null)
            {
                uiManager.monsterHpSlider = hpSlider;
                uiManager.monsterHpText = hpText;
            }
        }

        // --- Mid View (Main) ---
        Transform mainView = canvas.transform.Find("MainView");
        if (mainView != null)
        {
            GameObject equipTextObj = CreateUIElement("EquippedKatanaText", mainView, new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.2f));
            TextMeshProUGUI equipText = equipTextObj.AddComponent<TextMeshProUGUI>();
            equipText.alignment = TextAlignmentOptions.Center;
            equipText.color = Color.white;
            equipText.text = "Equipped: None";
            equipText.fontSize = 40;

            if (uiManager != null) uiManager.equippedKatanaText = equipText;
        }

        // --- Bottom View (Interaction) ---
        Transform interactionView = canvas.transform.Find("InteractionView");
        if (interactionView != null)
        {
            // Tabs
            GameObject tabArea = CreateUIElement("TabArea", interactionView, new Vector2(0, 0.8f), new Vector2(1, 1));
            Button craftTab = CreateButton("CraftTab", tabArea.transform, new Vector2(0, 0), new Vector2(0.33f, 1), "Crafting");
            Button equipTab = CreateButton("EquipTab", tabArea.transform, new Vector2(0.33f, 0), new Vector2(0.66f, 1), "Equipment");
            Button growthTab = CreateButton("GrowthTab", tabArea.transform, new Vector2(0.66f, 0), new Vector2(1, 1), "Growth");

            // Panels
            GameObject craftPanel = CreateUIElement("CraftingPanel", interactionView, new Vector2(0, 0), new Vector2(1, 0.8f));
            craftPanel.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f);
            Button forgeBtn = CreateButton("ForgeButton", craftPanel.transform, new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f), "FORGE KATANA\n(Cost: 10 Ores)");
            
            GameObject equipPanel = CreateUIElement("EquipmentPanel", interactionView, new Vector2(0, 0), new Vector2(1, 0.8f));
            equipPanel.AddComponent<Image>().color = new Color(0.3f, 0.3f, 0.3f);
            equipPanel.SetActive(false);

            GameObject growthPanel = CreateUIElement("GrowthPanel", interactionView, new Vector2(0, 0), new Vector2(1, 0.8f));
            growthPanel.AddComponent<Image>().color = new Color(0.4f, 0.4f, 0.4f);
            growthPanel.SetActive(false);

            if (uiManager != null)
            {
                uiManager.craftingPanel = craftPanel;
                uiManager.equipmentPanel = equipPanel;
                uiManager.growthPanel = growthPanel;

                // Setup Listeners
                UnityEditor.Events.UnityEventTools.AddPersistentListener(craftTab.onClick, uiManager.ShowCraftingPanel);
                UnityEditor.Events.UnityEventTools.AddPersistentListener(equipTab.onClick, uiManager.ShowEquipmentPanel);
                UnityEditor.Events.UnityEventTools.AddPersistentListener(growthTab.onClick, uiManager.ShowGrowthPanel);
                UnityEditor.Events.UnityEventTools.AddPersistentListener(forgeBtn.onClick, uiManager.OnClickForgeButton);
            }
        }

        // --- Resources (Temp Top) ---
        GameObject resArea = CreateUIElement("ResourceArea", canvas.transform, new Vector2(0, 0.95f), new Vector2(1, 1));
        TextMeshProUGUI goldText = CreateText("GoldText", resArea.transform, new Vector2(0, 0), new Vector2(0.33f, 1), "Gold: 0");
        TextMeshProUGUI oresText = CreateText("OresText", resArea.transform, new Vector2(0.33f, 0), new Vector2(0.66f, 1), "Ores: 0");
        TextMeshProUGUI fragsText = CreateText("FragsText", resArea.transform, new Vector2(0.66f, 0), new Vector2(1, 1), "Frags: 0");

        if (uiManager != null)
        {
            uiManager.goldText = goldText;
            uiManager.oresText = oresText;
            uiManager.fragmentsText = fragsText;
            EditorUtility.SetDirty(uiManager);
        }

        Debug.Log("Detailed UI Built successfully!");
    }

    private static GameObject CreateUIElement(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return obj;
    }

    private static Button CreateButton(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, string text)
    {
        GameObject obj = CreateUIElement(name, parent, anchorMin, anchorMax);
        Image img = obj.AddComponent<Image>();
        img.color = Color.white;
        Button btn = obj.AddComponent<Button>();
        
        GameObject textObj = CreateUIElement("Text", obj.transform, Vector2.zero, Vector2.one);
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.color = Color.black;
        tmp.alignment = TextAlignmentOptions.Center;
        
        return btn;
    }
    
    private static TextMeshProUGUI CreateText(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, string text)
    {
        GameObject obj = CreateUIElement(name, parent, anchorMin, anchorMax);
        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        return tmp;
    }
}
#endif
