using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace VRPuzzleAcademy.Editor
{
    /// <summary>Creates a small, reproducible XR bootstrap scene from installed Unity packages.</summary>
    public static class FirstVrSceneBuilder
    {
        private const string ScenePath = "Assets/_VRPuzzleAcademy/Scenes/MainScene.unity";
        private const string SceneDirectory = "Assets/_VRPuzzleAcademy/Scenes";
        private const string RigPrefabPath = "Assets/Samples/XR Interaction Toolkit/3.3.2/Hands Interaction Demo/Prefabs/XR Origin Hands (XR Rig).prefab";

        [MenuItem("VR Puzzle Academy/Build first VR scene")]
        public static void BuildFirstVrScene()
        {
            var rigPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(RigPrefabPath);
            if (rigPrefab == null)
            {
                EditorUtility.DisplayDialog(
                    "Official XR hands rig required",
                    "Import XRI 3.3.2 Starter Assets and Hands Interaction Demo, plus XR Hands 1.6.3 HandVisualizer. Wait for Unity to finish importing and compiling, then run this command again.",
                    "OK");
                return;
            }

            if (TMP_Settings.defaultFontAsset == null)
            {
                EditorUtility.DisplayDialog(
                    "TextMeshPro Essentials required",
                    "Import TMP Essential Resources from Window > TextMeshPro > Import TMP Essential Resources, then run this command again.",
                    "OK");
                return;
            }

            EnsureDirectory(SceneDirectory);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateXrOrigin(rigPrefab);
            CreateRoom();
            CreateWelcomePanel();
            CreateEventSystem();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"Created initial VR scene at {ScenePath}. Configure OpenXR and hand tracking before device testing.");
        }

        private static void CreateXrOrigin(GameObject rigPrefab)
        {
            var origin = (GameObject)PrefabUtility.InstantiatePrefab(rigPrefab);
            origin.name = "XR Origin Hands (XR Rig)";
            origin.transform.position = Vector3.zero;
        }

        private static void CreateRoom()
        {
            RenderSettings.ambientLight = new Color(0.55f, 0.59f, 0.66f);

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Table / floor";
            floor.transform.position = new Vector3(0f, -0.08f, 1.3f);
            floor.transform.localScale = new Vector3(2.8f, 0.16f, 1.6f);
            floor.GetComponent<Renderer>().sharedMaterial = CreateMaterial("VRPA Neutral Surface", new Color(0.16f, 0.24f, 0.32f));

            var lightObject = new GameObject("Soft key light");
            lightObject.transform.rotation = Quaternion.Euler(45f, -25f, 0f);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
        }

        private static void CreateWelcomePanel()
        {
            var canvasObject = new GameObject("Welcome Panel", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.position = new Vector3(0f, 1.48f, 1.15f);
            canvasObject.transform.rotation = Quaternion.identity;
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
            canvasObject.transform.localScale = Vector3.one * 0.0018f;

            var rect = canvasObject.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(900f, 540f);
            var background = canvasObject.AddComponent<Image>();
            background.color = new Color(0.055f, 0.09f, 0.14f, 0.96f);

            var title = CreateText("Title", canvasObject.transform, "VR Puzzle Academy", 54f, new Vector2(0f, 145f), new Vector2(820f, 100f));
            title.alignment = TextAlignmentOptions.Center;
            var hint = CreateText("Hint", canvasObject.transform, "Acerca tus manos y toca el botón para comenzar.", 28f,
                new Vector2(0f, 55f), new Vector2(820f, 80f));
            hint.alignment = TextAlignmentOptions.Center;
            var status = CreateText("Status", canvasObject.transform, "Seguimiento XR preparado para configurar.", 26f,
                new Vector2(0f, -180f), new Vector2(820f, 60f));
            status.alignment = TextAlignmentOptions.Center;

            var buttonObject = new GameObject("Start Button", typeof(RectTransform), typeof(Image), typeof(Button), typeof(VRPuzzleAcademy.Interaction.WelcomeButton));
            buttonObject.transform.SetParent(canvasObject.transform, false);
            var buttonRect = buttonObject.GetComponent<RectTransform>();
            buttonRect.anchoredPosition = new Vector2(0f, -65f);
            buttonRect.sizeDelta = new Vector2(430f, 110f);
            buttonObject.GetComponent<Image>().color = new Color(0.1f, 0.55f, 0.78f);
            var button = buttonObject.GetComponent<Button>();
            var colors = button.colors;
            colors.highlightedColor = new Color(0.16f, 0.7f, 0.93f);
            colors.pressedColor = new Color(0.06f, 0.36f, 0.54f);
            button.colors = colors;
            var buttonLabel = CreateText("Label", buttonObject.transform, "Comenzar", 36f, Vector2.zero, new Vector2(400f, 100f));
            buttonLabel.alignment = TextAlignmentOptions.Center;
            buttonLabel.raycastTarget = false;
            var response = buttonObject.GetComponent<VRPuzzleAcademy.Interaction.WelcomeButton>();
            var serialized = new SerializedObject(response);
            serialized.FindProperty("statusLabel").objectReferenceValue = status;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static TMP_Text CreateText(string name, Transform parent, string content, float fontSize, Vector2 position, Vector2 size)
        {
            var textObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(parent, false);
            var rect = textObject.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var text = textObject.GetComponent<TextMeshProUGUI>();
            text.text = content;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Midline;
            text.textWrappingMode = TextWrappingModes.Normal;
            return text;
        }

        private static void CreateEventSystem()
        {
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem));
            var inputModule = eventSystem.AddComponent<InputSystemUIInputModule>();
            inputModule.AssignDefaultActions();
            // Add XR Tracked Device Graphic Raycaster and hand poke interactor through
            // XRI/Meta Starter Assets after the package setup is completed.
        }

        private static Material CreateMaterial(string assetName, Color color)
        {
            var materialPath = $"{SceneDirectory}/{assetName.Replace(' ', '_')}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, materialPath);
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            var scenes = EditorBuildSettings.scenes;
            foreach (var existing in scenes)
            {
                if (existing.path == scenePath)
                {
                    return;
                }
            }

            Array.Resize(ref scenes, scenes.Length + 1);
            scenes[^1] = new EditorBuildSettingsScene(scenePath, true);
            EditorBuildSettings.scenes = scenes;
        }

        private static void EnsureDirectory(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
            {
                return;
            }

            var parent = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
            var folder = Path.GetFileName(assetPath);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureDirectory(parent);
            }

            AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
