#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class Palata13Build
{
    public static void BuildAndroid()
    {
        try
        {
            Palata13SceneBuilder.Build();
            PlayerSettings.productName = "ПАЛАТА № 13";
            PlayerSettings.companyName = "ZOLOVMI STUDIO";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.zolovmi.palata13");
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;

            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0) throw new System.Exception("No enabled scenes in Build Settings.");
            System.IO.Directory.CreateDirectory("build/Android");
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = "build/Android/PALATA13.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("Android build failed: " + report.summary.result + ", errors: " + report.summary.totalErrors);
            Debug.Log("PALATA 13 APK created: " + options.locationPathName);
            EditorApplication.Exit(0);
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
    }
}
#endif
