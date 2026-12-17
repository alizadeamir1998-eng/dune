using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BuildAutomation
{
    private const string ScenePath = "Assets/Scenes/DuneTouch.unity";

    public static void BuildAndroid()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.transform.position = new Vector3(0f, 0f, -10f);
        camera.backgroundColor = new Color(0.10f, 0.075f, 0.045f);
        camera.clearFlags = CameraClearFlags.SolidColor;

        GameObject gameObject = new GameObject("DuneGame");
        gameObject.AddComponent<DuneGame>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();

        PlayerSettings.companyName = "HaniStar";
        PlayerSettings.productName = "Dune II Touch Prototype";
        PlayerSettings.applicationIdentifier = "com.hanistar.dune.touch";
        PlayerSettings.bundleVersion = "0.1.0";
        PlayerSettings.Android.minSdkVersion = Android最低();
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        Directory.CreateDirectory("Builds/Android");
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "Builds/Android/DuneTouch.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Android build failed: " + report.summary.result);
        Debug.Log("DuneTouch APK built: " + report.summary.outputPath);
    }

    private static AndroidSdkVersions Android最低()
    {
        return AndroidSdkVersions.AndroidApiLevel26;
    }
}
