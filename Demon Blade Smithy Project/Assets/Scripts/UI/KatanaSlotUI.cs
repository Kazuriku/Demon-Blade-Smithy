using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class KatanaSlotUI : MonoBehaviour
{
    public KatanaInstance Katana { get; private set; }

    [Header("UI References")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI statText;
    public Button equipBtn;
    public Button dismantleBtn;

    public void Setup(KatanaInstance instance)
    {
        Katana = instance;
        KatanaData data = instance.data;
        
        nameText.text = $"{data.katanaName}\n<size=20>[{data.rarity}]</size>";
        statText.text = $"ATK: {data.baseAttack}\nSPD: {data.attackSpeedModifier}";

        Image bgImage = GetComponent<Image>();
        if (data.icon != null)
        {
            bgImage.sprite = data.icon;
            // bgImage.color = Color.white; 
        }

        equipBtn.onClick.RemoveAllListeners();
        equipBtn.onClick.AddListener(OnEquipClicked);

        dismantleBtn.onClick.RemoveAllListeners();
        dismantleBtn.onClick.AddListener(OnDismantleClicked);
        
        // Highlight if equipped
        if (InventoryManager.Instance.equippedKatana == instance)
        {
            GetComponent<Image>().color = new Color(0.2f, 0.4f, 0.2f); // Dark Greenish
            equipBtn.interactable = false;
            dismantleBtn.interactable = false;
        }
        else
        {
            GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f); // Dark Gray
            equipBtn.interactable = true;
            dismantleBtn.interactable = true;
        }
    }

    private void OnEquipClicked()
    {
        InventoryManager.Instance.EquipKatana(Katana);
        InventoryUIManager.Instance.RefreshInventory();
    }

    private void OnDismantleClicked()
    {
        InventoryManager.Instance.DismantleKatana(Katana);
        InventoryUIManager.Instance.RefreshInventory();
    }
}
