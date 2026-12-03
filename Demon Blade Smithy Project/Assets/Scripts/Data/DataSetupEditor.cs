#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class DataSetupEditor
{
    [MenuItem("YodoSmithy/Generate Default Data")]
    public static void GenerateData()
    {
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects/Katanas"))
        {
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Katanas");
        }

        List<KatanaData> katanas = new List<KatanaData>();

        // 1. Normal Tier (일반: Chapter 1, Furnace Lv.0~4)
        katanas.Add(CreateKatana("Katana_01_Bokken",     "수련용 목도 (Training Bokken)",     Rarity.Normal,    1, 0, 10f,      1.00f));
        katanas.Add(CreateKatana("Katana_02_Rusty",      "녹슨 철검 (Rusty Katana)",          Rarity.Normal,    1, 1, 18f,      1.02f));
        katanas.Add(CreateKatana("Katana_03_Apprentice", "수습생의 타도 (Apprentice Blade)",   Rarity.Normal,    1, 2, 30f,      1.05f));
        katanas.Add(CreateKatana("Katana_04_Ashigaru",   "아시가루 야태도 (Ashigaru Nodachi)", Rarity.Normal,    1, 4, 48f,      0.98f));

        // 2. Advanced Tier (고급: Chapter 1~2, Furnace Lv.3~9)
        katanas.Add(CreateKatana("Katana_05_FoldedSteel","백련강 카타나 (Folded Steel)",      Rarity.Advanced,  1, 3, 80f,      1.08f));
        katanas.Add(CreateKatana("Katana_06_Windcutter", "질풍의 와키자시 (Windcutter)",      Rarity.Advanced,  1, 5, 130f,     1.18f));
        katanas.Add(CreateKatana("Katana_07_ColdIron",   "한철 대태도 (Cold Iron Odachi)",    Rarity.Advanced,  1, 7, 210f,     1.05f));
        katanas.Add(CreateKatana("Katana_08_Masterwork", "명공의 타도 (Masterwork Tachi)",    Rarity.Advanced,  2, 9, 340f,     1.12f));

        // 3. Rare Tier (희귀: Chapter 2, Furnace Lv.8~17)
        katanas.Add(CreateKatana("Katana_09_CrimsonLotus","홍련도 (Crimson Lotus)",           Rarity.Rare,      2, 8,  550f,    1.15f));
        katanas.Add(CreateKatana("Katana_10_Thunderclap", "뇌명의 태도 (Thunderclap Tachi)",  Rarity.Rare,      2, 11, 900f,    1.25f));
        katanas.Add(CreateKatana("Katana_11_GhostMist",   "귀안개 카타나 (Ghost Mist)",       Rarity.Rare,      2, 14, 1450f,   1.18f));
        katanas.Add(CreateKatana("Katana_12_Frostflower", "빙결의 설화도 (Frostflower Blade)",Rarity.Rare,      2, 17, 2300f,   1.22f));

        // 4. Epic Tier (영웅: Chapter 3, Furnace Lv.16~25)
        katanas.Add(CreateKatana("Katana_13_Bloodmoon",  "혈월마도 (Bloodmoon Blade)",        Rarity.Epic,      3, 16, 3800f,   1.28f));
        katanas.Add(CreateKatana("Katana_14_Shadowfang", "영아 시라사야 (Shadowfang)",        Rarity.Epic,      3, 19, 6200f,   1.38f));
        katanas.Add(CreateKatana("Katana_15_Obsidian",   "흑요석 참마도 (Obsidian Cleaver)",  Rarity.Epic,      3, 22, 10000f,  1.22f));
        katanas.Add(CreateKatana("Katana_16_Wailing",    "귀곡성 태도 (Wailing Phantom)",     Rarity.Epic,      3, 25, 16000f,  1.32f));

        // 5. Legendary Tier (전설: Chapter 4, Furnace Lv.25~34)
        katanas.Add(CreateKatana("Katana_17_Onikiri",    "오니키리 (Onikiri)",               Rarity.Legendary, 4, 25, 26000f,  1.40f));
        katanas.Add(CreateKatana("Katana_18_Muramasa",   "무라마사의 송곳니 (Muramasa's Fang)",Rarity.Legendary,4, 28, 42000f,  1.50f));
        katanas.Add(CreateKatana("Katana_19_Purgatory",  "업화의 연옥도 (Infernal Purgatory)",Rarity.Legendary, 4, 31, 68000f,  1.38f));
        katanas.Add(CreateKatana("Katana_20_Kusanagi",   "쿠사나기의 환영 (Phantom Kusanagi)",Rarity.Legendary, 4, 34, 110000f, 1.48f));

        // 6. Mythic Tier (신화: Chapter 4~5, Furnace Lv.33~42)
        katanas.Add(CreateKatana("Katana_21_Dojigiri",   "도지기리 야스츠나 (Dojigiri)",      Rarity.Mythic,    4, 33, 175000f, 1.55f));
        katanas.Add(CreateKatana("Katana_22_Eclipse",    "심연의 일식 (Abyssal Eclipse)",     Rarity.Mythic,    4, 36, 280000f, 1.65f));
        katanas.Add(CreateKatana("Katana_23_DragonFang", "재앙룡의 역린도 (Calamity Fang)",   Rarity.Mythic,    5, 39, 450000f, 1.52f));
        katanas.Add(CreateKatana("Katana_24_HeavenSever","천마절도 (Heaven-Severing Blade)",  Rarity.Mythic,    5, 42, 720000f, 1.68f));

        // 7. Yodo Tier (요도: Chapter 5, Furnace Lv.40~48)
        katanas.Add(CreateKatana("Katana_25_SoulEater",   "요도: 혼식 (Yodo: Soul Eater)",    Rarity.Yodo,      5, 40, 1150000f, 1.75f));
        katanas.Add(CreateKatana("Katana_26_BloodWeeping","요도: 피눈물 (Yodo: Blood Weeping)",Rarity.Yodo,     5, 43, 1850000f, 1.88f));
        katanas.Add(CreateKatana("Katana_27_AviciHell",   "요도: 무간지옥 (Yodo: Avici Hell)", Rarity.Yodo,     5, 46, 3000000f, 1.95f));
        katanas.Add(CreateKatana("Katana_28_Kagutsuchi",  "진 요도: 카구츠치 (True Yodo)",    Rarity.Yodo,      5, 48, 5000000f, 2.10f));

        // Update legacy 5 Katana assets
        UpdateLegacyKatana("Katana_Normal",    "수련용 목도 (Training Bokken)", Rarity.Normal,    1, 0,  10f,    1.00f);
        UpdateLegacyKatana("Katana_Advanced",  "백련강 카타나 (Folded Steel)",  Rarity.Advanced,  1, 3,  80f,    1.08f);
        UpdateLegacyKatana("Katana_Rare",      "홍련도 (Crimson Lotus)",        Rarity.Rare,      2, 8,  550f,   1.15f);
        UpdateLegacyKatana("Katana_Epic",      "혈월마도 (Bloodmoon Blade)",    Rarity.Epic,      3, 16, 3800f,  1.28f);
        UpdateLegacyKatana("Katana_Legendary", "오니키리 (Onikiri)",            Rarity.Legendary, 4, 25, 26000f, 1.40f);

        // Assign all 28 Katanas to CraftingManager
        CraftingManager craftingManager = Object.FindFirstObjectByType<CraftingManager>(FindObjectsInactive.Include);
        if (craftingManager != null)
        {
            craftingManager.allKatanaData = katanas;
            EditorUtility.SetDirty(craftingManager);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"Generated {katanas.Count} subdivided Katanas across 7 Rarities (Chapters 1~5) and assigned to CraftingManager!");
    }

    private static KatanaData CreateKatana(string fileName, string name, Rarity rarity, int chapter, int minFurnaceLv, float baseAtk, float spdMod)
    {
        string path = $"Assets/ScriptableObjects/Katanas/{fileName}.asset";
        KatanaData data = AssetDatabase.LoadAssetAtPath<KatanaData>(path);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<KatanaData>();
            AssetDatabase.CreateAsset(data, path);
        }
        data.katanaName = name;
        data.rarity = rarity;
        data.unlockChapter = chapter;
        data.minFurnaceLevel = minFurnaceLv;
        data.baseAttack = baseAtk;
        data.attackSpeedModifier = spdMod;
        EditorUtility.SetDirty(data);
        return data;
    }

    private static void UpdateLegacyKatana(string fileName, string name, Rarity rarity, int chapter, int minFurnaceLv, float baseAtk, float spdMod)
    {
        string path = $"Assets/ScriptableObjects/{fileName}.asset";
        KatanaData data = AssetDatabase.LoadAssetAtPath<KatanaData>(path);
        if (data != null)
        {
            data.katanaName = name;
            data.rarity = rarity;
            data.unlockChapter = chapter;
            data.minFurnaceLevel = minFurnaceLv;
            data.baseAttack = baseAtk;
            data.attackSpeedModifier = spdMod;
            EditorUtility.SetDirty(data);
        }
    }
}
#endif
