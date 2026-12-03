#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class CharacterVisualSetupEditor
{
    private const string Sheet3Path = "Assets/Sprites/Character_Sprite_Sheet3.png";

    [MenuItem("YodoSmithy/Setup Character Sprite Animation")]
    public static void SetupCharacterAnimation()
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(Sheet3Path);
        var spriteList = assets.OfType<Sprite>().ToList();
        if (spriteList.Count == 0)
        {
            Debug.LogError($"No sprites found at {Sheet3Path}!");
            return;
        }

        var dict = spriteList.ToDictionary(s => s.name, s => s);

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

        RectTransform rect = charObj.GetComponent<RectTransform>();
        if (rect == null) rect = charObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(300f, 300f);
        rect.anchoredPosition = Vector2.zero;

        Image img = charObj.GetComponent<Image>();
        if (img == null) img = charObj.AddComponent<Image>();
        if (dict.TryGetValue("Character_Sprite_Sheet3_1", out Sprite idle))
        {
            img.sprite = idle;
        }
        img.color = Color.white;
        img.preserveAspect = true;

        CharacterVisuals visuals = charObj.GetComponent<CharacterVisuals>();
        if (visuals == null) visuals = charObj.AddComponent<CharacterVisuals>();

        visuals.characterRect = rect;
        visuals.characterImage = img;
        if (dict.TryGetValue("Character_Sprite_Sheet3_1", out Sprite s1)) visuals.idleSprite = s1;
        if (dict.TryGetValue("Character_Sprite_Sheet3_43", out Sprite s43)) visuals.restSprite = s43;
        if (dict.TryGetValue("Character_Sprite_Sheet3_35", out Sprite s35)) visuals.attackSprite = s35;

        EditorUtility.SetDirty(visuals);
        EditorUtility.SetDirty(charObj);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(charObj.scene);

        Debug.Log("Configured CharacterVisuals with 3 static poses (기본자세 / 휴식자세 / 공격중 자세)!");
    }
}
#endif
