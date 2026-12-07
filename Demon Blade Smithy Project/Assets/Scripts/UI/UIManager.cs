using UnityEngine;
using UnityEngine.UI;
using TMPro; // Assuming TextMeshPro is used, fallback to standard UI if not

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Top View (Combat)")]
    public Slider monsterHpSlider;
    public TextMeshProUGUI monsterHpText;
    public TextMeshProUGUI stageText;
    public Button prevStageButton;
    public Button nextStageButton;
    public Button bossModeButton;
    public TextMeshProUGUI bossModeButtonText;
    public TextMeshProUGUI restText;
    
    [Header("Mid View (Main)")]
    public Slider playerHpSlider;
    public TextMeshProUGUI playerHpText;
    public TextMeshProUGUI equippedKatanaText;
    public Image equippedKatanaFrameImage;
    public Image equippedKatanaIconImage;
    
    [Header("Bottom View (Interaction)")]
    public GameObject craftingPanel;
    public GameObject equipmentPanel;
    public GameObject growthPanel;
    public TextMeshProUGUI forgeButtonText;
    public TextMeshProUGUI craftingInfoText;
    private Button forgeButton;
    private Button forge10Button;
    private TextMeshProUGUI forge10ButtonText;
    private Image craftPreviewFrameImage;
    private Image craftPreviewIconImage;
    private TextMeshProUGUI craftPreviewText;
    private GameObject equipTabBadge;
    private Button craftTabButton;
    private Button equipTabButton;
    private Button growthTabButton;

    // Dirty-check caches to avoid per-frame string allocations (GC) in Update()
    private int cachedPlayerCurHp = -1;
    private int cachedPlayerMaxHp = -1;
    private int cachedMonsterCurHp = -1;
    private int cachedMonsterMaxHp = -1;
    private string cachedMonsterName = null;
    private bool cachedMonsterIsBoss = false;
    private int cachedStageNum = -1;
    private int cachedShownKills = -1;
    private int cachedReqKills = -1;
    private int cachedBossModeState = -1;
    private string cachedEquippedId = "__INIT__";
    private int cachedOreCost = -1;
    private int cachedGoldCost = -1;
    private int cachedMaxBatch = -1;
    private int cachedChapter = -1;
    private int cachedFurnaceLv = -1;
    private KatanaData cachedPreviewKatana = null;
    private bool hasInitializedPreview = false;
    
    [Header("Top Resources (Temp placement)")]
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI oresText;
    public TextMeshProUGUI fragmentsText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Subscribe to resource changes
        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.OnResourcesChanged += UpdateResourceUI;
            UpdateResourceUI(); // Initial update
        }
        
        // Find Panels if null
        Transform interactionView = transform.parent?.Find("InteractionView");
        if (interactionView == null && craftingPanel != null) interactionView = craftingPanel.transform.parent;
        if (interactionView == null)
        {
            Canvas c = Object.FindFirstObjectByType<Canvas>();
            if (c != null) interactionView = c.transform.Find("InteractionView");
        }

        if (interactionView != null)
        {
            if (craftingPanel == null) craftingPanel = interactionView.Find("CraftingPanel")?.gameObject;
            if (equipmentPanel == null) equipmentPanel = interactionView.Find("EquipmentPanel")?.gameObject;
            if (growthPanel == null) growthPanel = interactionView.Find("GrowthPanel")?.gameObject;
        }

        // Find and attach Forge Button + build x10 Forge button & Preview Card
        if (craftingPanel != null)
        {
            Transform forgeTrans = craftingPanel.transform.Find("ForgeButton");
            forgeButton = forgeTrans != null ? forgeTrans.GetComponent<Button>() : craftingPanel.GetComponentInChildren<Button>();
            if (forgeButton != null)
            {
                forgeButton.onClick.RemoveAllListeners();
                forgeButton.onClick.AddListener(OnClickForgeButton);
                if (forgeButtonText == null)
                {
                    forgeButtonText = forgeButton.GetComponentInChildren<TextMeshProUGUI>();
                }

                // Split bottom row into 1x Forge (left) and 10x Forge (right)
                RectTransform fRect = forgeButton.GetComponent<RectTransform>();
                if (fRect != null)
                {
                    fRect.anchorMin = new Vector2(0.04f, 0.06f);
                    fRect.anchorMax = new Vector2(0.485f, 0.34f);
                    fRect.offsetMin = Vector2.zero;
                    fRect.offsetMax = Vector2.zero;
                }

                Transform f10Trans = craftingPanel.transform.Find("Forge10Button");
                if (f10Trans == null)
                {
                    GameObject f10Obj = Instantiate(forgeButton.gameObject, craftingPanel.transform, false);
                    f10Obj.name = "Forge10Button";
                    f10Trans = f10Obj.transform;
                }
                RectTransform f10Rect = f10Trans.GetComponent<RectTransform>();
                if (f10Rect != null)
                {
                    f10Rect.anchorMin = new Vector2(0.515f, 0.06f);
                    f10Rect.anchorMax = new Vector2(0.96f, 0.34f);
                    f10Rect.offsetMin = Vector2.zero;
                    f10Rect.offsetMax = Vector2.zero;
                }
                forge10Button = f10Trans.GetComponent<Button>();
                forge10ButtonText = f10Trans.GetComponentInChildren<TextMeshProUGUI>(true);
                if (forge10Button != null)
                {
                    // Replace onClick completely so any persistent Inspector listener copied from ForgeButton is stripped
                    forge10Button.onClick = new Button.ButtonClickedEvent();
                    forge10Button.onClick.AddListener(OnClickForge10Button);
                }
            }
            if (craftingInfoText == null)
            {
                Transform infoTrans = craftingPanel.transform.Find("CraftingInfoText");
                if (infoTrans != null) craftingInfoText = infoTrans.GetComponent<TextMeshProUGUI>();
            }
            if (craftingInfoText != null)
            {
                RectTransform infoRect = craftingInfoText.rectTransform;
                infoRect.anchorMin = new Vector2(0.04f, 0.36f);
                infoRect.anchorMax = new Vector2(0.96f, 0.65f);
                infoRect.offsetMin = Vector2.zero;
                infoRect.offsetMax = Vector2.zero;
                craftingInfoText.enableAutoSizing = true;
                craftingInfoText.fontSizeMin = 14f;
                craftingInfoText.fontSizeMax = 22f;
            }

            SetupCraftPreviewCard();
        }

        // Setup Tabs
        Transform tabArea = transform.parent?.Find("InteractionView/TabArea");
        if (tabArea == null && craftingPanel != null) 
            tabArea = craftingPanel.transform.parent.Find("TabArea");
            
        if (tabArea != null)
        {
            craftTabButton = tabArea.Find("CraftTab")?.GetComponent<Button>();
            equipTabButton = tabArea.Find("EquipTab")?.GetComponent<Button>();
            growthTabButton = tabArea.Find("GrowthTab")?.GetComponent<Button>();

            if (craftTabButton != null)
            {
                craftTabButton.onClick.RemoveAllListeners();
                craftTabButton.onClick.AddListener(ShowCraftingPanel);
                var t = craftTabButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (t != null) t.text = "단조";
            }
            if (equipTabButton != null)
            {
                equipTabButton.onClick.RemoveAllListeners();
                equipTabButton.onClick.AddListener(ShowEquipmentPanel);
                var t = equipTabButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (t != null) t.text = "장비";
                SetupEquipTabBadge(equipTabButton.transform);
            }
            if (growthTabButton != null)
            {
                growthTabButton.onClick.RemoveAllListeners();
                growthTabButton.onClick.AddListener(ShowGrowthPanel);
                var t = growthTabButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (t != null) t.text = "성장";
            }
        }

        if (monsterHpText != null)
        {
            monsterHpText.enableAutoSizing = true;
            monsterHpText.fontSizeMin = 14f;
            monsterHpText.fontSizeMax = 24f;
            monsterHpText.textWrappingMode = TextWrappingModes.NoWrap;
            monsterHpText.overflowMode = TextOverflowModes.Ellipsis;
        }

        if (equippedKatanaText != null)
        {
            equippedKatanaText.enableAutoSizing = true;
            equippedKatanaText.fontSizeMin = 14f;
            equippedKatanaText.fontSizeMax = 22f;
            equippedKatanaText.textWrappingMode = TextWrappingModes.NoWrap;
            equippedKatanaText.overflowMode = TextOverflowModes.Ellipsis;
        }

        if (restText != null)
        {
            // Keep RESTING text visible above PlayerHPBar rather than hidden behind it
            restText.text = "휴식 중...";
            restText.rectTransform.anchoredPosition = new Vector2(0f, -310f);
            restText.transform.SetAsLastSibling();
        }

        Canvas mainCanvas = Object.FindFirstObjectByType<Canvas>();
        if (playerHpSlider == null || playerHpText == null)
        {
            Transform playerHpTrans = mainCanvas != null ? mainCanvas.transform.Find("MainView/PlayerHPBar") : null;
            if (playerHpTrans != null)
            {
                if (playerHpSlider == null) playerHpSlider = playerHpTrans.GetComponent<Slider>();
                if (playerHpText == null) playerHpText = playerHpTrans.Find("HPText")?.GetComponent<TextMeshProUGUI>();
            }
        }

        if (equippedKatanaIconImage == null || equippedKatanaFrameImage == null)
        {
            Transform eqFrame = mainCanvas != null ? mainCanvas.transform.Find("MainView/EquippedIconFrame") : null;
            if (eqFrame != null)
            {
                if (equippedKatanaFrameImage == null) equippedKatanaFrameImage = eqFrame.GetComponent<Image>();
                if (equippedKatanaIconImage == null) equippedKatanaIconImage = eqFrame.Find("EquippedIcon")?.GetComponent<Image>();
            }
        }

        Transform combatViewTrans = mainCanvas != null ? mainCanvas.transform.Find("CombatView") : null;
        if (combatViewTrans != null)
        {
            if (prevStageButton == null) prevStageButton = combatViewTrans.Find("PrevStageButton")?.GetComponent<Button>();
            if (nextStageButton == null) nextStageButton = combatViewTrans.Find("NextStageButton")?.GetComponent<Button>();
            if (bossModeButton == null) bossModeButton = combatViewTrans.Find("BossModeButton")?.GetComponent<Button>();
            if (bossModeButtonText == null && bossModeButton != null)
            {
                bossModeButtonText = bossModeButton.GetComponentInChildren<TextMeshProUGUI>();
            }
        }

        if (prevStageButton != null)
        {
            prevStageButton.onClick.RemoveAllListeners();
            prevStageButton.onClick.AddListener(OnClickPrevStage);
        }
        if (nextStageButton != null)
        {
            nextStageButton.onClick.RemoveAllListeners();
            nextStageButton.onClick.AddListener(OnClickNextStage);
        }
        if (bossModeButton != null)
        {
            bossModeButton.onClick.RemoveAllListeners();
            bossModeButton.onClick.AddListener(OnClickBossMode);
        }

        ShowCraftingPanel(); // Default view
    }

    private void OnDestroy()
    {
        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.OnResourcesChanged -= UpdateResourceUI;
        }
    }

    private void UpdateResourceUI()
    {
        if (goldText != null) goldText.text = $"골드: {ResourceManager.Instance.Gold:N0}";
        if (oresText != null) oresText.text = $"철광석: {ResourceManager.Instance.Ores:N0}";
        if (fragmentsText != null) fragmentsText.text = $"파편: {ResourceManager.Instance.Fragments:N0}";
    }

    // Called every frame, but only rebuilds strings when underlying values change (zero-GC steady state)
    private void Update()
    {
        if (CombatManager.Instance != null)
        {
            float maxPlayerHp = Mathf.Max(1f, CombatManager.Instance.GetTotalMaxHP());
            float curPlayerHp = Mathf.Clamp(CombatManager.Instance.currentHP, 0f, maxPlayerHp);
            int curPlayerInt = Mathf.CeilToInt(curPlayerHp);
            int maxPlayerInt = Mathf.RoundToInt(maxPlayerHp);

            if (playerHpSlider != null)
            {
                playerHpSlider.maxValue = maxPlayerHp;
                playerHpSlider.value = curPlayerHp;
            }
            if (playerHpText != null && (curPlayerInt != cachedPlayerCurHp || maxPlayerInt != cachedPlayerMaxHp))
            {
                cachedPlayerCurHp = curPlayerInt;
                cachedPlayerMaxHp = maxPlayerInt;
                playerHpText.text = $"츠무미 HP: {curPlayerInt:N0} / {maxPlayerInt:N0}";
            }

            if (prevStageButton != null)
            {
                prevStageButton.interactable = CombatManager.Instance.CanGoPrevStage();
            }
            if (nextStageButton != null)
            {
                nextStageButton.interactable = CombatManager.Instance.CanGoNextStage();
            }
        }

        if (CombatManager.Instance != null && CombatManager.Instance.currentMonsterData != null && DataManager.Instance != null && DataManager.Instance.CurrentData != null)
        {
            float maxMonsterHp = Mathf.Max(1f, CombatManager.Instance.currentMonsterData.maxHP);
            float curMonsterHp = Mathf.Clamp(CombatManager.Instance.monsterCurrentHP, 0f, maxMonsterHp);
            int curMobInt = Mathf.CeilToInt(curMonsterHp);
            int maxMobInt = Mathf.RoundToInt(maxMonsterHp);
            string mobName = CombatManager.Instance.currentMonsterData.monsterName;
            bool isBoss = CombatManager.Instance.isBossFight;

            if (monsterHpSlider != null)
            {
                monsterHpSlider.maxValue = maxMonsterHp;
                monsterHpSlider.value = curMonsterHp;
            }
            if (monsterHpText != null && (curMobInt != cachedMonsterCurHp || maxMobInt != cachedMonsterMaxHp || mobName != cachedMonsterName || isBoss != cachedMonsterIsBoss))
            {
                cachedMonsterCurHp = curMobInt;
                cachedMonsterMaxHp = maxMobInt;
                cachedMonsterName = mobName;
                cachedMonsterIsBoss = isBoss;
                string prefix = isBoss ? $"<color=#FFD266>[보스]</color> {mobName}" : mobName;
                monsterHpText.text = $"{prefix}  ({curMobInt:N0} / {maxMobInt:N0})";
            }

            int stgIdx = DataManager.Instance.CurrentData.currentStage;
            int stg = stgIdx + 1;
            int reqKills = (stgIdx >= 0 && stgIdx < CombatManager.Instance.allStages.Count)
                ? CombatManager.Instance.allStages[stgIdx].killsRequiredForBoss
                : 10;
            int shownKills = Mathf.Min(CombatManager.Instance.currentKillsInStage, reqKills);

            if (stageText != null && (stg != cachedStageNum || shownKills != cachedShownKills || reqKills != cachedReqKills || isBoss != cachedMonsterIsBoss))
            {
                cachedStageNum = stg;
                cachedShownKills = shownKills;
                cachedReqKills = reqKills;
                stageText.text = isBoss ? $"스테이지 {stg} [보스]" : $"스테이지 {stg} ({shownKills}/{reqKills})";
            }

            if (bossModeButtonText != null)
            {
                bool autoBoss = DataManager.Instance.CurrentData.autoBossChallenge;
                int bossModeState = isBoss ? 0 : (autoBoss ? 1 : (CombatManager.Instance.currentKillsInStage >= reqKills ? 2 : 3));
                if (bossModeState != cachedBossModeState)
                {
                    cachedBossModeState = bossModeState;
                    switch (bossModeState)
                    {
                        case 0: bossModeButtonText.text = "<color=#FF8866>보스전 포기</color>"; break;
                        case 1: bossModeButtonText.text = "<color=#FFE066>보스 자동 ON</color>"; break;
                        case 2: bossModeButtonText.text = "<color=#FFCC33>★ 보스 도전 ★</color>"; break;
                        default: bossModeButtonText.text = "<color=#88DDFF>반복 사냥중</color>"; break;
                    }
                }
            }
        }

        string currentEquippedId = (InventoryManager.Instance != null && InventoryManager.Instance.equippedKatana != null && InventoryManager.Instance.equippedKatana.data != null)
            ? InventoryManager.Instance.equippedKatana.id
            : "";

        if (currentEquippedId != cachedEquippedId)
        {
            cachedEquippedId = currentEquippedId;
            if (!string.IsNullOrEmpty(currentEquippedId))
            {
                var kd = InventoryManager.Instance.equippedKatana.data;
                if (equippedKatanaText != null)
                {
                    string rKo = KatanaSlotUI.GetRarityKoreanName(kd.rarity);
                    equippedKatanaText.text = $"장착: [{rKo}] {kd.katanaName} (공격력 {kd.baseAttack:N0})";
                }
                if (equippedKatanaIconImage != null)
                {
                    equippedKatanaIconImage.sprite = kd.icon;
                    equippedKatanaIconImage.enabled = (kd.icon != null);
                }
                if (equippedKatanaFrameImage != null)
                {
                    equippedKatanaFrameImage.color = KatanaSlotUI.GetRarityFrameTint(kd.rarity);
                }
            }
            else
            {
                if (equippedKatanaText != null)
                {
                    equippedKatanaText.text = "장착 무기: 없음";
                }
                if (equippedKatanaIconImage != null)
                {
                    equippedKatanaIconImage.sprite = null;
                    equippedKatanaIconImage.enabled = false;
                }
                if (equippedKatanaFrameImage != null)
                {
                    equippedKatanaFrameImage.color = Color.white;
                }
            }
        }

        if (equipTabBadge != null && InventoryManager.Instance != null)
        {
            KatanaInstance best = InventoryManager.Instance.GetBestOwnedKatana();
            KatanaInstance eq = InventoryManager.Instance.equippedKatana;
            bool hasBetter = best != null && (eq == null || InventoryManager.GetKatanaScore(best) > InventoryManager.GetKatanaScore(eq));
            if (equipTabBadge.activeSelf != hasBetter) equipTabBadge.SetActive(hasBetter);
        }

        if (CraftingManager.Instance != null && craftingPanel != null && craftingPanel.activeSelf)
        {
            int oreCost = CraftingManager.Instance.GetCurrentOreCost();
            int goldCost = CraftingManager.Instance.GetCurrentGoldCost();
            int maxBatch = CraftingManager.Instance.GetMaxAffordableCraftCount(10);

            if (forgeButton != null)
            {
                forgeButton.interactable = CraftingManager.Instance.CanCraft();
            }
            if (forge10Button != null)
            {
                forge10Button.interactable = maxBatch >= 1;
            }

            if (oreCost != cachedOreCost || goldCost != cachedGoldCost || maxBatch != cachedMaxBatch)
            {
                cachedOreCost = oreCost;
                cachedGoldCost = goldCost;
                cachedMaxBatch = maxBatch;

                if (forgeButtonText != null)
                {
                    forgeButtonText.text = goldCost > 0
                        ? $"1회 단조\n<size=18>철광석 {oreCost:N0} / 골드 {goldCost:N0}</size>"
                        : $"1회 단조\n<size=18>철광석 {oreCost:N0}</size>";
                }
                if (forge10ButtonText != null)
                {
                    int displayBatch = maxBatch >= 2 ? maxBatch : 10;
                    int batchOres = oreCost * displayBatch;
                    int batchGold = goldCost * displayBatch;
                    string label = maxBatch >= 2 ? $"{maxBatch}회 연속 단조" : "10회 연속 단조";
                    forge10ButtonText.text = batchGold > 0
                        ? $"{label}\n<size=18>철광석 {batchOres:N0} / 골드 {batchGold:N0}</size>"
                        : $"{label}\n<size=18>철광석 {batchOres:N0}</size>";
                }
            }

            int ch = CraftingManager.Instance.GetCurrentChapter();
            int fLv = UpgradeManager.Instance != null ? UpgradeManager.Instance.FurnaceLevel : 0;
            if (craftingInfoText != null && (ch != cachedChapter || fLv != cachedFurnaceLv))
            {
                cachedChapter = ch;
                cachedFurnaceLv = fLv;
                float[] p = CraftingManager.Instance.GetRarityProbabilities();
                craftingInfoText.text =
                    $"<b>[{ch}장 | 화로 Lv.{fLv}] 단조 확률</b>\n" +
                    $"<color=#DDDDDD>일반 {p[0]:F1}%</color> | <color=#72E072>고급 {p[1]:F1}%</color> | <color=#66BCFF>희귀 {p[2]:F1}%</color> | <color=#D888FF>영웅 {p[3]:F1}%</color>\n" +
                    $"<color=#FFAD42>전설 {p[4]:F1}%</color> | <color=#FF5C82>신화 {p[5]:F1}%</color> | <color=#FFE047>요도 {p[6]:F1}%</color>";
            }

            KatanaData lastCrafted = CraftingManager.Instance.lastCraftedKatana;
            if (!hasInitializedPreview || lastCrafted != cachedPreviewKatana)
            {
                hasInitializedPreview = true;
                cachedPreviewKatana = lastCrafted;
                UpdateCraftPreviewCard();
            }
        }

        if (GameManager.Instance != null && restText != null)
        {
            bool resting = GameManager.Instance.CurrentState == GameManager.GameState.Rest;
            if (restText.gameObject.activeSelf != resting) restText.gameObject.SetActive(resting);
        }
    }

    public void OnClickPrevStage()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        CombatManager.Instance?.ChangeStage(-1);
    }

    public void OnClickNextStage()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        CombatManager.Instance?.ChangeStage(1);
    }

    public void OnClickBossMode()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        CombatManager.Instance?.ToggleBossChallengeMode();
    }

    private float lastForgeTime = 0f;
    private float lastForge10Time = 0f;
    public void OnClickForgeButton()
    {
        if (Time.unscaledTime - lastForgeTime < 0.05f) return; // Prevent double trigger
        lastForgeTime = Time.unscaledTime;
        
        CraftingManager.Instance?.TryCraftKatana();
    }

    public void OnClickForge10Button()
    {
        if (Time.unscaledTime - lastForge10Time < 0.08f) return;
        lastForge10Time = Time.unscaledTime;

        CraftingManager.Instance?.TryCraftMultiple(10);
    }

    private void SetupCraftPreviewCard()
    {
        if (craftingPanel == null) return;
        Transform existing = craftingPanel.transform.Find("CraftPreviewCard");
        GameObject cardObj;
        if (existing == null)
        {
            cardObj = new GameObject("CraftPreviewCard", typeof(RectTransform), typeof(Image));
            cardObj.transform.SetParent(craftingPanel.transform, false);
        }
        else
        {
            cardObj = existing.gameObject;
        }

        RectTransform cardRect = cardObj.GetComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.04f, 0.67f);
        cardRect.anchorMax = new Vector2(0.96f, 0.95f);
        cardRect.offsetMin = Vector2.zero;
        cardRect.offsetMax = Vector2.zero;

        Image cardBg = cardObj.GetComponent<Image>();
        cardBg.color = new Color(0.09f, 0.08f, 0.11f, 0.92f);
        cardBg.raycastTarget = false;

        // Icon Frame (Left)
        Transform frameTrans = cardObj.transform.Find("IconFrame");
        if (frameTrans == null)
        {
            GameObject fObj = new GameObject("IconFrame", typeof(RectTransform), typeof(Image));
            fObj.transform.SetParent(cardObj.transform, false);
            frameTrans = fObj.transform;
        }
        RectTransform fRect = frameTrans.GetComponent<RectTransform>();
        fRect.anchorMin = new Vector2(0.02f, 0.10f);
        fRect.anchorMax = new Vector2(0.18f, 0.90f);
        fRect.offsetMin = Vector2.zero;
        fRect.offsetMax = Vector2.zero;
        craftPreviewFrameImage = frameTrans.GetComponent<Image>();
        if (equippedKatanaFrameImage != null && equippedKatanaFrameImage.sprite != null)
        {
            craftPreviewFrameImage.sprite = equippedKatanaFrameImage.sprite;
            craftPreviewFrameImage.type = Image.Type.Sliced;
        }
        craftPreviewFrameImage.color = new Color(0.35f, 0.35f, 0.4f, 1f);
        craftPreviewFrameImage.raycastTarget = false;

        Transform iconTrans = frameTrans.Find("Icon");
        if (iconTrans == null)
        {
            GameObject iObj = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iObj.transform.SetParent(frameTrans, false);
            iconTrans = iObj.transform;
        }
        RectTransform iRect = iconTrans.GetComponent<RectTransform>();
        iRect.anchorMin = new Vector2(0.10f, 0.10f);
        iRect.anchorMax = new Vector2(0.90f, 0.90f);
        iRect.offsetMin = Vector2.zero;
        iRect.offsetMax = Vector2.zero;
        craftPreviewIconImage = iconTrans.GetComponent<Image>();
        craftPreviewIconImage.preserveAspect = true;
        craftPreviewIconImage.enabled = false;
        craftPreviewIconImage.raycastTarget = false;

        // Text (Right)
        Transform txtTrans = cardObj.transform.Find("PreviewText");
        if (txtTrans == null)
        {
            GameObject tObj = new GameObject("PreviewText", typeof(RectTransform), typeof(TextMeshProUGUI));
            tObj.transform.SetParent(cardObj.transform, false);
            txtTrans = tObj.transform;
        }
        RectTransform tRect = txtTrans.GetComponent<RectTransform>();
        tRect.anchorMin = new Vector2(0.21f, 0.08f);
        tRect.anchorMax = new Vector2(0.97f, 0.92f);
        tRect.offsetMin = Vector2.zero;
        tRect.offsetMax = Vector2.zero;
        craftPreviewText = txtTrans.GetComponent<TextMeshProUGUI>();
        if (craftingInfoText != null && craftingInfoText.font != null)
        {
            craftPreviewText.font = craftingInfoText.font;
        }
        craftPreviewText.alignment = TextAlignmentOptions.MidlineLeft;
        craftPreviewText.enableAutoSizing = true;
        craftPreviewText.fontSizeMin = 15f;
        craftPreviewText.fontSizeMax = 24f;
        craftPreviewText.color = Color.white;
        craftPreviewText.raycastTarget = false;
    }

    private void UpdateCraftPreviewCard()
    {
        if (craftPreviewText == null || CraftingManager.Instance == null) return;
        KatanaData kd = CraftingManager.Instance.lastCraftedKatana;
        if (kd == null)
        {
            craftPreviewText.text = "<color=#C8B89A>최근 단조 결과 없음</color>\n<size=85%><color=#9999AA>화로를 두드려 첫 검을 단조하세요.</color></size>";
            if (craftPreviewIconImage != null) craftPreviewIconImage.enabled = false;
            if (craftPreviewFrameImage != null) craftPreviewFrameImage.color = new Color(0.35f, 0.35f, 0.4f, 1f);
            return;
        }

        Color tint = KatanaSlotUI.GetRarityFrameTint(kd.rarity);
        string hex = ColorUtility.ToHtmlStringRGB(tint);
        string rKo = KatanaSlotUI.GetRarityKoreanName(kd.rarity);
        craftPreviewText.text = $"<color=#{hex}>[{rKo}]</color> <b>{kd.katanaName}</b>\n<size=88%>공격력 {kd.baseAttack:N0}  |  공속 {kd.attackSpeedModifier:F2}x</size>";
        if (craftPreviewFrameImage != null) craftPreviewFrameImage.color = tint;
        if (craftPreviewIconImage != null)
        {
            craftPreviewIconImage.sprite = kd.icon;
            craftPreviewIconImage.enabled = (kd.icon != null);
        }
    }

    private void SetupEquipTabBadge(Transform tabTransform)
    {
        if (tabTransform == null) return;
        Transform existing = tabTransform.Find("EquipNewBadge");
        GameObject badgeObj;
        if (existing == null)
        {
            badgeObj = new GameObject("EquipNewBadge", typeof(RectTransform), typeof(Image));
            badgeObj.transform.SetParent(tabTransform, false);
        }
        else
        {
            badgeObj = existing.gameObject;
        }

        RectTransform rt = badgeObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.84f, 0.64f);
        rt.anchorMax = new Vector2(0.96f, 0.90f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image img = badgeObj.GetComponent<Image>();
        img.color = new Color(0.95f, 0.22f, 0.22f, 1f);
        img.raycastTarget = false;

        Transform txtTrans = badgeObj.transform.Find("Text");
        if (txtTrans == null)
        {
            GameObject tObj = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            tObj.transform.SetParent(badgeObj.transform, false);
            txtTrans = tObj.transform;
        }
        RectTransform tRect = txtTrans.GetComponent<RectTransform>();
        tRect.anchorMin = Vector2.zero;
        tRect.anchorMax = Vector2.one;
        tRect.offsetMin = Vector2.zero;
        tRect.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = txtTrans.GetComponent<TextMeshProUGUI>();
        if (craftingInfoText != null && craftingInfoText.font != null) tmp.font = craftingInfoText.font;
        tmp.text = "N";
        tmp.fontSize = 16f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;

        equipTabBadge = badgeObj;
        equipTabBadge.SetActive(false);
    }

    private void UpdateTabHighlights(Button activeTab)
    {
        SetTabVisual(craftTabButton, craftTabButton == activeTab);
        SetTabVisual(equipTabButton, equipTabButton == activeTab);
        SetTabVisual(growthTabButton, growthTabButton == activeTab);
    }

    private void SetTabVisual(Button tabBtn, bool isActive)
    {
        if (tabBtn == null) return;
        Image img = tabBtn.GetComponent<Image>();
        if (img != null)
        {
            img.color = isActive ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.85f);
        }
        TextMeshProUGUI txt = tabBtn.GetComponentInChildren<TextMeshProUGUI>(true);
        if (txt != null)
        {
            txt.color = isActive ? new Color(1f, 0.92f, 0.55f, 1f) : new Color(0.72f, 0.72f, 0.72f, 0.85f);
        }
    }

    public void ShowCraftingPanel()
    {
        if (Time.timeSinceLevelLoad > 0.1f && SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        craftingPanel?.SetActive(true);
        equipmentPanel?.SetActive(false);
        growthPanel?.SetActive(false);
        UpdateTabHighlights(craftTabButton);
    }

    public void ShowEquipmentPanel()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        craftingPanel?.SetActive(false);
        equipmentPanel?.SetActive(true);
        growthPanel?.SetActive(false);
        UpdateTabHighlights(equipTabButton);
    }

    public void ShowGrowthPanel()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        craftingPanel?.SetActive(false);
        equipmentPanel?.SetActive(false);
        growthPanel?.SetActive(true);
        UpdateTabHighlights(growthTabButton);
    }
}
