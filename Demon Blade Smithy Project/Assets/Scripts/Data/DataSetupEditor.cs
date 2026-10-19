#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class DataSetupEditor
{
    [MenuItem("YodoSmithy/Generate Default Data")]
    public static void GenerateData()
    {
        // 1. Create KatanaData
        CreateKatana("Normal Katana", Rarity.Normal, 5f, 1f);
        CreateKatana("Advanced Katana", Rarity.Advanced, 15f, 1.1f);
        CreateKatana("Rare Katana", Rarity.Rare, 50f, 1.2f);
        CreateKatana("Epic Katana", Rarity.Epic, 150f, 1.5f);
        CreateKatana("Yodo (Legendary)", Rarity.Legendary, 500f, 2.0f);

        // 2. Create MonsterData
        MonsterData slime = ScriptableObject.CreateInstance<MonsterData>();
        slime.monsterName = "Yokai Slime";
        slime.maxHP = 50f;
        slime.attackPower = 5f;
        slime.attackSpeed = 0.5f;
        slime.dropGold = 10;
        slime.dropOres = 5;
        slime.dropFragments = 0;
        AssetDatabase.CreateAsset(slime, "Assets/ScriptableObjects/Monster_Slime.asset");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log("Default Data Generation Complete!");
    }

    private static void CreateKatana(string name, Rarity rarity, float baseAtk, float spdMod)
    {
        KatanaData data = ScriptableObject.CreateInstance<KatanaData>();
        data.katanaName = name;
        data.rarity = rarity;
        data.baseAttack = baseAtk;
        data.attackSpeedModifier = spdMod;
        
        AssetDatabase.CreateAsset(data, $"Assets/ScriptableObjects/Katana_{rarity.ToString()}.asset");
    }
}
#endif
