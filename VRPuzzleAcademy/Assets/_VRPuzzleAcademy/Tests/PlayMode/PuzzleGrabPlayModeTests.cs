using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using VRPuzzleAcademy.Catalog;
using VRPuzzleAcademy.Puzzle;
using VRPuzzleAcademy.Quiz;

namespace VRPuzzleAcademy.Tests
{
    public sealed class PuzzleGrabPlayModeTests
    {
        [UnityTest]
        public IEnumerator RolePortal_UsesExclusiveScreensAndWorldSpaceKeyboard()
        {
            SceneManager.LoadScene("MainScene");
            yield return null;
            yield return null;
            var portal = Object.FindFirstObjectByType<RolePortalController>();
            Assert.NotNull(portal);
            Assert.AreEqual(PortalScreen.RoleSelection, portal.CurrentScreen);
            Assert.IsFalse(FindButtonIncludingInactive("Start Button").gameObject.activeInHierarchy,
                "El Welcome legado debe quedar oculto tras instalar el portal.");
            var teacher = GameObject.Find("Profesor")?.GetComponent<Button>();
            var student = GameObject.Find("Alumno")?.GetComponent<Button>();
            Assert.NotNull(teacher);
            Assert.NotNull(student);
            var roleScreen = portal.ActivePanel;
            teacher.onClick.Invoke();
            Assert.IsFalse(roleScreen.gameObject.activeSelf);
            Assert.IsFalse(roleScreen.GetComponent<CanvasGroup>().blocksRaycasts,
                "Una pantalla oculta no debe interceptar raycasts XR.");
            Assert.AreEqual(PortalScreen.TeacherDashboard, portal.CurrentScreen);
            Assert.NotNull(GameObject.Find("Crear asignatura"));
            Assert.NotNull(GameObject.Find("Crear examen"));
            Assert.NotNull(GameObject.Find("Editar preguntas"));

            var input = GameObject.Find("Nombre de asignatura").GetComponent<TMPro.TMP_InputField>();
            input.onSelect.Invoke(string.Empty);
            Assert.IsTrue(portal.Keyboard.IsOpen);
            portal.Keyboard.InputCharacter("Asignatura teclado XR");
            portal.Keyboard.Close(true);
            Assert.AreEqual("Asignatura teclado XR", input.text);
            var previousCount = portal.Catalog.subjects.Count;
            GameObject.Find("Crear asignatura").GetComponent<Button>().onClick.Invoke();
            Assert.AreEqual(previousCount + 1, portal.Catalog.subjects.Count);
            Assert.IsTrue(portal.Catalog.subjects.Exists(item => item.name == "Asignatura teclado XR"));
            GameObject.Find("Siguiente examen").GetComponent<Button>().onClick.Invoke();

            GameObject.Find("Editar preguntas").GetComponent<Button>().onClick.Invoke();
            Assert.NotNull(GameObject.Find("Guardar borrador"));
            Assert.NotNull(GameObject.Find("Delete Question"));
            GameObject.Find("Volver").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Volver").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Alumno").GetComponent<Button>().onClick.Invoke();
            Assert.AreEqual(PortalScreen.StudentSubjectSelection, portal.CurrentScreen);
            Assert.IsNull(GameObject.Find("Crear asignatura"),
                "El alumno no debe ver controles administrativos.");
            Assert.IsNull(GameObject.Find("Editar preguntas"));
            var catalogBeforeStudentNavigation = JsonUtility.ToJson(portal.Catalog);
            var subjectButton = FindButtonWithPrefix("Seleccionar asignatura ");
            Assert.NotNull(subjectButton);
            subjectButton.onClick.Invoke();
            Assert.AreEqual(PortalScreen.StudentExamSelection, portal.CurrentScreen);
            var selectedSubjectId = portal.StudentNavigation.SelectedSubject.id;
            Assert.IsTrue(portal.StudentNavigation.Exams.Count > 0);
            Assert.IsTrue(portal.StudentNavigation.Exams.All(exam =>
                exam.subjectId == selectedSubjectId && exam.status == ExamStatus.Published));
            var examButton = FindButtonWithPrefix("Seleccionar examen ");
            Assert.NotNull(examButton);
            var expectedExamId = examButton.name.Substring("Seleccionar examen ".Length);
            examButton.onClick.Invoke();
            Assert.AreEqual(expectedExamId, portal.StudentNavigation.SelectedExam.id);
            GameObject.Find("Volver a asignaturas").GetComponent<Button>().onClick.Invoke();
            Assert.AreEqual(PortalScreen.StudentSubjectSelection, portal.CurrentScreen);
            Assert.AreEqual(catalogBeforeStudentNavigation, JsonUtility.ToJson(portal.Catalog));
            FindButtonWithPrefix($"Seleccionar asignatura {selectedSubjectId}").onClick.Invoke();
            FindButtonWithPrefix($"Seleccionar examen {expectedExamId}").onClick.Invoke();
            GameObject.Find("Comenzar examen").GetComponent<Button>().onClick.Invoke();
            Assert.AreEqual(PortalScreen.Quiz, portal.CurrentScreen);
            Assert.AreEqual(GamePhase.Quiz, Object.FindFirstObjectByType<QuizGameController>().Phase);
        }

