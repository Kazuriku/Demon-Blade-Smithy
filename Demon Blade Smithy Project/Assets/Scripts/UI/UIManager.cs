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
    public TextMeshProUGUI restText;
    
    [Header("Mid View (Main)")]
    public TextMeshProUGUI equippedKatanaText;
    
    [Header("Bottom View (Interaction)")]
    public GameObject craftingPanel;
    public GameObject equipmentPanel;
    public GameObject growthPanel;
    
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

        // Find and attach Forge Button
        if (craftingPanel != null)
        {
            Button forgeBtn = craftingPanel.GetComponentInChildren<Button>();
            if (forgeBtn != null)
            {
                forgeBtn.onClick.RemoveAllListeners();
                forgeBtn.onClick.AddListener(OnClickForgeButton);
            }
        }

        // Setup Tabs
        Transform tabArea = transform.parent?.Find("InteractionView/TabArea");
        if (tabArea == null && craftingPanel != null) 
            tabArea = craftingPanel.transform.parent.Find("TabArea");
            
        if (tabArea != null)
        {
            Button craftTab = tabArea.Find("CraftTab")?.GetComponent<Button>();
            Button equipTab = tabArea.Find("EquipTab")?.GetComponent<Button>();
            Button growthTab = tabArea.Find("GrowthTab")?.GetComponent<Button>();

            if (craftTab != null) { craftTab.onClick.RemoveAllListeners(); craftTab.onClick.AddListener(ShowCraftingPanel); }
            if (equipTab != null) { equipTab.onClick.RemoveAllListeners(); equipTab.onClick.AddListener(ShowEquipmentPanel); }
            if (growthTab != null) { growthTab.onClick.RemoveAllListeners(); growthTab.onClick.AddListener(ShowGrowthPanel); }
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
        if (goldText != null) goldText.text = $"Gold: {ResourceManager.Instance.Gold}";
        if (oresText != null) oresText.text = $"Ores: {ResourceManager.Instance.Ores}";
        if (fragmentsText != null) fragmentsText.text = $"Frags: {ResourceManager.Instance.Fragments}";
    }

    // Called every frame to update volatile UI like HP
    private void Update()
    {
        if (CombatManager.Instance != null && CombatManager.Instance.currentMonsterData != null)
        {
            if (monsterHpSlider != null)
            {
                monsterHpSlider.maxValue = CombatManager.Instance.currentMonsterData.maxHP;
                monsterHpSlider.value = CombatManager.Instance.monsterCurrentHP;
            }
            if (monsterHpText != null)
            {
                monsterHpText.text = $"HP: {Mathf.CeilToInt(CombatManager.Instance.monsterCurrentHP)} / {CombatManager.Instance.currentMonsterData.maxHP}";
            }
            if (stageText != null)
            {
                int stg = DataManager.Instance.CurrentData.currentStage + 1;
                if (CombatManager.Instance.isBossFight)
                    stageText.text = $"Stage {stg} - BOSS!";
                else
                    stageText.text = $"Stage {stg} - {CombatManager.Instance.currentKillsInStage}/10";
            }
        }
        
        if (InventoryManager.Instance != null && InventoryManager.Instance.equippedKatana != null && InventoryManager.Instance.equippedKatana.data != null)
        {
            if (equippedKatanaText != null)
                equippedKatanaText.text = $"Equipped: {InventoryManager.Instance.equippedKatana.data.katanaName}";
        }

        if (GameManager.Instance != null && restText != null)
        {
            restText.gameObject.SetActive(GameManager.Instance.CurrentState == GameManager.GameState.Rest);
        }
    }

    private float lastForgeTime = 0f;
    public void OnClickForgeButton()
    {
        if (Time.time - lastForgeTime < 0.05f) return; // Prevent double trigger
        lastForgeTime = Time.time;
        
        CraftingManager.Instance?.TryCraftKatana();
    }

    public void ShowCraftingPanel()
    {
        craftingPanel?.SetActive(true);
        equipmentPanel?.SetActive(false);
        growthPanel?.SetActive(false);
    }

    public void ShowEquipmentPanel()
    {
        craftingPanel?.SetActive(false);
        equipmentPanel?.SetActive(true);
        growthPanel?.SetActive(false);
    }

    public void ShowGrowthPanel()
    {
        craftingPanel?.SetActive(false);
        equipmentPanel?.SetActive(false);
        growthPanel?.SetActive(true);
    }
}
