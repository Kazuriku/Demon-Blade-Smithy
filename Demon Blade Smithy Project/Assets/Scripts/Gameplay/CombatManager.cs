using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CombatManager : MonoBehaviour
{
    public static CombatManager Instance { get; private set; }

    [Header("Character Stats")]
    public float characterMaxHP = 100f;
    public float currentHP;
    
    [Header("Stage Settings")]
    public System.Collections.Generic.List<StageData> allStages = new System.Collections.Generic.List<StageData>();
    public int currentKillsInStage = 0;
    public bool isBossFight = false;
    
    [Header("Combat Settings")]
    public float baseAttackSpeed = 1f; // Attacks per second
    public MonsterData currentMonsterData;
    public float monsterCurrentHP;

    private Coroutine combatCoroutine;
    private Coroutine restCoroutine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        currentHP = characterMaxHP;
        // Do not auto-spawn monster on Start since we are on Title Screen.
    }

    public void StartCombat()
    {
        currentHP = characterMaxHP;
        currentKillsInStage = 0;
        isBossFight = false;
        SpawnNextMonster();
    }

    public void SpawnNextMonster()
    {
        if (allStages.Count == 0)
        {
            Debug.LogError("No stages assigned to CombatManager!");
            return;
        }

        int currentStageIdx = DataManager.Instance.CurrentData.currentStage;
        if (currentStageIdx >= allStages.Count)
        {
            Debug.Log("GAME BEATEN! Final Boss Defeated!");
            if (EndingUIManager.Instance != null)
            {
                EndingUIManager.Instance.ShowEnding();
            }
            return;
        }

        StageData stage = allStages[currentStageIdx];
        
        if (currentKillsInStage >= stage.killsRequiredForBoss)
        {
            currentMonsterData = stage.bossMonster;
            isBossFight = true;
            Debug.Log($"BOSS APPEARED: {currentMonsterData.monsterName}");
        }
        else
        {
            currentMonsterData = stage.normalMonster;
            isBossFight = false;
        }

        if (currentMonsterData != null)
        {
            monsterCurrentHP = currentMonsterData.maxHP;
            Debug.Log($"Spawned {currentMonsterData.monsterName}");
            
            if (combatCoroutine != null) StopCoroutine(combatCoroutine);
            combatCoroutine = StartCoroutine(CombatLoop());
        }
    }

    private IEnumerator CombatLoop()
    {
        while (currentHP > 0 && monsterCurrentHP > 0)
        {
            // Calculate delay based on attack speed and weapon modifier
            float attackDelay = 1f / baseAttackSpeed;
            if (InventoryManager.Instance != null && InventoryManager.Instance.equippedKatana != null && InventoryManager.Instance.equippedKatana.data != null)
            {
                attackDelay /= InventoryManager.Instance.equippedKatana.data.attackSpeedModifier;
            }
            
            yield return new WaitForSeconds(attackDelay);

            // Character attacks monster
            float damage = 10f; // Base damage
            
            if (UpgradeManager.Instance != null)
            {
                damage += UpgradeManager.Instance.GetCharacterBonus();
            }

            if (InventoryManager.Instance != null && InventoryManager.Instance.equippedKatana != null && InventoryManager.Instance.equippedKatana.data != null)
            {
                damage += InventoryManager.Instance.equippedKatana.data.baseAttack;
            }
            
            if (CharacterVisuals.Instance != null)
            {
                CharacterVisuals.Instance.PlayAttackAnimation();
            }

            // --- NEW: Trigger Visual Effects ---
            if (EffectManager.Instance != null)
            {
                // Position of the monster (approximate center of CombatView)
                Vector2 monsterPos = new Vector2(0, -100); 
                Transform monsterPlaceholder = GameObject.Find("MonsterPlaceholder")?.transform;
                if (monsterPlaceholder != null)
                {
                    monsterPos = monsterPlaceholder.GetComponent<RectTransform>().anchoredPosition;
                    Image monsterImg = monsterPlaceholder.GetComponent<Image>();
                    if (monsterImg != null)
                    {
                        EffectManager.Instance.TriggerHitFlash(monsterImg);
                    }
                }

                EffectManager.Instance.SpawnSlashEffect(monsterPos);
                EffectManager.Instance.SpawnDamageText(damage, monsterPos);
                EffectManager.Instance.TriggerScreenShake(6f, 0.12f);
            }
            // -----------------------------------

            monsterCurrentHP -= damage;
            Debug.Log($"Attacked monster for {damage} damage. Monster HP: {monsterCurrentHP}");

            if (monsterCurrentHP <= 0)
            {
                OnMonsterDefeated();
                break;
            }

            // Monster attacks character (simplified)
            currentHP -= currentMonsterData.attackPower;
            Debug.Log($"Monster attacked character. Character HP: {currentHP}");

            if (currentHP <= 0)
            {
                OnCharacterDefeated();
                break;
            }
        }
    }

    private void OnMonsterDefeated()
    {
        Debug.Log("Monster defeated! Loot dropped.");
        ResourceManager.Instance.Gold += currentMonsterData.dropGold;
        ResourceManager.Instance.Ores += currentMonsterData.dropOres;
        ResourceManager.Instance.Fragments += currentMonsterData.dropFragments;
        
        if (isBossFight)
        {
            DataManager.Instance.CurrentData.currentStage++;
            currentKillsInStage = 0;
            isBossFight = false;
            Debug.Log($"Stage Cleared! Advancing to Stage {DataManager.Instance.CurrentData.currentStage}");
            DataManager.Instance.SaveGame(); // Save progress!
        }
        else
        {
            currentKillsInStage++;
        }

        SpawnNextMonster();
    }

    private void OnCharacterDefeated()
    {
        Debug.Log("Character defeated! Entering Rest State...");
        GameManager.Instance.ChangeState(GameManager.GameState.Rest);
        
        if (restCoroutine != null) StopCoroutine(restCoroutine);
        restCoroutine = StartCoroutine(RestLoop());
    }

    private IEnumerator RestLoop()
    {
        // Recover HP over time
        while (currentHP < characterMaxHP)
        {
            currentHP += (characterMaxHP * 0.1f); // 10% per second
            if (currentHP > characterMaxHP) currentHP = characterMaxHP;
            Debug.Log($"Resting... HP: {currentHP}");
            yield return new WaitForSeconds(1f);
        }

        Debug.Log("Fully recovered! Resuming combat.");
        GameManager.Instance.ChangeState(GameManager.GameState.Combat);
        SpawnNextMonster();
    }
}
