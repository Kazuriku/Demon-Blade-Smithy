using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class CharacterVisuals : MonoBehaviour
{
    public static CharacterVisuals Instance { get; private set; }

    [Header("UI References")]
    public RectTransform characterRect;
    public Image characterImage;

    [Header("Character Sprites (Only 3 Poses, No Animation)")]
    public Sprite idleSprite;   // 기본자세 (Character_Sprite_Sheet3_1)
    public Sprite restSprite;   // 휴식자세 (Character_Sprite_Sheet3_43)
    public Sprite attackSprite; // 공격중 자세 (Character_Sprite_Sheet3_35)

    private bool isAttacking = false;
    private Coroutine attackCoroutine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        AutoLoadSpritesIfEmpty();
    }

    public void AutoLoadSpritesIfEmpty()
    {
#if UNITY_EDITOR
        string spriteSheet3Path = "Assets/Sprites/Character_Sprite_Sheet3.png";
        Object[] assets3 = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(spriteSheet3Path);
        var spriteList3 = assets3.OfType<Sprite>().ToList();
        if (spriteList3.Count > 0)
        {
            Dictionary<string, Sprite> dict = spriteList3.ToDictionary(s => s.name, s => s);

            if (idleSprite == null && dict.TryGetValue("Character_Sprite_Sheet3_1", out Sprite s1)) idleSprite = s1;
            if (restSprite == null && dict.TryGetValue("Character_Sprite_Sheet3_43", out Sprite s43)) restSprite = s43;
            if (attackSprite == null && dict.TryGetValue("Character_Sprite_Sheet3_35", out Sprite s35)) attackSprite = s35;
        }
#endif
    }

    private void Start()
    {
        if (characterRect == null) characterRect = GetComponent<RectTransform>();
        if (characterImage == null) characterImage = GetComponent<Image>();

        if (characterRect != null)
        {
            characterRect.sizeDelta = new Vector2(300f, 300f);
            characterRect.anchoredPosition = Vector2.zero;
        }

        if (characterImage != null)
        {
            characterImage.color = Color.white;
            characterImage.preserveAspect = true;
            if (idleSprite != null)
            {
                characterImage.sprite = idleSprite;
            }
        }
    }

    private void Update()
    {
        if (characterImage == null || GameManager.Instance == null) return;

        if (GameManager.Instance.CurrentState == GameManager.GameState.Rest)
        {
            if (isAttacking)
            {
                if (attackCoroutine != null) StopCoroutine(attackCoroutine);
                attackCoroutine = null;
                isAttacking = false;
            }

            if (restSprite != null && characterImage.sprite != restSprite)
            {
                characterImage.sprite = restSprite;
            }
        }
        else if (GameManager.Instance.CurrentState == GameManager.GameState.Combat)
        {
            if (!isAttacking && idleSprite != null && characterImage.sprite != idleSprite)
            {
                characterImage.sprite = idleSprite;
            }
        }
    }

    public void PlayAttackAnimation(float duration = 0.45f)
    {
        if (characterImage == null) return;

        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
        }
        attackCoroutine = StartCoroutine(AttackPoseRoutine(Mathf.Clamp(duration, 0.15f, 0.6f)));
    }

    private IEnumerator AttackPoseRoutine(float duration)
    {
        isAttacking = true;

        if (attackSprite != null)
        {
            characterImage.sprite = attackSprite;
        }

        yield return new WaitForSeconds(duration);

        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameManager.GameState.Rest)
        {
            if (restSprite != null) characterImage.sprite = restSprite;
        }
        else
        {
            if (idleSprite != null) characterImage.sprite = idleSprite;
        }

        isAttacking = false;
        attackCoroutine = null;
    }
}


