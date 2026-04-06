using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class QuickAPKBuilder
{
    [MenuItem("Tools/Build APK (1 Click)")]
    public static void BuildAPK()
    {
        string path = "Builds/MyGame.apk";

        // Đảm bảo folder tồn tại
        System.IO.Directory.CreateDirectory("Builds");

        // Bỏ AppBundle để build APK
        PlayerSettings.Android.useCustomKeystore = false;
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;

        BuildPlayerOptions buildOptions = new BuildPlayerOptions
        {
            scenes = new[] {
                "Assets/Scenes/MainMenu.unity", 
                "Assets/Scenes/LevelSelect.unity",
                "Assets/Scenes/GameScene.unity"
            },
            locationPathName = path,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        Debug.Log("Building APK...");

        BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("BUILD APK THÀNH CÔNG: " + path);
            EditorUtility.RevealInFinder(path);
        }
        else
        {
            Debug.LogError("BUILD APK THẤT BẠI!");
        }
    }
}