        [UnityTest]
        public IEnumerator MainScene_StartButton_EntersQuizWithoutAnyPhysicalPiece()
        {
            SceneManager.LoadScene("MainScene");
            yield return null;
            var button = FindButtonIncludingInactive("Start Button");
            var controller = GameObject.Find("Welcome Panel").GetComponent<QuizGameController>();
            Assert.AreEqual(GamePhase.Welcome, controller.Phase);
            Assert.AreEqual(0, Object.FindObjectsByType<PuzzlePiece>(FindObjectsSortMode.None).Length);
            button.onClick.Invoke();
            Assert.AreEqual(GamePhase.Quiz, controller.Phase);
            var quizView = Object.FindFirstObjectByType<QuizView>();
            var camera = Camera.main;
            Assert.NotNull(quizView);
            Assert.NotNull(camera);
            Assert.IsTrue(quizView.IsComfortPlaced);
            var cameraToPanel = quizView.transform.position - camera.transform.position;
            Assert.AreEqual(QuizView.ComfortDistance,
                Vector3.ProjectOnPlane(cameraToPanel, Vector3.up).magnitude, .015f);
            var panelFront = -(quizView.transform.rotation * Vector3.forward);
            Assert.Greater(Vector3.Dot(panelFront,
                -Vector3.ProjectOnPlane(camera.transform.forward, Vector3.up).normalized), .99f);
            var stage = GameObject.Find("Puzzle Stage").GetComponent<PuzzleManager>();
            Assert.AreEqual(0, stage.SpawnedPieceCount);
            Assert.NotNull(stage.SafetyFloor);
            Assert.NotNull(stage.SafetyFloor.FloorCollider);
            Assert.IsFalse(stage.SafetyFloor.FloorCollider.isTrigger);
            Assert.IsNull(stage.SafetyFloor.GetComponent<MeshRenderer>());
            Assert.AreEqual(0, Object.FindObjectsByType<PuzzlePiece>(FindObjectsSortMode.None).Length);
            Assert.AreEqual(0, stage.Board.State.OccupiedCount);
            Assert.IsFalse(stage.Board.AssemblyVisible);
            Assert.NotNull(stage.Board.PlayerBoundary);
            Assert.IsNull(stage.Board.PlayerBoundary.GetComponent<Collider>());
            Assert.NotNull(stage.Board.PlayerBoundary.CharacterController);
            Assert.LessOrEqual(stage.Board.PlayerBoundary.CharacterController.stepOffset,
                PuzzleTableSafetyBoundary.SafeStepOffset);
            Assert.AreEqual(Physics.IgnoreRaycastLayer, GameObject.Find("Mesa de montaje").layer,
                "La gravedad XRI no debe interpretar el tablero como suelo del jugador.");
            var xrController = stage.Board.PlayerBoundary.CharacterController;
            controller.RestartGame();
            yield return null;
            Assert.AreEqual(.5f, xrController.stepOffset, .0001f,
                "Al salir de la partida debe restaurarse el stepOffset oficial.");
        }

