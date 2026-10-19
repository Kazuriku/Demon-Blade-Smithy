#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class CharacterVisualSetupEditor
{
    [MenuItem("YodoSmithy/Setup Character Sprite Animation")]
    public static void SetupCharacterAnimation()
    {
        // 1. Load All Sprites from Character_Sprite_Sheet3.png
        string spriteSheetPath = "Assets/Sprites/Character_Sprite_Sheet3.png";
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(spriteSheetPath);
        
        var spriteList = assets.OfType<Sprite>().ToList();
        if (spriteList.Count == 0)
        {
            Debug.LogError($"No sprites found at {spriteSheetPath}!");
            return;
        }

        var dict = spriteList.ToDictionary(s => s.name, s => s);

        // 2. Find CharacterPlaceholder in Scene
        GameObject charObj = GameObject.Find("CharacterPlaceholder");
        if (charObj == null)
        {
            GameObject mainGameCanvas = GameObject.Find("MainGameCanvas");
            if (mainGameCanvas == null) mainGameCanvas = GameObject.Find("Canvas");

            if (mainGameCanvas != null)
            {
                Transform mainView = mainGameCanvas.transform.Find("MainView");
                if (mainView != null)
                {
                    charObj = new GameObject("CharacterPlaceholder");
                    charObj.transform.SetParent(mainView, false);
                }
            }
        }

        if (charObj == null)
        {
            Debug.LogError("Could not find or create CharacterPlaceholder in Scene!");
            return;
        }

        // 3. Configure RectTransform
        RectTransform rect = charObj.GetComponent<RectTransform>();
        if (rect == null) rect = charObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(300f, 300f);
        rect.anchoredPosition = new Vector2(0, 0);

        // 4. Configure Image
        Image img = charObj.GetComponent<Image>();
        if (img == null) img = charObj.AddComponent<Image>();
        
        if (dict.TryGetValue("Character_Sprite_Sheet3_1", out Sprite idle))
        {
            img.sprite = idle;
        }
        img.color = Color.white;
        img.preserveAspect = true;

        // 5. Configure CharacterVisuals Component
        CharacterVisuals visuals = charObj.GetComponent<CharacterVisuals>();
        if (visuals == null) visuals = charObj.AddComponent<CharacterVisuals>();

        visuals.characterRect = rect;
        visuals.characterImage = img;
        if (dict.TryGetValue("Character_Sprite_Sheet3_1", out Sprite s1)) visuals.idleSprite = s1;
        if (dict.TryGetValue("Character_Sprite_Sheet3_2", out Sprite s2)) visuals.walk1Sprite = s2;
        if (dict.TryGetValue("Character_Sprite_Sheet3_3", out Sprite s3)) visuals.walk2Sprite = s3;
        if (dict.TryGetValue("Character_Sprite_Sheet3_7", out Sprite s7)) visuals.readySprite = s7;
        if (dict.TryGetValue("Character_Sprite_Sheet3_35", out Sprite s35)) visuals.attackSprite = s35;
        if (dict.TryGetValue("Character_Sprite_Sheet3_41", out Sprite s41)) visuals.kneelSprite = s41;
        if (dict.TryGetValue("Character_Sprite_Sheet3_43", out Sprite s43)) visuals.sitRestSprite = s43;

        EditorUtility.SetDirty(charObj);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(charObj.scene);

        Debug.Log("Successfully configured CharacterVisuals with Character_Sprite_Sheet3 sprites!");
    }
}
#endif
