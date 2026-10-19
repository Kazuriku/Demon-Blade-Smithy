using UnityEngine;
using System;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    [Header("Upgrade Data")]
    public UpgradeData furnaceUpgradeData;
    public UpgradeData characterUpgradeData;

    public event Action OnUpgradeChanged;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public int FurnaceLevel => DataManager.Instance.CurrentData.furnaceLevel;
    public int CharacterLevel => DataManager.Instance.CurrentData.characterLevel;

    // --- Furnace ---
    public bool CanUpgradeFurnace()
    {
        if (furnaceUpgradeData == null || FurnaceLevel >= furnaceUpgradeData.maxLevel) return false;
        return ResourceManager.Instance.Gold >= furnaceUpgradeData.goldCostPerLevel[FurnaceLevel];
    }

    public void UpgradeFurnace()
    {
        if (CanUpgradeFurnace())
        {
            ResourceManager.Instance.ConsumeGold(furnaceUpgradeData.goldCostPerLevel[FurnaceLevel]);
            DataManager.Instance.CurrentData.furnaceLevel++;
            OnUpgradeChanged?.Invoke();
            Debug.Log($"Furnace upgraded to Lv.{FurnaceLevel}");
        }
    }

    public float GetFurnaceBonus()
    {
        if (furnaceUpgradeData == null) return 0f;
        int lvl = Mathf.Min(FurnaceLevel, furnaceUpgradeData.maxLevel - 1);
        if (lvl < 0) return 0f;
        return furnaceUpgradeData.valuePerLevel[lvl];
    }

    // --- Character ---
    public bool CanUpgradeCharacter()
    {
        if (characterUpgradeData == null || CharacterLevel >= characterUpgradeData.maxLevel) return false;
        return ResourceManager.Instance.Gold >= characterUpgradeData.goldCostPerLevel[CharacterLevel];
    }

    public void UpgradeCharacter()
    {
        if (CanUpgradeCharacter())
        {
            ResourceManager.Instance.ConsumeGold(characterUpgradeData.goldCostPerLevel[CharacterLevel]);
            DataManager.Instance.CurrentData.characterLevel++;
            OnUpgradeChanged?.Invoke();
            Debug.Log($"Character upgraded to Lv.{CharacterLevel}");
        }
    }

    public float GetCharacterBonus()
    {
        if (characterUpgradeData == null) return 0f;
        int lvl = Mathf.Min(CharacterLevel, characterUpgradeData.maxLevel - 1);
        if (lvl < 0) return 0f;
        return characterUpgradeData.valuePerLevel[lvl];
    }
}
