using NUnit.Framework;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VRPuzzleAcademy.Quiz;

namespace VRPuzzleAcademy.Tests
{
    public class QuizM3Tests
    {
        private const string BankPath = "QuestionBanks/interfaces_usuario";

        [Test]
        public void DemoJson_LoadsSixValidQuestions()
        {
            var asset = Resources.Load<TextAsset>(BankPath);
            Assert.That(asset, Is.Not.Null);
            Assert.That(QuizBankLoader.TryParse(asset.text, out var bank, out var error), Is.True, error);
            Assert.That(bank.subject, Is.EqualTo("Interfaces de Usuario"));
            Assert.That(bank.questions.Length, Is.GreaterThanOrEqualTo(6));
            Assert.That(Resources.LoadAll<TextAsset>("QuestionBanks").Length, Is.GreaterThanOrEqualTo(2),
                "The welcome selector needs two available banks.");
            var alternate = Resources.Load<TextAsset>("QuestionBanks/accesibilidad");
            Assert.That(alternate, Is.Not.Null);
            Assert.That(QuizBankLoader.TryParse(alternate.text, out var alternateBank, out error), Is.True, error);
            Assert.That(alternateBank.subject, Is.EqualTo("Accesibilidad de Interfaces"));
        }

        [Test]
        public void InvalidJson_ReportsClearErrors()
        {
            Assert.That(QuizBankLoader.TryParse("{", out _, out var syntaxError), Is.False);
            Assert.That(syntaxError, Is.Not.Empty);
            Assert.That(QuizBankLoader.TryParse("{}", out _, out var emptyError), Is.False);
            Assert.That(emptyError, Does.Contain("subject"));

            var bank = LoadBank();
            bank.questions[1].id = bank.questions[0].id;
            AssertInvalid(bank, "duplicado");
            bank = LoadBank();
            bank.questions[0].answers = new[] { "A", "B", "C" };
            AssertInvalid(bank, "cuatro");
            bank = LoadBank();
            bank.questions[0].answers[1] = " ";
            AssertInvalid(bank, "vacía");
            bank = LoadBank();
            bank.questions[0].correctIndex = 4;
            AssertInvalid(bank, "correctIndex");
            bank = LoadBank();
            bank.questions[0].prompt = "";
            AssertInvalid(bank, "enunciado");
            bank = LoadBank();
            bank.questions = new[] { bank.questions[0] };
            AssertInvalid(bank, "seis");
        }

        [Test]
        public void WrongAnswer_RetryThenCorrect_AwardsExactlyOnce()
        {
            var rewards = new PieceRewardLedger();
            var awardedEvents = 0;
            rewards.PieceAwarded += _ => awardedEvents++;
            var session = new QuizSession(LoadBank(), rewards);
            var wrong = (session.CurrentQuestion.correctIndex + 1) % 4;
            Assert.That(session.Submit(wrong), Is.EqualTo(AnswerResult.Incorrect));
            Assert.That(session.PieceCount, Is.Zero);
            Assert.That(session.Advance(), Is.False);
            Assert.That(session.Submit(session.CurrentQuestion.correctIndex), Is.EqualTo(AnswerResult.Correct));
            Assert.That(session.Submit(session.CurrentQuestion.correctIndex), Is.EqualTo(AnswerResult.AlreadyResolved));
            Assert.That(session.PieceCount, Is.EqualTo(1));
            Assert.That(awardedEvents, Is.EqualTo(1));
            Assert.That(session.Advance(), Is.True);
            Assert.That(session.CurrentIndex, Is.EqualTo(1));
        }

