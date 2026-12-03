using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GrowthUIManager : MonoBehaviour
{
    public UpgradeRowUI furnaceRow;
    public UpgradeRowUI characterRow;
    public UpgradeRowUI soulRow;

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
            furnaceRow.upgradeBtn.onClick.AddListener(() =>
            {
                if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
                UpgradeManager.Instance.UpgradeFurnace();
            });
        }

        if (characterRow != null && characterRow.upgradeBtn != null)
        {
            characterRow.upgradeBtn.onClick.RemoveAllListeners();
            characterRow.upgradeBtn.onClick.AddListener(() =>
            {
                if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
                UpgradeManager.Instance.UpgradeCharacter();
            });
        }

        if (soulRow != null && soulRow.upgradeBtn != null)
        {
            soulRow.upgradeBtn.onClick.RemoveAllListeners();
            soulRow.upgradeBtn.onClick.AddListener(() =>
            {
                if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
                UpgradeManager.Instance.UpgradeSoul();
            });
        }

        RefreshUI();
    }

    public void RefreshUI()
    {
        if (UpgradeManager.Instance == null) return;

        UpdateRow(furnaceRow, UpgradeManager.Instance.furnaceUpgradeData, UpgradeManager.Instance.FurnaceLevel, "골드", "단조 등급 보정");
        UpdateCharacterRow(characterRow, UpgradeManager.Instance.characterUpgradeData, UpgradeManager.Instance.CharacterLevel);
        UpdateRow(soulRow, UpgradeManager.Instance.soulUpgradeData, UpgradeManager.Instance.SoulLevel, "파편", "최종 피해 배율");
    }

    private void UpdateCharacterRow(UpgradeRowUI row, UpgradeData data, int currentLevel)
    {
        if (row == null || data == null) return;

        float curHp = currentLevel <= 0 ? 0f : Mathf.Round(100f * (Mathf.Pow(1.22f, currentLevel) - 1f));
        if (currentLevel >= data.maxLevel)
        {
            float maxAtk = data.valuePerLevel[data.maxLevel - 1];
            row.infoText.text = $"{data.upgradeName} <color=yellow>[최대 레벨]</color>\n공격력 +{maxAtk:N0} | 체력 +{curHp:N0}";
            row.costText.text = "최대";
            row.upgradeBtn.interactable = false;
        }
        else
        {
            float curAtk = data.valuePerLevel[Mathf.Clamp(currentLevel, 0, data.valuePerLevel.Length - 1)];
            float nextAtk = data.valuePerLevel[Mathf.Clamp(currentLevel + 1, 0, data.valuePerLevel.Length - 1)];
            float nextHp = Mathf.Round(100f * (Mathf.Pow(1.22f, currentLevel + 1) - 1f));
            row.infoText.text = $"{data.upgradeName} (Lv.{currentLevel}/{data.maxLevel})\n공격력 +{curAtk:N0}→+{nextAtk:N0} | 체력 +{curHp:N0}→+{nextHp:N0}";
            row.costText.text = $"{data.goldCostPerLevel[currentLevel]:N0} 골드";
        }
    }

    private void Update()
    {
        if (UpgradeManager.Instance == null) return;
        
        UpdateRowInteractable(furnaceRow, UpgradeManager.Instance.CanUpgradeFurnace(), UpgradeManager.Instance.furnaceUpgradeData, UpgradeManager.Instance.FurnaceLevel);
        UpdateRowInteractable(characterRow, UpgradeManager.Instance.CanUpgradeCharacter(), UpgradeManager.Instance.characterUpgradeData, UpgradeManager.Instance.CharacterLevel);
        UpdateRowInteractable(soulRow, UpgradeManager.Instance.CanUpgradeSoul(), UpgradeManager.Instance.soulUpgradeData, UpgradeManager.Instance.SoulLevel);
    }

    private void UpdateRowInteractable(UpgradeRowUI row, bool canUpgrade, UpgradeData data, int level)
    {
        if (row == null || row.upgradeBtn == null) return;
        row.upgradeBtn.interactable = canUpgrade;
        if (row.costText != null)
        {
            bool isMax = data != null && level >= data.maxLevel;
            row.costText.color = isMax
                ? new Color(1f, 0.85f, 0.35f, 1f)
                : (canUpgrade ? Color.white : new Color(1f, 0.45f, 0.45f, 0.75f));
        }
        Image btnImg = row.upgradeBtn.GetComponent<Image>();
        if (btnImg != null)
        {
            btnImg.color = canUpgrade ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.85f);
        }
    }

    private void UpdateRow(UpgradeRowUI row, UpgradeData data, int currentLevel, string currencyLabel, string descLabel)
    {
        if (row == null || data == null) return;

        if (currentLevel >= data.maxLevel)
        {
            float maxVal = data.valuePerLevel[data.maxLevel - 1];
            string valStr = data.usesFragments ? $"x{maxVal:F1}" : $"+{maxVal:N0}";
            row.infoText.text = $"{data.upgradeName} <color=yellow>[Lv.MAX]</color>\n{descLabel}: {valStr}";
            row.costText.text = "MAX";
            row.upgradeBtn.interactable = false;
        }
        else
        {
            float curVal = data.valuePerLevel[Mathf.Clamp(currentLevel, 0, data.valuePerLevel.Length - 1)];
            float nextVal = data.valuePerLevel[Mathf.Clamp(currentLevel + 1, 0, data.valuePerLevel.Length - 1)];
            string valStr = data.usesFragments ? $"x{curVal:F1} -> x{nextVal:F1}" : $"+{curVal:N0} -> +{nextVal:N0}";
            row.infoText.text = $"{data.upgradeName} (Lv.{currentLevel}/{data.maxLevel})\n{descLabel}: {valStr}";
            row.costText.text = $"{data.goldCostPerLevel[currentLevel]:N0} {currencyLabel}";
        }
    }
}
