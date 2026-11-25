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

        [Test]
        public void BoardState_RejectsOccupiedSlotAndSupportsRemoval()
        {
            var state = new PuzzleBoardState();
            Assert.IsTrue(state.TryPlace("lion-0", 0, new CubePose(0, 0)));
            Assert.IsFalse(state.TryPlace("lion-1", 0, new CubePose(1, 0)));
            Assert.IsFalse(state.TryPlace("lion-0", 1, new CubePose(0, 0)));
            Assert.AreEqual(1, state.OccupiedCount);
            Assert.IsTrue(state.Remove("lion-0"));
            Assert.IsTrue(state.TryPlace("lion-0", 1, new CubePose(0, 0)));
            Assert.AreEqual("lion-0", state.PieceAt(1));
            state.Reset();
            Assert.AreEqual(0, state.OccupiedCount);
        }

        [Test]
        public void CubeOrientation_RoundTripsAllTwentyFourPostures()
        {
            for (var face = 0; face < 6; face++)
                for (var turn = 0; turn < 4; turn++)
                {
                    var nearest = CubeOrientation.Nearest(CubeOrientation.Rotation(new CubePose(face, turn)));
                    Assert.AreEqual(face, nearest.Face);
                    Assert.AreEqual(turn, nearest.Turn);
                }
        }

        [Test]
        public void Board_SnapsNearbyPieceWithoutChoosingCorrectFace()
        {
            var root = new GameObject("Tablero de prueba");
            var board = root.AddComponent<PuzzleBoard>();
            board.Initialize();
            var piece = PuzzlePieceFactory.Create("lion-0", board.SlotPosition(0));
            try
            {
                piece.transform.rotation = CubeOrientation.Rotation(new CubePose(3, 2));
                Assert.IsTrue(board.TrySnap(piece));
                Assert.AreEqual("lion-0", board.State.PieceAt(0));
                Assert.AreEqual(3, board.State.PoseAt(0).Face);
                Assert.AreEqual(2, board.State.PoseAt(0).Turn);
                Assert.IsTrue(piece.GetComponent<Rigidbody>().isKinematic);
            }
            finally
            {
                Object.DestroyImmediate(piece.gameObject);
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void Validator_RequiresSixCorrectIdsFacesAndTurns()
        {
            Assert.IsTrue(PuzzleAssetLoader.TryLoad("Puzzles/lion", out var definition,
                out _, out var error), error);
            var board = new PuzzleBoardState();
            Assert.AreEqual(PuzzleCheckResult.Incomplete, PuzzleValidator.Check(definition, board));
            foreach (var spec in definition.pieces)
                Assert.IsTrue(board.TryPlace(spec.id, spec.slot, new CubePose(spec.face, spec.turn)));
            Assert.AreEqual(PuzzleCheckResult.Solved, PuzzleValidator.Check(definition, board));

            board.Remove("lion-0");
            board.Remove("lion-1");
            board.TryPlace("lion-0", 1, new CubePose(0, 0));
            board.TryPlace("lion-1", 0, new CubePose(1, 0));
            Assert.AreEqual(PuzzleCheckResult.IncorrectPosition, PuzzleValidator.Check(definition, board));

            board.Remove("lion-0");
            board.Remove("lion-1");
            board.TryPlace("lion-0", 0, new CubePose(2, 0));
            board.TryPlace("lion-1", 1, new CubePose(1, 0));
            Assert.AreEqual(PuzzleCheckResult.IncorrectFace, PuzzleValidator.Check(definition, board));

            board.Remove("lion-0");
            board.TryPlace("lion-0", 0, new CubePose(0, 1));
            Assert.AreEqual(PuzzleCheckResult.IncorrectRotation, PuzzleValidator.Check(definition, board));
            board.Remove("lion-0");
            Assert.AreEqual(PuzzleCheckResult.Incomplete, PuzzleValidator.Check(definition, board));
        }
    }
}
