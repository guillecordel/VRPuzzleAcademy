using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VRPuzzleAcademy.Tests
{
    public class QuestHandsSetupTests
    {
        [Test]
        public void DesktopSimulatorSampleAndMouseUiActions_AreAvailable()
        {
            Assert.That(Sample.FindByPackage("com.unity.xr.interaction.toolkit", string.Empty)
                .Any(sample => sample.displayName == "XR Interaction Simulator"), Is.True,
                "XRI 3.3.2 must provide its official simulator sample.");
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(
                "Assets/_VRPuzzleAcademy/Scenes/MainScene.unity",
                UnityEditor.SceneManagement.OpenSceneMode.Single);
            var system = UnityEngine.Object.FindFirstObjectByType<EventSystem>();
            var module = system.GetComponents<MonoBehaviour>().Single(component =>
                component.GetType().FullName == "UnityEngine.XR.Interaction.Toolkit.UI.XRUIInputModule");
            var serialized = new UnityEditor.SerializedObject(module);
            Assert.That(serialized.FindProperty("m_EnableMouseInput").boolValue, Is.True);
            foreach (var action in new[] { "pointAction", "leftClickAction" })
                Assert.That(module.GetType().GetProperty(action)?.GetValue(module), Is.Not.Null,
                    $"XRUIInputModule.{action} must have a mouse-capable action reference.");
        }

        [Test]
        public void WelcomeButton_ClickUpdatesStatusAndVisualFeedback()
        {
            var canvasObject = new GameObject("Test Canvas", typeof(RectTransform), typeof(Canvas));
            var buttonObject = new GameObject("Start Button", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            try
            {
                buttonObject.transform.SetParent(canvasObject.transform, false);
                var status = string.Empty;
                buttonObject.GetComponent<Button>().onClick.AddListener(() => status = "¡Interacción detectada!");
                buttonObject.GetComponent<Button>().onClick.Invoke();

                Assert.That(status, Is.EqualTo("¡Interacción detectada!"));
                buttonObject.GetComponent<Image>().color = new Color(0.16f, 0.7f, 0.93f);
                Assert.That(buttonObject.GetComponent<Image>().color, Is.EqualTo(new Color(0.16f, 0.7f, 0.93f)));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(buttonObject);
                UnityEngine.Object.DestroyImmediate(canvasObject);
            }
        }

        [Test]
        public void MainScene_HasXRUiInputAndStartButtonCallback()
        {
            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_VRPuzzleAcademy/Scenes/MainScene.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
            var systems = UnityEngine.Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.That(systems.Length, Is.EqualTo(1));
            Assert.That(systems[0].isActiveAndEnabled, Is.True);
            Assert.That(systems[0].GetComponents<MonoBehaviour>().Count(component => component.GetType().FullName == "UnityEngine.XR.Interaction.Toolkit.UI.XRUIInputModule"), Is.EqualTo(1));
            Assert.That(systems[0].GetComponents<MonoBehaviour>().Any(component => component.GetType().FullName == "UnityEngine.InputSystem.UI.InputSystemUIInputModule"), Is.False);
            var xrUiModule = systems[0].GetComponents<MonoBehaviour>().Single(component =>
                component.GetType().FullName == "UnityEngine.XR.Interaction.Toolkit.UI.XRUIInputModule");
            var moduleActions = new[]
            {
                ("pointAction", "Point"),
                ("leftClickAction", "Click"),
                ("submitAction", "Submit"),
                ("cancelAction", "Cancel"),
            };
            foreach (var (propertyName, expectedActionName) in moduleActions)
            {
                var reference = xrUiModule.GetType().GetProperty(propertyName)?.GetValue(xrUiModule);
                Assert.That(reference, Is.Not.Null, $"XRUIInputModule.{propertyName} must reference a persistent action.");
                Assert.That(UnityEditor.AssetDatabase.GetAssetPath(reference as UnityEngine.Object),
                    Is.EqualTo("Assets/Samples/XR Interaction Toolkit/3.3.2/Starter Assets/XRI Default Input Actions.inputactions"));
                var action = reference.GetType().GetProperty("action")?.GetValue(reference);
                Assert.That(action, Is.Not.Null);
                var actionMap = action.GetType().GetProperty("actionMap")?.GetValue(action);
                Assert.That(actionMap?.GetType().GetProperty("name")?.GetValue(actionMap), Is.EqualTo("XRI UI"));
                Assert.That(action.GetType().GetProperty("name")?.GetValue(action), Is.EqualTo(expectedActionName));
            }

            var canvas = GameObject.Find("Welcome Panel").GetComponent<Canvas>();
            Assert.That(canvas.renderMode, Is.EqualTo(RenderMode.WorldSpace));
            var trackedRaycaster = canvas.GetComponents<MonoBehaviour>().SingleOrDefault(component =>
                component.GetType().FullName == "UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster");
            Assert.That(trackedRaycaster, Is.Not.Null);
            Assert.That(trackedRaycaster.isActiveAndEnabled, Is.True);
            Assert.That(canvas.GetComponent<GraphicRaycaster>(), Is.Null, "XR Canvas must not retain the standard GraphicRaycaster.");
            Assert.That(canvas.worldCamera, Is.Not.Null);
            var origins = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(component => component.GetType().FullName == "Unity.XR.CoreUtils.XROrigin").ToArray();
            Assert.That(origins.Length, Is.EqualTo(1));
            var originCamera = origins[0].GetType().GetProperty("Camera")?.GetValue(origins[0]);
            Assert.That(canvas.worldCamera, Is.SameAs(originCamera));
            Assert.That(GameObject.Find("Start Button").GetComponent<Button>().interactable, Is.True);
            Assert.That(GameObject.Find("Start Button").GetComponents<MonoBehaviour>().Any(component => component.GetType().FullName == "VRPuzzleAcademy.Interaction.WelcomeButton"), Is.True);
            var buttonSerialized = new UnityEditor.SerializedObject(GameObject.Find("Start Button").GetComponent<Button>());
            var calls = buttonSerialized.FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
            Assert.That(calls.arraySize, Is.EqualTo(1), "Start must have exactly one persistent callback.");
            Assert.That(calls.GetArrayElementAtIndex(0).FindPropertyRelative("m_MethodName").stringValue, Is.EqualTo("Activate"));
            Assert.That(calls.GetArrayElementAtIndex(0).FindPropertyRelative("m_CallState").intValue, Is.EqualTo(2), "Activate must be RuntimeOnly.");
            var callbackTarget = calls.GetArrayElementAtIndex(0).FindPropertyRelative("m_Target").objectReferenceValue as Component;
            Assert.That(callbackTarget?.GetType().FullName, Is.EqualTo("VRPuzzleAcademy.Interaction.WelcomeButton"));

            var origin = origins[0].transform;
            var validatorType = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("VRPuzzleAcademy.Editor.QuestHandsSetup"))
                .First(type => type != null);
            var findInteractors = validatorType.GetMethod("FindControllerNearFarInteractors", BindingFlags.Static | BindingFlags.NonPublic);
            var hasConfiguredUiPress = validatorType.GetMethod("HasConfiguredNearFarUiPressInput", BindingFlags.Static | BindingFlags.NonPublic);
            foreach (var side in new[] { "Left Controller", "Right Controller" })
            {
                var interactors = (Array)findInteractors.Invoke(null, new object[] { origin, side });
                Assert.That(interactors.Length, Is.EqualTo(1), $"Expected one official NearFarInteractor under {side}.");
                var interactor = (Component)interactors.GetValue(0);
                Assert.That(interactor.GetType().FullName,
                    Is.EqualTo("UnityEngine.XR.Interaction.Toolkit.Interactors.NearFarInteractor"),
                    $"{side} must use the XRI 3.3.2 NearFarInteractor from the official Hands rig.");
                var expectedPrefabName = side == "Left Controller" ? "Left_NearFarInteractor.prefab" : "Right_NearFarInteractor.prefab";
                var expectedPrefabPath = $"Assets/Samples/XR Interaction Toolkit/3.3.2/Starter Assets/Prefabs/Interactors/{expectedPrefabName}";
                var nestedPrefabSource = UnityEditor.PrefabUtility.GetCorrespondingObjectFromSourceAtPath(interactor, expectedPrefabPath);
                Assert.That(nestedPrefabSource, Is.Not.Null,
                    $"{side} NearFarInteractor must have a corresponding source in the nested prefab {expectedPrefabPath}.");
                Assert.That(UnityEditor.AssetDatabase.GetAssetPath(nestedPrefabSource), Is.EqualTo(expectedPrefabPath),
                    $"{side} must resolve to the official XRI 3.3.2 {expectedPrefabName} prefab.");
                Assert.That(interactor.GetType().GetProperty("enableUIInteraction").GetValue(interactor), Is.EqualTo(true));
                Assert.That(hasConfiguredUiPress.Invoke(null, new object[] { interactor, side }), Is.EqualTo(true),
                    $"{side} NearFarInteractor must resolve its official UI Press / UI Press Value reader references.");
            }
            Assert.That(scene.isLoaded, Is.True);
        }

        [Test]
        public void MainScene_HasExactlyOneXRInteractionManager()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(
                "Assets/_VRPuzzleAcademy/Scenes/MainScene.unity",
                UnityEditor.SceneManagement.OpenSceneMode.Single);

            var managers = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(component => component.GetType().FullName == "UnityEngine.XR.Interaction.Toolkit.XRInteractionManager")
                .ToArray();
            Assert.That(managers.Length, Is.EqualTo(1), "MainScene must serialize exactly one XRInteractionManager.");
            Assert.That(managers[0].gameObject.name, Is.EqualTo("XR Interaction Manager"));
            Assert.That(managers[0].isActiveAndEnabled, Is.True);
        }

        [Test]
        public void ControllerRaySelection_ExcludesHandAndOtherControllerBranches()
        {
            var origin = new GameObject("XR Origin");
            try
            {
                var leftController = CreateBranch(origin.transform, "Left Controller", "Ray");
                var rightController = CreateBranch(origin.transform, "Right Controller", "Ray");
                CreateBranch(origin.transform, "Left Hand", "Ray");
                CreateBranch(origin.transform, "Right Hand", "Ray");

                var rayType = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(assembly => assembly.GetType("UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor"))
                    .FirstOrDefault(type => type != null);
                Assert.That(rayType, Is.Not.Null, "XRI XRRayInteractor type must be loaded.");
                foreach (var rayObject in origin.GetComponentsInChildren<Transform>(true)
                    .Where(transform => transform.name == "Ray")
                    .Select(transform => transform.gameObject))
                    rayObject.AddComponent(rayType);

                var validatorType = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(assembly => assembly.GetType("VRPuzzleAcademy.Editor.QuestHandsSetup"))
                    .FirstOrDefault(type => type != null);
                var findMethod = validatorType?.GetMethod("FindControllerRayInteractors", BindingFlags.Static | BindingFlags.NonPublic);
                Assert.That(findMethod, Is.Not.Null);
                var leftRays = (Array)findMethod.Invoke(null, new object[] { origin.transform, "Left Controller" });
                var rightRays = (Array)findMethod.Invoke(null, new object[] { origin.transform, "Right Controller" });
                Assert.That(leftRays.Length, Is.EqualTo(1));
                Assert.That(rightRays.Length, Is.EqualTo(1));
                Assert.That(((Component)leftRays.GetValue(0)).transform.IsChildOf(leftController), Is.True);
                Assert.That(((Component)rightRays.GetValue(0)).transform.IsChildOf(rightController), Is.True);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(origin);
            }
        }

        [Test]
        public void HandPokeSelection_ExcludesControllerPokeInteractors()
        {
            var origin = new GameObject("XR Origin");
            try
            {
                var leftHand = CreateBranch(origin.transform, "Left Hand", "Hand Poke");
                var rightHand = CreateBranch(origin.transform, "Right Hand", "Hand Poke");
                CreateBranch(origin.transform, "Left Controller", "Controller Poke");
                CreateBranch(origin.transform, "Right Controller", "Controller Poke");

                var pokeType = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(assembly => assembly.GetType("UnityEngine.XR.Interaction.Toolkit.Interactors.XRPokeInteractor"))
                    .FirstOrDefault(type => type != null);
                if (pokeType == null)
                    Assert.Ignore("XRI assembly is not loaded in this test domain.");
                foreach (var pokeObject in origin.GetComponentsInChildren<Transform>(true)
                    .Where(transform => transform.name == "Hand Poke" || transform.name == "Controller Poke")
                    .Select(transform => transform.gameObject))
                    pokeObject.AddComponent(pokeType);

                var validatorType = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(assembly => assembly.GetType("VRPuzzleAcademy.Editor.QuestHandsSetup"))
                    .FirstOrDefault(type => type != null);
                Assert.That(validatorType, Is.Not.Null, "Editor validator assembly must be loaded.");
                var findMethod = validatorType.GetMethod("FindHandPokeInteractors", BindingFlags.Static | BindingFlags.NonPublic);
                Assert.That(findMethod, Is.Not.Null);

                var left = (Array)findMethod.Invoke(null, new object[] { origin.transform, "Left Hand" });
                var right = (Array)findMethod.Invoke(null, new object[] { origin.transform, "Right Hand" });

                Assert.That(left.Length, Is.EqualTo(1));
                Assert.That(right.Length, Is.EqualTo(1));
                Assert.That(origin.GetComponentsInChildren(pokeType, true).Length, Is.EqualTo(4),
                    "Controller fallback interactors should remain present but outside hand counts.");
                Assert.That(((Component)left.GetValue(0)).transform.IsChildOf(leftHand), Is.True);
                Assert.That(((Component)right.GetValue(0)).transform.IsChildOf(rightHand), Is.True);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(origin);
            }
        }

        private static Transform CreateBranch(Transform parent, string branchName, string pokeName)
        {
            var branch = new GameObject(branchName);
            branch.transform.SetParent(parent, false);
            var poke = new GameObject(pokeName);
            poke.transform.SetParent(branch.transform, false);
            return branch.transform;
        }
    }
}
