using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeRowUI : MonoBehaviour
{
    public TextMeshProUGUI infoText;
    public TextMeshProUGUI costText;
    public Button upgradeBtn;
}

public class GrowthUIManager : MonoBehaviour
{
    public UpgradeRowUI furnaceRow;
    public UpgradeRowUI characterRow;

    private void OnEnable()
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnUpgradeChanged += RefreshUI;
            RefreshUI();
        }
    }

    private void OnDisable()
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnUpgradeChanged -= RefreshUI;
        }
    }

    private void Start()
    {
        if (furnaceRow != null && furnaceRow.upgradeBtn != null)
        {
            furnaceRow.upgradeBtn.onClick.RemoveAllListeners();
            furnaceRow.upgradeBtn.onClick.AddListener(UpgradeManager.Instance.UpgradeFurnace);
        }

        if (characterRow != null && characterRow.upgradeBtn != null)
        {
            characterRow.upgradeBtn.onClick.RemoveAllListeners();
            characterRow.upgradeBtn.onClick.AddListener(UpgradeManager.Instance.UpgradeCharacter);
        }
    }

    public void RefreshUI()
    {
        if (UpgradeManager.Instance == null) return;

        UpdateRow(furnaceRow, UpgradeManager.Instance.furnaceUpgradeData, UpgradeManager.Instance.FurnaceLevel, UpgradeManager.Instance.CanUpgradeFurnace());
        UpdateRow(characterRow, UpgradeManager.Instance.characterUpgradeData, UpgradeManager.Instance.CharacterLevel, UpgradeManager.Instance.CanUpgradeCharacter());
    }

    private void Update()
    {
        // Continuously check affordability to enable/disable buttons
        if (UpgradeManager.Instance == null) return;
        
        if (furnaceRow != null && furnaceRow.upgradeBtn != null)
        {
            furnaceRow.upgradeBtn.interactable = UpgradeManager.Instance.CanUpgradeFurnace();
        }

        if (characterRow != null && characterRow.upgradeBtn != null)
        {
            characterRow.upgradeBtn.interactable = UpgradeManager.Instance.CanUpgradeCharacter();
        }
    }

    private void UpdateRow(UpgradeRowUI row, UpgradeData data, int currentLevel, bool canUpgrade)
    {
        if (row == null || data == null) return;

        if (currentLevel >= data.maxLevel)
        {
            row.infoText.text = $"{data.upgradeName}\n<color=yellow>Lv.MAX</color>\nBonus: {data.valuePerLevel[data.maxLevel-1]}";
            row.costText.text = "MAX";
            row.upgradeBtn.interactable = false;
        }
        else
        {
            row.infoText.text = $"{data.upgradeName}\nLv.{currentLevel} -> Lv.{currentLevel+1}\nBonus: {data.valuePerLevel[currentLevel]}";
            row.costText.text = $"{data.goldCostPerLevel[currentLevel]} G";
        }
    }
}
