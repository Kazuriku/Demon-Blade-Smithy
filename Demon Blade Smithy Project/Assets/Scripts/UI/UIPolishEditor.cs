#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIPolishEditor
{
    [MenuItem("YodoSmithy/Polish UI (Fix Overlap & Add Rest Text)")]
    public static void PolishUI()
    {
        GameObject mainGameCanvas = GameObject.Find("MainGameCanvas");
        if (mainGameCanvas == null) mainGameCanvas = GameObject.Find("Canvas");

        if (mainGameCanvas == null)
        {
            Debug.LogError("MainGameCanvas not found.");
            return;
        }

        Transform combatView = mainGameCanvas.transform.Find("CombatView");
        if (combatView != null)
        {
            // 1. Fix StageText overlap
            Transform stageTxtTrans = combatView.Find("StageText");
            if (stageTxtTrans != null)
            {
                RectTransform rect = stageTxtTrans.GetComponent<RectTransform>();
                // Move it slightly lower to avoid ResourcePanel
                rect.anchorMin = new Vector2(0.5f, 0.7f);
                rect.anchorMax = new Vector2(0.95f, 0.85f);
                EditorUtility.SetDirty(stageTxtTrans.gameObject);
            }

            // 2. Add Rest Text
            Transform restTxtTrans = combatView.Find("RestText");
            TextMeshProUGUI restTmp = null;
            if (restTxtTrans == null)
            {
                GameObject restObj = new GameObject("RestText");
                restObj.transform.SetParent(combatView, false);
                RectTransform rect = restObj.AddComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.2f, 0.4f);
                rect.anchorMax = new Vector2(0.8f, 0.6f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                
                restTmp = restObj.AddComponent<TextMeshProUGUI>();
                restTmp.text = "RESTING...";
                restTmp.alignment = TextAlignmentOptions.Center;
                restTmp.fontSize = 60;
                restTmp.color = Color.red;
                restTmp.fontStyle = FontStyles.Bold;
                
                restObj.SetActive(false); // Hidden by default
            }
            else
            {
                restTmp = restTxtTrans.GetComponent<TextMeshProUGUI>();
            }

            // Assign to UIManager
            UIManager uiManager = Object.FindFirstObjectByType<UIManager>(FindObjectsInactive.Include);
            if (uiManager != null)
            {
                uiManager.restText = restTmp;
                EditorUtility.SetDirty(uiManager);
            }
        }
        
        Debug.Log("UI Polish Complete: StageText moved, RestText added.");
    }
}
#endif
