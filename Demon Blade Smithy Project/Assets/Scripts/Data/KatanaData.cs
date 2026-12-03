using UnityEngine;

[CreateAssetMenu(fileName = "New Katana Data", menuName = "YodoSmithy/Data/KatanaData")]
public class KatanaData : ScriptableObject
{
    public string katanaName;
    public Rarity rarity;
    public int unlockChapter = 1;
    public int minFurnaceLevel = 0;
    public float baseAttack;
    public float attackSpeedModifier;
    
    // UI Representation
    public Sprite icon;
}

public enum Rarity
{
    Normal,
    Advanced,
    Rare,
    Epic,
    Legendary,
    Mythic,
    Yodo
}