        [Test]
        public void SixCorrectAnswers_CompleteAndReset()
        {
            var session = new QuizSession(LoadBank(), new PieceRewardLedger());
            for (var i = 0; i < 6; i++)
            {
                Assert.That(session.CurrentIndex, Is.EqualTo(i));
                Assert.That(session.Submit(session.CurrentQuestion.correctIndex), Is.EqualTo(AnswerResult.Correct));
                Assert.That(session.PieceCount, Is.EqualTo(i + 1));
                if (i < 5) Assert.That(session.Advance(), Is.True);
            }
            Assert.That(session.IsComplete, Is.True);
            Assert.That(session.Advance(), Is.False);
            Assert.That(session.Submit(0), Is.EqualTo(AnswerResult.Unavailable));
            session.Reset();
            Assert.That(session.CurrentIndex, Is.Zero);
            Assert.That(session.PieceCount, Is.Zero);
            Assert.That(session.IsComplete, Is.False);
        }

        [Test]
        public void QuizButtons_ReceivePointerAndClickEvents()
        {
            var eventSystemObject = new GameObject("Test EventSystem", typeof(EventSystem));
            var canvasObject = new GameObject("Test Canvas", typeof(RectTransform), typeof(Canvas));
            var panel = new GameObject("Quiz Panel", typeof(RectTransform), typeof(Image), typeof(QuizView));
            try
            {
                panel.transform.SetParent(canvasObject.transform, false);
                var view = panel.GetComponent<QuizView>();
                view.Initialize();
                view.ShowQuestion(new QuizSession(LoadBank(), new PieceRewardLedger()));
                var button = view.AnswerButtons[0];
                var feedback = button.GetComponent<QuizAnswerPointerFeedback>();
                var clicks = 0;
                view.AnswerSelected += _ => clicks++;
                var pointer = new PointerEventData(eventSystemObject.GetComponent<EventSystem>())
                {
                    button = PointerEventData.InputButton.Left
                };
                ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerEnterHandler);
                ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerDownHandler);
                ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerUpHandler);
                ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerClickHandler);
                Assert.That(feedback.ReceivedPointerEnter && feedback.ReceivedPointerDown &&
                    feedback.ReceivedPointerUp && feedback.ReceivedPointerClick, Is.True);
                Assert.That(clicks, Is.EqualTo(1));
                Assert.That(button.GetComponent<Image>().raycastTarget, Is.True);
            }
            finally
            {
                Object.DestroyImmediate(canvasObject);
                Object.DestroyImmediate(eventSystemObject);
            }
        }

        [Test]
        public void QuizPanel_ComfortPoseIsCloseVerticalAndFacesUser()
        {
            var cameraPosition = new Vector3(2f, 1.66f, -3f);
            var cameraForward = new Vector3(.65f, -.3f, .72f).normalized;
            QuizView.CalculateComfortPose(cameraPosition, cameraForward, out var panelPosition,
                out var panelRotation);
            var horizontalForward = Vector3.ProjectOnPlane(cameraForward, Vector3.up).normalized;
            var displacement = panelPosition - cameraPosition;

            Assert.AreEqual(QuizView.ComfortDistance, displacement.magnitude, .0001f);
            Assert.That(QuizView.ComfortDistance, Is.InRange(1.1f, 1.3f));
            Assert.AreEqual(cameraPosition.y, panelPosition.y, .0001f);
            Assert.Greater(Vector3.Dot(displacement.normalized, horizontalForward), .999f);
            Assert.Greater(Vector3.Dot(-(panelRotation * Vector3.forward), -horizontalForward), .999f);
            Assert.Greater(Vector3.Dot(panelRotation * Vector3.up, Vector3.up), .999f);
        }

        [Test]
        public void QuizPanel_UsesReadableControlsWithoutChangingSharedCanvas()
        {
            var canvasObject = new GameObject("Canvas compartido", typeof(RectTransform), typeof(Canvas));
            var panel = new GameObject("Quiz Panel", typeof(RectTransform), typeof(Image), typeof(QuizView));
            try
            {
                panel.transform.SetParent(canvasObject.transform, false);
                var canvasPosition = new Vector3(3f, 2f, 1f);
                canvasObject.transform.position = canvasPosition;
                var view = panel.GetComponent<QuizView>();
                view.Initialize();
                var panelRect = panel.GetComponent<RectTransform>();
                Assert.AreEqual(new Vector2(1000f, 660f), panelRect.sizeDelta);
                Assert.AreEqual(QuizView.ComfortScale, panelRect.localScale.x, .0001f);
                Assert.IsTrue(view.AnswerButtons.All(button =>
                    button.GetComponent<RectTransform>().sizeDelta.x >= 450f &&
                    button.GetComponent<RectTransform>().sizeDelta.y >= 110f));
                Assert.IsTrue(view.AnswerButtons.All(button =>
                    button.GetComponentInChildren<TMP_Text>().fontSize >= 30f));
                Assert.AreEqual(canvasPosition, canvasObject.transform.position,
                    "La adaptación del cuestionario no debe mover el Canvas de roles M5.2.");
            }
            finally { Object.DestroyImmediate(canvasObject); }
        }

        [Test]
        public void MainScene_QuizUsesExistingXrCanvas()
        {
            EditorSceneManager.OpenScene("Assets/_VRPuzzleAcademy/Scenes/MainScene.unity", OpenSceneMode.Single);
            var canvas = GameObject.Find("Welcome Panel").GetComponent<Canvas>();
            var controller = canvas.GetComponent<QuizGameController>();
            Assert.That(controller, Is.Not.Null);
            Assert.That(canvas.renderMode, Is.EqualTo(RenderMode.WorldSpace));
            Assert.That(canvas.GetComponent<UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster>(), Is.Not.Null);
            Assert.That(Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length, Is.EqualTo(1));
            var serialized = new SerializedObject(controller);
            Assert.That(serialized.FindProperty("questionBankResourcePath").stringValue, Is.EqualTo(BankPath));
            Assert.That(serialized.FindProperty("welcomeStatus").objectReferenceValue, Is.Not.Null);
            Assert.That(Resources.Load<TextAsset>(BankPath), Is.Not.Null);
        }

        [Test]
        public void MainScene_StartActionOpensFourAnswerQuiz()
        {
            EditorSceneManager.OpenScene("Assets/_VRPuzzleAcademy/Scenes/MainScene.unity", OpenSceneMode.Single);
            var canvas = GameObject.Find("Welcome Panel").GetComponent<Canvas>();
            var controller = canvas.GetComponent<QuizGameController>();
            controller.GetType().GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(controller, null);
            var nextBank = canvas.transform.Find("Asignatura siguiente").GetComponent<Button>();
            Assert.That(nextBank.interactable, Is.True);
            nextBank.onClick.Invoke();
            var start = GameObject.Find("Start Button").GetComponents<MonoBehaviour>()
                .Single(component => component.GetType().FullName == "VRPuzzleAcademy.Interaction.WelcomeButton");
            start.GetType().GetMethod("Activate").Invoke(start, null);

            Assert.That(controller.Phase, Is.EqualTo(GamePhase.Quiz));
            var panel = canvas.transform.Find("Quiz Panel");
            Assert.That(panel, Is.Not.Null);
            Assert.That(panel.gameObject.activeSelf, Is.True);
            Assert.That(panel.GetComponent<QuizView>().AnswerButtons.Count(button => button.interactable), Is.EqualTo(4));
            Assert.That(panel.Find("Asignatura").GetComponent<TMP_Text>().text,
                Is.EqualTo("Accesibilidad de Interfaces"));
            Assert.That(canvas.GetComponent<UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster>(), Is.Not.Null);
        }

        private static QuizBank LoadBank()
        {
            var asset = Resources.Load<TextAsset>(BankPath);
            Assert.That(asset, Is.Not.Null);
            Assert.That(QuizBankLoader.TryParse(asset.text, out var bank, out var error), Is.True, error);
            return bank;
        }

        private static void AssertInvalid(QuizBank bank, string expectedText)
        {
            Assert.That(QuizBankLoader.TryParse(JsonUtility.ToJson(bank), out _, out var error), Is.False);
            Assert.That(error, Does.Contain(expectedText));
        }
    }
}
