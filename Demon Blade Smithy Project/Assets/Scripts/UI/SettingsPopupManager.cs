using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsPopupManager : MonoBehaviour
{
    public static SettingsPopupManager Instance { get; private set; }

    [Header("Top-Right Gear Button")]
    public Button openSettingsButton;

    [Header("Settings Popup UI")]
    public GameObject settingsPopupCanvas;
    public Slider bgmSlider;
    public TextMeshProUGUI bgmValueText;
    public Slider sfxSlider;
    public TextMeshProUGUI sfxValueText;
    public Button manualSaveButton;
    public Button returnToTitleButton;
    public Button closeButton;

    private float previousTimeScale = 1f;
    private bool isOpen = false;
    private bool suppressSliderCallback = false;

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
        if (settingsPopupCanvas == null)
        {
            Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Canvas c in canvases)
            {
                if (c.gameObject.name == "SettingsPopupCanvas")
                {
                    settingsPopupCanvas = c.gameObject;
                    break;
                }
            }
        }

        if (openSettingsButton == null)
        {
            GameObject mainCanvas = GameObject.Find("MainGameCanvas");
            if (mainCanvas != null)
            {
                Transform btnTrans = mainCanvas.transform.Find("SettingsButton");
                if (btnTrans != null) openSettingsButton = btnTrans.GetComponent<Button>();
            }
        }

        if (settingsPopupCanvas != null)
        {
            Transform win = settingsPopupCanvas.transform.Find("PopupWindow");
            if (win != null)
            {
                if (bgmSlider == null) bgmSlider = win.Find("BGMSlider")?.GetComponent<Slider>();
                if (bgmValueText == null) bgmValueText = win.Find("BGMValueText")?.GetComponent<TextMeshProUGUI>();
                if (sfxSlider == null) sfxSlider = win.Find("SFXSlider")?.GetComponent<Slider>();
                if (sfxValueText == null) sfxValueText = win.Find("SFXValueText")?.GetComponent<TextMeshProUGUI>();
                if (manualSaveButton == null) manualSaveButton = win.Find("ManualSaveButton")?.GetComponent<Button>();
                if (returnToTitleButton == null) returnToTitleButton = win.Find("ReturnToTitleButton")?.GetComponent<Button>();
                if (closeButton == null) closeButton = win.Find("CloseButton")?.GetComponent<Button>();
            }

            settingsPopupCanvas.SetActive(false);
        }

        if (openSettingsButton != null)
        {
            openSettingsButton.onClick.RemoveAllListeners();
            openSettingsButton.onClick.AddListener(OpenSettingsPopup);

            // Improve visibility of the dark top-right settings icon with a crisp gold label/tint
            Transform iconChild = openSettingsButton.transform.Find("Icon");
            if (iconChild != null)
            {
                Image iconImg = iconChild.GetComponent<Image>();
                if (iconImg != null) iconImg.color = new Color(1f, 0.88f, 0.55f, 0.45f);
            }
            if (openSettingsButton.transform.Find("SettingsLabel") == null)
            {
                GameObject lblObj = new GameObject("SettingsLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
                lblObj.transform.SetParent(openSettingsButton.transform, false);
                RectTransform lRect = lblObj.GetComponent<RectTransform>();
                lRect.anchorMin = Vector2.zero;
                lRect.anchorMax = Vector2.one;
                lRect.offsetMin = Vector2.zero;
                lRect.offsetMax = Vector2.zero;
                TextMeshProUGUI lTmp = lblObj.GetComponent<TextMeshProUGUI>();
                if (bgmValueText != null && bgmValueText.font != null) lTmp.font = bgmValueText.font;
                lTmp.text = "설정";
                lTmp.fontSize = 22f;
                lTmp.fontStyle = FontStyles.Bold;
                lTmp.alignment = TextAlignmentOptions.Center;
                lTmp.color = new Color(1f, 0.92f, 0.62f, 1f);
                lTmp.raycastTarget = false;
            }
        }

        if (bgmSlider != null)
        {
            bgmSlider.onValueChanged.RemoveAllListeners();
            bgmSlider.onValueChanged.AddListener(OnBGMSliderChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.onValueChanged.AddListener(OnSFXSliderChanged);
        }

        if (manualSaveButton != null)
        {
            manualSaveButton.onClick.RemoveAllListeners();
            manualSaveButton.onClick.AddListener(OnManualSaveClicked);
        }

        if (returnToTitleButton != null)
        {
            returnToTitleButton.onClick.RemoveAllListeners();
            returnToTitleButton.onClick.AddListener(OnReturnToTitleClicked);
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseSettingsPopup);

            // Place "스토리 회상" button cleanly beside CloseButton
            Transform win = closeButton.transform.parent;
            if (win != null && win.Find("StoryReplayButton") == null)
            {
                RectTransform closeRect = closeButton.GetComponent<RectTransform>();
                if (closeRect != null)
                {
                    Vector2 origMin = closeRect.anchorMin;
                    Vector2 origMax = closeRect.anchorMax;
                    GameObject replayObj = Instantiate(closeButton.gameObject, win, false);
                    replayObj.name = "StoryReplayButton";

                    RectTransform rRect = replayObj.GetComponent<RectTransform>();
                    rRect.anchorMin = new Vector2(0.08f, origMin.y);
                    rRect.anchorMax = new Vector2(0.48f, origMax.y);
                    rRect.offsetMin = Vector2.zero;
                    rRect.offsetMax = Vector2.zero;

                    closeRect.anchorMin = new Vector2(0.52f, origMin.y);
                    closeRect.anchorMax = new Vector2(0.92f, origMax.y);
                    closeRect.offsetMin = Vector2.zero;
                    closeRect.offsetMax = Vector2.zero;

                    TextMeshProUGUI rTmp = replayObj.GetComponentInChildren<TextMeshProUGUI>(true);
                    if (rTmp != null) rTmp.text = "스토리 회상";

                    Button replayBtn = replayObj.GetComponent<Button>();
                    if (replayBtn != null)
                    {
                        replayBtn.onClick.RemoveAllListeners();
                        replayBtn.onClick.AddListener(OnStoryReplayClicked);
                    }
                }
            }
        }

        SyncVolumeUI();
    }

    private void SyncVolumeUI()
    {
        float bgm = SoundManager.Instance != null ? SoundManager.Instance.bgmVolume : 0.45f;
        float sfx = SoundManager.Instance != null ? SoundManager.Instance.sfxVolume : 0.80f;

        suppressSliderCallback = true;
        if (bgmSlider != null) bgmSlider.value = bgm;
        if (sfxSlider != null) sfxSlider.value = sfx;
        suppressSliderCallback = false;

        if (bgmValueText != null) bgmValueText.text = $"{Mathf.RoundToInt(bgm * 100f)}%";
        if (sfxValueText != null) sfxValueText.text = $"{Mathf.RoundToInt(sfx * 100f)}%";
    }

    public void OpenSettingsPopup()
    {
        if (settingsPopupCanvas == null) return;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayUIClick();
        }

        SyncVolumeUI();

        if (!isOpen)
        {
            previousTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
            isOpen = true;
        }

        settingsPopupCanvas.SetActive(true);
    }

    public void CloseSettingsPopup()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayUIClick();
        }

        if (settingsPopupCanvas != null)
        {
            settingsPopupCanvas.SetActive(false);
        }

        if (isOpen)
        {
            Time.timeScale = previousTimeScale;
            isOpen = false;
        }
    }

    private void OnBGMSliderChanged(float val)
    {
        if (suppressSliderCallback) return;
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetBGMVolume(val);
        }
        if (bgmValueText != null)
        {
            bgmValueText.text = $"{Mathf.RoundToInt(val * 100f)}%";
        }
    }

    private void OnSFXSliderChanged(float val)
    {
        if (suppressSliderCallback) return;
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetSFXVolume(val);
        }
        if (sfxValueText != null)
        {
            sfxValueText.text = $"{Mathf.RoundToInt(val * 100f)}%";
        }
    }

    public void OnStoryReplayClicked()
    {
        CloseSettingsPopup();
        if (DialogManager.Instance != null)
        {
            DialogManager.Instance.OpenStoryReplayPopup();
        }
    }

    public void OnManualSaveClicked()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayUIClick();
        }

        if (DataManager.Instance != null && DataManager.Instance.CurrentData != null)
        {
            DataManager.Instance.SaveGame();
        }

        CloseSettingsPopup();

        if (EffectManager.Instance != null)
        {
            EffectManager.Instance.ShowToastMessage("게임 데이터가 안전하게 저장되었습니다.", new Color(0.4f, 1f, 0.55f));
        }
    }

    public void OnReturnToTitleClicked()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayUIClick();
        }

        if (DataManager.Instance != null && DataManager.Instance.CurrentData != null)
        {
            DataManager.Instance.SaveGame();
        }

        if (settingsPopupCanvas != null)
        {
            settingsPopupCanvas.SetActive(false);
        }
        Time.timeScale = 1f;
        isOpen = false;

        if (CombatManager.Instance != null)
        {
            CombatManager.Instance.StopCombat();
        }

        if (TitleUIManager.Instance != null)
        {
            TitleUIManager.Instance.ReturnToTitle();
        }
        else
        {
            TitleUIManager tMgr = Object.FindFirstObjectByType<TitleUIManager>(FindObjectsInactive.Include);
            if (tMgr != null) tMgr.ReturnToTitle();
        }
    }
}
