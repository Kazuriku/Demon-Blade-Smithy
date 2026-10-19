#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public class InputFixEditor
{
    [MenuItem("YodoSmithy/Fix Input Module")]
    public static void FixInput()
    {
        EventSystem es = Object.FindFirstObjectByType<EventSystem>();
        if (es != null)
        {
            var standalone = es.GetComponent<StandaloneInputModule>();
            if (standalone != null)
            {
                Object.DestroyImmediate(standalone);
                Debug.Log("Removed old StandaloneInputModule.");
            }

#if ENABLE_INPUT_SYSTEM
            var inputSystemModule = es.GetComponent<InputSystemUIInputModule>();
            if (inputSystemModule == null)
            {
                es.gameObject.AddComponent<InputSystemUIInputModule>();
                Debug.Log("Added InputSystemUIInputModule.");
            }
#else
            Debug.LogWarning("Input System Package is not enabled. Cannot add InputSystemUIInputModule.");
#endif
            EditorUtility.SetDirty(es.gameObject);
        }
        else
        {
            Debug.LogWarning("No EventSystem found in the scene.");
        }
    }
}
#endif
