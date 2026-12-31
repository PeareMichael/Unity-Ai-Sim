#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnityAiSim.Editor
{
    public static class AndroidGen1Builder
    {
        private const string ScenePath = "Assets/World/FirstWorld.unity";
        private const string OutputPath = "Build/Android/UnityAiSim-Gen1.apk";

        [MenuItem("World/Configure Xperia L3 Android Target")]
        public static void ConfigureTarget()
        {
            PlayerSettings.productName = "Unity AI Sim";
            PlayerSettings.applicationIdentifier = "com.pearemichael.unityaisim";
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel27;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
            EditorUtility.DisplayDialog("Android target configured",
                "Minimum Android API: 27 (Android 8.1). ARMv7 + ARM64. OpenGL ES 3.0. This targets the Xperia L3 baseline.", "OK");
        }

        [MenuItem("World/Build Xperia L3 Android APK")]
        public static void BuildApk()
        {
            if (!File.Exists(ScenePath))
            {
                EditorUtility.DisplayDialog("First World missing",
                    "Run World → Build First World before building the Android APK.", "OK");
                return;
            }

            ConfigureTarget();
            Directory.CreateDirectory("Build/Android");
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            bool success = report.summary.result == BuildResult.Succeeded;
            EditorUtility.DisplayDialog(success ? "Android build complete" : "Android build failed",
                success ? "APK created at " + OutputPath + "\nInstall it on the Xperia L3 to test Gen 1."
                        : "Build result: " + report.summary.result + "\nCheck the Unity Console for errors.", "OK");
        }
    }
}
#endif
