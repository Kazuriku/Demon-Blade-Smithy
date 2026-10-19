using UnityEngine;

[CreateAssetMenu(fileName = "New Katana Data", menuName = "YodoSmithy/Data/KatanaData")]
public class KatanaData : ScriptableObject
{
    public string katanaName;
    public Rarity rarity;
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
    Legendary
}