        [UnityTest]
        public IEnumerator TableBoundary_WarnsWithoutMovingTrackedHeadOrBreakingBoardPhysics()
        {
            var boardObject = new GameObject("Tablero límite");
            boardObject.transform.position = new Vector3(0f, .7f, 0f);
            var board = boardObject.AddComponent<PuzzleBoard>();
            board.Initialize(6);
            var headObject = new GameObject("Cabeza simulada");
            headObject.transform.position = board.transform.TransformPoint(new Vector3(0f, 1f, -2f));
            board.ConfigurePlayerBoundary(headObject.transform);
            try
            {
                board.PlayerBoundary.RefreshWarning();
                Assert.IsFalse(board.PlayerBoundary.IsWarningVisible);
                headObject.transform.position = board.transform.TransformPoint(new Vector3(0f, 1f, 0f));
                board.PlayerBoundary.RefreshWarning();
                Assert.IsTrue(board.PlayerBoundary.IsWarningVisible);
                yield return null;
                Assert.AreEqual(board.transform.TransformPoint(new Vector3(0f, 1f, 0f)),
                    headObject.transform.position,
                    "El aviso solo lee tracking; nunca fuerza la cabeza ni XR Origin.");
                Assert.IsNotNull(GameObject.Find("Mesa de montaje").GetComponent<BoxCollider>(),
                    "La mesa conserva su collider para la caída de los cubos.");
                Assert.IsNull(board.PlayerBoundary.GetComponent<Collider>(),
                    "El límite del usuario no puede generar una corrección de penetración vertical.");
            }
            finally
            {
                Object.Destroy(headObject);
                Object.Destroy(boardObject);
            }
        }

        [UnityTest]
        public IEnumerator SafetyFloor_StopsFallenPieceAndAllowsAssemblyGrab()
        {
            var boardObject = new GameObject("Tablero con SafetyFloor");
            boardObject.transform.position = new Vector3(0f, .70f, 0f);
            var board = boardObject.AddComponent<PuzzleBoard>();
            board.Initialize(6);
            var floorObject = new GameObject("SafetyFloor prueba", typeof(BoxCollider),
                typeof(PuzzleSafetyFloor));
            var floor = floorObject.GetComponent<PuzzleSafetyFloor>();
            floor.Initialize(board);
            var piece = PuzzlePieceFactory.Create("floor-piece", new Vector3(1.1f, .75f, 0f),
                null, false);
            floor.Register(piece, 0);
            floor.SetAssemblyEnabled(true);
            try
            {
                Assert.AreEqual(PuzzleSafetyFloor.DefaultSize, floor.FloorCollider.size);
                Assert.AreEqual(PuzzleSafetyFloor.DefaultTopHeight, floor.TopHeight, .0001f);
                Assert.IsNull(floor.GetComponent<MeshRenderer>());
                for (var frame = 0; frame < 120; frame++)
                    yield return new WaitForFixedUpdate();

                var minimumCenter = floor.TopHeight + PuzzlePieceFactory.Side * .5f - .025f;
                Assert.GreaterOrEqual(piece.transform.position.y, minimumCenter,
                    "La pieza no debe atravesar el suelo en una caída normal.");
                Assert.Less(piece.transform.position.y, .25f,
                    "La pieza debe haber caído hasta el SafetyFloor, lejos de la mesa.");
                Assert.IsTrue(piece.IsGrabbable);
                Assert.AreEqual(0, board.State.OccupiedCount);
            }
            finally
            {
                Object.Destroy(piece.gameObject);
                Object.Destroy(floorObject);
                Object.Destroy(boardObject);
            }
        }

