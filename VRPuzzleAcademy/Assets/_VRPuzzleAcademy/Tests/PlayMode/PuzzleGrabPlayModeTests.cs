using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using VRPuzzleAcademy.Puzzle;

namespace VRPuzzleAcademy.Tests
{
    public sealed class PuzzleGrabPlayModeTests
    {
        [UnityTest]
        public IEnumerator DirectInteractor_GrabAndRelease_SnapsPiece()
        {
            var managerObject = new GameObject("XR Interaction Manager prueba");
            var manager = managerObject.AddComponent<XRInteractionManager>();
            var boardObject = new GameObject("Tablero prueba");
            var board = boardObject.AddComponent<PuzzleBoard>();
            board.Initialize();
            var piece = PuzzlePieceFactory.Create("lion-0", board.SlotPosition(0) + Vector3.up * .12f);
            var grab = piece.GetComponent<XRGrabInteractable>();
            grab.interactionManager = manager;
            board.AttachPiece(piece);
            var handObject = new GameObject("Interactor directo prueba", typeof(SphereCollider));
            var collider = handObject.GetComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = .12f;
            handObject.transform.position = piece.transform.position;
            var interactor = handObject.AddComponent<XRDirectInteractor>();
            interactor.interactionManager = manager;
            yield return null;
            try
            {
                manager.SelectEnter((IXRSelectInteractor)interactor, (IXRSelectInteractable)grab);
                Assert.IsTrue(piece.IsHeld);
                Assert.IsTrue(piece.GetComponent<Rigidbody>().isKinematic);
                piece.transform.position = board.SlotPosition(0);
                piece.transform.rotation = CubeOrientation.Rotation(new CubePose(2, 1));
                manager.SelectExit((IXRSelectInteractor)interactor, (IXRSelectInteractable)grab);
                Assert.IsFalse(piece.IsHeld);
                Assert.AreEqual("lion-0", board.State.PieceAt(0));
                Assert.AreEqual(2, board.State.PoseAt(0).Face);
                Assert.AreEqual(1, board.State.PoseAt(0).Turn);
                Assert.IsTrue(piece.IsSnapped);
                manager.SelectEnter((IXRSelectInteractor)interactor, (IXRSelectInteractable)grab);
                Assert.AreEqual(0, board.State.OccupiedCount);
                piece.transform.position = board.SlotPosition(0) + Vector3.forward * .5f;
                manager.SelectExit((IXRSelectInteractor)interactor, (IXRSelectInteractable)grab);
                yield return null;
                Assert.IsFalse(piece.GetComponent<Rigidbody>().isKinematic);
                Assert.IsFalse(piece.IsSnapped);
            }
            finally
            {
                Object.Destroy(handObject);
                Object.Destroy(piece.gameObject);
                Object.Destroy(boardObject);
                Object.Destroy(managerObject);
            }
        }
    }
}
