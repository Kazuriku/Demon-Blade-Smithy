using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class QuitPopupManager : MonoBehaviour
{
    public static QuitPopupManager Instance { get; private set; }

    [Header("UI References")]
    public GameObject quitPopupCanvas;
    public Button yesButton;
    public Button noButton;

    private float previousTimeScale = 1f;
    private bool isPopupOpen = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this)
        {
            Destroy(this);
            return;
        }
    }

    private void Start()
    {
        if (quitPopupCanvas == null)
        {
            Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Canvas c in canvases)
            {
                if (c.gameObject.name == "QuitPopupCanvas")
                {
                    quitPopupCanvas = c.gameObject;
                    break;
                }
            }
        }

        if (quitPopupCanvas != null)
        {
            if (yesButton == null)
            {
                Transform yesTrans = quitPopupCanvas.transform.Find("PopupWindow/YesButton");
                if (yesTrans != null) yesButton = yesTrans.GetComponent<Button>();
            }
            if (noButton == null)
            {
                Transform noTrans = quitPopupCanvas.transform.Find("PopupWindow/NoButton");
                if (noTrans != null) noButton = noTrans.GetComponent<Button>();
            }

            quitPopupCanvas.SetActive(false);
        }

        if (yesButton != null)
        {
            yesButton.onClick.RemoveAllListeners();
            yesButton.onClick.AddListener(OnYesClicked);
        }

        if (noButton != null)
        {
            noButton.onClick.RemoveAllListeners();
            noButton.onClick.AddListener(OnNoClicked);
        }

        isPopupOpen = false;
    }

    private void Update()
    {
        if (IsBackButtonPressedThisFrame())
        {
            if (!isPopupOpen)
            {
                ShowQuitPopup();
            }
            else
            {
                OnNoClicked();
            }
        }
    }

    private bool IsBackButtonPressedThisFrame()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            return true;
        }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            return true;
        }
#endif
        return false;
    }

    public void ShowQuitPopup()
    {
        if (quitPopupCanvas == null) return;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayUIClick();
        }

        if (!isPopupOpen)
        {
            previousTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
            isPopupOpen = true;
        }

        quitPopupCanvas.SetActive(true);
    }

    public void OnNoClicked()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayUIClick();
        }

        if (quitPopupCanvas != null)
        {
            quitPopupCanvas.SetActive(false);
        }

        if (isPopupOpen)
        {
            Time.timeScale = previousTimeScale;
            isPopupOpen = false;
        }
    }

    public void OnYesClicked()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayUIClick();
        }

        Time.timeScale = 1f;
        isPopupOpen = false;

        if (DataManager.Instance != null && DataManager.Instance.CurrentData != null)
        {
            DataManager.Instance.SaveGame();
        }

        Debug.Log("Quitting Game via Quit Confirmation Popup...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
