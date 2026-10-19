using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class EndingUIManager : MonoBehaviour
{
    public static EndingUIManager Instance { get; private set; }

    public GameObject endingCanvas;
    public RectTransform creditsTransform;
    public Button returnToTitleBtn;

    public float scrollSpeed = 50f;
    private bool isScrolling = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (endingCanvas != null) endingCanvas.SetActive(false);

        if (returnToTitleBtn != null)
        {
            returnToTitleBtn.gameObject.SetActive(false);
            returnToTitleBtn.onClick.AddListener(ReturnToTitle);
        }
    }

    public void ShowEnding()
    {
        if (endingCanvas != null)
        {
            endingCanvas.SetActive(true);
            isScrolling = true;
            
            // Reset credits position to bottom of screen
            if (creditsTransform != null)
            {
                creditsTransform.anchoredPosition = new Vector2(0, -1000f);
            }
        }
    }

    private void Update()
    {
        if (isScrolling && creditsTransform != null)
        {
            creditsTransform.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;

            // When credits scroll far enough, stop and show button
            if (creditsTransform.anchoredPosition.y > 2500f)
            {
                isScrolling = false;
                if (returnToTitleBtn != null) returnToTitleBtn.gameObject.SetActive(true);
            }
        }
    }

    private void ReturnToTitle()
    {
        // Optional: clear save data if you want a true roguelike/package experience
        // DataManager.Instance.CreateNewData();
        
        // Go back to Title Canvas
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}
