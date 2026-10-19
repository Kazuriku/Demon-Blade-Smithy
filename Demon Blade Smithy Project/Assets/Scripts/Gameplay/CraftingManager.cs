using UnityEngine;
using System.Collections.Generic;

public class CraftingManager : MonoBehaviour
{
    public static CraftingManager Instance { get; private set; }

    [Header("Configuration")]
    public int craftOreCost = 10;
    
    // Probabilities (0-100)
    public float probNormal = 50f;
    public float probAdvanced = 30f;
    public float probRare = 15f;
    public float probEpic = 4.5f;
    public float probLegendary = 0.5f;

    [Header("Databases")]
    public List<KatanaData> allKatanaData;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void TryCraftKatana()
    {
        if (ResourceManager.Instance.Ores >= craftOreCost)
        {
            ResourceManager.Instance.ConsumeGold(0); // Optional: gold cost
            ResourceManager.Instance.Ores -= craftOreCost;
            
            KatanaData craftedData = GenerateKatana();
            KatanaInstance craftedKatana = new KatanaInstance(craftedData);
            InventoryManager.Instance.AddKatana(craftedKatana);
            
            Debug.Log($"Crafted a {craftedData.rarity} katana: {craftedData.katanaName}!");
            
            if (craftedData.rarity == Rarity.Legendary)
            {
                ShowLegendaryPopup(craftedData);
            }
        }
        else
        {
            Debug.LogWarning("Not enough Ores to craft!");
        }
    }

    private KatanaData GenerateKatana()
    {
        float roll = Random.Range(0f, 100f);
        Rarity craftedRarity;

        float bonus = 0f;
        if (UpgradeManager.Instance != null)
        {
            bonus = UpgradeManager.Instance.GetFurnaceBonus();
        }

        // Add bonus to higher rarities, reducing from normal/advanced proportionally
        float currentProbLegendary = probLegendary + (bonus * 0.1f); 
        float currentProbEpic = probEpic + (bonus * 0.3f);
        float currentProbRare = probRare + (bonus * 0.6f);
        
        // This is a simple additive approach for prototyping. 
        // In a real game, you'd rebalance out of 100%.

        if (roll < currentProbLegendary) craftedRarity = Rarity.Legendary;
        else if (roll < currentProbLegendary + currentProbEpic) craftedRarity = Rarity.Epic;
        else if (roll < currentProbLegendary + currentProbEpic + currentProbRare) craftedRarity = Rarity.Rare;
        else if (roll < currentProbLegendary + currentProbEpic + currentProbRare + probAdvanced) craftedRarity = Rarity.Advanced;
        else craftedRarity = Rarity.Normal;

        // Filter katana data by rarity
        List<KatanaData> possibleKatanas = allKatanaData.FindAll(k => k.rarity == craftedRarity);
        
        if (possibleKatanas.Count > 0)
        {
            return possibleKatanas[Random.Range(0, possibleKatanas.Count)];
        }
        
        Debug.LogError("No KatanaData found for rarity: " + craftedRarity);
        return null;
    }

    private void ShowLegendaryPopup(KatanaData katana)
    {
        // TODO: UI implementation for legendary popup
        Debug.Log(">>> LEGENDARY WEAPON ACQUIRED! <<<");
    }
}
