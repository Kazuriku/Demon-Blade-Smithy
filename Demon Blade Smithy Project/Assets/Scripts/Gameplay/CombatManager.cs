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
    private RectTransform cachedMonsterRect;
    private Image cachedMonsterImage;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public float GetTotalMaxHP()
    {
        return characterMaxHP + (UpgradeManager.Instance != null ? UpgradeManager.Instance.GetCharacterHPBonus() : 0f);
    }

    public void RefreshMaxHP(bool healFull)
    {
        float maxHp = GetTotalMaxHP();
        if (healFull || currentHP > maxHp)
        {
            currentHP = maxHp;
        }
    }

    private void Start()
    {
        currentHP = GetTotalMaxHP();
        // Do not auto-spawn monster on Start since we are on Title Screen.
    }

    private bool hasInitializedHP = false;

    public void ResetHPForNewGame()
    {
        hasInitializedHP = true;
        currentHP = GetTotalMaxHP();
    }

    public void StartCombat()
    {
        if (!hasInitializedHP || currentHP <= 0f)
        {
            currentHP = GetTotalMaxHP();
            hasInitializedHP = true;
        }
        else
        {
            RefreshMaxHP(false);
        }
        currentKillsInStage = 0;
        isBossFight = false;
        SpawnNextMonster();
    }

    public void StopCombat()
    {
        if (combatCoroutine != null)
        {
            StopCoroutine(combatCoroutine);
            combatCoroutine = null;
        }
        if (restCoroutine != null)
        {
            StopCoroutine(restCoroutine);
            restCoroutine = null;
        }
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ChangeState(GameManager.GameState.Combat);
        }
    }

    public bool CanGoPrevStage()
    {
        if (DataManager.Instance == null || DataManager.Instance.CurrentData == null) return false;
        return DataManager.Instance.CurrentData.currentStage > 0;
    }

    public bool CanGoNextStage()
    {
        if (DataManager.Instance == null || DataManager.Instance.CurrentData == null) return false;
        int cur = DataManager.Instance.CurrentData.currentStage;
        int max = Mathf.Max(cur, DataManager.Instance.CurrentData.maxUnlockedStage);
        return cur < max && cur < allStages.Count - 1;
    }

    public void ChangeStage(int delta)
    {
        if (DataManager.Instance == null || DataManager.Instance.CurrentData == null || allStages.Count == 0) return;

        int cur = DataManager.Instance.CurrentData.currentStage;
        int maxAllowed = Mathf.Min(allStages.Count - 1, Mathf.Max(cur, DataManager.Instance.CurrentData.maxUnlockedStage));
        int nextStage = Mathf.Clamp(cur + delta, 0, maxAllowed);
        if (nextStage == cur) return;

        DataManager.Instance.CurrentData.currentStage = nextStage;
        currentKillsInStage = 0;
        isBossFight = false;

        DataManager.Instance.SaveGame();

        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameManager.GameState.Rest)
        {
            // Keep resting; next stage monster will spawn once RestLoop finishes
            return;
        }

        SpawnNextMonster();
    }

    public void ToggleBossChallengeMode()
    {
        if (DataManager.Instance == null || DataManager.Instance.CurrentData == null || allStages.Count == 0) return;

        int stgIdx = Mathf.Clamp(DataManager.Instance.CurrentData.currentStage, 0, allStages.Count - 1);
        StageData stage = allStages[stgIdx];

        if (isBossFight)
        {
            // Give up current boss fight and switch to repeat farming mode without resetting HP
            DataManager.Instance.CurrentData.autoBossChallenge = false;
            isBossFight = false;
            DataManager.Instance.SaveGame();
            EffectManager.Instance?.ShowToastMessage("보스전을 포기하고 반복 사냥(파밍) 모드로 전환합니다.", new Color(0.4f, 0.85f, 1f));
            SpawnNextMonster();
            return;
        }

        bool newMode = !DataManager.Instance.CurrentData.autoBossChallenge;
        DataManager.Instance.CurrentData.autoBossChallenge = newMode;
        DataManager.Instance.SaveGame();

        if (newMode)
        {
            if (currentKillsInStage >= stage.killsRequiredForBoss &&
                (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Rest))
            {
                EffectManager.Instance?.ShowToastMessage("보스 도전을 시작합니다!", new Color(1f, 0.75f, 0.25f));
                SpawnNextMonster();
            }
            else
            {
                EffectManager.Instance?.ShowToastMessage("보스 자동 도전 ON", new Color(1f, 0.85f, 0.3f));
            }
        }
        else
        {
            EffectManager.Instance?.ShowToastMessage("반복 사냥(파밍) 모드 ON", new Color(0.4f, 0.85f, 1f));
        }
    }

    public void SpawnNextMonster()
    {
        if (allStages.Count == 0)
        {
            Debug.LogError("No stages assigned to CombatManager!");
            return;
        }

        int currentStageIdx = DataManager.Instance.CurrentData.currentStage;
        if (DataManager.Instance.CurrentData.maxUnlockedStage < currentStageIdx)
        {
            DataManager.Instance.CurrentData.maxUnlockedStage = currentStageIdx;
        }

        if (currentStageIdx >= allStages.Count)
        {
            Debug.Log("GAME BEATEN! Final Boss Defeated!");
            if (DialogManager.Instance != null && DialogManager.Instance.TryPlayFinalBossDefeated(() =>
            {
                if (EndingUIManager.Instance != null) EndingUIManager.Instance.ShowEnding();
            }))
            {
                return;
            }

            if (EndingUIManager.Instance != null)
            {
                EndingUIManager.Instance.ShowEnding();
            }
            return;
        }

        StageData stage = allStages[currentStageIdx];
        
        if (currentKillsInStage >= stage.killsRequiredForBoss && DataManager.Instance.CurrentData.autoBossChallenge)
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

            if (MonsterVisuals.Instance != null)
            {
                MonsterVisuals.Instance.SetMonster(currentMonsterData, isBossFight);
            }
            
            if (combatCoroutine != null) StopCoroutine(combatCoroutine);

            // Trigger Story Dialog if applicable before starting combat loop
            if (DialogManager.Instance != null)
            {
                if (!isBossFight && currentKillsInStage == 0)
                {
                    if (DialogManager.Instance.TryPlayStageStory(currentStageIdx, BeginCombatLoop))
                    {
                        return;
                    }
                }
                else if (isBossFight && currentStageIdx == allStages.Count - 1)
                {
                    if (DialogManager.Instance.TryPlayFinalBossIntro(BeginCombatLoop))
                    {
                        return;
                    }
                }
            }

            BeginCombatLoop();
        }
    }

    private void BeginCombatLoop()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBGM(isBossFight ? SoundManager.BGMType.Boss : SoundManager.BGMType.Combat);
        }
        if (combatCoroutine != null) StopCoroutine(combatCoroutine);
        combatCoroutine = StartCoroutine(CombatLoop());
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
            float damage = 15f; // Base damage
            
            if (UpgradeManager.Instance != null)
            {
                damage += UpgradeManager.Instance.GetCharacterBonus();
            }

            if (InventoryManager.Instance != null && InventoryManager.Instance.equippedKatana != null && InventoryManager.Instance.equippedKatana.data != null)
            {
                damage += InventoryManager.Instance.equippedKatana.data.baseAttack;
            }

            if (UpgradeManager.Instance != null)
            {
                damage = Mathf.Round(damage * UpgradeManager.Instance.GetSoulMultiplier());
            }
            
            if (CharacterVisuals.Instance != null)
            {
                CharacterVisuals.Instance.PlayAttackAnimation(Mathf.Min(0.45f, attackDelay * 0.55f));
            }

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySwordSlash();
            }

            // --- NEW: Trigger Visual Effects ---
            if (EffectManager.Instance != null)
            {
                // Position of the monster (approximate center of CombatView)
                Vector2 monsterPos = new Vector2(0, -100);
                if (cachedMonsterRect == null)
                {
                    GameObject monsterPlaceholderObj = GameObject.Find("MonsterPlaceholder");
                    if (monsterPlaceholderObj != null)
                    {
                        cachedMonsterRect = monsterPlaceholderObj.GetComponent<RectTransform>();
                        cachedMonsterImage = monsterPlaceholderObj.GetComponent<Image>();
                    }
                }
                if (cachedMonsterRect != null)
                {
                    monsterPos = cachedMonsterRect.anchoredPosition;
                    if (cachedMonsterImage != null)
                    {
                        EffectManager.Instance.TriggerHitFlash(cachedMonsterImage);
                    }
                }

                EffectManager.Instance.SpawnSlashEffect(monsterPos);
                EffectManager.Instance.SpawnDamageText(damage, monsterPos);
                EffectManager.Instance.TriggerScreenShake(6f, 0.12f);
            }
            // -----------------------------------

            monsterCurrentHP = Mathf.Max(0f, monsterCurrentHP - damage);

            if (monsterCurrentHP <= 0f)
            {
                yield return new WaitForSeconds(0.5f);
                OnMonsterDefeated();
                break;
            }

            // Monster attacks character (simplified)
            currentHP = Mathf.Max(0f, currentHP - currentMonsterData.attackPower);

            if (currentHP <= 0f)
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
            if (DataManager.Instance.CurrentData.maxUnlockedStage < DataManager.Instance.CurrentData.currentStage)
            {
                DataManager.Instance.CurrentData.maxUnlockedStage = DataManager.Instance.CurrentData.currentStage;
            }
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
        if (currentMonsterData != null && ResourceManager.Instance != null)
        {
            int halfGold = currentMonsterData.dropGold > 0 ? Mathf.Max(1, currentMonsterData.dropGold / 2) : 0;
            int halfOres = currentMonsterData.dropOres > 0 ? Mathf.Max(1, currentMonsterData.dropOres / 2) : 0;
            int halfFrags = currentMonsterData.dropFragments / 2;

            ResourceManager.Instance.Gold += halfGold;
            ResourceManager.Instance.Ores += halfOres;
            ResourceManager.Instance.Fragments += halfFrags;
            Debug.Log($"Character defeated! Granted half rewards: +{halfGold} Gold, +{halfOres} Ores, +{halfFrags} Frags. Entering Rest State...");
        }
        else
        {
            Debug.Log("Character defeated! Entering Rest State...");
        }

        if (isBossFight)
        {
            // Switch to repeat farming mode on boss defeat so player can safely farm and tap Boss Challenge when ready
            DataManager.Instance.CurrentData.autoBossChallenge = false;
            DataManager.Instance.SaveGame();
            EffectManager.Instance?.ShowToastMessage("보스전 패배: 반복 사냥(파밍) 모드로 전환됩니다.", new Color(1f, 0.55f, 0.35f));
        }
        else
        {
            currentKillsInStage = 0;
        }

        isBossFight = false;
        GameManager.Instance.ChangeState(GameManager.GameState.Rest);
        
        if (restCoroutine != null) StopCoroutine(restCoroutine);
        restCoroutine = StartCoroutine(RestLoop());
    }

    private IEnumerator RestLoop()
    {
        // Recover HP over time
        float maxHp = GetTotalMaxHP();
        while (currentHP < maxHp)
        {
            maxHp = GetTotalMaxHP();
            currentHP += (maxHp * 0.2f); // 20% per second (5s recovery)
            if (currentHP > maxHp) currentHP = maxHp;
            Debug.Log($"Resting... HP: {currentHP}/{maxHp}");
            yield return new WaitForSeconds(1f);
        }

        Debug.Log("Fully recovered! Resuming combat.");
        GameManager.Instance.ChangeState(GameManager.GameState.Combat);
        SpawnNextMonster();
    }
}
