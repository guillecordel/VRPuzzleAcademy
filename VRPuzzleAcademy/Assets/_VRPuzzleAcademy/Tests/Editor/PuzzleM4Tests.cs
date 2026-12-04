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
        public void OfficialXrOrigin_ExposesCharacterControllerParameters()
        {
            const string path = "Assets/Samples/XR Interaction Toolkit/3.3.2/Hands Interaction Demo/Prefabs/XR Origin Hands (XR Rig).prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.NotNull(prefab);
            var controller = prefab.GetComponent<CharacterController>();
            Assert.NotNull(controller,
                "El CharacterController procede de la composición anidada del prefab oficial.");
            Debug.Log($"[XR-DIAGNOSTIC] CharacterController stepOffset={controller.stepOffset:F3}, " +
                      $"slopeLimit={controller.slopeLimit:F1}, skinWidth={controller.skinWidth:F3}, " +
                      $"height={controller.height:F3}, center={controller.center}.");
            Assert.IsNull(prefab.GetComponent<Rigidbody>());
            Assert.AreEqual(1, prefab.GetComponentsInChildren<CharacterController>(true).Length);
            Assert.AreEqual(.5f, controller.stepOffset, .0001f,
                "El stepOffset oficial de medio metro es una ruta real de elevación sobre la mesa.");
            Assert.AreEqual(45f, controller.slopeLimit, .0001f);
        }

        [Test]
        public void TableBoundary_BlocksArtificialEntryWithoutVerticalDisplacement()
        {
            var table = new Vector2(1.25f, .70f);
            var head = new Vector3(0f, 1.65f, -.8f);
            var entry = PuzzleTableSafetyBoundary.ConstrainArtificialDelta(head,
                new Vector3(0f, .25f, .5f), table);
            Assert.AreEqual(Vector3.zero, entry,
                "La entrada artificial debe bloquearse sin escalón ni desplazamiento vertical.");

            var outside = head;
            for (var attempt = 0; attempt < 20; attempt++)
            {
                var constrained = PuzzleTableSafetyBoundary.ConstrainArtificialDelta(outside,
                    new Vector3(0f, .10f, .5f), table);
                outside += constrained;
                Assert.AreEqual(1.65f, outside.y, .0001f,
                    "Los intentos repetidos no deben acumular altura en XR Origin.");
            }
        }

        [Test]
        public void TableBoundary_LimitsAndRestoresCharacterControllerStepOffset()
        {
            var origin = new GameObject("XR Origin simulado", typeof(CharacterController));
            var head = new GameObject("Cabeza simulada");
            var boardObject = new GameObject("Tablero simulado");
            head.transform.SetParent(origin.transform, false);
            var controller = origin.GetComponent<CharacterController>();
            controller.stepOffset = .5f;
            var board = boardObject.AddComponent<PuzzleBoard>();
            board.Initialize(6);
            try
            {
                board.ConfigurePlayerBoundary(head.transform);
                Assert.AreEqual(PuzzleTableSafetyBoundary.SafeStepOffset, controller.stepOffset, .0001f);
                Assert.AreEqual(Physics.IgnoreRaycastLayer, GameObject.Find("Mesa de montaje").layer);
                Assert.AreEqual(Physics.IgnoreRaycastLayer, GameObject.Find("Base azul de piezas ganadas").layer);
                board.PlayerBoundary.RestoreControllerSettings();
                Object.DestroyImmediate(boardObject);
                Assert.AreEqual(.5f, controller.stepOffset, .0001f,
                    "Al reiniciar la partida se debe restaurar la configuración original del rig.");
            }
            finally
            {
                if (boardObject != null) Object.DestroyImmediate(boardObject);
                Object.DestroyImmediate(origin);
            }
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
        public void UserPuzzleCatalog_LoadsBothOriginalImagesAndSelectsUniformly()
        {
            Assert.IsTrue(PuzzleImageCatalogLoader.TryLoad("PuzzleImages/puzzles", out var catalog,
                out var error), error);
            Assert.AreEqual(2, catalog.imageSources.Length);
            Assert.AreEqual("limon", catalog.Select(0).id);
            Assert.AreEqual("perro", catalog.Select(1).id);
            var lemon = Resources.Load<Texture2D>(catalog.Select(0).ResourcePath);
            var dog = Resources.Load<Texture2D>(catalog.Select(1).ResourcePath);
            Assert.AreEqual(919, lemon.width);
            Assert.AreEqual(667, lemon.height);
            Assert.AreEqual(1441, dog.width);
            Assert.AreEqual(1536, dog.height);
            Assert.IsTrue(lemon.isReadable);
            Assert.IsTrue(dog.isReadable);

            var random = new System.Random(4217);
            var lemonCount = 0;
            var dogCount = 0;
            for (var i = 0; i < 1000; i++)
            {
                if (catalog.SelectRandom(random).id == "limon") lemonCount++;
                else dogCount++;
            }
            Assert.That(lemonCount, Is.InRange(400, 600));
            Assert.That(dogCount, Is.InRange(400, 600));
        }

        [TestCase(4, 2, 2)]
        [TestCase(5, 3, 2)]
        [TestCase(6, 3, 2)]
        [TestCase(8, 4, 2)]
        public void UserImageTiler_CreatesExactlyOneFragmentPerQuestion(int count, int columns, int rows)
        {
            Assert.IsTrue(PuzzleImageCatalogLoader.TryLoad("PuzzleImages/puzzles", out var catalog,
                out var error), error);
            var layout = PuzzleGridLayout.Create(count);
            Assert.AreEqual(columns, layout.Columns);
            Assert.AreEqual(rows, layout.Rows);
            Assert.AreEqual(count, layout.Cells.Count);
            var uniqueSlots = new System.Collections.Generic.HashSet<int>();
            foreach (var cell in layout.Cells)
            {
                Assert.IsTrue(uniqueSlots.Add(cell.Slot));
                var uv = cell.UvRect(layout.Columns, layout.Rows);
                Assert.GreaterOrEqual(uv.xMin, 0f);
                Assert.GreaterOrEqual(uv.yMin, 0f);
                Assert.LessOrEqual(uv.xMax, 1f);
                Assert.LessOrEqual(uv.yMax, 1f);
            }

            foreach (var image in catalog.imageSources)
            {
                var source = Resources.Load<Texture2D>(image.ResourcePath);
                var fitted = PuzzleImageTiler.ComputeContainedRect(source.width, source.height, layout);
                var fittedAspect = fitted.width * layout.Columns / (fitted.height * layout.Rows);
                Assert.That(fittedAspect,
                    Is.EqualTo(source.width / (float)source.height).Within(.002f), image.id);
                var atlas = PuzzleImageTiler.CreateContainedAtlas(source, layout);
                try
                {
                    var definition = PuzzleDefinition.Create(image, layout);
                    Assert.IsTrue(definition.TryValidate(out error), error);
                    Assert.AreEqual(count, definition.pieces.Length);
                    Assert.AreEqual(columns, definition.gridColumns);
                    Assert.AreEqual(rows, definition.gridRows);
                    Assert.AreEqual(1024, atlas.width);
                    Assert.AreEqual(Mathf.RoundToInt(1024f / layout.AspectRatio), atlas.height);
                }
                finally { Object.DestroyImmediate(atlas); }
            }
        }

        [Test]
        public void QuizSession_UsesTheConfiguredQuestionCountForPuzzleRewards()
        {
            var questions = new QuizQuestion[8];
            for (var i = 0; i < questions.Length; i++)
                questions[i] = new QuizQuestion
                {
                    id = $"q{i}", prompt = $"Pregunta {i}", answers = new[] { "correcta", "b", "c", "d" },
                    correctIndex = 0
                };
            var rewards = new PieceRewardLedger();
            var session = new QuizSession(new QuizBank { subject = "Prueba", questions = questions }, rewards);
            Assert.AreEqual(8, session.QuestionCount);
            for (var i = 0; i < questions.Length; i++)
            {
                Assert.AreEqual(AnswerResult.Correct, session.Submit(0));
                Assert.AreEqual(i + 1, session.PieceCount);
                if (i < questions.Length - 1) Assert.IsTrue(session.Advance());
            }
            Assert.IsTrue(session.IsComplete);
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

        [TestCase(4)]
        [TestCase(5)]
        [TestCase(6)]
        [TestCase(8)]
        public void BoardState_SupportsConfiguredPieceCounts(int count)
        {
            var state = new PuzzleBoardState(count);
            for (var i = 0; i < count; i++)
                Assert.IsTrue(state.TryPlace($"piece-{i}", i, new CubePose(i % 6, i % 4)));
            Assert.AreEqual(count, state.OccupiedCount);
            for (var i = 0; i < count; i++)
                Assert.IsTrue(state.Remove($"piece-{i}"));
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
        public void Board_RejectsPieceInAnySlotOtherThanItsCorrectSlot()
        {
            var root = new GameObject("Tablero correcto");
            var board = root.AddComponent<PuzzleBoard>();
            board.Initialize(6);
            Assert.IsTrue(PuzzleImageCatalogLoader.TryLoad("PuzzleImages/puzzles", out var catalog,
                out var error), error);
            var layout = PuzzleGridLayout.Create(6);
            var definition = PuzzleDefinition.Create(catalog.Select(0), layout);
            var atlas = PuzzleImageTiler.CreateContainedAtlas(
                Resources.Load<Texture2D>(catalog.Select(0).ResourcePath), layout);
            var piece = PuzzlePieceFactory.Create(definition.pieces[1], atlas, layout.Cells[1],
                layout, board.SlotPosition(0), null, true);
            try
            {
                Assert.IsFalse(board.TrySnap(piece));
                Assert.AreEqual(0, board.State.OccupiedCount);
                piece.transform.position = board.SlotPosition(1);
                Assert.IsTrue(board.TrySnap(piece));
                Assert.AreEqual(definition.pieces[1].id, board.State.PieceAt(1));
            }
            finally
            {
                Object.DestroyImmediate(piece.gameObject);
                Object.DestroyImmediate(root);
                PuzzlePieceFactory.ReleaseAtlas(atlas);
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
                ui.Initialize("Limón", "Interfaces de Usuario", 6);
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
            var session = (QuizSession)typeof(QuizGameController)
                .GetField("session", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(controller);
            Assert.IsTrue(controller.StartQuiz());
            var stage = GameObject.Find("Puzzle Stage").GetComponent<PuzzleManager>();
            Assert.IsNotNull(controller.SelectedPuzzleImage);
            Assert.AreEqual(0, stage.SpawnedPieceCount);
            Assert.AreEqual(0, stage.Board.State.OccupiedCount);
            Assert.IsFalse(stage.Board.AssemblyVisible);
            Assert.AreEqual(GamePhase.Quiz, controller.Phase);
            Assert.AreEqual(6, stage.Pieces.Length);
            Assert.IsTrue(System.Array.TrueForAll(stage.Pieces, piece => piece == null));
            Assert.IsNotNull(stage.Board.StorageArea.GetComponent<Collider>());
            for (var i = 0; i < 5; i++)
            {
                Assert.AreEqual(AnswerResult.Correct, session.Submit(session.CurrentQuestion.correctIndex));
                Assert.AreEqual(i + 1, stage.SpawnedPieceCount);
                Assert.IsFalse(stage.SpawnRewardPiece(i + 1));
                Assert.AreEqual(0, stage.Board.State.OccupiedCount);
                Assert.IsFalse(stage.Pieces[i].IsGrabbable);
                Assert.IsFalse(stage.Pieces[i].IsSnapped);
                Assert.IsTrue(stage.Pieces[i].GetComponent<Rigidbody>().useGravity);
                Assert.IsFalse(stage.Pieces[i].GetComponent<Rigidbody>().isKinematic);
                Assert.That(Vector3.Distance(stage.Pieces[i].transform.position,
                    stage.Board.StoragePosition(i)), Is.EqualTo(.42f).Within(.01f));
                Assert.IsTrue(session.Advance());
            }
            Assert.IsFalse(controller.CanEnterPuzzle);
            typeof(QuizGameController).GetMethod("SubmitAnswer", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(controller, new object[] { session.CurrentQuestion.correctIndex });
            Assert.AreEqual(GamePhase.Quiz, controller.Phase);
            Assert.AreEqual(6, session.PieceCount);
            Assert.AreEqual(6, stage.SpawnedPieceCount);
            Assert.AreEqual(0, stage.Board.State.OccupiedCount);
            Assert.AreSame(controller.SelectedPuzzleImage, stage.SelectedImage);
            Assert.AreEqual(PuzzleCheckResult.Incomplete, stage.Check());
            Assert.IsTrue(controller.CanEnterPuzzle);
            Assert.IsTrue(canvas.transform.Find("Quiz Panel").GetComponent<QuizView>().PuzzleButton.interactable);
            Assert.IsTrue(controller.EnterPuzzle());
            Assert.AreEqual(GamePhase.PuzzleAssembly, controller.Phase);
            Assert.IsTrue(stage.Board.AssemblyVisible);
            Assert.IsTrue(System.Array.TrueForAll(stage.Pieces, piece => piece.IsGrabbable));
            Assert.IsFalse(controller.EnterPuzzle());
            Assert.AreEqual(6, stage.Pieces.Length);
            Assert.AreEqual(6, stage.Definition.pieces.Length);
            Assert.AreEqual(6, stage.SpawnedPieceCount);
            Assert.AreEqual(PuzzleCheckResult.Incomplete, stage.Check());
            controller.RestartGame();
            Assert.AreEqual(GamePhase.Welcome, controller.Phase);
            Assert.IsNull(GameObject.Find("Puzzle Stage"));
            Assert.AreEqual(0, session.PieceCount);
            Assert.IsFalse(controller.CanEnterPuzzle);
        }

        [Test]
        public void StartButton_Click_OpensQuizWithoutSpawningPieces()
        {
            EditorSceneManager.OpenScene("Assets/_VRPuzzleAcademy/Scenes/MainScene.unity", OpenSceneMode.Single);
            var canvas = GameObject.Find("Welcome Panel").GetComponent<Canvas>();
            var controller = canvas.GetComponent<QuizGameController>();
            typeof(QuizGameController).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(controller, null);
            var button = GameObject.Find("Start Button").GetComponent<Button>();
            Assert.AreEqual(1, button.onClick.GetPersistentEventCount());
            Assert.AreEqual("Activate", button.onClick.GetPersistentMethodName(0));
            var welcome = button.GetComponent("WelcomeButton");
            Assert.IsNotNull(welcome);
            welcome.GetType().GetMethod("Activate").Invoke(welcome, null);
            Assert.AreEqual(GamePhase.Quiz, controller.Phase);
            Assert.IsTrue(canvas.transform.Find("Quiz Panel").gameObject.activeSelf);
            var stage = GameObject.Find("Puzzle Stage").GetComponent<PuzzleManager>();
            Assert.AreEqual(0, stage.SpawnedPieceCount);
            Assert.AreEqual(0, stage.Board.State.OccupiedCount);
            Assert.IsFalse(stage.Board.AssemblyVisible);
            Assert.IsTrue(System.Array.TrueForAll(stage.Pieces, piece => piece == null));
        }

        [Test]
        public void PuzzleSurface_IsPackagedAsUrpUnlitResource()
        {
            var material = Resources.Load<Material>(PuzzleMaterialLibrary.ResourcePath);
            Assert.IsNotNull(material);
            Assert.IsNotNull(material.shader);
            Assert.AreEqual("Universal Render Pipeline/Unlit", material.shader.name);
            Assert.IsTrue(material.shader.isSupported);
            Assert.IsTrue(material.HasProperty("_BaseMap"));
            Assert.IsTrue(material.HasProperty("_BaseColor"));
        }

        [Test]
        public void BothPuzzleImages_AreAssignedToTheCorrectThreeDimensionalPieceFace()
        {
            Assert.IsTrue(PuzzleImageCatalogLoader.TryLoad("PuzzleImages/puzzles", out var catalog,
                out var error), error);
            var layout = PuzzleGridLayout.Create(6);
            foreach (var image in catalog.imageSources)
            {
                var source = Resources.Load<Texture2D>(image.ResourcePath);
                var atlas = PuzzleImageTiler.CreateContainedAtlas(source, layout);
                var definition = PuzzleDefinition.Create(image, layout);
                try
                {
                    foreach (var spec in definition.pieces)
                    {
                        var piece = PuzzlePieceFactory.Create(spec, atlas, layout.Cells[spec.slot],
                            layout, Vector3.zero, null, false);
                        try
                        {
                            var renderer = piece.GetComponent<MeshRenderer>();
                            Assert.AreSame(atlas, renderer.sharedMaterials[spec.face].GetTexture("_BaseMap"));
                            Assert.AreEqual("Universal Render Pipeline/Unlit",
                                renderer.sharedMaterials[spec.face].shader.name);
                            Assert.IsFalse(piece.IsGrabbable);
                        }
                        finally { Object.DestroyImmediate(piece.gameObject); }
                    }
                }
                finally { PuzzlePieceFactory.ReleaseAtlas(atlas); }
            }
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
