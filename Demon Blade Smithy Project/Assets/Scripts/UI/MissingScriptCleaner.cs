#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class MissingScriptCleaner
{
    [MenuItem("YodoSmithy/Clean Missing Scripts")]
    public static void CleanMissingScripts()
    {
        int totalRemoved = 0;
        GameObject[] allObjects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        
        foreach (GameObject obj in allObjects)
        {
            int removedCount = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(obj);
            if (removedCount > 0)
            {
                Debug.Log($"Removed {removedCount} missing scripts from {obj.name}");
                totalRemoved += removedCount;
            }
        }
        
        Debug.Log($"Total missing scripts removed: {totalRemoved}");
    }
}
#endif
