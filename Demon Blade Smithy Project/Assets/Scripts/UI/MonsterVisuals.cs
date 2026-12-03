using UnityEngine;
using UnityEngine.UI;

public class MonsterVisuals : MonoBehaviour
{
    public static MonsterVisuals Instance { get; private set; }

    public RectTransform monsterRect;
    public Image monsterImage;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (monsterRect == null) monsterRect = GetComponent<RectTransform>();
        if (monsterImage == null) monsterImage = GetComponent<Image>();
    }

    private void Update()
    {
        if (monsterImage == null || GameManager.Instance == null) return;
        bool isResting = GameManager.Instance.CurrentState == GameManager.GameState.Rest;
        float targetAlpha = isResting ? 0f : 1f;
        if (!Mathf.Approximately(monsterImage.color.a, targetAlpha))
        {
            Color c = monsterImage.color;
            c.a = Mathf.MoveTowards(c.a, targetAlpha, Time.deltaTime * 4f);
            monsterImage.color = c;
        }
    }

    public void SetMonster(MonsterData data, bool isBoss)
    {
        if (monsterImage == null) return;

        monsterImage.color = Color.white;
        monsterImage.preserveAspect = true;

        if (monsterRect != null)
        {
            monsterRect.sizeDelta = isBoss ? new Vector2(360f, 360f) : new Vector2(280f, 280f);
        }

        if (data != null && data.artwork != null)
        {
            monsterImage.sprite = data.artwork;
        }
    }
}
