using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.PackageManager.UI;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Samples.Hands;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using UnityEngine.XR.OpenXR.Features.MetaQuestSupport;
using UnityEngine.XR.Hands.OpenXR;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using Unity.XR.CoreUtils;

namespace VRPuzzleAcademy.Editor
{
    /// <summary>Idempotent Editor setup and validation for the project's XRI hands demo rig.</summary>
    public static class QuestHandsSetup
    {
        private const string ScenePath = "Assets/_VRPuzzleAcademy/Scenes/MainScene.unity";
        private const string XriPackage = "com.unity.xr.interaction.toolkit";
        private const string XriVersion = "3.3.2";
        private const string HandsPackage = "com.unity.xr.hands";
        private const string HandsVersion = "1.6.3";
        private const string RigPrefabPath = "Assets/Samples/XR Interaction Toolkit/3.3.2/Hands Interaction Demo/Prefabs/XR Origin Hands (XR Rig).prefab";
        private const string XriInputActionsPath = "Assets/Samples/XR Interaction Toolkit/3.3.2/Starter Assets/XRI Default Input Actions.inputactions";

        [MenuItem("VR Puzzle Academy/Hands/1. Import official XRI hands samples")]
        public static void ImportHandsSamples()
        {
            var samples = Sample.FindByPackage(XriPackage, XriVersion);
            ImportSample(samples, "Starter Assets");
            ImportSample(samples, "Hands Interaction Demo");
            ImportSample(Sample.FindByPackage(HandsPackage, HandsVersion), "HandVisualizer");
            AssetDatabase.Refresh();
            Debug.Log("XRI Starter Assets, Hands Interaction Demo and XR Hands HandVisualizer imported (or already present). Wait for compilation, then run VR Puzzle Academy > Hands > 2. Configure Quest 2 hand tracking.");
        }

        [MenuItem("VR Puzzle Academy/Hands/2. Configure Quest 2 hand tracking")]
        public static void Configure()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var rigPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(RigPrefabPath);
            if (rigPrefab == null)
            {
                EditorUtility.DisplayDialog("XRI hand sample missing", "Run Hands > 1. Import official XRI hands samples, wait for compilation, then retry.", "OK");
                return;
            }

            if (AssetDatabase.GUIDToAssetPath("2e9813c68d7d6f44282ace8bd2d1fd46") is not string handVisualizerPath ||
                !handVisualizerPath.EndsWith("HandVisualizer.cs", StringComparison.Ordinal))
            {
                EditorUtility.DisplayDialog("XR Hands HandVisualizer missing", "Import the official XR Hands 1.6.3 HandVisualizer sample and wait for compilation before configuring the rig.", "OK");
                return;
            }

            ConfigureOpenXrAndroid();
            ConfigureAndroidPlayerSettings();
            var scene = SceneManager.GetSceneByPath(ScenePath);
            if (!scene.IsValid() || !scene.isLoaded)
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var origins = UnityEngine.Object.FindObjectsByType<XROrigin>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (origins.Length == 0)
            {
                var placeholder = GameObject.Find("XR Origin (configure via XR Interaction Toolkit)");
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(rigPrefab, scene);
                instance.name = "XR Origin Hands (XR Rig)";
                if (placeholder != null)
                    Undo.DestroyObjectImmediate(placeholder);
            }
            else if (origins.Length > 1)
            {
                throw new InvalidOperationException($"Scene contains {origins.Length} XROrigin components; refusing to choose or delete one.");
            }

            ConfigureUi(scene);
            EnsureInteractionManager();
            ConfigureStartButton(scene);
            PutMainSceneFirst();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Validate(scene, true);
        }

        [MenuItem("VR Puzzle Academy/Hands/3. Validate Quest 2 hand setup")]
        public static void ValidateOpenScene()
        {
            Validate(SceneManager.GetActiveScene(), false);
        }

