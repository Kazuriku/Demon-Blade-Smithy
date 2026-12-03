#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using System.Collections.Generic;

public class MonsterSpriteAutoSlicer
{
    [MenuItem("YodoSmithy/Slice Monster Sprite Sheets")]
    public static void SliceAllMonsterSheets()
    {
        SliceSheet4();
        SliceSheet3();
        SliceSheet5();
        AssetDatabase.Refresh();
        Debug.Log("Successfully sliced Monster Sprite Sheets 3, 4, and 5!");
    }

    private static void ApplySpriteRects(TextureImporter importer, List<SpriteRect> rects)
    {
        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
        dataProvider.InitSpriteEditorDataProvider();
        dataProvider.SetSpriteRects(rects.ToArray());
        dataProvider.Apply();
        EditorUtility.SetDirty(importer);
        importer.SaveAndReimport();
    }

    public static void SliceSheet4()
    {
        string path = "Assets/Sprites/Monster_Sprite_Sheet4.png";
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.isReadable = true;
        importer.filterMode = FilterMode.Bilinear;
        importer.maxTextureSize = 2048;

        int cols = 3;
        int rows = 2;
        int cellW = 512;
        int cellH = 512;

        string[] names = new string[]
        {
            "Monster_4_Monk", "Monster_4_Golem", "Monster_4_DemonBat",        // Bottom row (y=0)
            "Monster_4_FireOni", "Monster_4_AquaBeast", "Monster_4_GhostFox"   // Top row (y=512)
        };

        List<SpriteRect> rectList = new List<SpriteRect>();
        int idx = 0;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                SpriteRect sr = new SpriteRect
                {
                    name = names[idx++],
                    rect = new Rect(c * cellW, r * cellH, cellW, cellH),
                    pivot = new Vector2(0.5f, 0.5f),
                    alignment = SpriteAlignment.Center,
                    spriteID = GUID.Generate()
                };
                rectList.Add(sr);
            }
        }

        ApplySpriteRects(importer, rectList);
        Debug.Log("Sliced Monster_Sprite_Sheet4 into 6 monster sprites.");
    }

    public static void SliceSheet3()
    {
        string path = "Assets/Sprites/Monster_Sprite_Sheet3.png";
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.isReadable = true;
        importer.filterMode = FilterMode.Bilinear;
        importer.maxTextureSize = 2048;

        int cols = 4;
        int rows = 3;
        int cellW = 384;
        int cellH = 341; // 1024 / 3 ~ 341.3

        List<SpriteRect> rectList = new List<SpriteRect>();
        int idx = 0;
        // In Unity textures, y=0 is bottom
        for (int r = rows - 1; r >= 0; r--)
        {
            for (int c = 0; c < cols; c++)
            {
                SpriteRect sr = new SpriteRect
                {
                    name = $"Monster_3_OniBoss_{idx++}",
                    rect = new Rect(c * cellW, r * cellH, cellW, cellH),
                    pivot = new Vector2(0.5f, 0.5f),
                    alignment = SpriteAlignment.Center,
                    spriteID = GUID.Generate()
                };
                rectList.Add(sr);
            }
        }

        ApplySpriteRects(importer, rectList);
        Debug.Log("Sliced Monster_Sprite_Sheet3 into 12 Oni Boss animation sprites.");
    }

    public static void SliceSheet5()
    {
        string path = "Assets/Sprites/Monster_Sprite_Sheet5.png";
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.isReadable = true;
        importer.filterMode = FilterMode.Bilinear;
        importer.maxTextureSize = 2048;

        int cols = 3;
        int rows = 3;
        int cellW = 512;
        int cellH = 341;

        List<SpriteRect> rectList = new List<SpriteRect>();
        int idx = 0;
        for (int r = rows - 1; r >= 0; r--)
        {
            for (int c = 0; c < cols; c++)
            {
                SpriteRect sr = new SpriteRect
                {
                    name = $"Monster_5_Species_{idx++}",
                    rect = new Rect(c * cellW, r * cellH, cellW, cellH),
                    pivot = new Vector2(0.5f, 0.5f),
                    alignment = SpriteAlignment.Center,
                    spriteID = GUID.Generate()
                };
                rectList.Add(sr);
            }
        }

        ApplySpriteRects(importer, rectList);
        Debug.Log("Sliced Monster_Sprite_Sheet5 into 9 Species sprites.");
    }
}
#endif
