#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class StageBuilderEditor : Editor
{
    [MenuItem("YodoSmithy/Setup Stage System")]
    public static void SetupStages()
    {
        // 1. Create Stage UI Text
        GameObject mainGameCanvas = GameObject.Find("MainGameCanvas");
        if (mainGameCanvas == null)
        {
            // Fallback for older names
            mainGameCanvas = GameObject.Find("Canvas");
        }
        
        GameObject combatView = null;
        if (mainGameCanvas != null)
        {
            Transform view = mainGameCanvas.transform.Find("CombatView");
            if (view != null) combatView = view.gameObject;
        }

        if (combatView != null)
        {
            Transform stageTxtTrans = combatView.transform.Find("StageText");
            TextMeshProUGUI stageTmp = null;
            if (stageTxtTrans == null)
            {
                GameObject stageObj = new GameObject("StageText");
                stageObj.transform.SetParent(combatView.transform, false);
                RectTransform rect = stageObj.AddComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 0.8f);
                rect.anchorMax = new Vector2(1f, 1f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                stageTmp = stageObj.AddComponent<TextMeshProUGUI>();
                stageTmp.alignment = TextAlignmentOptions.Right;
                stageTmp.fontSize = 32;
                stageTmp.color = Color.white;
                stageTmp.fontStyle = FontStyles.Bold;
            }
            else
            {
                stageTmp = stageTxtTrans.GetComponent<TextMeshProUGUI>();
            }

            UIManager uiManager = Object.FindFirstObjectByType<UIManager>(FindObjectsInactive.Include);
            if (uiManager != null)
            {
                uiManager.stageText = stageTmp;
                EditorUtility.SetDirty(uiManager);
            }
        }
        else
        {
            Debug.LogError("CombatView not found! Stage Text could not be created.");
        }

        // 2. Generate 50 Stages and Monsters
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects/Stages"))
        {
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Stages");
        }
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects/Monsters"))
        {
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Monsters");
        }

        List<StageData> generatedStages = new List<StageData>();

        for (int i = 0; i < 50; i++)
        {
            int stageNum = i + 1;
            
            // Create Normal Monster for stage
            MonsterData normalMob = CreateMonster($"Stage{stageNum}_Normal", $"Mob {stageNum}", 
                Mathf.RoundToInt(50 * Mathf.Pow(1.35f, i)), // 1.35x HP
                Mathf.RoundToInt(5 * Mathf.Pow(1.25f, i)), // Attack
                Mathf.RoundToInt(10 * Mathf.Pow(1.3f, i)), // Gold
                Mathf.RoundToInt(5 * Mathf.Pow(1.3f, i)) // Ores
            );

            // Create Boss Monster for stage
            MonsterData bossMob = CreateMonster($"Stage{stageNum}_Boss", $"BOSS {stageNum}", 
                Mathf.RoundToInt(250 * Mathf.Pow(1.35f, i)), // 1.35x HP for boss
                Mathf.RoundToInt(15 * Mathf.Pow(1.25f, i)), // Attack
                Mathf.RoundToInt(100 * Mathf.Pow(1.3f, i)), // Boss Gold
                Mathf.RoundToInt(50 * Mathf.Pow(1.3f, i)) // Boss Ores
            );

            // Create Stage Data
            StageData stage = ScriptableObject.CreateInstance<StageData>();
            stage.stageNumber = stageNum;
            stage.stageName = $"Chapter {(i / 10) + 1} - Stage {stageNum}";
            stage.normalMonster = normalMob;
            stage.bossMonster = bossMob;
            stage.killsRequiredForBoss = 10;

            string path = $"Assets/ScriptableObjects/Stages/Stage_{stageNum}.asset";
            AssetDatabase.CreateAsset(stage, path);
            generatedStages.Add(stage);
        }

        AssetDatabase.SaveAssets();

        // 3. Assign to CombatManager
        CombatManager combatManager = Object.FindFirstObjectByType<CombatManager>(FindObjectsInactive.Include);
        if (combatManager != null)
        {
            combatManager.allStages = generatedStages;
            EditorUtility.SetDirty(combatManager);
            Debug.Log("Generated 50 Stages and assigned to CombatManager!");
        }
    }

    private static MonsterData CreateMonster(string fileName, string name, int hp, int atk, int gold, int ores)
    {
        string path = $"Assets/ScriptableObjects/Monsters/{fileName}.asset";
        MonsterData mob = AssetDatabase.LoadAssetAtPath<MonsterData>(path);
        if (mob == null)
        {
            mob = ScriptableObject.CreateInstance<MonsterData>();
            AssetDatabase.CreateAsset(mob, path);
        }
        mob.monsterName = name;
        mob.maxHP = hp;
        mob.attackPower = atk;
        mob.dropGold = gold;
        mob.dropOres = ores;
        mob.dropFragments = 0;
        EditorUtility.SetDirty(mob);
        return mob;
    }
}
#endif
