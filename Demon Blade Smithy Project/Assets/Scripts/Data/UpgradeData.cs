using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade Data", menuName = "YodoSmithy/Data/UpgradeData")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    public int maxLevel;
    public int[] goldCostPerLevel;
    public float[] valuePerLevel; // e.g. % increase in crafting speed or legendary chance
}
