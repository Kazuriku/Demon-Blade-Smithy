using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class KatanaSlotUI : MonoBehaviour
{
    public KatanaInstance Katana { get; private set; }

    [Header("UI References")]
    public Image iconFrameImage;
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI statText;
    public Button equipBtn;
    public Button dismantleBtn;

    private string GetRarityColorHex(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Normal: return "#CCCCCC";
            case Rarity.Advanced: return "#66CC66";
            case Rarity.Rare: return "#4DA6FF";
            case Rarity.Epic: return "#CC66FF";
            case Rarity.Legendary: return "#FF9933";
            case Rarity.Mythic: return "#FF3366";
            case Rarity.Yodo: return "#FFD700";
            default: return "#FFFFFF";
        }
    }

    public static string GetRarityKoreanName(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Normal: return "일반";
            case Rarity.Advanced: return "고급";
            case Rarity.Rare: return "희귀";
            case Rarity.Epic: return "영웅";
            case Rarity.Legendary: return "전설";
            case Rarity.Mythic: return "신화";
            case Rarity.Yodo: return "요도";
            default: return "일반";
        }
    }

    public static Color GetRarityFrameTint(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Normal: return new Color(0.78f, 0.78f, 0.82f, 1f);
            case Rarity.Advanced: return new Color(0.45f, 0.88f, 0.55f, 1f);
            case Rarity.Rare: return new Color(0.40f, 0.72f, 1.00f, 1f);
            case Rarity.Epic: return new Color(0.82f, 0.45f, 1.00f, 1f);
            case Rarity.Legendary: return new Color(1.00f, 0.68f, 0.28f, 1f);
            case Rarity.Mythic: return new Color(1.00f, 0.32f, 0.48f, 1f);
            case Rarity.Yodo: return new Color(1.00f, 0.88f, 0.32f, 1f);
            default: return Color.white;
        }
    }

    public void Setup(KatanaInstance instance)
    {
        Katana = instance;
        KatanaData data = instance.data;
        
        string colorHex = GetRarityColorHex(data.rarity);
        string rarityKo = GetRarityKoreanName(data.rarity);
        int frags = InventoryManager.GetDismantleFragments(data.rarity);

        if (nameText != null)
        {
            nameText.enableAutoSizing = true;
            nameText.fontSizeMin = 13f;
            nameText.fontSizeMax = 21f;
            nameText.text = $"{data.katanaName}\n<size=85%><color={colorHex}>[{rarityKo}]</color></size>";
        }
        if (statText != null)
        {
            statText.enableAutoSizing = true;
            statText.fontSizeMin = 13f;
            statText.fontSizeMax = 19f;
            statText.text = $"공격력: {data.baseAttack:N0}\n공속: {data.attackSpeedModifier:F2}x (<color=#88CCFF>+{frags} 파편</color>)";
        }

        if (iconFrameImage == null)
        {
            Transform frameTrans = transform.Find("IconFrame");
            if (frameTrans != null) iconFrameImage = frameTrans.GetComponent<Image>();
        }
        if (iconImage == null)
        {
            Transform iconTrans = transform.Find("IconFrame/IconImage");
            if (iconTrans != null) iconImage = iconTrans.GetComponent<Image>();
        }

        if (iconFrameImage != null)
        {
            iconFrameImage.color = GetRarityFrameTint(data.rarity);
        }
        if (iconImage != null)
        {
            iconImage.sprite = data.icon;
            iconImage.color = Color.white;
            iconImage.preserveAspect = true;
            iconImage.enabled = (data.icon != null);
        }

        equipBtn.onClick.RemoveAllListeners();
        equipBtn.onClick.AddListener(OnEquipClicked);

        dismantleBtn.onClick.RemoveAllListeners();
        dismantleBtn.onClick.AddListener(OnDismantleClicked);
        
        // Highlight if equipped
        Image slotBg = GetComponent<Image>();
        TextMeshProUGUI equipBtnTxt = equipBtn != null ? equipBtn.GetComponentInChildren<TextMeshProUGUI>(true) : null;
        TextMeshProUGUI dismantleBtnTxt = dismantleBtn != null ? dismantleBtn.GetComponentInChildren<TextMeshProUGUI>(true) : null;
        Image equipBtnImg = equipBtn != null ? equipBtn.GetComponent<Image>() : null;
        Image dismantleBtnImg = dismantleBtn != null ? dismantleBtn.GetComponent<Image>() : null;

        if (equipBtnTxt != null)
        {
            equipBtnTxt.enableAutoSizing = true;
            equipBtnTxt.fontSizeMin = 12f;
            equipBtnTxt.fontSizeMax = 18f;
        }
        if (dismantleBtnTxt != null)
        {
            dismantleBtnTxt.enableAutoSizing = true;
            dismantleBtnTxt.fontSizeMin = 11f;
            dismantleBtnTxt.fontSizeMax = 17f;
        }

        if (InventoryManager.Instance.equippedKatana == instance)
        {
            if (slotBg != null) slotBg.color = new Color(1f, 0.92f, 0.68f, 1f); // Warm golden highlight tint
            equipBtn.interactable = false;
            dismantleBtn.interactable = false;
            if (equipBtnTxt != null) { equipBtnTxt.text = "장착 중"; equipBtnTxt.color = new Color(1f, 0.88f, 0.4f, 1f); }
            if (dismantleBtnTxt != null) { dismantleBtnTxt.text = "분해 불가"; dismantleBtnTxt.color = new Color(0.65f, 0.65f, 0.65f, 0.8f); }
            if (equipBtnImg != null) equipBtnImg.color = new Color(0.55f, 0.55f, 0.55f, 0.85f);
            if (dismantleBtnImg != null) dismantleBtnImg.color = new Color(0.45f, 0.45f, 0.45f, 0.7f);
        }
        else
        {
            if (slotBg != null) slotBg.color = Color.white;
            equipBtn.interactable = true;
            dismantleBtn.interactable = true;
            if (equipBtnTxt != null) { equipBtnTxt.text = "장착"; equipBtnTxt.color = Color.white; }
            if (dismantleBtnTxt != null) { dismantleBtnTxt.text = "분해"; dismantleBtnTxt.color = Color.white; }
            if (equipBtnImg != null) equipBtnImg.color = Color.white;
            if (dismantleBtnImg != null) dismantleBtnImg.color = Color.white;
        }
    }

    private void OnEquipClicked()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        InventoryManager.Instance.EquipKatana(Katana);
        InventoryUIManager.Instance.RefreshInventory();
    }

    private void OnDismantleClicked()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        InventoryManager.Instance.DismantleKatana(Katana);
        InventoryUIManager.Instance.RefreshInventory();
    }
}
