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
}

