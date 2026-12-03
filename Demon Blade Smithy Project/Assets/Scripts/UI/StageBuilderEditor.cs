#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;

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
            Sprite squareBtnSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI_DarkOriental/SquareButton_DarkIron.png");
            Sprite longBtnSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI_DarkOriental/Button_CrimsonGold.png");
            Sprite bannerBgSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI_DarkOriental/Panel_ObsidianGold.png");

            // Adjust MonsterHPBar slightly so stage navigation bar fits cleanly between MonsterHPBar and ResourceArea
            Transform monsterHpBarTrans = combatView.transform.Find("MonsterHPBar");
            if (monsterHpBarTrans != null)
            {
                RectTransform mHpRect = monsterHpBarTrans.GetComponent<RectTransform>();
                if (mHpRect != null)
                {
                    mHpRect.anchorMin = new Vector2(0.10f, 0.58f);
                    mHpRect.anchorMax = new Vector2(0.90f, 0.69f);
                    mHpRect.offsetMin = Vector2.zero;
                    mHpRect.offsetMax = Vector2.zero;
                    mHpRect.anchoredPosition = Vector2.zero;
                }
            }

            // Stage Banner Background behind StageText
            Transform stageBannerTrans = combatView.transform.Find("StageBannerBg");
            if (stageBannerTrans == null)
            {
                GameObject bannerObj = new GameObject("StageBannerBg", typeof(RectTransform));
                bannerObj.transform.SetParent(combatView.transform, false);
                stageBannerTrans = bannerObj.transform;
            }
            RectTransform sbRect = stageBannerTrans.GetComponent<RectTransform>();
            sbRect.anchorMin = new Vector2(0.145f, 0.705f);
            sbRect.anchorMax = new Vector2(0.555f, 0.80f);
            sbRect.offsetMin = Vector2.zero;
            sbRect.offsetMax = Vector2.zero;
            Image sbImg = stageBannerTrans.GetComponent<Image>();
            if (sbImg == null) sbImg = stageBannerTrans.gameObject.AddComponent<Image>();
            if (bannerBgSprite != null)
            {
                sbImg.sprite = bannerBgSprite;
                sbImg.type = Image.Type.Sliced;
                sbImg.color = new Color(1f, 1f, 1f, 0.88f);
            }
            else
            {
                sbImg.color = new Color(0.08f, 0.08f, 0.12f, 0.82f);
            }
            sbImg.raycastTarget = false;

            // StageText
            Transform stageTxtTrans = combatView.transform.Find("StageText");
            TextMeshProUGUI stageTmp = null;
            if (stageTxtTrans == null)
            {
                GameObject stageObj = new GameObject("StageText", typeof(RectTransform));
                stageObj.transform.SetParent(combatView.transform, false);
                stageTxtTrans = stageObj.transform;
                stageTmp = stageObj.AddComponent<TextMeshProUGUI>();
            }
            else
            {
                stageTmp = stageTxtTrans.GetComponent<TextMeshProUGUI>();
            }
            stageTxtTrans.SetAsLastSibling();
            RectTransform stRect = stageTxtTrans.GetComponent<RectTransform>();
            stRect.anchorMin = new Vector2(0.15f, 0.705f);
            stRect.anchorMax = new Vector2(0.55f, 0.80f);
            stRect.offsetMin = Vector2.zero;
            stRect.offsetMax = Vector2.zero;
            stageTmp.alignment = TextAlignmentOptions.Center;
            stageTmp.fontSize = 26;
            stageTmp.color = new Color(1f, 0.95f, 0.82f, 1f);
            stageTmp.fontStyle = FontStyles.Bold;
            stageTmp.textWrappingMode = TextWrappingModes.NoWrap;
            stageTmp.text = "Stage 1 (0/8)";

            // PrevStageButton (◀)
            Button prevBtn = CreateOrUpdateStageButton(
                combatView.transform,
                "PrevStageButton",
                "◀",
                new Vector2(0.04f, 0.705f),
                new Vector2(0.135f, 0.80f),
                squareBtnSprite,
                28,
                out _
            );

            // NextStageButton (▶)
            Button nextBtn = CreateOrUpdateStageButton(
                combatView.transform,
                "NextStageButton",
                "▶",
                new Vector2(0.565f, 0.705f),
                new Vector2(0.66f, 0.80f),
                squareBtnSprite,
                28,
                out _
            );

            // BossModeButton
            Button bossModeBtn = CreateOrUpdateStageButton(
                combatView.transform,
                "BossModeButton",
                "<color=#FFE066>보스 자동 ON</color>",
                new Vector2(0.675f, 0.705f),
                new Vector2(0.96f, 0.80f),
                longBtnSprite,
                22,
                out TextMeshProUGUI bossModeTmp
            );

            UIManager uiManager = Object.FindFirstObjectByType<UIManager>(FindObjectsInactive.Include);
            if (uiManager != null)
            {
                uiManager.stageText = stageTmp;
                uiManager.prevStageButton = prevBtn;
                uiManager.nextStageButton = nextBtn;
                uiManager.bossModeButton = bossModeBtn;
                uiManager.bossModeButtonText = bossModeTmp;

                // Setup PlayerHPBar in MainView
                Transform mainView = mainGameCanvas.transform.Find("MainView");
                if (mainView != null && monsterHpBarTrans != null)
                {
                    Transform playerHpBarTrans = mainView.Find("PlayerHPBar");
                    if (playerHpBarTrans == null)
                    {
                        GameObject clone = Object.Instantiate(monsterHpBarTrans.gameObject, mainView, false);
                        clone.name = "PlayerHPBar";
                        playerHpBarTrans = clone.transform;
                    }

                    RectTransform pRect = playerHpBarTrans.GetComponent<RectTransform>();
                    pRect.anchorMin = new Vector2(0.10f, 0.82f);
                    pRect.anchorMax = new Vector2(0.90f, 0.94f);
                    pRect.offsetMin = Vector2.zero;
                    pRect.offsetMax = Vector2.zero;
                    pRect.anchoredPosition = Vector2.zero;

                    Transform fillTrans = playerHpBarTrans.Find("Fill Area/Fill");
                    if (fillTrans != null)
                    {
                        Image fillImg = fillTrans.GetComponent<Image>();
                        if (fillImg != null) fillImg.color = new Color(0.18f, 0.78f, 0.32f, 1f);
                    }

                    uiManager.playerHpSlider = playerHpBarTrans.GetComponent<Slider>();
                    Transform pTxtTrans = playerHpBarTrans.Find("HPText");
                    if (pTxtTrans != null)
                    {
                        uiManager.playerHpText = pTxtTrans.GetComponent<TextMeshProUGUI>();
                        if (uiManager.playerHpText != null)
                        {
                            uiManager.playerHpText.text = "츠무미 HP: 100 / 100";
                        }
                    }
                }

                EditorUtility.SetDirty(uiManager);
            }
        }
        else
        {
            Debug.LogError("CombatView not found! Stage Text could not be created.");
        }

        // 2. Load Monster Sprites
        // Boss Monsters: Boss_Monster6~16 (44) + Monster_Sprite_Sheet4 (6) + Boss_Final_Kurogane (Stage 50 Final Boss)
        List<Sprite> bossPool = new List<Sprite>();
        for (int bIdx = 6; bIdx <= 16; bIdx++)
        {
            string bPath = $"Assets/Sprites/Boss_Monster{bIdx}.png";
            var bSprites = AssetDatabase.LoadAllAssetsAtPath(bPath)
                .OfType<Sprite>()
                .OrderBy(s => s.rect.x)
                .ToList();
            bossPool.AddRange(bSprites);
        }
        var sheet4Bosses = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/Monster_Sprite_Sheet4.png")
            .OfType<Sprite>()
            .OrderByDescending(s => s.rect.y)
            .ThenBy(s => s.rect.x)
            .ToList();
        bossPool.AddRange(sheet4Bosses);

        Sprite finalBossKurogane = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Boss_Final_Kurogane.png");

        // Normal Monsters: Monster_Sprite_Sheet6~11 (24 distinct mini yokai)
        var sheet6Dict = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/Monster_Sprite_Sheet6.png")
            .OfType<Sprite>().ToDictionary(s => s.name, s => s);
        var sheet7Dict = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/Monster_Sprite_Sheet7.png")
            .OfType<Sprite>().ToDictionary(s => s.name, s => s);
        var sheet8Sprites = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/Monster_Sprite_Sheet8.png")
            .OfType<Sprite>().OrderBy(s => s.rect.x).ToList();
        var sheet9Sprites = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/Monster_Sprite_Sheet9.png")
            .OfType<Sprite>().OrderBy(s => s.rect.x).ToList();
        var sheet10Sprites = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/Monster_Sprite_Sheet10.png")
            .OfType<Sprite>().OrderBy(s => s.rect.x).ToList();
        var sheet11Sprites = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/Monster_Sprite_Sheet11.png")
            .OfType<Sprite>().OrderBy(s => s.rect.x).ToList();

        List<Sprite> normalPool = new List<Sprite>();
        string[] sheet6BaseKeys = { "Monster_Sprite_Sheet6_0", "Monster_Sprite_Sheet6_6", "Monster_Sprite_Sheet6_12", "Monster_Sprite_Sheet6_18" };
        foreach (string k in sheet6BaseKeys)
        {
            if (sheet6Dict.TryGetValue(k, out Sprite s)) normalPool.Add(s);
        }

        string[] sheet7BaseKeys = { "Monster_Sprite_Sheet7_0", "Monster_Sprite_Sheet7_6", "Monster_Sprite_Sheet7_12", "Monster_Sprite_Sheet7_18" };
        foreach (string k in sheet7BaseKeys)
        {
            if (sheet7Dict.TryGetValue(k, out Sprite s)) normalPool.Add(s);
        }

        normalPool.AddRange(sheet8Sprites);
        normalPool.AddRange(sheet9Sprites);
        normalPool.AddRange(sheet10Sprites);
        normalPool.AddRange(sheet11Sprites);

        // 3. Setup MonsterVisuals on MonsterPlaceholder (Static, No Animation)
        GameObject monsterObj = GameObject.Find("MonsterPlaceholder");
        if (monsterObj != null)
        {
            MonsterVisuals mv = monsterObj.GetComponent<MonsterVisuals>();
            if (mv == null) mv = monsterObj.AddComponent<MonsterVisuals>();
            mv.monsterRect = monsterObj.GetComponent<RectTransform>();
            mv.monsterImage = monsterObj.GetComponent<Image>();
            if (mv.monsterImage != null)
            {
                mv.monsterImage.color = Color.white;
                mv.monsterImage.preserveAspect = true;
                if (normalPool.Count > 0) mv.monsterImage.sprite = normalPool[0];
            }
            EditorUtility.SetDirty(mv);
        }

        // 4. Generate 50 Stages and Monsters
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
            
            Sprite normalSprite = normalPool.Count > 0 ? normalPool[i % normalPool.Count] : null;
            Sprite bossSprite = (stageNum == 50 && finalBossKurogane != null)
                ? finalBossKurogane
                : (bossPool.Count > 0 ? bossPool[i % bossPool.Count] : normalSprite);

            string normalName = $"요괴 (Yokai) {stageNum}";
            string bossName = stageNum == 50 ? "흑철의 대요괴 쿠로가네" : $"보스 요괴 (BOSS) {stageNum}";

            int chapter = (i / 10) + 1;
            int[] chapterKillsReq = { 8, 10, 12, 15, 18 };

            // Create Normal Monster for stage (2x HP applied: 120 * 1.26^i)
            MonsterData normalMob = CreateMonster($"Stage{stageNum}_Normal", normalName, 
                Mathf.RoundToInt(120f * Mathf.Pow(1.26f, i)), // 2x HP
                Mathf.RoundToInt(5f * Mathf.Pow(1.20f, i)),   // Attack curve
                Mathf.RoundToInt(15f * Mathf.Pow(1.24f, i)),  // Gold drop
                8 + (i * 3),                                  // Ores drop
                0,
                normalSprite
            );

            // Create Boss Monster for stage (Stage 50 Final Boss Kurogane has dedicated climactic scaling)
            int bossFrags = 10 + ((i / 2) * 5);
            int bossHp = stageNum == 50 ? 450000000 : Mathf.RoundToInt(720f * Mathf.Pow(1.26f, i));
            int bossAtk = stageNum == 50 ? 140000 : Mathf.RoundToInt(12f * Mathf.Pow(1.20f, i));
            MonsterData bossMob = CreateMonster($"Stage{stageNum}_Boss", bossName, 
                bossHp,
                bossAtk,
                Mathf.RoundToInt(120f * Mathf.Pow(1.24f, i)), // Boss Gold
                40 + (i * 15),                                // Boss Ores
                bossFrags,                                    // Boss Fragments drop
                bossSprite
            );

            // Create or Update Stage Data
            string path = $"Assets/ScriptableObjects/Stages/Stage_{stageNum}.asset";
            StageData stage = AssetDatabase.LoadAssetAtPath<StageData>(path);
            if (stage == null)
            {
                stage = ScriptableObject.CreateInstance<StageData>();
                AssetDatabase.CreateAsset(stage, path);
            }
            stage.stageNumber = stageNum;
            stage.stageName = $"Chapter {chapter} - Stage {stageNum}";
            stage.normalMonster = normalMob;
            stage.bossMonster = bossMob;
            stage.killsRequiredForBoss = chapterKillsReq[Mathf.Clamp(chapter - 1, 0, 4)];
            EditorUtility.SetDirty(stage);
            generatedStages.Add(stage);
        }

        AssetDatabase.SaveAssets();

        // 5. Assign to CombatManager
        CombatManager combatManager = Object.FindFirstObjectByType<CombatManager>(FindObjectsInactive.Include);
        if (combatManager != null)
        {
            combatManager.allStages = generatedStages;
            EditorUtility.SetDirty(combatManager);
            Debug.Log("Generated 50 Rebalanced Stages with Monster Sprites and assigned to CombatManager!");
        }
    }

    private static MonsterData CreateMonster(string fileName, string name, int hp, int atk, int gold, int ores, int frags, Sprite artwork)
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
        mob.dropFragments = frags;
        mob.artwork = artwork;
        EditorUtility.SetDirty(mob);
        return mob;
    }

    private static Button CreateOrUpdateStageButton(
        Transform parent,
        string name,
        string label,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Sprite bgSprite,
        int fontSize,
        out TextMeshProUGUI tmpOut)
    {
        Transform btnTrans = parent.Find(name);
        GameObject btnObj;
        if (btnTrans == null)
        {
            btnObj = new GameObject(name, typeof(RectTransform));
            btnObj.transform.SetParent(parent, false);
        }
        else
        {
            btnObj = btnTrans.gameObject;
        }
        btnObj.transform.SetAsLastSibling();

        RectTransform rect = btnObj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image img = btnObj.GetComponent<Image>();
        if (img == null) img = btnObj.AddComponent<Image>();
        if (bgSprite != null)
        {
            img.sprite = bgSprite;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
        }
        else
        {
            img.color = new Color(0.22f, 0.28f, 0.42f, 0.95f);
        }

        Button btn = btnObj.GetComponent<Button>();
        if (btn == null) btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = img;

        Transform txtTrans = btnObj.transform.Find("Text");
        GameObject txtObj;
        if (txtTrans == null)
        {
            txtObj = new GameObject("Text", typeof(RectTransform));
            txtObj.transform.SetParent(btnObj.transform, false);
        }
        else
        {
            txtObj = txtTrans.gameObject;
        }

        RectTransform txtRect = txtObj.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;

        tmpOut = txtObj.GetComponent<TextMeshProUGUI>();
        if (tmpOut == null) tmpOut = txtObj.AddComponent<TextMeshProUGUI>();
        tmpOut.text = label;
        tmpOut.fontSize = fontSize;
        tmpOut.fontStyle = FontStyles.Bold;
        tmpOut.alignment = TextAlignmentOptions.Center;
        tmpOut.color = Color.white;
        tmpOut.textWrappingMode = TextWrappingModes.NoWrap;
        tmpOut.raycastTarget = false;

        return btn;
    }
}
#endif
