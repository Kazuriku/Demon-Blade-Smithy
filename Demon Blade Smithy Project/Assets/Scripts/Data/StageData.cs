using UnityEngine;

[CreateAssetMenu(fileName = "New StageData", menuName = "YodoSmithy/Stage Data")]
public class StageData : ScriptableObject
{
    public int stageNumber;
    public string stageName;
    
    public MonsterData normalMonster;
    public MonsterData bossMonster;
    
    public int killsRequiredForBoss = 10;
}
