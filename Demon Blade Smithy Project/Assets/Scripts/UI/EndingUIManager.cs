using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class EndingUIManager : MonoBehaviour
{
    public static EndingUIManager Instance { get; private set; }

    public GameObject endingCanvas;
    public RectTransform creditsTransform;
    public Button returnToTitleBtn;

    public float scrollSpeed = 110f;
    public float fastForwardMultiplier = 3.2f;
    private bool isScrolling = false;
    private float targetEndY = 2300f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (endingCanvas != null) endingCanvas.SetActive(false);
        WireReturnButton();
    }

    private void WireReturnButton()
    {
        if (returnToTitleBtn == null && endingCanvas != null)
        {
            Transform btnTrans = endingCanvas.transform.Find("ReturnTitleBtn");
            if (btnTrans != null) returnToTitleBtn = btnTrans.GetComponent<Button>();
        }
        if (returnToTitleBtn != null)
        {
            returnToTitleBtn.onClick = new Button.ButtonClickedEvent();
            returnToTitleBtn.onClick.AddListener(ReturnToTitle);
            returnToTitleBtn.transform.SetAsLastSibling();
            TextMeshProUGUI btnTxt = returnToTitleBtn.GetComponentInChildren<TextMeshProUGUI>(true);
            if (btnTxt != null)
            {
                btnTxt.text = "타이틀로 돌아가기";
                btnTxt.raycastTarget = false;
            }
        }
    }

    public void ShowEnding()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBGM(SoundManager.BGMType.Ending);
        }

        if (endingCanvas != null)
        {
            endingCanvas.SetActive(true);
            isScrolling = true;
            WireReturnButton();
            if (returnToTitleBtn != null) returnToTitleBtn.gameObject.SetActive(false);

            if (creditsTransform != null)
            {
                VerticalLayoutGroup vlg = creditsTransform.GetComponent<VerticalLayoutGroup>();
                if (vlg != null)
                {
                    vlg.childControlWidth = true;
                    vlg.childForceExpandWidth = true;
                }
                LayoutRebuilder.ForceRebuildLayoutImmediate(creditsTransform);
                TextMeshProUGUI tmp = creditsTransform.GetComponentInChildren<TextMeshProUGUI>(true);
                if (tmp != null) tmp.raycastTarget = false;
                float contentHeight = tmp != null ? Mathf.Max(creditsTransform.rect.height, tmp.preferredHeight) : 1600f;
                creditsTransform.anchoredPosition = new Vector2(0, -900f);
                targetEndY = Mathf.Max(1500f, contentHeight + 350f);
            }
        }
    }

    private bool IsFastForwardHeld()
    {
#if ENABLE_INPUT_SYSTEM
        if (Pointer.current != null && Pointer.current.press.isPressed) return true;
        if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed) return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetMouseButton(0) || Input.touchCount > 0 || Input.GetKey(KeyCode.Space)) return true;
#endif
        return false;
    }

    private void Update()
    {
        if (isScrolling && creditsTransform != null)
        {
            float speed = Mathf.Max(95f, scrollSpeed);
            if (IsFastForwardHeld()) speed *= fastForwardMultiplier;

            creditsTransform.anchoredPosition += Vector2.up * speed * Time.unscaledDeltaTime;

            if (creditsTransform.anchoredPosition.y >= targetEndY)
            {
                isScrolling = false;
                if (returnToTitleBtn != null)
                {
                    returnToTitleBtn.gameObject.SetActive(true);
                    returnToTitleBtn.interactable = true;
                    returnToTitleBtn.transform.SetAsLastSibling();
                }
            }
        }
    }

    public void ReturnToTitle()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();

        if (DataManager.Instance != null && DataManager.Instance.CurrentData != null)
        {
            DataManager.Instance.SaveGame();
        }

        isScrolling = false;
        Time.timeScale = 1f;

        if (endingCanvas != null)
        {
            endingCanvas.SetActive(false);
        }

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
            else UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }
}