        [UnityTest]
        public IEnumerator SafetyFloor_RecoversLostPieceWithoutRewardOrPlacement()
        {
            var boardObject = new GameObject("Tablero recuperación");
            boardObject.transform.position = new Vector3(0f, .70f, 0f);
            var board = boardObject.AddComponent<PuzzleBoard>();
            board.Initialize(6);
            var floorObject = new GameObject("SafetyFloor recuperación", typeof(BoxCollider),
                typeof(PuzzleSafetyFloor));
            var floor = floorObject.GetComponent<PuzzleSafetyFloor>();
            floor.Initialize(board);
            var piece = PuzzlePieceFactory.Create("recovery-piece", board.SlotPosition(0), null, false);
            board.AttachPiece(piece);
            floor.Register(piece, 0);
            yield return null;
            try
            {
                Assert.IsTrue(board.TrySnap(piece));
                Assert.AreEqual(1, board.State.OccupiedCount);
                piece.transform.position = new Vector3(0f, floor.RecoveryLimit - .5f, 0f);
                Assert.IsTrue(floor.RecoverNow(piece));
                Assert.AreEqual(0, board.State.OccupiedCount);
                Assert.IsFalse(piece.IsSnapped);
                Assert.IsFalse(piece.IsGrabbable, "Durante QUIZ la pieza recuperada sigue bloqueada.");
                Assert.AreEqual(1, floor.RegisteredPieceCount);
                Assert.AreEqual(1, floor.RecoveryCount);
                Assert.That(Vector3.Distance(piece.transform.position, board.StorageSpawnPosition(0)),
                    Is.LessThan(.001f));

                floor.SetAssemblyEnabled(true);
                piece.transform.position = new Vector3(0f, floor.RecoveryLimit - .5f, 0f);
                Assert.IsTrue(floor.RecoverNow(piece));
                Assert.IsTrue(piece.IsGrabbable, "En PUZZLE_ASSEMBLY debe poder recogerse.");
                Assert.AreEqual(0, board.State.OccupiedCount);
                Assert.AreEqual(1, floor.RegisteredPieceCount,
                    "Recuperar no crea otra pieza ni otra recompensa.");
            }
            finally
            {
                Object.Destroy(piece.gameObject);
                Object.Destroy(floorObject);
                Object.Destroy(boardObject);
            }
        }

        [UnityTest]
        public IEnumerator DesktopAnswerPath_SpawnsOnePerCorrectAnswer_ThenEnablesAssembly()
        {
            SceneManager.LoadScene("MainScene");
            yield return null;
            var game = GameObject.Find("Welcome Panel").GetComponent<QuizGameController>();
            FindButtonIncludingInactive("Start Button").onClick.Invoke();
            Assert.AreEqual(GamePhase.Quiz, game.Phase);
            var stage = game.CurrentPuzzle;
            Assert.NotNull(stage);
            Assert.AreEqual(0, stage.SpawnedPieceCount);
            Assert.AreEqual(0, stage.Board.State.OccupiedCount);

            for (var number = 0; number < game.QuestionCount; number++)
            {
                var correct = game.CurrentQuestion.correctIndex;
                game.AnswerQuestion((correct + 1) % 4);
                Assert.AreEqual(number, stage.SpawnedPieceCount, "Un error no concede piezas.");
                game.AnswerQuestion(correct);
                Assert.AreEqual(number + 1, stage.SpawnedPieceCount, "Cada acierto concede una pieza.");
                game.AnswerQuestion(correct);
                Assert.AreEqual(number + 1, stage.SpawnedPieceCount, "No debe duplicarse el premio.");
                Assert.AreEqual(0, stage.Board.State.OccupiedCount, "El tablero permanece vacío durante QUIZ.");
                Assert.IsFalse(stage.Pieces[number].IsGrabbable);
                if (number + 1 < game.QuestionCount)
                    yield return new WaitForSeconds(2.1f);
            }

            Assert.IsTrue(game.CanEnterPuzzle);
            Assert.AreEqual(game.QuestionCount, stage.Pieces.Length);
            Assert.AreEqual(GamePhase.Quiz, game.Phase);
            Assert.IsTrue(game.EnterPuzzle());
            Assert.AreEqual(GamePhase.PuzzleAssembly, game.Phase);
            Assert.AreEqual(0, stage.Board.State.OccupiedCount);
            foreach (var piece in stage.Pieces)
                Assert.IsTrue(piece.IsGrabbable);
            game.RestartGame();
            yield return null;
            Assert.AreEqual(GamePhase.Welcome, game.Phase);
            Assert.AreEqual(0, Object.FindObjectsByType<PuzzlePiece>(FindObjectsSortMode.None).Length);
        }

