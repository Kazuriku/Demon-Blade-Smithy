using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class EffectManager : MonoBehaviour
{
    public static EffectManager Instance { get; private set; }

    public Transform combatViewTransform; // Where to spawn effects

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void SpawnDamageText(float damage, Vector2 position)
    {
        if (combatViewTransform == null) return;

        // Create Text Object
        GameObject txtObj = new GameObject("DamageText");
        txtObj.transform.SetParent(combatViewTransform, false);
        
        RectTransform rect = txtObj.AddComponent<RectTransform>();
        rect.anchoredPosition = position + new Vector2(Random.Range(-20f, 20f), Random.Range(-10f, 10f));
        
        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        tmp.text = $"-{Mathf.CeilToInt(damage)}";
        tmp.color = Color.red;
        tmp.fontSize = 45;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;

        StartCoroutine(AnimateDamageText(txtObj, tmp, rect));
    }

    private IEnumerator AnimateDamageText(GameObject obj, TextMeshProUGUI tmp, RectTransform rect)
    {
        float duration = 0.8f;
        float elapsed = 0f;
        Vector2 startPos = rect.anchoredPosition;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // Move up
            rect.anchoredPosition = startPos + new Vector2(0, t * 100f);

            // Fade out
            Color c = tmp.color;
            c.a = 1f - t;
            tmp.color = c;

            yield return null;
        }

        Destroy(obj);
    }

    public void SpawnSlashEffect(Vector2 position)
    {
        if (combatViewTransform == null) return;

        // Create Slash Line Object
        GameObject slashObj = new GameObject("SlashEffect");
        slashObj.transform.SetParent(combatViewTransform, false);
        
        RectTransform rect = slashObj.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(200, 10);
        
        // Random rotation for variation
        rect.localRotation = Quaternion.Euler(0, 0, Random.Range(-45f, 45f));

        Image img = slashObj.AddComponent<Image>();
        img.color = Color.white; // Bright white slash

        StartCoroutine(AnimateSlash(slashObj, img, rect));
    }

    private IEnumerator AnimateSlash(GameObject obj, Image img, RectTransform rect)
    {
        float duration = 0.15f; // Very fast slash
        float elapsed = 0f;
        Vector2 startSize = rect.sizeDelta;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // Expand then shrink
            if (t < 0.5f)
                rect.sizeDelta = new Vector2(startSize.x + (t * 200f), startSize.y + (t * 10f));
            else
                rect.sizeDelta = new Vector2(startSize.x - (t * 100f), startSize.y - (t * 10f));

            // Fade out fast
            Color c = img.color;
            c.a = 1f - t;
            img.color = c;

            yield return null;
        }

        Destroy(obj);
    }

    public void TriggerScreenShake(float intensity = 8f, float duration = 0.15f)
    {
        if (combatViewTransform != null)
        {
            StartCoroutine(ScreenShakeRoutine(combatViewTransform, intensity, duration));
        }
    }

    private IEnumerator ScreenShakeRoutine(Transform target, float intensity, float duration)
    {
        Vector3 initialPos = target.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float damper = 1.0f - (elapsed / duration);
            float x = Random.Range(-1f, 1f) * intensity * damper;
            float y = Random.Range(-1f, 1f) * intensity * damper;
            target.localPosition = initialPos + new Vector3(x, y, 0);
            yield return null;
        }

        target.localPosition = initialPos;
    }

    public GameObject highTierBannerObj;
    public TextMeshProUGUI highTierTitleText;
    public TextMeshProUGUI highTierDescText;
    private Coroutine highTierBannerCoroutine;

    public void TriggerHitFlash(Image targetImage)
    {
        if (targetImage != null)
        {
            StartCoroutine(HitFlashRoutine(targetImage));
        }
    }

    private IEnumerator HitFlashRoutine(Image img)
    {
        Color original = img.color;
        img.color = new Color(1f, 0.3f, 0.3f, 1f); // Reddish flash
        yield return new WaitForSeconds(0.08f);
        if (img != null)
        {
            img.color = original;
        }
    }

    public void ShowHighTierKatanaBanner(KatanaData katana)
    {
        if (katana == null) return;

        if (highTierBannerObj == null)
        {
            GameObject mainCanvas = GameObject.Find("MainGameCanvas");
            if (mainCanvas != null)
            {
                Transform bannerTrans = mainCanvas.transform.Find("HighTierBanner");
                if (bannerTrans != null)
                {
                    highTierBannerObj = bannerTrans.gameObject;
                    highTierTitleText = bannerTrans.Find("TitleText")?.GetComponent<TextMeshProUGUI>();
                    highTierDescText = bannerTrans.Find("DescText")?.GetComponent<TextMeshProUGUI>();
                }
            }
        }

        string title;
        Color titleColor;
        switch (katana.rarity)
        {
            case Rarity.Yodo:
                title = "★★★ 요도(YODO) 각성!! ★★★";
                titleColor = new Color(1f, 0.85f, 0.15f, 1f);
                break;
            case Rarity.Mythic:
                title = "★★ 신화(MYTHIC) 신검 강림! ★★";
                titleColor = new Color(1f, 0.25f, 0.45f, 1f);
                break;
            default:
                title = "★ 전설(LEGENDARY) 명검 탄생! ★";
                titleColor = new Color(1f, 0.62f, 0.20f, 1f);
                break;
        }

        string desc = $"{katana.katanaName}  (ATK {katana.baseAttack:N0} / SPD {katana.attackSpeedModifier:F2}x)";

        TriggerScreenShake(10f, 0.25f);

        if (highTierBannerObj != null)
        {
            if (highTierTitleText != null)
            {
                highTierTitleText.text = title;
                highTierTitleText.color = titleColor;
            }
            if (highTierDescText != null)
            {
                highTierDescText.text = desc;
            }

            if (highTierBannerCoroutine != null) StopCoroutine(highTierBannerCoroutine);
            highTierBannerCoroutine = StartCoroutine(AnimateHighTierBannerRoutine());
        }
        else
        {
            ShowToastMessage($"{title}\n{desc}", titleColor);
        }
    }

    private IEnumerator AnimateHighTierBannerRoutine()
    {
        highTierBannerObj.SetActive(true);
        RectTransform rect = highTierBannerObj.GetComponent<RectTransform>();
        CanvasGroup cg = highTierBannerObj.GetComponent<CanvasGroup>();
        if (cg == null) cg = highTierBannerObj.AddComponent<CanvasGroup>();

        cg.alpha = 1f;
        float popDuration = 0.22f;
        float elapsed = 0f;
        while (elapsed < popDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / popDuration;
            float scale = t < 0.7f
                ? Mathf.Lerp(0.55f, 1.08f, t / 0.7f)
                : Mathf.Lerp(1.08f, 1.0f, (t - 0.7f) / 0.3f);
            rect.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }
        rect.localScale = Vector3.one;

        yield return new WaitForSeconds(2.0f);

        float fadeDuration = 0.45f;
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = 1f - (elapsed / fadeDuration);
            yield return null;
        }

        cg.alpha = 1f;
        highTierBannerObj.SetActive(false);
    }

    public void ShowToastMessage(string message, Color textColor)
    {
        GameObject mainCanvas = GameObject.Find("MainGameCanvas");
        Transform parentTrans = mainCanvas != null ? mainCanvas.transform.Find("MainView") : combatViewTransform;
        if (parentTrans == null) return;

        GameObject toastObj = new GameObject("ToastNotification", typeof(RectTransform));
        toastObj.transform.SetParent(parentTrans, false);
        RectTransform rect = toastObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.1f, 0.45f);
        rect.anchorMax = new Vector2(0.9f, 0.60f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = toastObj.AddComponent<TextMeshProUGUI>();
        if (highTierTitleText != null && highTierTitleText.font != null)
        {
            tmp.font = highTierTitleText.font;
        }
        tmp.text = message;
        tmp.color = textColor;
        tmp.fontSize = 30;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;

        StartCoroutine(AnimateDamageText(toastObj, tmp, rect));
    }
}

