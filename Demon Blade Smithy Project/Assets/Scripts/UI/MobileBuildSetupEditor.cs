#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.UI;

public class MobileBuildSetupEditor : Editor
{
    private const string AppIconPath = "Assets/Sprites/UI_DarkOriental/AppIcon_YodoSmithy.png";
    private const string MainScenePath = "Assets/Scenes/MainScene.unity";

    [MenuItem("YodoSmithy/Setup Mobile SafeArea & Android Build Settings")]
    public static void SetupMobileAndBuildSettings()
    {
        // 1. Attach SafeAreaFitter and standardize CanvasScaler across all Canvases in the scene
        Canvas[] allCanvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int fittedCanvases = 0;
        foreach (Canvas c in allCanvases)
        {
            if (c == null || !c.isRootCanvas) continue;

            CanvasScaler scaler = c.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = c.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            SafeAreaFitter fitter = c.GetComponent<SafeAreaFitter>();
            if (fitter == null) fitter = c.gameObject.AddComponent<SafeAreaFitter>();

            EditorUtility.SetDirty(c.gameObject);
            fittedCanvases++;
        }

        // 2. Configure PlayerSettings (Company, Product Name, Version, Portrait Lock)
        PlayerSettings.companyName = "YodoSmithyStudio";
        PlayerSettings.productName = "요도 대장간";
        PlayerSettings.bundleVersion = "1.0.0";

        // Portrait Orientation Lock
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.allowedAutorotateToPortrait = true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = false;
        PlayerSettings.allowedAutorotateToLandscapeRight = false;

        // 3. Configure Android Specific Settings
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.yodosmithy.demonbladesmithy");
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.yodosmithy.demonbladesmithy");
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.renderOutsideSafeArea = true;

        // 4. Assign App Icon across Default, Android, and Standalone
        Texture2D appIcon = AssetDatabase.LoadAssetAtPath<Texture2D>(AppIconPath);
        if (appIcon != null)
        {
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new Texture2D[] { appIcon }, IconKind.Any);
        }

        // 5. Register MainScene.unity in EditorBuildSettings.scenes
        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>();
        buildScenes.Add(new EditorBuildSettingsScene(MainScenePath, true));
        EditorBuildSettings.scenes = buildScenes.ToArray();

        AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log($"Mobile SafeArea & Android Build Settings Configured! ({fittedCanvases} root canvases fitted with SafeAreaFitter, Portrait Locked, Package ID: com.yodosmithy.demonbladesmithy)");
    }
}
#endif
