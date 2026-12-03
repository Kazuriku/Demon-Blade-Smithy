using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TitleUIManager : MonoBehaviour
{
    public static TitleUIManager Instance { get; private set; }

    public GameObject titleCanvas;
    public GameObject mainGameCanvas;
    public Button newGameBtn;
    public Button loadGameBtn;
    public Button closeBtn;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this) Destroy(this);
    }

    private void Start()
    {
        FixTitleBackgroundAspect();
        ReturnToTitle();
    }

    private void FixTitleBackgroundAspect()
    {
        if (titleCanvas == null) return;
        Transform bgTrans = titleCanvas.transform.Find("Background");
        if (bgTrans == null) return;
        Image bgImg = bgTrans.GetComponent<Image>();
        if (bgImg == null || bgImg.sprite == null) return;

        AspectRatioFitter fitter = bgTrans.GetComponent<AspectRatioFitter>();
        if (fitter == null) fitter = bgTrans.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = bgImg.sprite.rect.width / Mathf.Max(1f, bgImg.sprite.rect.height);
    }

    public void ReturnToTitle()
    {
        // Setup initial state
        if (titleCanvas != null) titleCanvas.SetActive(true);
        if (mainGameCanvas != null) mainGameCanvas.SetActive(false);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBGM(SoundManager.BGMType.Title);
        }

        // Bind buttons
        if (newGameBtn != null)
        {
            newGameBtn.onClick.RemoveAllListeners();
            newGameBtn.onClick.AddListener(OnNewGameClicked);
            TextMeshProUGUI txt = newGameBtn.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null) txt.text = "새 게임";
        }

        if (loadGameBtn != null)
        {
            loadGameBtn.onClick.RemoveAllListeners();
            TextMeshProUGUI txt = loadGameBtn.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null) txt.text = "이어하기";
            
            // Check if save exists
            if (DataManager.Instance != null && DataManager.Instance.HasSaveData())
            {
                loadGameBtn.interactable = true;
                loadGameBtn.onClick.AddListener(OnLoadGameClicked);
                if (txt != null) txt.color = Color.white;
            }
            else
            {
                loadGameBtn.interactable = false;
                if (txt != null) txt.color = Color.gray;
            }
        }

        if (closeBtn != null)
        {
            closeBtn.onClick.RemoveAllListeners();
            closeBtn.onClick.AddListener(OnCloseClicked);
            TextMeshProUGUI txt = closeBtn.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null) txt.text = "종료";
        }
    }

    private void OnNewGameClicked()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        Debug.Log("Starting New Game...");
        if (InventoryManager.Instance != null) InventoryManager.Instance.ClearInventory();
        if (CraftingManager.Instance != null) CraftingManager.Instance.ResetLastCrafted();
        DataManager.Instance.CreateNewData();
        if (CombatManager.Instance != null) CombatManager.Instance.ResetHPForNewGame();
        StartGame();
    }

    private void OnLoadGameClicked()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        Debug.Log("Loading Game...");
        DataManager.Instance.LoadGame();
        StartGame();
    }

    private void StartGame()
    {
        // Notify other managers to refresh their state with the loaded/created data
        if (ResourceManager.Instance != null) ResourceManager.Instance.ForceUpdateUI();
        
        // Find InventoryUIManager and refresh
        InventoryUIManager invUI = Object.FindFirstObjectByType<InventoryUIManager>(FindObjectsInactive.Include);
        if (invUI != null) invUI.RefreshInventory();
        
        if (titleCanvas != null) titleCanvas.SetActive(false);
        if (mainGameCanvas != null) mainGameCanvas.SetActive(true);

        if (CombatManager.Instance != null) CombatManager.Instance.StartCombat();
    }

    private void OnCloseClicked()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        Debug.Log("Closing Game...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
