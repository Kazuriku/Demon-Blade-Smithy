using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryUIManager : MonoBehaviour
{
    public static InventoryUIManager Instance { get; private set; }

    public Transform contentParent; // The Content object in ScrollView
    public GameObject slotPrefab;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void OnEnable()
    {
        RefreshInventory();
    }

    public void RefreshInventory()
    {
        Debug.Log("[UI DEBUG] RefreshInventory called.");
        if (InventoryManager.Instance == null) { Debug.LogError("[UI DEBUG] InventoryManager is null!"); return; }
        
        if (contentParent == null) 
        {
            Transform content = transform.Find("Scroll View/Viewport/Content");
            if (content != null) contentParent = content;
            else { Debug.LogError("[UI DEBUG] ContentParent is missing!"); return; }
        }

        if (slotPrefab == null)
        {
#if UNITY_EDITOR
            slotPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/KatanaSlot.prefab");
#endif
            if (slotPrefab == null) { Debug.LogError("SlotPrefab is missing!"); return; }
        }

        // Clear old slots
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        // Create new slots
        int slotCount = 0;
        foreach (KatanaInstance katana in InventoryManager.Instance.ownedKatanas)
        {
            GameObject slotObj = Instantiate(slotPrefab, contentParent);
            slotObj.transform.localScale = Vector3.one;
            
            LayoutElement le = slotObj.GetComponent<LayoutElement>();
            if (le == null) le = slotObj.AddComponent<LayoutElement>();
            le.minHeight = 100;
            
            KatanaSlotUI slotUI = slotObj.GetComponent<KatanaSlotUI>();
            if (slotUI != null)
            {
                slotUI.Setup(katana);
            }
            slotCount++;
        }
        Debug.Log($"[UI DEBUG] Refreshed Inventory. Displaying {slotCount} items. (Owned: {InventoryManager.Instance.ownedKatanas.Count})");
    }
}
