using NUnit.Framework;
using System.Reflection;
using UnityEditor.SceneManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using VRPuzzleAcademy.Puzzle;
using VRPuzzleAcademy.Quiz;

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
        public void Board_DoesNotRedirectDropFromOccupiedSlotToNeighbor()
        {
            var root = new GameObject("Tablero de prueba");
            var board = root.AddComponent<PuzzleBoard>();
            board.Initialize();
            var first = PuzzlePieceFactory.Create("lion-0", board.SlotPosition(0));
            var second = PuzzlePieceFactory.Create("lion-1", board.SlotPosition(0));
            try
            {
                Assert.IsTrue(board.TrySnap(first));
                Assert.IsFalse(board.TrySnap(second));
                Assert.AreEqual(1, board.State.OccupiedCount);
                Assert.IsNull(board.State.PieceAt(1));
            }
            finally
            {
                Object.DestroyImmediate(first.gameObject);
                Object.DestroyImmediate(second.gameObject);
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

        [Test]
        public void PuzzleButtons_ReceivePointerClick()
        {
            var eventSystem = new GameObject("EventSystem prueba", typeof(EventSystem));
            var canvas = new GameObject("Canvas prueba", typeof(RectTransform), typeof(Canvas));
            var panel = new GameObject("Puzzle UI", typeof(RectTransform), typeof(Image), typeof(PuzzleUIController));
            try
            {
                panel.transform.SetParent(canvas.transform, false);
                var ui = panel.GetComponent<PuzzleUIController>();
                ui.Initialize("León", "Interfaces de Usuario");
                var clicks = 0;
                ui.CheckRequested += () => clicks++;
                var data = new PointerEventData(eventSystem.GetComponent<EventSystem>())
                    { button = PointerEventData.InputButton.Left };
                ExecuteEvents.Execute(ui.CheckButton.gameObject, data, ExecuteEvents.pointerEnterHandler);
                ExecuteEvents.Execute(ui.CheckButton.gameObject, data, ExecuteEvents.pointerDownHandler);
                ExecuteEvents.Execute(ui.CheckButton.gameObject, data, ExecuteEvents.pointerUpHandler);
                ExecuteEvents.Execute(ui.CheckButton.gameObject, data, ExecuteEvents.pointerClickHandler);
                Assert.AreEqual(1, clicks);
                Assert.IsTrue(ui.CheckButton.GetComponent<Image>().raycastTarget);
                Assert.IsTrue(ui.RestartButton.GetComponent<Image>().raycastTarget);
            }
            finally
            {
                Object.DestroyImmediate(canvas);
                Object.DestroyImmediate(eventSystem);
            }
        }

        [Test]
        public void M3Completion_UnlocksExactlySixPuzzlePiecesAndCanRestart()
        {
            EditorSceneManager.OpenScene("Assets/_VRPuzzleAcademy/Scenes/MainScene.unity", OpenSceneMode.Single);
            var canvas = GameObject.Find("Welcome Panel").GetComponent<Canvas>();
            var controller = canvas.GetComponent<QuizGameController>();
            typeof(QuizGameController).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(controller, null);
            Assert.IsTrue(controller.StartQuiz());
            var session = (QuizSession)typeof(QuizGameController)
                .GetField("session", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(controller);
            for (var i = 0; i < 5; i++)
            {
                Assert.AreEqual(AnswerResult.Correct, session.Submit(session.CurrentQuestion.correctIndex));
                Assert.IsTrue(session.Advance());
            }
            Assert.IsFalse(controller.CanEnterPuzzle);
            typeof(QuizGameController).GetMethod("SubmitAnswer", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(controller, new object[] { session.CurrentQuestion.correctIndex });
            Assert.AreEqual(GamePhase.Puzzle, controller.Phase);
            Assert.AreEqual(6, session.PieceCount);
            Assert.IsTrue(controller.CanEnterPuzzle);
            Assert.IsTrue(canvas.transform.Find("Quiz Panel").GetComponent<QuizView>().PuzzleButton.interactable);
            Assert.IsTrue(controller.EnterPuzzle());
            Assert.IsFalse(controller.EnterPuzzle());
            var stage = GameObject.Find("Puzzle Stage").GetComponent<PuzzleManager>();
            Assert.AreEqual(6, stage.Pieces.Length);
            Assert.AreEqual(6, stage.Definition.pieces.Length);
            Assert.AreEqual(PuzzleCheckResult.Incomplete, stage.Check());
            controller.RestartGame();
            Assert.AreEqual(GamePhase.Welcome, controller.Phase);
            Assert.AreEqual(0, session.PieceCount);
            Assert.IsFalse(controller.CanEnterPuzzle);
        }

        [Test]
        public void MainScene_HandPinchInteractorsShareGrabLayer()
        {
            EditorSceneManager.OpenScene("Assets/_VRPuzzleAcademy/Scenes/MainScene.unity", OpenSceneMode.Single);
            var origin = GameObject.Find("XR Origin Hands (XR Rig)");
            Assert.IsNotNull(origin);
            foreach (var side in new[] { "Left Hand", "Right Hand" })
            {
                var path = $"Camera Offset/{side}/Near-Far Interactor";
                var child = origin.transform.Find(path);
                Assert.IsNotNull(child, path);
                var interactor = child.GetComponent<NearFarInteractor>();
                Assert.IsNotNull(interactor, path);
                Assert.IsTrue(interactor.enabled && child.gameObject.activeInHierarchy, path);
                Assert.AreEqual(1, interactor.interactionLayers.value & 1, path);
                var input = new SerializedObject(interactor)
                    .FindProperty("m_SelectInput.m_ObjectReferenceObject");
                Assert.IsNotNull(input, path);
                Assert.IsNotNull(input.objectReferenceValue, $"{path} needs the official pinch Select Input reader.");
            }
        }
    }
}
