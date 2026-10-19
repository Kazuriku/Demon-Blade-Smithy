using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TitleUIManager : MonoBehaviour
{
    public GameObject titleCanvas;
    public GameObject mainGameCanvas;
    public Button newGameBtn;
    public Button loadGameBtn;
    public Button closeBtn;

    private void Start()
    {
        // Setup initial state
        if (titleCanvas != null) titleCanvas.SetActive(true);
        if (mainGameCanvas != null) mainGameCanvas.SetActive(false);

        // Bind buttons
        if (newGameBtn != null)
        {
            newGameBtn.onClick.RemoveAllListeners();
            newGameBtn.onClick.AddListener(OnNewGameClicked);
        }

        if (loadGameBtn != null)
        {
            loadGameBtn.onClick.RemoveAllListeners();
            
            // Check if save exists
            if (DataManager.Instance != null && DataManager.Instance.HasSaveData())
            {
                loadGameBtn.interactable = true;
                loadGameBtn.onClick.AddListener(OnLoadGameClicked);
            }
            else
            {
                loadGameBtn.interactable = false;
                TextMeshProUGUI txt = loadGameBtn.GetComponentInChildren<TextMeshProUGUI>();
                if (txt != null) txt.color = Color.gray;
            }
        }

        if (closeBtn != null)
        {
            closeBtn.onClick.RemoveAllListeners();
            closeBtn.onClick.AddListener(OnCloseClicked);
        }
    }

    private void OnNewGameClicked()
    {
        Debug.Log("Starting New Game...");
        DataManager.Instance.CreateNewData();
        StartGame();
    }

    private void OnLoadGameClicked()
    {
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
        Debug.Log("Closing Game...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
