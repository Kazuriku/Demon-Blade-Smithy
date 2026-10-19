#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryBuilderEditor : Editor
{
    [MenuItem("YodoSmithy/Setup Inventory UI")]
    public static void SetupInventory()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        // Search for EquipmentPanel more robustly
        Transform equipmentPanel = null;
        Transform[] allTransforms = canvas.GetComponentsInChildren<Transform>(true);
        foreach (Transform t in allTransforms)
        {
            if (t.name == "EquipmentPanel")
            {
                equipmentPanel = t;
                break;
            }
        }

        if (equipmentPanel == null)
        {
            Debug.LogError("EquipmentPanel not found! Run 'Build Detailed UI' first. Check if it exists under InteractionView.");
            return;
        }

        // Add InventoryUIManager to EquipmentPanel
        InventoryUIManager invUI = equipmentPanel.gameObject.GetComponent<InventoryUIManager>();
        if (invUI == null) invUI = equipmentPanel.gameObject.AddComponent<InventoryUIManager>();

        // Create Scroll View
        Transform existingScroll = equipmentPanel.Find("Scroll View");
        GameObject scrollViewObj;
        if (existingScroll == null)
        {
            scrollViewObj = new GameObject("Scroll View");
            scrollViewObj.transform.SetParent(equipmentPanel, false);
            RectTransform scrollRectTrans = scrollViewObj.AddComponent<RectTransform>();
            scrollRectTrans.anchorMin = new Vector2(0.05f, 0.05f);
            scrollRectTrans.anchorMax = new Vector2(0.95f, 0.95f);
            scrollRectTrans.offsetMin = Vector2.zero;
            scrollRectTrans.offsetMax = Vector2.zero;
            
            ScrollRect scrollRect = scrollViewObj.AddComponent<ScrollRect>();
            scrollViewObj.AddComponent<Image>().color = new Color(0, 0, 0, 0.5f);

            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollViewObj.transform, false);
            RectTransform viewRect = viewport.AddComponent<RectTransform>();
            viewRect.anchorMin = Vector2.zero;
            viewRect.anchorMax = Vector2.one;
            viewRect.offsetMin = Vector2.zero;
            viewRect.offsetMax = Vector2.zero;
            viewport.AddComponent<Image>().color = Color.white;
            viewport.AddComponent<Mask>().showMaskGraphic = false;

            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewport.transform, false);
            RectTransform contentRect = content.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.sizeDelta = new Vector2(0, 500); // Will expand
            contentRect.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.childControlHeight = true;
            vlg.childControlWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.spacing = 10;

            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.content = contentRect;
            scrollRect.viewport = viewRect;
            scrollRect.horizontal = false;

            invUI.contentParent = contentRect;
            Debug.Log("Created Scroll View for Inventory.");
        }
        else
        {
            invUI.contentParent = existingScroll.Find("Viewport/Content");
        }

        // Build Prefab
        GameObject slotPrefabObj = CreateKatanaSlotPrefab();
        invUI.slotPrefab = slotPrefabObj;

        EditorUtility.SetDirty(equipmentPanel.gameObject);
        Debug.Log("Inventory Setup Complete!");
    }

    private static GameObject CreateKatanaSlotPrefab()
    {
        string prefabPath = "Assets/Prefabs/KatanaSlot.prefab";
        GameObject existingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (existingPrefab != null) return existingPrefab;

        GameObject slot = new GameObject("KatanaSlot");
        RectTransform rect = slot.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(0, 150); // width controlled by VLG
        
        Image bg = slot.AddComponent<Image>();
        bg.color = Color.white;
        
        KatanaSlotUI ui = slot.AddComponent<KatanaSlotUI>();

        // Name
        GameObject nameObj = new GameObject("NameText");
        nameObj.transform.SetParent(slot.transform, false);
        RectTransform nRect = nameObj.AddComponent<RectTransform>();
        nRect.anchorMin = new Vector2(0.05f, 0.5f);
        nRect.anchorMax = new Vector2(0.5f, 1f);
        nRect.offsetMin = Vector2.zero;
        nRect.offsetMax = Vector2.zero;
        TextMeshProUGUI nTmp = nameObj.AddComponent<TextMeshProUGUI>();
        nTmp.color = Color.black;
        nTmp.alignment = TextAlignmentOptions.Left;
        ui.nameText = nTmp;

        // Stats
        GameObject statObj = new GameObject("StatText");
        statObj.transform.SetParent(slot.transform, false);
        RectTransform sRect = statObj.AddComponent<RectTransform>();
        sRect.anchorMin = new Vector2(0.05f, 0f);
        sRect.anchorMax = new Vector2(0.5f, 0.5f);
        sRect.offsetMin = Vector2.zero;
        sRect.offsetMax = Vector2.zero;
        TextMeshProUGUI sTmp = statObj.AddComponent<TextMeshProUGUI>();
        sTmp.color = Color.black;
        sTmp.alignment = TextAlignmentOptions.Left;
        sTmp.fontSize = 20;
        ui.statText = sTmp;

        // Equip Btn
        GameObject eqBtn = CreateBtn("EquipBtn", slot.transform, new Vector2(0.55f, 0.1f), new Vector2(0.75f, 0.9f), "Equip");
        ui.equipBtn = eqBtn.GetComponent<Button>();

        // Dismantle Btn
        GameObject disBtn = CreateBtn("DismantleBtn", slot.transform, new Vector2(0.78f, 0.1f), new Vector2(0.98f, 0.9f), "Dismantle");
        ui.dismantleBtn = disBtn.GetComponent<Button>();
        disBtn.GetComponent<Image>().color = new Color(1, 0.5f, 0.5f); // Reddish

        // Save as Prefab
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(slot, prefabPath);
        Object.DestroyImmediate(slot); // Destroy temp obj
        
        return prefab;
    }

    private static GameObject CreateBtn(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, string text)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        
        Image img = obj.AddComponent<Image>();
        img.color = Color.white;
        Button btn = obj.AddComponent<Button>();
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(obj.transform, false);
        RectTransform tRect = textObj.AddComponent<RectTransform>();
        tRect.anchorMin = Vector2.zero;
        tRect.anchorMax = Vector2.one;
        tRect.offsetMin = Vector2.zero;
        tRect.offsetMax = Vector2.zero;
        
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.color = Color.black;
        tmp.alignment = TextAlignmentOptions.Center;
        
        return obj;
    }
}
#endif
