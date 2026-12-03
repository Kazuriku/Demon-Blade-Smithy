using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade Data", menuName = "YodoSmithy/Data/UpgradeData")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    public int maxLevel;
    public bool usesFragments = false;
    public int[] goldCostPerLevel;
    public float[] valuePerLevel;
}
