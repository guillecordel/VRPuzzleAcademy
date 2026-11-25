using NUnit.Framework;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using VRPuzzleAcademy.Puzzle;

namespace VRPuzzleAcademy.Tests
{
    public sealed class PuzzleM4Tests
    {
        [Test]
        public void PrototypePiece_HasPhysicalGrabComponents()
        {
            var piece = PuzzlePieceFactory.Create("lion-0", Vector3.zero);
            try
            {
                Assert.AreEqual("lion-0", piece.PieceId);
                Assert.AreEqual(PuzzlePieceFactory.Side, piece.transform.localScale.x);
                Assert.IsNotNull(piece.GetComponent<MeshFilter>().sharedMesh);
                Assert.IsNotNull(piece.GetComponent<BoxCollider>());
                Assert.IsNotNull(piece.GetComponent<Rigidbody>());
                var grab = piece.GetComponent<XRGrabInteractable>();
                Assert.IsNotNull(grab);
                Assert.AreEqual(1, grab.interactionLayers.value);
                Assert.IsFalse(grab.throwOnDetach);
            }
            finally { Object.DestroyImmediate(piece.gameObject); }
        }
    }
}
