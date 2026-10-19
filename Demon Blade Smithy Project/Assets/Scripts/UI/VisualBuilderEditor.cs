#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class VisualBuilderEditor : Editor
{
    [MenuItem("YodoSmithy/Setup Visuals (2D Placeholder)")]
    public static void SetupVisuals()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("No Canvas found!");
            return;
        }

        // Add EffectManager to Managers if missing
        GameObject managers = GameObject.Find("Managers");
        if (managers != null && managers.GetComponent<EffectManager>() == null)
        {
            EffectManager em = managers.AddComponent<EffectManager>();
            em.combatViewTransform = canvas.transform.Find("CombatView");
            Debug.Log("Added EffectManager to Managers.");
        }

        // Setup Character in MainView
        Transform mainView = canvas.transform.Find("MainView");
        if (mainView != null)
        {
            Transform existingChar = mainView.Find("CharacterPlaceholder");
            if (existingChar == null)
            {
                GameObject charObj = new GameObject("CharacterPlaceholder");
                charObj.transform.SetParent(mainView, false);
                
                RectTransform rect = charObj.AddComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(200, 300);
                rect.anchoredPosition = new Vector2(0, 0);

                Image img = charObj.AddComponent<Image>();
                img.color = Color.cyan; // Placeholder color for character

                CharacterVisuals visuals = charObj.AddComponent<CharacterVisuals>();
                visuals.characterRect = rect;
                visuals.characterImage = img;

                Debug.Log("Character placeholder created.");
            }
        }

        // Setup Monster in CombatView
        Transform combatView = canvas.transform.Find("CombatView");
        if (combatView != null)
        {
            Transform existingMonster = combatView.Find("MonsterPlaceholder");
            if (existingMonster == null)
            {
                GameObject monsterObj = new GameObject("MonsterPlaceholder");
                monsterObj.transform.SetParent(combatView, false);
                monsterObj.transform.SetSiblingIndex(0); // Put it behind HP bar
                
                RectTransform rect = monsterObj.AddComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 0.4f);
                rect.anchorMax = new Vector2(0.5f, 0.4f);
                rect.sizeDelta = new Vector2(150, 150);
                rect.anchoredPosition = new Vector2(0, 0);

                Image img = monsterObj.AddComponent<Image>();
                img.color = Color.magenta; // Placeholder color for monster

                Debug.Log("Monster placeholder created.");
            }
        }

        EditorUtility.SetDirty(canvas.gameObject);
        Debug.Log("Visual setup complete. Ready for 2D Sprite swapping.");
    }
}
#endif
