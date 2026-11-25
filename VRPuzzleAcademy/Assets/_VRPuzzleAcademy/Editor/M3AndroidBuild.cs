using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace VRPuzzleAcademy.Editor
{
    public static class M3AndroidBuild
    {
        private const string ScenePath = "Assets/_VRPuzzleAcademy/Scenes/MainScene.unity";
        private const string PackageName = "com.vrpuzzleacademy.game";
        private const string ApkPath = "Builds/Android/VRPuzzleAcademy-Quest2-v0.3-m3.apk";

        [MenuItem("VR Puzzle Academy/M3/Build Quest 2 quiz APK")]
        public static void BuildQuestQuizApk()
        {
            if (PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android) != PackageName)
                throw new InvalidOperationException($"Android package name debe ser {PackageName}.");
            if (PlayerSettings.bundleVersion != "0.3.0" || PlayerSettings.Android.bundleVersionCode != 3)
                throw new InvalidOperationException("El APK M3 debe declarar versión 0.3.0 (código 3).");
            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP ||
                PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
                throw new InvalidOperationException("El build M3 requiere Android ARM64 e IL2CPP.");
            if (!EditorBuildSettings.scenes.Any(scene => scene.enabled && scene.path == ScenePath))
                throw new InvalidOperationException("MainScene debe estar habilitada en Scenes In Build.");

            Directory.CreateDirectory(Path.GetDirectoryName(ApkPath));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Build Android M3 falló: {report.summary.result}.");
            Debug.Log($"[M3] APK creado: {Path.GetFullPath(ApkPath)}");
        }
    }
}
