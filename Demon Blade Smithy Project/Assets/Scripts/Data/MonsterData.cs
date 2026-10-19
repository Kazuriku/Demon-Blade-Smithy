using UnityEngine;

[CreateAssetMenu(fileName = "New Monster Data", menuName = "YodoSmithy/Data/MonsterData")]
public class MonsterData : ScriptableObject
{
    public string monsterName;
    public float maxHP;
    public float attackPower;
    public float attackSpeed;
    
    // Rewards
    public int dropGold;
    public int dropOres;
    public int dropFragments;
    
    public Sprite artwork;
}
