using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace VRPuzzleAcademy.Tests
{
    public class QuestHandsSetupTests
    {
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
                Assert.That(pokeType, Is.Not.Null, "XRI XRPokeInteractor type must be loaded.");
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
