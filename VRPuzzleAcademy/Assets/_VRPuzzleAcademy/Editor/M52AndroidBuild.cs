using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace VRPuzzleAcademy.Editor
{
    public static class M52AndroidBuild
    {
        private const string ScenePath = "Assets/_VRPuzzleAcademy/Scenes/MainScene.unity";
        private const string ApkPath = "Builds/Android/VRPuzzleAcademy-Quest2-v0.5.2-m5-navigation.apk";

        [MenuItem("VR Puzzle Academy/M5/Build Quest 2 Navigation APK")]
        public static void BuildQuestApk()
        {
            if (PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android) != "com.vrpuzzleacademy.game")
                throw new InvalidOperationException("El package name Android debe ser com.vrpuzzleacademy.game.");
            if (PlayerSettings.bundleVersion != "0.5.2" || PlayerSettings.Android.bundleVersionCode != 10)
                throw new InvalidOperationException("El APK M5.2 debe declarar versión 0.5.2 (código 10).");
            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP ||
                PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
                throw new InvalidOperationException("El build M5.2 requiere Android ARM64 e IL2CPP.");
            if (!EditorBuildSettings.scenes.Any(scene => scene.enabled && scene.path == ScenePath))
                throw new InvalidOperationException("MainScene debe estar habilitada en Scenes In Build.");

            Directory.CreateDirectory(Path.GetDirectoryName(ApkPath));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath }, locationPathName = ApkPath,
                target = BuildTarget.Android, options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Build Android M5.2 falló: {report.summary.result}.");
            Debug.Log($"[M5.2] APK creado: {Path.GetFullPath(ApkPath)}");
        }
    }
}
