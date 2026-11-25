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

        [Test]
        public void LionAsset_HasSixDistinctPiecesAndMappedFaces()
        {
            Assert.IsTrue(PuzzleAssetLoader.TryLoad("Puzzles/lion", out var definition,
                out var atlas, out var error), error);
            Assert.AreEqual(6, definition.pieces.Length);
            Assert.AreEqual(768, atlas.width);
            Assert.AreEqual(512, atlas.height);
            for (var i = 0; i < 6; i++)
            {
                var spec = definition.pieces[i];
                Assert.AreEqual(i, spec.slot);
                Assert.AreEqual(i, spec.face);
                var piece = PuzzlePieceFactory.Create(spec, atlas, Vector3.zero);
                try
                {
                    var mesh = piece.GetComponent<MeshFilter>().sharedMesh;
                    Assert.AreEqual(6, mesh.subMeshCount);
                    Assert.AreEqual(24, mesh.vertexCount);
                    Assert.AreEqual(6, piece.GetComponent<MeshRenderer>().sharedMaterials.Length);
                    var bottomLeft = mesh.uv[spec.face * 4];
                    Assert.That(bottomLeft.x, Is.EqualTo((i % 3) / 3f).Within(.0001f));
                    Assert.That(bottomLeft.y, Is.EqualTo((1 - i / 3) / 2f).Within(.0001f));
                }
                finally { Object.DestroyImmediate(piece.gameObject); }
            }
        }

        [Test]
        public void PuzzleDefinition_RejectsDuplicateAndMissingPieces()
        {
            Assert.IsFalse(PuzzleDefinition.TryParse("{}", out _, out var error));
            StringAssert.Contains("identidad", error);
            var json = Resources.Load<TextAsset>("Puzzles/lion").text;
            Assert.IsFalse(PuzzleDefinition.TryParse(json.Replace("lion-5", "lion-0"), out _, out error));
            StringAssert.Contains("únicos", error);
        }
    }
}
