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

    [Header("Character_Sprite_Sheet3 Sprites")]
    public Sprite idleSprite;      // Character_Sprite_Sheet3_1 (Standing Idle)
    public Sprite walk1Sprite;     // Character_Sprite_Sheet3_2 (Walk 1)
    public Sprite walk2Sprite;     // Character_Sprite_Sheet3_3 (Walk 2)
    public Sprite readySprite;     // Character_Sprite_Sheet3_7 (Katana Draw / Upper Stance)
    public Sprite attackSprite;    // Character_Sprite_Sheet3_35 (Wide Slash / Combat Stance)
    public Sprite kneelSprite;     // Character_Sprite_Sheet3_41 (Kneeling)
    public Sprite sitRestSprite;   // Character_Sprite_Sheet3_43 (Sitting Rest)

    private Vector2 originalPosition;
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
        string spriteSheetPath = "Assets/Sprites/Character_Sprite_Sheet3.png";
        Object[] assets = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(spriteSheetPath);
        var spriteList = assets.OfType<Sprite>().ToList();
        if (spriteList.Count > 0)
        {
            Dictionary<string, Sprite> dict = spriteList.ToDictionary(s => s.name, s => s);

            if (dict.TryGetValue("Character_Sprite_Sheet3_1", out Sprite s1)) idleSprite = s1;
            if (dict.TryGetValue("Character_Sprite_Sheet3_2", out Sprite s2)) walk1Sprite = s2;
            if (dict.TryGetValue("Character_Sprite_Sheet3_3", out Sprite s3)) walk2Sprite = s3;
            if (dict.TryGetValue("Character_Sprite_Sheet3_7", out Sprite s7)) readySprite = s7;
            if (dict.TryGetValue("Character_Sprite_Sheet3_35", out Sprite s35)) attackSprite = s35;
            if (dict.TryGetValue("Character_Sprite_Sheet3_41", out Sprite s41)) kneelSprite = s41;
            if (dict.TryGetValue("Character_Sprite_Sheet3_43", out Sprite s43)) sitRestSprite = s43;
        }
#endif
    }

    private void Start()
    {
        if (characterRect == null) characterRect = GetComponent<RectTransform>();
        if (characterImage == null) characterImage = GetComponent<Image>();

        if (characterRect != null)
        {
            originalPosition = characterRect.anchoredPosition;
            characterRect.sizeDelta = new Vector2(300f, 300f);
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
        if (characterRect == null || characterImage == null) return;

        if (!isAttacking && GameManager.Instance != null)
        {
            if (GameManager.Instance.CurrentState == GameManager.GameState.Combat)
            {
                // Breathing idle
                float breathing = Mathf.Sin(Time.time * 3f) * 4f;
                characterRect.anchoredPosition = originalPosition + new Vector2(0, breathing);
                
                if (idleSprite != null && characterImage.sprite != idleSprite)
                {
                    characterImage.sprite = idleSprite;
                }
            }
            else if (GameManager.Instance.CurrentState == GameManager.GameState.Rest)
            {
                characterRect.anchoredPosition = originalPosition + new Vector2(0, -20f);
                Sprite targetRest = sitRestSprite != null ? sitRestSprite : kneelSprite;
                if (targetRest != null && characterImage.sprite != targetRest)
                {
                    characterImage.sprite = targetRest;
                }
            }
        }
    }

    public void PlayAttackAnimation()
    {
        if (characterRect == null || characterImage == null) return;

        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
        }
        attackCoroutine = StartCoroutine(AttackSequenceRoutine());
    }

    private IEnumerator AttackSequenceRoutine()
    {
        isAttacking = true;

        // Step 1: Draw / Ready Stance
        if (readySprite != null)
        {
            characterImage.sprite = readySprite;
        }
        characterRect.anchoredPosition = originalPosition + new Vector2(0, 15f);
        yield return new WaitForSeconds(0.08f);

        // Step 2: Slash / Wide Combat Stance
        if (attackSprite != null)
        {
            characterImage.sprite = attackSprite;
        }
        characterRect.anchoredPosition = originalPosition + new Vector2(10f, 45f);
        yield return new WaitForSeconds(0.12f);

        // Step 3: Return to Idle Stance
        characterRect.anchoredPosition = originalPosition;
        if (idleSprite != null)
        {
            characterImage.sprite = idleSprite;
        }

        isAttacking = false;
        attackCoroutine = null;
    }
}


