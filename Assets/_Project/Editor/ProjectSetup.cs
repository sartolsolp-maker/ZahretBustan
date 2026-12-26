using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Zahret.EditorTools
{
    /// <summary>ينشئ أصول URP ويضبط إعدادات Android تلقائياً عند أول فتح.</summary>
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        const string Settings = "Assets/_Project/Settings";
        static readonly string[] Scenes = new[] { "Boot", "MainMenu", "DrivingCity" }
            .Select(n => "Assets/_Project/Scenes/" + n + ".unity").ToArray();

        static ProjectSetup()
        {
            EditorApplication.delayCall += () =>
            {
                if (!File.Exists(Settings + "/URP_Mobile.asset")) Apply();
            };
        }

        [MenuItem("Zahret/1. Setup Project")]
        public static void Apply()
        {
            Directory.CreateDirectory(Settings);
            AssetDatabase.Refresh();
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Settings + "/URP_Mobile.asset");
            if (pipeline == null)
            {
                var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, Settings + "/URP_Renderer.asset");
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                pipeline.shadowDistance = 45;
                AssetDatabase.CreateAsset(pipeline, Settings + "/URP_Mobile.asset");
            }
            GraphicsSettings.defaultRenderPipeline = pipeline;
            int current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipeline;
            }
            QualitySettings.SetQualityLevel(current, true);

            // مواد أساسية داخل Resources حتى لا تُحذف الـ shaders من البناء
            Material("BaseLit", "Universal Render Pipeline/Lit");
            Material("BaseUnlit", "Universal Render Pipeline/Unlit");

            PlayerSettings.companyName = "Zahret Bustan";
            PlayerSettings.productName = "مندوب المبيعات";
            PlayerSettings.bundleVersion = "0.1.0";
            var android = NamedBuildTarget.Android;
            PlayerSettings.SetApplicationIdentifier(android, "com.zahretbustan.salesman");
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Resources/icon.png");
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            EditorBuildSettings.scenes = Scenes.Select(p => new EditorBuildSettingsScene(p, true)).ToArray();
            UseLegacyInput();
            AssetDatabase.SaveAssets();
            Debug.Log("[Zahret] Project setup done.");
        }

        static void Material(string name, string shader)
        {
            string path = "Assets/_Project/Resources/" + name + ".mat";
            if (!File.Exists(path)) AssetDatabase.CreateAsset(new Material(Shader.Find(shader)), path);
        }

        static void UseLegacyInput()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            var p = so.FindProperty("activeInputHandler");
            if (p == null || p.intValue == 0) return;
            p.intValue = 0;
            so.ApplyModifiedProperties();
            Debug.LogWarning("[Zahret] Input handling changed: restart the Unity Editor before building.");
        }

        [MenuItem("Zahret/2. Build Android APK")]
        public static void BuildApk()
        {
            Apply();
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-customBuildPath");
            string path = i >= 0 && i + 1 < args.Length ? args[i + 1] : "Builds/Android/ZahretBustan.apk";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = path,
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Android build failed: " + report.summary.result);
            Debug.Log("[Zahret] APK: " + path);
        }
    }
}
