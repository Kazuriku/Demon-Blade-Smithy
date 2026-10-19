#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryPolishEditor
{
    [MenuItem("YodoSmithy/Polish Inventory UI")]
    public static void PolishInventory()
    {
        // 1. Remove sprites from KatanaData
        string[] guids = AssetDatabase.FindAssets("t:KatanaData");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            KatanaData data = AssetDatabase.LoadAssetAtPath<KatanaData>(path);
            if (data != null && data.icon != null)
            {
                data.icon = null;
                EditorUtility.SetDirty(data);
            }
        }
        AssetDatabase.SaveAssets();

        // 2. Modify KatanaSlot Prefab
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/KatanaSlot.prefab");
        if (prefab != null)
        {
            // Dark background
            Image bg = prefab.GetComponent<Image>();
            if (bg != null) bg.color = new Color(0.2f, 0.2f, 0.2f, 1f); // Dark gray

            // Layout element height
            LayoutElement le = prefab.GetComponent<LayoutElement>();
            if (le != null) le.minHeight = 100;

            // Make text white and larger
            TextMeshProUGUI[] texts = prefab.GetComponentsInChildren<TextMeshProUGUI>();
            foreach (TextMeshProUGUI tmp in texts)
            {
                tmp.color = Color.white;
                // Increase font size slightly
                if (tmp.gameObject.name == "NameText") tmp.fontSize = 28;
                if (tmp.gameObject.name == "StatText") tmp.fontSize = 22;
                if (tmp.gameObject.name == "Text") tmp.fontSize = 24; // Button text
            }

            // Adjust Equip button background color so it stands out against dark background
            Button btn = prefab.GetComponentInChildren<Button>();
            if (btn != null)
            {
                Image btnBg = btn.GetComponent<Image>();
                if (btnBg != null) btnBg.color = new Color(0.3f, 0.5f, 0.8f, 1f); // Blue-ish button
            }

            PrefabUtility.SavePrefabAsset(prefab);
            Debug.Log("KatanaSlot prefab and KatanaData updated successfully!");
        }
        else
        {
            Debug.LogError("Assets/Prefabs/KatanaSlot.prefab not found!");
        }
    }
}
#endif
