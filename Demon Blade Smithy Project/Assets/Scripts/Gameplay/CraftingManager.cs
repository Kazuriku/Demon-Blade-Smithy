using UnityEngine;
using System;
using System.Collections.Generic;

public class CraftingManager : MonoBehaviour
{
    public static CraftingManager Instance { get; private set; }

    [Header("Base Configuration")]
    public int baseOreCost = 10;

    [Header("Databases")]
    public List<KatanaData> allKatanaData = new List<KatanaData>();

    public KatanaData lastCraftedKatana { get; private set; }
    public event Action<KatanaData> OnKatanaCrafted;

    public void ResetLastCrafted()
    {
        lastCraftedKatana = null;
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public int GetCurrentChapter()
    {
        int stageIdx = (DataManager.Instance != null && DataManager.Instance.CurrentData != null)
            ? Mathf.Max(DataManager.Instance.CurrentData.currentStage, DataManager.Instance.CurrentData.maxUnlockedStage)
            : 0;
        return Mathf.Clamp((stageIdx / 10) + 1, 1, 5);
    }

    public int GetCurrentOreCost()
    {
        int furnaceLvl = UpgradeManager.Instance != null ? UpgradeManager.Instance.FurnaceLevel : 0;
        return baseOreCost + (furnaceLvl * 4);
    }

    public int GetCurrentGoldCost()
    {
        int furnaceLvl = UpgradeManager.Instance != null ? UpgradeManager.Instance.FurnaceLevel : 0;
        if (furnaceLvl <= 0) return 0;
        return Mathf.RoundToInt(15f * Mathf.Pow(1.22f, furnaceLvl - 1));
    }

    public bool CanCraft()
    {
        if (ResourceManager.Instance == null) return false;
        return ResourceManager.Instance.Ores >= GetCurrentOreCost() &&
               ResourceManager.Instance.Gold >= GetCurrentGoldCost();
    }

    public bool CanCraftCount(int count)
    {
        if (ResourceManager.Instance == null || count <= 0) return false;
        return ResourceManager.Instance.Ores >= GetCurrentOreCost() * count &&
               ResourceManager.Instance.Gold >= GetCurrentGoldCost() * count;
    }

    public int GetMaxAffordableCraftCount(int cap = 10)
    {
        if (ResourceManager.Instance == null || cap <= 0) return 0;
        int oreCost = GetCurrentOreCost();
        int goldCost = GetCurrentGoldCost();
        int byOre = oreCost > 0 ? ResourceManager.Instance.Ores / oreCost : cap;
        int byGold = goldCost > 0 ? ResourceManager.Instance.Gold / goldCost : cap;
        return Mathf.Clamp(Mathf.Min(byOre, byGold), 0, cap);
    }

    public void TryCraftKatana()
    {
        int oreCost = GetCurrentOreCost();
        int goldCost = GetCurrentGoldCost();

        if (ResourceManager.Instance.Ores >= oreCost && ResourceManager.Instance.Gold >= goldCost)
        {
            if (goldCost > 0) ResourceManager.Instance.ConsumeGold(goldCost);
            ResourceManager.Instance.Ores -= oreCost;
            
            KatanaData craftedData = GenerateKatana();
            if (craftedData != null)
            {
                KatanaInstance craftedKatana = new KatanaInstance(craftedData);
                InventoryManager.Instance.AddKatana(craftedKatana);

                bool autoEquipped = false;
                if (InventoryManager.Instance.equippedKatana == null)
                {
                    InventoryManager.Instance.EquipKatana(craftedKatana);
                    autoEquipped = true;
                }

                lastCraftedKatana = craftedData;
                OnKatanaCrafted?.Invoke(craftedData);

                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.PlayForgeHammer();
                }

                if (autoEquipped && EffectManager.Instance != null)
                {
                    EffectManager.Instance.ShowToastMessage($"첫 무기 자동 장착: {craftedData.katanaName}", new Color(0.45f, 0.92f, 1f));
                }

                if (craftedData.rarity >= Rarity.Legendary)
                {
                    ShowLegendaryPopup(craftedData);
                }

                if (InventoryUIManager.Instance != null && InventoryUIManager.Instance.gameObject.activeInHierarchy)
                {
                    InventoryUIManager.Instance.RefreshInventory();
                }
            }
        }
        else
        {
            Debug.LogWarning($"Not enough resources to craft! Need {oreCost} Ores and {goldCost} Gold.");
        }
    }