        private static void ImportSample(System.Collections.Generic.IEnumerable<Sample> samples, string displayName)
        {
            var sample = samples.FirstOrDefault(candidate => candidate.displayName == displayName);
            if (string.IsNullOrEmpty(sample.displayName))
                throw new InvalidOperationException($"XRI {XriVersion} does not expose sample '{displayName}'.");
            if (!sample.isImported && !sample.Import(Sample.ImportOptions.None))
                throw new InvalidOperationException($"Unity failed to import XRI sample '{displayName}'.");
        }

        private static void ConfigureOpenXrAndroid()
        {
            var settingsAsset = AssetDatabase.FindAssets("t:XRGeneralSettingsPerBuildTarget")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>)
                .FirstOrDefault(asset => asset != null);
            if (settingsAsset == null)
            {
                const string path = "Assets/XR/Settings/XRGeneralSettingsPerBuildTarget.asset";
                settingsAsset = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(settingsAsset, path);
            }
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, settingsAsset, true);
            if (!settingsAsset.HasSettingsForBuildTarget(BuildTargetGroup.Android))
                settingsAsset.CreateDefaultSettingsForBuildTarget(BuildTargetGroup.Android);
            if (!settingsAsset.HasManagerSettingsForBuildTarget(BuildTargetGroup.Android))
                settingsAsset.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.Android);

            var manager = settingsAsset.ManagerSettingsForBuildTarget(BuildTargetGroup.Android);
            if (!XRPackageMetadataStore.AssignLoader(manager, "UnityEngine.XR.OpenXR.OpenXRLoader", BuildTargetGroup.Android))
                throw new InvalidOperationException("XR Plug-in Management could not assign OpenXRLoader to Android.");

            var openXr = OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android);
            if (openXr == null)
                throw new InvalidOperationException("OpenXR Android settings are unavailable. Confirm OpenXR package resolution and restart Unity.");
            SetEnabled(openXr.GetFeature<MetaQuestFeature>(), "Meta Quest Support");
            SetEnabled(openXr.GetFeature<HandTracking>(), "XR Hand Tracking Subsystem");
            SetEnabled(openXr.GetFeature<MetaHandTrackingAim>(), "Meta Hand Tracking Aim");
            EditorUtility.SetDirty(openXr);
            EditorUtility.SetDirty(manager);
            EditorUtility.SetDirty(settingsAsset);
            AssetDatabase.SaveAssets();
        }

        private static void ConfigureAndroidPlayerSettings()
        {
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel32;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            var graphicsApis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
            if (graphicsApis.Length == 0 || graphicsApis[0] != GraphicsDeviceType.Vulkan)
                PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });
        }

        private static void SetEnabled(OpenXRFeature feature, string name)
        {
            if (feature == null)
                throw new InvalidOperationException($"OpenXR feature '{name}' is unavailable in the current package version.");
            feature.enabled = true;
        }

        private static void ConfigureUi(Scene scene)
        {
            var eventSystems = UnityEngine.Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (eventSystems.Length != 1)
                throw new InvalidOperationException($"Expected exactly one EventSystem in MainScene, found {eventSystems.Length}; refusing to create or delete systems.");
            var eventSystem = eventSystems[0];
            var oldInputModule = eventSystem.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            var xrInputModule = eventSystem.GetComponent<XRUIInputModule>();
            if (xrInputModule == null)
            {
                if (oldInputModule != null)
                    Undo.DestroyObjectImmediate(oldInputModule);
                xrInputModule = Undo.AddComponent<XRUIInputModule>(eventSystem.gameObject);
            }
            ConfigureXrUiActions(xrInputModule);

            foreach (var canvas in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (canvas.renderMode != RenderMode.WorldSpace)
                    continue;
                var origin = UnityEngine.Object.FindObjectsByType<XROrigin>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single();
                canvas.worldCamera = origin.Camera;
                var standardRaycaster = canvas.GetComponent<GraphicRaycaster>();
                if (standardRaycaster != null)
                    Undo.DestroyObjectImmediate(standardRaycaster);
                if (canvas.GetComponent<TrackedDeviceGraphicRaycaster>() == null)
                    Undo.AddComponent<TrackedDeviceGraphicRaycaster>(canvas.gameObject);
            }

            var handPokes = UnityEngine.Object.FindObjectsByType<XRPokeInteractor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var poke in handPokes)
                poke.enableUIInteraction = true;
            foreach (var ray in UnityEngine.Object.FindObjectsByType<XRRayInteractor>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                ray.enableUIInteraction = true;
                var controllerBranch = FindControllerBranch(ray.transform, ray.transform.root, null);
                if (controllerBranch != null)
                    ConfigureRayUiPressInput(ray, controllerBranch.name);
            }
        }

        private static void ConfigureRayUiPressInput(XRRayInteractor ray, string controllerBranchName)
        {
            if (HasConfiguredRayUiPressInput(ray, controllerBranchName))
                return;

            var mapName = controllerBranchName == "Left Controller" ? "XRI Left Interaction" : "XRI Right Interaction";
            var reader = ray.uiPressInput;
            reader.inputSourceMode = XRInputButtonReader.InputSourceMode.InputActionReference;
            reader.inputActionReferencePerformed = FindXriInputActionReference(mapName, "UI Press");
            reader.inputActionReferenceValue = FindXriInputActionReference(mapName, "UI Press Value");
            ray.uiPressInput = reader;
            if (!HasConfiguredRayUiPressInput(ray, controllerBranchName))
                throw new InvalidOperationException($"XRRayInteractor '{ray.name}' could not be configured with {mapName} UI Press actions.");
        }

        private static Transform FindControllerBranch(Transform target, Transform originRoot, string controllerName)
        {
            for (var current = target; current != null && current != originRoot; current = current.parent)
            {
                if (current.name == "Left Controller" || current.name == "Right Controller")
                    return controllerName == null || current.name == controllerName ? current : null;
            }

            return null;
        }

        private static bool HasConfiguredNearFarUiPressInput(NearFarInteractor interactor, string controllerBranchName)
        {
            if (interactor == null || !interactor.enableUIInteraction ||
                (controllerBranchName != "Left Controller" && controllerBranchName != "Right Controller"))
                return false;

            var expectedMapName = controllerBranchName == "Left Controller" ? "XRI Left Interaction" : "XRI Right Interaction";
            var reader = interactor.uiPressInput;
            if (reader.inputSourceMode == XRInputButtonReader.InputSourceMode.ObjectReference)
            {
                if (reader.GetObjectReference() is not ReleaseThresholdButtonReader releaseThresholdReader)
                    return false;
                reader = releaseThresholdReader.valueInput;
            }
            else if (reader.inputSourceMode != XRInputButtonReader.InputSourceMode.InputActionReference)
            {
                return false;
            }

            return IsExpectedActionReference(reader.inputActionReferencePerformed, expectedMapName, "UI Press") &&
                IsExpectedActionReference(reader.inputActionReferenceValue, expectedMapName, "UI Press Value");
        }

        // Retained for the optional controller XRRayInteractors configured by the existing setup routine.
        // Quest UI validation targets the official controller NearFarInteractors below.
        private static bool HasConfiguredRayUiPressInput(XRRayInteractor ray, string controllerBranchName)
        {
            if (ray == null || !ray.enableUIInteraction ||
                (controllerBranchName != "Left Controller" && controllerBranchName != "Right Controller"))
                return false;

            var expectedMapName = controllerBranchName == "Left Controller" ? "XRI Left Interaction" : "XRI Right Interaction";
            var reader = ray.uiPressInput;
            if (reader.inputSourceMode == XRInputButtonReader.InputSourceMode.ObjectReference)
            {
                if (reader.GetObjectReference() is not ReleaseThresholdButtonReader releaseThresholdReader)
                    return false;
                reader = releaseThresholdReader.valueInput;
            }
            else if (reader.inputSourceMode != XRInputButtonReader.InputSourceMode.InputActionReference)
            {
                return false;
            }

            return IsExpectedActionReference(reader.inputActionReferencePerformed, expectedMapName, "UI Press") &&
                IsExpectedActionReference(reader.inputActionReferenceValue, expectedMapName, "UI Press Value");
        }

        private static string GetHierarchyPath(Transform transform)
        {
            var segments = new System.Collections.Generic.Stack<string>();
            for (var current = transform; current != null; current = current.parent)
                segments.Push(current.name);
            return string.Join("/", segments);
        }

        private static string DescribeAction(InputActionReference reference)
        {
            var action = reference?.action;
            return action == null
                ? "<none>"
                : $"{action.actionMap?.name ?? "<no-map>"}/{action.name} [{AssetDatabase.GetAssetPath(reference)}]";
        }

        private static string DescribeUiPressReader(NearFarInteractor interactor)
        {
            var reader = interactor.uiPressInput;
            var source = reader.GetObjectReference();
            if (reader.inputSourceMode == XRInputButtonReader.InputSourceMode.ObjectReference &&
                source is ReleaseThresholdButtonReader thresholdReader)
            {
                var valueInput = thresholdReader.valueInput;
                return $"mode={reader.inputSourceMode}, object={source.GetType().FullName}, " +
                    $"valueMode={valueInput.inputSourceMode}, performed={DescribeAction(valueInput.inputActionReferencePerformed)}, " +
                    $"value={DescribeAction(valueInput.inputActionReferenceValue)}";
            }

            return $"mode={reader.inputSourceMode}, performed={DescribeAction(reader.inputActionReferencePerformed)}, " +
                $"value={DescribeAction(reader.inputActionReferenceValue)}";
        }

        private static void LogControllerUiDiagnostics(Transform originRoot, string branchName,
            NearFarInteractor[] interactors, XRInteractionManager manager, int managerCount)
        {
            var expectedMapName = branchName == "Left Controller" ? "XRI Left Interaction" : "XRI Right Interaction";
            if (interactors.Length == 0)
            {
                Debug.Log($"[QuestHandsSetup][UI-DIAG] branch={GetHierarchyPath(originRoot)}/{branchName}; " +
                    "component=<none>; foundExpectedInteractor=False");
                return;
            }

            foreach (var interactor in interactors)
            {
                var buttonReader = interactor.uiPressInput;
                var resolved = buttonReader.GetObjectReference();
                var sourceReader = resolved as ReleaseThresholdButtonReader;
                var effectiveReader = buttonReader.inputSourceMode == XRInputButtonReader.InputSourceMode.ObjectReference && sourceReader != null
                    ? sourceReader.valueInput
                    : buttonReader;
                var pressAction = effectiveReader.inputActionReferencePerformed;
                var valueAction = effectiveReader.inputActionReferenceValue;
                var uiEnabled = interactor.enableUIInteraction;
                var pressReaderValid = HasConfiguredNearFarUiPressInput(interactor, branchName);
                var managerCountValid = managerCount == 1;
                var managerLinkValid = managerCountValid &&
                    (interactor.interactionManager == null || interactor.interactionManager == manager);
                var scrollReader = interactor.uiScrollInput;
                Debug.Log($"[QuestHandsSetup][UI-DIAG] path={GetHierarchyPath(interactor.transform)}; " +
                    $"type={interactor.GetType().FullName}; foundExpectedInteractor=True; UIInteraction={uiEnabled} (pass={uiEnabled}); " +
                    $"UIPress={DescribeUiPressReader(interactor)}; mapCheck={expectedMapName} (pass={pressReaderValid}); " +
                    $"scrollMode={scrollReader.inputSourceMode}, scrollAction={DescribeAction(scrollReader.inputActionReference)}; " +
                    $"managerField={(interactor.interactionManager == null ? "None (XRI auto-discovery)" : GetHierarchyPath(interactor.interactionManager.transform))}, " +
                    $"managerExistsOnce={managerCountValid}, managerLinkValid={managerLinkValid}; " +
                    $"conditions: type=pass, uiInteraction={(uiEnabled ? "pass" : "FAIL")}, " +
                    $"uiPressActions={(pressReaderValid ? "pass" : "FAIL")}, manager={(managerLinkValid ? "pass" : "FAIL")}; " +
                    $"actionsResolved={DescribeAction(pressAction)} / {DescribeAction(valueAction)}");
            }
        }

        private static bool IsExpectedActionReference(InputActionReference reference, string mapName, string actionName)
        {
            var action = reference?.action;
            return action != null && action.name == actionName && action.actionMap.name == mapName &&
                AssetDatabase.GetAssetPath(reference) == XriInputActionsPath;
        }

        private static void ConfigureXrUiActions(XRUIInputModule module)
        {
            module.pointAction = FindXriInputActionReference("XRI UI", "Point");
            module.leftClickAction = FindXriInputActionReference("XRI UI", "Click");
            module.submitAction = FindXriInputActionReference("XRI UI", "Submit");
            module.cancelAction = FindXriInputActionReference("XRI UI", "Cancel");
        }

        private static InputActionReference FindXriInputActionReference(string mapName, string actionName)
        {
            var references = AssetDatabase.LoadAllAssetsAtPath(XriInputActionsPath).OfType<InputActionReference>().ToArray();
            if (references.Length == 0)
                throw new InvalidOperationException($"{XriInputActionsPath} has no persistent InputActionReference subassets.");

            var matches = references.Where(reference => reference.action != null &&
                reference.action.actionMap.name == mapName && reference.action.name == actionName).ToArray();
            if (matches.Length != 1)
                throw new InvalidOperationException($"Expected one '{mapName}/{actionName}' Input Action reference, found {matches.Length}.");
            return matches[0];
        }

        private static void ConfigureStartButton(Scene scene)
        {
            var start = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Button>(true))
                .SingleOrDefault(button => button.name == "Start Button");
            if (start == null)
                throw new InvalidOperationException("MainScene requires one Start Button.");
            var welcome = start.GetComponent<VRPuzzleAcademy.Interaction.WelcomeButton>();
            if (welcome == null)
                welcome = Undo.AddComponent<VRPuzzleAcademy.Interaction.WelcomeButton>(start.gameObject);
            var status = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<TMPro.TMP_Text>(true))
                .FirstOrDefault(label => label.name == "Status");
            if (status == null)
                throw new InvalidOperationException("MainScene requires a Status TMP label.");
            var serializedWelcome = new SerializedObject(welcome);
            serializedWelcome.FindProperty("statusLabel").objectReferenceValue = status;
            serializedWelcome.FindProperty("confirmationMessage").stringValue = "¡Interacción detectada!";
            serializedWelcome.ApplyModifiedPropertiesWithoutUndo();

            var buttonSerialized = new SerializedObject(start);
            var calls = buttonSerialized.FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
            var hasWelcomeCall = false;
            for (var index = 0; index < calls.arraySize; index++)
            {
                var call = calls.GetArrayElementAtIndex(index);
                if (call.FindPropertyRelative("m_Target").objectReferenceValue == welcome &&
                    call.FindPropertyRelative("m_MethodName").stringValue == "Activate")
                    hasWelcomeCall = true;
            }
            if (!hasWelcomeCall)
            {
                var index = calls.arraySize;
                calls.InsertArrayElementAtIndex(index);
                var call = calls.GetArrayElementAtIndex(index);
                call.FindPropertyRelative("m_Target").objectReferenceValue = welcome;
                call.FindPropertyRelative("m_TargetAssemblyTypeName").stringValue = typeof(VRPuzzleAcademy.Interaction.WelcomeButton).AssemblyQualifiedName;
                call.FindPropertyRelative("m_MethodName").stringValue = "Activate";
                call.FindPropertyRelative("m_Mode").intValue = (int)PersistentListenerMode.Void;
                call.FindPropertyRelative("m_CallState").intValue = (int)UnityEventCallState.RuntimeOnly;
            }
            buttonSerialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(welcome);
            EditorUtility.SetDirty(start);
        }

        private static void EnsureInteractionManager()
        {
            var managers = UnityEngine.Object.FindObjectsByType<UnityEngine.XR.Interaction.Toolkit.XRInteractionManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (managers.Length > 1)
                throw new InvalidOperationException($"Scene contains {managers.Length} XRInteractionManagers; refusing to remove any.");
            if (managers.Length == 0)
            {
                var managerObject = new GameObject("XR Interaction Manager");
                Undo.RegisterCreatedObjectUndo(managerObject, "Add XR Interaction Manager");
                managerObject.AddComponent<UnityEngine.XR.Interaction.Toolkit.XRInteractionManager>();
                SceneManager.MoveGameObjectToScene(managerObject, SceneManager.GetActiveScene());
            }
            var manager = UnityEngine.Object.FindObjectsByType<UnityEngine.XR.Interaction.Toolkit.XRInteractionManager>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single();
            foreach (var interactor in UnityEngine.Object.FindObjectsByType<UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                interactor.interactionManager = manager;
        }

        private static void PutMainSceneFirst()
        {
            var scenes = EditorBuildSettings.scenes;
            var targetIndex = Array.FindIndex(scenes, scene => scene.path == ScenePath);
            if (targetIndex < 0)
                throw new InvalidOperationException("MainScene is missing from Build Profiles' global scene list.");
            var target = scenes[targetIndex];
            if (!target.enabled)
                throw new InvalidOperationException("MainScene is disabled in the build scene list.");
            if (targetIndex == 0)
                return;
            var reordered = new EditorBuildSettingsScene[scenes.Length];
            reordered[0] = target;
            Array.Copy(scenes, 0, reordered, 1, targetIndex);
            Array.Copy(scenes, targetIndex + 1, reordered, targetIndex + 1, scenes.Length - targetIndex - 1);
            EditorBuildSettings.scenes = reordered;
        }

        private static void Validate(Scene scene, bool throwOnFailure)
        {
            var errors = new System.Collections.Generic.List<string>();
            if (!scene.IsValid() || scene.path != ScenePath)
                errors.Add("Active scene is not MainScene.");
            var origins = UnityEngine.Object.FindObjectsByType<XROrigin>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (origins.Length != 1)
                errors.Add($"Expected one XROrigin component, found {origins.Length}.");
            else
            {
                var camera = origins[0].Camera;
                if (camera == null || camera.GetComponent<AudioListener>() == null)
                    errors.Add("XROrigin must reference the XR camera and audio listener.");
                else if (camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>() == null)
                    errors.Add("XR camera has no Input System TrackedPoseDriver.");
                if (camera != null && (!camera.enabled || !camera.gameObject.activeInHierarchy ||
                    !camera.transform.IsChildOf(origins[0].transform) || !camera.CompareTag("MainCamera")))
                    errors.Add("XROrigin camera must be an active MainCamera child of the XR Origin.");

                var leftHandPokes = FindHandPokeInteractors(origins[0].transform, "Left Hand");
                var rightHandPokes = FindHandPokeInteractors(origins[0].transform, "Right Hand");
                if (leftHandPokes.Length != 1)
                    errors.Add($"Expected exactly one XRPokeInteractor under Left Hand, found {leftHandPokes.Length}.");
                if (rightHandPokes.Length != 1)
                    errors.Add($"Expected exactly one XRPokeInteractor under Right Hand, found {rightHandPokes.Length}.");
                if (leftHandPokes.Any(poke => !poke.enableUIInteraction) || rightHandPokes.Any(poke => !poke.enableUIInteraction))
                    errors.Add("Both hand XRPokeInteractors must have UI interaction enabled.");
                var managersForDiagnostics = UnityEngine.Object.FindObjectsByType<XRInteractionManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                var manager = managersForDiagnostics.FirstOrDefault();
                var leftControllerInteractors = FindControllerNearFarInteractors(origins[0].transform, "Left Controller");
                var rightControllerInteractors = FindControllerNearFarInteractors(origins[0].transform, "Right Controller");
                LogControllerUiDiagnostics(origins[0].transform, "Left Controller", leftControllerInteractors, manager, managersForDiagnostics.Length);
                LogControllerUiDiagnostics(origins[0].transform, "Right Controller", rightControllerInteractors, manager, managersForDiagnostics.Length);
                if (leftControllerInteractors.Length != 1)
                    errors.Add($"Expected one NearFarInteractor under Left Controller, found {leftControllerInteractors.Length}.");
                if (rightControllerInteractors.Length != 1)
                    errors.Add($"Expected one NearFarInteractor under Right Controller, found {rightControllerInteractors.Length}.");
                if (leftControllerInteractors.Any(interactor => !HasConfiguredNearFarUiPressInput(interactor, "Left Controller")) ||
                    rightControllerInteractors.Any(interactor => !HasConfiguredNearFarUiPressInput(interactor, "Right Controller")))
                    errors.Add("Both controller NearFarInteractors must enable UI interaction and use configured UI Press and UI Press Value actions from their matching controller maps.");
                var controllerInteractors = leftControllerInteractors.Concat(rightControllerInteractors).ToArray();
                if (controllerInteractors.Any(interactor => interactor.interactionManager != null && interactor.interactionManager != manager))
                    errors.Add("Controller NearFarInteractors must use the unique scene XRInteractionManager or leave the field None for XRI auto-discovery.");
                var trackingEvents = origins[0].GetComponentsInChildren<UnityEngine.XR.Hands.XRHandTrackingEvents>(true);
                if (trackingEvents.Length < 2)
                    errors.Add($"Expected left/right XRHandTrackingEvents, found {trackingEvents.Length}.");
            }
            var eventSystems = UnityEngine.Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (eventSystems.Length != 1 || !eventSystems[0].isActiveAndEnabled ||
                eventSystems[0].GetComponent<XRUIInputModule>() is not { isActiveAndEnabled: true } ||
                eventSystems[0].GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>() != null)
                errors.Add("MainScene must contain exactly one active EventSystem with XRUIInputModule and no duplicate InputSystemUIInputModule.");
            else
            {
                var module = eventSystems[0].GetComponent<XRUIInputModule>();
                var moduleActions = new[]
                {
                    (module.pointAction, "Point"),
                    (module.leftClickAction, "Click"),
                    (module.submitAction, "Submit"),
                    (module.cancelAction, "Cancel"),
                };
                if (moduleActions.Any(item => item.Item1?.action == null ||
                    item.Item1.action.actionMap.name != "XRI UI" || item.Item1.action.name != item.Item2))
                    errors.Add("XRUIInputModule is missing Point, Click, Submit or Cancel Input Action references.");
            }
            var managers = UnityEngine.Object.FindObjectsByType<UnityEngine.XR.Interaction.Toolkit.XRInteractionManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (managers.Length != 1)
                errors.Add($"MainScene must contain exactly one XRInteractionManager, found {managers.Length}.");
            var worldSpaceCanvases = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(item => item.renderMode == RenderMode.WorldSpace).ToArray();
            if (worldSpaceCanvases.Length == 0)
                errors.Add("MainScene must contain a World Space Canvas for XR UI interaction.");
            foreach (var canvas in worldSpaceCanvases)
            {
                var trackedRaycaster = canvas.GetComponent<TrackedDeviceGraphicRaycaster>();
                if (trackedRaycaster == null || !trackedRaycaster.isActiveAndEnabled)
                    errors.Add($"World-space canvas '{canvas.name}' must have an active TrackedDeviceGraphicRaycaster.");
                if (canvas.GetComponent<GraphicRaycaster>() != null)
                    errors.Add($"World-space canvas '{canvas.name}' must not use the standard GraphicRaycaster for XR input.");
                if (canvas.worldCamera == null || !canvas.worldCamera.enabled)
                    errors.Add($"World-space canvas '{canvas.name}' must reference the active XR camera.");
            }
            if (GameObject.Find("Start Button")?.GetComponent<Button>() == null)
                errors.Add("Start Button or its Unity UI Button component is missing.");
            else if (!GameObject.Find("Start Button").GetComponent<Button>().interactable ||
                GameObject.Find("Start Button").GetComponent<VRPuzzleAcademy.Interaction.WelcomeButton>() == null)
                errors.Add("Start Button must be interactable and have WelcomeButton diagnostics/callback.");
            else if (GameObject.Find("Welcome Panel")?.GetComponent<Canvas>()?.worldCamera != origins.FirstOrDefault()?.Camera)
                errors.Add("Welcome Panel worldCamera must reference the XR Origin camera.");
            if (!EditorBuildSettings.scenes.Any(item => item.enabled && item.path == ScenePath))
                errors.Add("MainScene is not enabled in Build Profiles' scene list.");
            var androidOpenXr = OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android);
            if (androidOpenXr == null || androidOpenXr.GetFeature<MetaQuestFeature>()?.enabled != true ||
                androidOpenXr.GetFeature<HandTracking>()?.enabled != true ||
                androidOpenXr.GetFeature<MetaHandTrackingAim>()?.enabled != true)
                errors.Add("Android OpenXR loader/Meta Quest/Hand Tracking settings are incomplete.");
            var xrSettings = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android);
            if (xrSettings?.Manager == null || !xrSettings.Manager.activeLoaders.Any(loader => loader is OpenXRLoader))
                errors.Add("OpenXRLoader is not assigned to XR Plug-in Management Android settings.");
            if (PlayerSettings.Android.minSdkVersion != AndroidSdkVersions.AndroidApiLevel32 ||
                PlayerSettings.Android.targetSdkVersion != AndroidSdkVersions.AndroidApiLevel34 ||
                PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64 ||
                PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP)
                errors.Add("Android player settings must be API 32 min, API 34 target, ARM64 and IL2CPP.");
            var graphicsApis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
            if (graphicsApis.Length == 0 || graphicsApis[0] != GraphicsDeviceType.Vulkan)
                errors.Add("Vulkan must be the first Android graphics API for the Quest 2 profile.");

            if (errors.Count == 0)
                Debug.Log("Quest 2 editor-side hand setup validation passed. This does not validate tracking or UI poke on physical hardware.");
            else if (throwOnFailure)
                throw new InvalidOperationException(string.Join("\n", errors));
            else
                Debug.LogError("Quest 2 editor-side setup validation failed:\n- " + string.Join("\n- ", errors));
        }

        /// <summary>
        /// Returns only poke interactors under the named tracked-hand branch.
        /// Controller branches in the XRI rig may also contain poke interactors.
        /// </summary>
        internal static XRPokeInteractor[] FindHandPokeInteractors(Transform originRoot, string handRootName)
        {
            if (originRoot == null)
                throw new ArgumentNullException(nameof(originRoot));
            if (handRootName != "Left Hand" && handRootName != "Right Hand")
                throw new ArgumentException("Expected a Left Hand or Right Hand branch name.", nameof(handRootName));

            return originRoot.GetComponentsInChildren<XRPokeInteractor>(true)
                .Where(interactor => IsUnderHandBranch(interactor.transform, originRoot, handRootName))
                .ToArray();
        }

        internal static XRRayInteractor[] FindControllerRayInteractors(Transform originRoot, string controllerRootName)
        {
            if (originRoot == null)
                throw new ArgumentNullException(nameof(originRoot));
            if (controllerRootName != "Left Controller" && controllerRootName != "Right Controller")
                throw new ArgumentException("Expected a Left Controller or Right Controller branch name.", nameof(controllerRootName));

            return originRoot.GetComponentsInChildren<XRRayInteractor>(true)
                .Where(interactor => FindControllerBranch(interactor.transform, originRoot, controllerRootName) != null)
                .ToArray();
        }

        internal static NearFarInteractor[] FindControllerNearFarInteractors(Transform originRoot, string controllerRootName)
        {
            if (originRoot == null)
                throw new ArgumentNullException(nameof(originRoot));
            if (controllerRootName != "Left Controller" && controllerRootName != "Right Controller")
                throw new ArgumentException("Expected a Left Controller or Right Controller branch name.", nameof(controllerRootName));

            return originRoot.GetComponentsInChildren<NearFarInteractor>(true)
                .Where(interactor => FindControllerBranch(interactor.transform, originRoot, controllerRootName) != null)
                .ToArray();
        }

        private static bool IsUnderHandBranch(Transform target, Transform originRoot, string handRootName)
        {
            for (var current = target; current != null && current != originRoot; current = current.parent)
            {
                if (current.name == "Left Hand" || current.name == "Right Hand")
                    return current.name == handRootName;
            }

            return false;
        }
    }
}
