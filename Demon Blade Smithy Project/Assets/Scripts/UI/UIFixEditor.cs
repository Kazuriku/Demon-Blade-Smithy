#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class UIFixEditor
{
    [MenuItem("YodoSmithy/Fix UI Overlap")]
    public static void FixOverlap()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        // Move Resource Area to the very top (95% to 100%)
        Transform resourceArea = canvas.transform.Find("ResourceArea");
        if (resourceArea != null)
        {
            RectTransform rect = resourceArea.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0.95f);
            rect.anchorMax = new Vector2(1, 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Debug.Log("Moved Resource Area.");
        }

        // Move HP Bar lower down within the CombatView (60% to 75%)
        Transform combatView = canvas.transform.Find("CombatView");
        if (combatView != null)
        {
            Transform hpBar = combatView.Find("MonsterHPBar");
            if (hpBar != null)
            {
                RectTransform rect = hpBar.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.1f, 0.6f);
                rect.anchorMax = new Vector2(0.9f, 0.75f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                Debug.Log("Moved Monster HP Bar.");
            }
        }

        EditorUtility.SetDirty(canvas.gameObject);
        Debug.Log("UI Overlap Fixed.");
    }
}
#endif
