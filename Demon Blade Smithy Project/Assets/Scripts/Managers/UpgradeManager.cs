using UnityEngine;
using System;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    [Header("Upgrade Data")]
    public UpgradeData furnaceUpgradeData;
    public UpgradeData characterUpgradeData;
    public UpgradeData soulUpgradeData;

    public event Action OnUpgradeChanged;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public int FurnaceLevel => DataManager.Instance != null && DataManager.Instance.CurrentData != null ? DataManager.Instance.CurrentData.furnaceLevel : 0;
    public int CharacterLevel => DataManager.Instance != null && DataManager.Instance.CurrentData != null ? DataManager.Instance.CurrentData.characterLevel : 0;
    public int SoulLevel => DataManager.Instance != null && DataManager.Instance.CurrentData != null ? DataManager.Instance.CurrentData.soulLevel : 0;

    // --- Furnace (Gold) ---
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
            DataManager.Instance.SaveGame();
            OnUpgradeChanged?.Invoke();
            Debug.Log($"Furnace upgraded to Lv.{FurnaceLevel}");
        }
    }

    public float GetFurnaceBonus()
    {
        if (furnaceUpgradeData == null || furnaceUpgradeData.valuePerLevel.Length == 0) return 0f;
        int lvl = Mathf.Clamp(FurnaceLevel, 0, furnaceUpgradeData.valuePerLevel.Length - 1);
        return furnaceUpgradeData.valuePerLevel[lvl];
    }

    // --- Character (Gold) ---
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
            if (CombatManager.Instance != null)
            {
                CombatManager.Instance.RefreshMaxHP(false);
            }
            DataManager.Instance.SaveGame();
            OnUpgradeChanged?.Invoke();
            Debug.Log($"Character upgraded to Lv.{CharacterLevel}");
        }
    }

    public float GetCharacterBonus()
    {
        if (characterUpgradeData == null || characterUpgradeData.valuePerLevel.Length == 0) return 0f;
        int lvl = Mathf.Clamp(CharacterLevel, 0, characterUpgradeData.valuePerLevel.Length - 1);
        return characterUpgradeData.valuePerLevel[lvl];
    }

    public float GetCharacterHPBonus()
    {
        if (CharacterLevel <= 0) return 0f;
        // Exponential HP growth so the character can survive up to Stage 50 Boss
        return Mathf.Round(100f * (Mathf.Pow(1.22f, CharacterLevel) - 1f));
    }

    // --- Soul Resonance (Frags) ---
    public bool CanUpgradeSoul()
    {
        if (soulUpgradeData == null || SoulLevel >= soulUpgradeData.maxLevel) return false;
        return ResourceManager.Instance.Fragments >= soulUpgradeData.goldCostPerLevel[SoulLevel];
    }

    public void UpgradeSoul()
    {
        if (CanUpgradeSoul())
        {
            ResourceManager.Instance.ConsumeFragments(soulUpgradeData.goldCostPerLevel[SoulLevel]);
            DataManager.Instance.CurrentData.soulLevel++;
            DataManager.Instance.SaveGame();
            OnUpgradeChanged?.Invoke();
            Debug.Log($"Soul Resonance upgraded to Lv.{SoulLevel}");
        }
    }

    public float GetSoulMultiplier()
    {
        if (soulUpgradeData == null || soulUpgradeData.valuePerLevel.Length == 0) return 1f;
        int lvl = Mathf.Clamp(SoulLevel, 0, soulUpgradeData.valuePerLevel.Length - 1);
        return Mathf.Max(1f, soulUpgradeData.valuePerLevel[lvl]);
    }
}
