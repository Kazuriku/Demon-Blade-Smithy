#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ViewportFixEditor
{
    [MenuItem("YodoSmithy/Fix Viewport Mask Bug")]
    public static void FixViewport()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas != null)
        {
            Transform[] all = canvas.GetComponentsInChildren<Transform>(true);
            foreach (Transform t in all)
            {
                if (t.name == "Viewport")
                {
                    Image img = t.GetComponent<Image>();
                    if (img != null && img.color == Color.clear)
                    {
                        img.color = Color.white;
                        Debug.Log("Fixed Viewport Image color to allow rendering!");
                        EditorUtility.SetDirty(t.gameObject);
                    }
                }
            }
        }
    }
}
#endif
