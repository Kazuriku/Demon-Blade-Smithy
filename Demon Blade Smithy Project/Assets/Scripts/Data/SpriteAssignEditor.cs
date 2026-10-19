#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class SpriteAssignEditor
{
    [MenuItem("YodoSmithy/Assign Test Sprite to Katanas")]
    public static void AssignSprite()
    {
        // 1. Find Test_Sprite in Assets/Sprites
        string[] spriteGuids = AssetDatabase.FindAssets("Test_Sprite t:Sprite");
        if (spriteGuids.Length == 0)
        {
            spriteGuids = AssetDatabase.FindAssets("Test_Sprite t:Texture2D");
        }
        
        Sprite testSprite = null;
        if (spriteGuids.Length > 0)
        {
            string path = AssetDatabase.GUIDToAssetPath(spriteGuids[0]);
            testSprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            
            // If it's loaded as Texture2D, try getting the Sprite representation
            if (testSprite == null)
            {
                Object[] allAssets = AssetDatabase.LoadAllAssetsAtPath(path);
                foreach (Object obj in allAssets)
                {
                    if (obj is Sprite)
                    {
                        testSprite = (Sprite)obj;
                        break;
                    }
                }
            }
        }

        if (testSprite == null)
        {
            Debug.LogError("Could not find a Sprite named 'Test_Sprite' in the project.");
            return;
        }

        // 2. Assign to all KatanaData
        string[] katanaGuids = AssetDatabase.FindAssets("t:KatanaData");
        foreach (string guid in katanaGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            KatanaData kd = AssetDatabase.LoadAssetAtPath<KatanaData>(path);
            if (kd != null)
            {
                kd.icon = testSprite;
                EditorUtility.SetDirty(kd);
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"Successfully assigned '{testSprite.name}' to {katanaGuids.Length} KatanaData assets.");
    }
}
#endif