    public void TryCraftMultiple(int requestedCount)
    {
        int count = GetMaxAffordableCraftCount(requestedCount);
        if (count <= 0)
        {
            EffectManager.Instance?.ShowToastMessage("단조에 필요한 재화가 부족합니다.", new Color(1f, 0.5f, 0.45f));
            return;
        }

        int oreCost = GetCurrentOreCost() * count;
        int goldCost = GetCurrentGoldCost() * count;

        if (goldCost > 0) ResourceManager.Instance.ConsumeGold(goldCost);
        ResourceManager.Instance.Ores -= oreCost;

        KatanaInstance bestCrafted = null;
        float bestScore = -1f;
        KatanaData highestLegendary = null;

        for (int i = 0; i < count; i++)
        {
            KatanaData craftedData = GenerateKatana();
            if (craftedData == null) continue;

            KatanaInstance inst = new KatanaInstance(craftedData);
            InventoryManager.Instance.ownedKatanas.Add(inst);

            float score = InventoryManager.GetKatanaScore(inst);
            if (score > bestScore)
            {
                bestScore = score;
                bestCrafted = inst;
            }
            if (craftedData.rarity >= Rarity.Legendary && (highestLegendary == null || craftedData.rarity > highestLegendary.rarity))
            {
                highestLegendary = craftedData;
            }
        }

        bool autoEquipped = false;
        if (InventoryManager.Instance.equippedKatana == null && bestCrafted != null)
        {
            InventoryManager.Instance.equippedKatana = bestCrafted;
            autoEquipped = true;
        }

        DataManager.Instance?.SaveGame();

        if (bestCrafted != null && bestCrafted.data != null)
        {
            lastCraftedKatana = bestCrafted.data;
            OnKatanaCrafted?.Invoke(bestCrafted.data);

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayForgeHammer();
            }

            if (EffectManager.Instance != null)
            {
                string prefix = autoEquipped ? $"{count}회 단조 및 자동 장착! " : $"{count}회 단조 완료! 최고: ";
                EffectManager.Instance.ShowToastMessage($"{prefix}[{bestCrafted.data.rarity}] {bestCrafted.data.katanaName}", new Color(1f, 0.88f, 0.35f));
            }
        }

        if (highestLegendary != null)
        {
            ShowLegendaryPopup(highestLegendary);
        }