        private static Button FindButtonIncludingInactive(string name)
        {
            foreach (var button in Object.FindObjectsByType<Button>(FindObjectsInactive.Include,
                         FindObjectsSortMode.None))
                if (button.name == name) return button;
            return null;
        }

        private static Button FindButtonWithPrefix(string prefix)
        {
            foreach (var button in Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude,
                         FindObjectsSortMode.None))
                if (button.name.StartsWith(prefix, System.StringComparison.Ordinal)) return button;
            return null;
        }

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

        [UnityTest]
        public IEnumerator RewardedPiece_FallsOnBlueStorageButCannotBeGrabbedDuringQuiz()
        {
            var managerObject = new GameObject("XR Interaction Manager base azul");
            var manager = managerObject.AddComponent<XRInteractionManager>();
            var boardObject = new GameObject("Tablero y base azul prueba");
            boardObject.transform.position = new Vector3(10f, .70f, 0f);
            var board = boardObject.AddComponent<PuzzleBoard>();
            board.Initialize(6);
            Assert.IsTrue(PuzzleImageCatalogLoader.TryLoad("PuzzleImages/puzzles", out var catalog,
                out var error), error);
            var layout = PuzzleGridLayout.Create(6);
            var definition = PuzzleDefinition.Create(catalog.Select(0), layout);
            var atlas = PuzzleImageTiler.CreateContainedAtlas(
                Resources.Load<Texture2D>(catalog.Select(0).ResourcePath), layout);
            var piece = PuzzlePieceFactory.Create(definition.pieces[0], atlas, layout.Cells[0],
                layout, board.StorageSpawnPosition(0), null, false);
            piece.GetComponent<XRGrabInteractable>().interactionManager = manager;
            board.AttachPiece(piece);
            var spawn = piece.transform.position;
            try
            {
                Assert.IsFalse(piece.IsGrabbable);
                Assert.IsTrue(piece.GetComponent<Rigidbody>().useGravity);
                Assert.IsFalse(piece.IsSnapped);
                Assert.AreEqual(0, board.State.OccupiedCount);

                for (var frame = 0; frame < 80 && !piece.HasLandedInStorage; frame++)
                    yield return new WaitForFixedUpdate();

                Assert.IsTrue(piece.HasLandedInStorage, "La pieza debe colisionar con la plataforma azul.");
                Assert.IsFalse(piece.IsGrabbable);
                Assert.IsFalse(piece.GetComponent<XRGrabInteractable>().enabled);
                Assert.Less(piece.transform.position.y, spawn.y - .20f);
                Assert.That(Vector3.Distance(piece.transform.position, board.StoragePosition(0)), Is.LessThan(.035f));
                Assert.AreEqual(0, board.State.OccupiedCount, "Caer en almacenamiento no ocupa un slot final.");
                piece.SetGrabbable(true);
                Assert.IsTrue(piece.IsGrabbable, "El montaje debe permitir habilitar el agarre tras el cuestionario.");
            }
            finally
            {
                Object.Destroy(piece.gameObject);
                Object.Destroy(boardObject);
                Object.Destroy(managerObject);
                PuzzlePieceFactory.ReleaseAtlas(atlas);
            }
        }
    }
}