        if (InventoryUIManager.Instance != null && InventoryUIManager.Instance.gameObject.activeInHierarchy)
        {
            InventoryUIManager.Instance.RefreshInventory();
        }
    }

    public float[] GetRarityProbabilities()
    {
        int furnaceLvl = UpgradeManager.Instance != null ? UpgradeManager.Instance.FurnaceLevel : 0;
        int chapter = GetCurrentChapter();
        float[] weights = GetRarityWeights(furnaceLvl, chapter);

        float total = 0f;
        for (int i = 0; i < weights.Length; i++) total += weights[i];

        float[] probs = new float[weights.Length];
        if (total > 0f)
        {
            for (int i = 0; i < weights.Length; i++)
            {
                probs[i] = (weights[i] / total) * 100f;
            }
        }
        return probs;
    }

    private float[] GetRarityWeights(int furnaceLvl, int chapter)
    {
        // 7 Rarities: Normal(0), Advanced(1), Rare(2), Epic(3), Legendary(4), Mythic(5), Yodo(6)
        // Unlocks are gated by both Chapter (1~5) and Furnace Level (0~50)
        float[] w = new float[7];

        w[(int)Rarity.Normal] = Mathf.Max(2f, 70f - furnaceLvl * 2.5f);

        w[(int)Rarity.Advanced] = furnaceLvl >= 1 || chapter >= 1
            ? Mathf.Max(4f, 22f + furnaceLvl * 2.2f - Mathf.Max(0, furnaceLvl - 10) * 2.8f)
            : 0f;

        w[(int)Rarity.Rare] = (chapter >= 2 || furnaceLvl >= 6)
            ? Mathf.Max(4f, (furnaceLvl - 4) * 3.2f - Mathf.Max(0, furnaceLvl - 20) * 2.5f)
            : (furnaceLvl >= 3 ? (furnaceLvl - 2) * 1.5f : 0f);

        w[(int)Rarity.Epic] = (chapter >= 3 || furnaceLvl >= 16)
            ? Mathf.Max(3f, (furnaceLvl - 14) * 3.0f - Mathf.Max(0, furnaceLvl - 30) * 2.2f)
            : (chapter >= 2 && furnaceLvl >= 10 ? (furnaceLvl - 9) * 1.2f : 0f);

        w[(int)Rarity.Legendary] = (chapter >= 4 || furnaceLvl >= 25)
            ? Mathf.Max(2f, (furnaceLvl - 23) * 2.8f - Mathf.Max(0, furnaceLvl - 38) * 1.8f)
            : (chapter >= 3 && furnaceLvl >= 20 ? (furnaceLvl - 19) * 0.8f : 0f);

        w[(int)Rarity.Mythic] = (chapter >= 4 && furnaceLvl >= 32)
            ? Mathf.Max(1.5f, (furnaceLvl - 31) * 2.4f)
            : 0f;

        w[(int)Rarity.Yodo] = (chapter >= 5 && furnaceLvl >= 40)
            ? Mathf.Max(1.0f, (furnaceLvl - 39) * 2.2f)
            : 0f;

        return w;
    }

    private KatanaData GenerateKatana()
    {
        int furnaceLvl = UpgradeManager.Instance != null ? UpgradeManager.Instance.FurnaceLevel : 0;
        int chapter = GetCurrentChapter();
        float[] weights = GetRarityWeights(furnaceLvl, chapter);

        float totalWeight = 0f;
        for (int i = 0; i < weights.Length; i++) totalWeight += weights[i];

        float roll = UnityEngine.Random.Range(0f, totalWeight);
        Rarity craftedRarity = Rarity.Normal;
        float cumulative = 0f;

        for (int i = weights.Length - 1; i >= 0; i--)
        {
            if (weights[i] <= 0f) continue;
            cumulative += weights[i];
            if (roll <= cumulative)
            {
                craftedRarity = (Rarity)i;
                break;
            }
        }

        // Filter katana data by rarity AND unlocked sub-tier (Furnace Level & Chapter)
        List<KatanaData> rarityPool = allKatanaData.FindAll(k => k != null && k.rarity == craftedRarity);
        List<KatanaData> unlockedPool = rarityPool.FindAll(k => furnaceLvl >= k.minFurnaceLevel && chapter >= k.unlockChapter);

        if (unlockedPool.Count > 0)
        {
            // Weight slightly toward the highest unlocked sub-tier in that rarity
            int count = unlockedPool.Count;
            int totalSubWeight = count * (count + 1) / 2;
            int subRoll = UnityEngine.Random.Range(0, totalSubWeight);
            int acc = 0;
            for (int i = count - 1; i >= 0; i--)
            {
                acc += (i + 1);
                if (subRoll < acc) return unlockedPool[i];
            }
            return unlockedPool[unlockedPool.Count - 1];
        }

        if (rarityPool.Count > 0)
        {
            return rarityPool[0];
        }
        
        if (allKatanaData.Count > 0)
        {
            return allKatanaData[0];
        }

        Debug.LogError("No KatanaData found for rarity: " + craftedRarity);
        return null;
    }

    private void ShowLegendaryPopup(KatanaData katana)
    {
        Debug.Log($">>> HIGH TIER WEAPON ACQUIRED: [{katana.rarity}] {katana.katanaName}! <<<");
        if (EffectManager.Instance != null)
        {
            EffectManager.Instance.ShowHighTierKatanaBanner(katana);
        }
    }
}
