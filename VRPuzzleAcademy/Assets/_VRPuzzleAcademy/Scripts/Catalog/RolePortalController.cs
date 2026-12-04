using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VRPuzzleAcademy.Quiz;

namespace VRPuzzleAcademy.Catalog
{
    public enum PortalScreen { RoleSelection, TeacherDashboard, StudentSubjectSelection, StudentExamSelection, ExamEditor, Quiz }

    public sealed class RolePortalController : MonoBehaviour
    {
        private QuizGameController game;
        private LocalRoleAuthorization authorization;
        private CatalogRepository repository;
        private RectTransform panel;
        private CanvasGroup panelGroup;
        private TMP_Text status;
        private TMP_InputField subjectName;
        private TMP_InputField examTitle;
        private SubjectRecord selectedSubject;
        private ExamRecord selectedExam;
        private ExamDraftEditor draftEditor;
        private int selectedQuestionIndex;
        private TMP_InputField questionPrompt;
        private readonly TMP_InputField[] answerInputs = new TMP_InputField[4];
        private TMP_InputField explanationInput;
        private int selectedCorrectIndex = -1;
        private bool deleteArmed;
        private int studentSubjectPage;
        private int studentExamPage;
        private const int StudentPageSize = 4;

        public PortalScreen CurrentScreen { get; private set; }
        public RectTransform ActivePanel => panel;
        public WorldSpaceKeyboard Keyboard { get; private set; }
        public EducationCatalog Catalog => repository?.Catalog;
        public StudentCatalogNavigator StudentNavigation { get; private set; }
        public InitialMenuPlacement MenuPlacement { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            var controller = Object.FindFirstObjectByType<QuizGameController>();
            if (controller != null && controller.GetComponent<RolePortalController>() == null)
                controller.gameObject.AddComponent<RolePortalController>();
        }

        private void Start()
        {
            game = GetComponent<QuizGameController>();
            var banks = new List<QuizBank>();
            foreach (var asset in Resources.LoadAll<TextAsset>("QuestionBanks"))
                if (QuizBankLoader.TryParse(asset.text, out var bank, out _)) banks.Add(bank);
            if (!CatalogPersistence.TryLoadOrCreate(CatalogPersistence.DefaultPath,
                    CatalogSeed.FromQuizBanks(banks), out var catalog, out var error))
            {
                Debug.LogError($"[CATALOG] {error}", this);
                return;
            }
            authorization = new LocalRoleAuthorization();
            repository = new CatalogRepository(catalog, authorization);
            StudentNavigation = new StudentCatalogNavigator(repository);
            draftEditor = new ExamDraftEditor(authorization);
            if (!CatalogTransfer.TryImportInbox(Application.persistentDataPath, catalog,
                    out var imported, out var importError))
                Debug.LogError($"[CATALOG IMPORT] {importError}", this);
            else if (imported > 0)
                CatalogPersistence.TrySave(CatalogPersistence.DefaultPath, catalog, out _);
            CreateKeyboard();
            MenuPlacement = GetComponent<InitialMenuPlacement>() ?? gameObject.AddComponent<InitialMenuPlacement>();
            MenuPlacement.Initialize(GetComponent<Canvas>());
            game.ReturnedToWelcome += ShowRoleSelection;
            ShowRoleSelection();
        }

        private void OnDestroy()
        {
            if (game != null) game.ReturnedToWelcome -= ShowRoleSelection;
        }

        public void ShowRoleSelection()
        {
            game.SetWelcomeScreenVisible(false);
            CreatePanel("Elige cómo quieres entrar", PortalScreen.RoleSelection, new Vector2(940f, 690f));
            CreateTextOnPanel("Profesor crea y publica contenidos. Alumno juega exámenes publicados.",
                new Vector2(0f, 165f), 27f, new Vector2(820f, 80f));
            CreateButton("Profesor", new Vector2(0f, 55f), () =>
            {
                authorization.Select(UserRole.Teacher);
                ShowTeacherPanel();
            }, new Vector2(480f, 82f));
            CreateButton("Alumno", new Vector2(0f, -55f), () =>
            {
                authorization.Select(UserRole.Student);
                StudentNavigation.Reset();
                selectedSubject = null;
                selectedExam = null;
                studentSubjectPage = 0;
                ShowStudentSubjectSelection();
            }, new Vector2(480f, 82f));
            SetStatus("Selecciona un perfil para continuar.");
        }

        public void ShowStudentSubjectSelection()
        {
            CreatePanel("Elige una asignatura", PortalScreen.StudentSubjectSelection, new Vector2(1040f, 900f));
            var subjects = StudentNavigation.Subjects;
            var pageCount = Mathf.Max(1, Mathf.CeilToInt(subjects.Count / (float)StudentPageSize));
            studentSubjectPage = Mathf.Clamp(studentSubjectPage, 0, pageCount - 1);
            var first = studentSubjectPage * StudentPageSize;
            for (var index = first; index < Mathf.Min(first + StudentPageSize, subjects.Count); index++)
            {
                var subject = subjects[index];
                var count = repository.PublishedExams(subject.id).Count;
                var button = CreateButton($"{subject.name}\n{count} examen{(count == 1 ? string.Empty : "es")} publicado{(count == 1 ? string.Empty : "s")}",
                    new Vector2(0f, 245f - (index - first) * 100f),
                    () => SelectStudentSubject(subject.id), new Vector2(820f, 82f));
                button.name = $"Seleccionar asignatura {subject.id}";
            }
            if (pageCount > 1)
            {
                CreateButton("Página anterior", new Vector2(-230f, -175f), () => ChangeSubjectPage(-1), new Vector2(390f, 68f));
                CreateButton("Página siguiente", new Vector2(230f, -175f), () => ChangeSubjectPage(1), new Vector2(390f, 68f));
            }
            CreateButton("Volver", new Vector2(0f, -265f), ShowRoleSelection, new Vector2(360f, 68f), true);
            SetStatus(subjects.Count == 0 ? "No hay asignaturas con exámenes publicados." :
                $"Página {studentSubjectPage + 1}/{pageCount} · {subjects.Count} asignaturas disponibles");
        }

        private void SelectStudentSubject(string subjectId)
        {
            if (!StudentNavigation.SelectSubject(subjectId))
            {
                SetStatus("La asignatura ya no tiene exámenes publicados.");
                return;
            }
            selectedSubject = StudentNavigation.SelectedSubject;
            selectedExam = null;
            studentExamPage = 0;
            ShowStudentExamSelection();
        }

        private void ChangeSubjectPage(int offset)
        {
            studentSubjectPage += offset;
            ShowStudentSubjectSelection();
        }

        private void ShowStudentExamSelection()
        {
            if (StudentNavigation.SelectedSubject == null)
            {
                ShowStudentSubjectSelection();
                return;
            }
            CreatePanel(StudentNavigation.SelectedSubject.name, PortalScreen.StudentExamSelection, new Vector2(1040f, 900f));
            var exams = StudentNavigation.Exams;
            var pageCount = Mathf.Max(1, Mathf.CeilToInt(exams.Count / (float)StudentPageSize));
            studentExamPage = Mathf.Clamp(studentExamPage, 0, pageCount - 1);
            var first = studentExamPage * StudentPageSize;
            for (var index = first; index < Mathf.Min(first + StudentPageSize, exams.Count); index++)
            {
                var exam = exams[index];
                var selected = StudentNavigation.SelectedExam?.id == exam.id;
                var button = CreateButton($"{(selected ? "✓ " : string.Empty)}{exam.title}\n{exam.questions.Count} preguntas",
                    new Vector2(0f, 245f - (index - first) * 100f),
                    () => SelectStudentExam(exam.id), new Vector2(820f, 82f));
                button.name = $"Seleccionar examen {exam.id}";
            }
            if (pageCount > 1)
            {
                CreateButton("Página anterior", new Vector2(-230f, -175f), () => ChangeExamPage(-1), new Vector2(390f, 68f));
                CreateButton("Página siguiente", new Vector2(230f, -175f), () => ChangeExamPage(1), new Vector2(390f, 68f));
            }
            CreateButton("Comenzar examen", new Vector2(-220f, -265f), StartSelectedExam, new Vector2(410f, 72f));
            CreateButton("Volver a asignaturas", new Vector2(240f, -265f), ReturnToStudentSubjects, new Vector2(440f, 72f), true);
            SetStatus(StudentNavigation.SelectedExam == null
                ? $"Página {studentExamPage + 1}/{pageCount} · elige un examen concreto."
                : $"Seleccionado: {StudentNavigation.SelectedExam.title}");
        }

        private void SelectStudentExam(string examId)
        {
            if (!StudentNavigation.SelectExam(examId))
            {
                SetStatus("El examen no está publicado en esta asignatura.");
                return;
            }
            selectedSubject = StudentNavigation.SelectedSubject;
            selectedExam = StudentNavigation.SelectedExam;
            ShowStudentExamSelection();
        }

        private void ChangeExamPage(int offset)
        {
            studentExamPage += offset;
            ShowStudentExamSelection();
        }

        private void ReturnToStudentSubjects()
        {
            StudentNavigation.ReturnToSubjects();
            selectedSubject = null;
            selectedExam = null;
            ShowStudentSubjectSelection();
        }

        private void ShowTeacherPanel()
        {
            CreatePanel("Panel Profesor", PortalScreen.TeacherDashboard, new Vector2(1060f, 820f));
            subjectName = CreateInput("Nombre de asignatura", new Vector2(-250f, 190f), new Vector2(470f, 68f));
            examTitle = CreateInput("Título del examen", new Vector2(250f, 190f), new Vector2(470f, 68f));
            CreateButton("Crear asignatura", new Vector2(-250f, 100f), CreateSubject, new Vector2(420f, 70f));
            CreateButton("Renombrar asignatura", new Vector2(250f, 100f), RenameSubject, new Vector2(420f, 70f));
            CreateButton("Crear examen", new Vector2(-250f, 10f), CreateExam, new Vector2(420f, 70f));
            CreateButton("Siguiente examen", new Vector2(250f, 10f), () => SelectTeacherExam(1), new Vector2(420f, 70f));
            CreateButton("Editar preguntas", new Vector2(-250f, -80f), ShowQuestionEditor, new Vector2(420f, 70f));
            CreateButton("Publicar / despublicar", new Vector2(250f, -80f), TogglePublished, new Vector2(420f, 70f));
            CreateButton("Probar examen", new Vector2(-250f, -170f), StartSelectedExam, new Vector2(420f, 70f));
            CreateButton("Volver", new Vector2(250f, -170f), ShowRoleSelection, new Vector2(420f, 70f), true);
            selectedSubject ??= repository.Catalog.subjects.FirstOrDefault();
            selectedExam ??= selectedSubject?.exams.FirstOrDefault();
            RefreshSelectionStatus();
        }

        private void CreateSubject()
        {
            var created = repository.CreateSubject(subjectName.text, null, out var error);
            if (created != null) { selectedSubject = created; selectedExam = null; Save(); }
            SetStatus(error ?? $"Asignatura creada: {created.name}.");
        }

        private void RenameSubject()
        {
            if (selectedSubject == null) { SetStatus("Selecciona una asignatura."); return; }
            if (repository.RenameSubject(selectedSubject.id, subjectName.text, out var error)) Save();
            SetStatus(error ?? $"Asignatura renombrada: {selectedSubject.name}.");
        }

        private void CreateExam()
        {
            if (selectedSubject == null) { SetStatus("Crea o selecciona una asignatura."); return; }
            var created = repository.CreateExam(selectedSubject.id, examTitle.text, null, out var error);
            if (created != null) { selectedExam = created; Save(); }
            SetStatus(error ?? "Examen borrador creado. Añade y revisa sus preguntas antes de publicarlo.");
        }

        private void TogglePublished()
        {
            if (selectedExam == null) { SetStatus("No hay examen seleccionado."); return; }
            var publish = selectedExam.status != ExamStatus.Published;
            if (repository.SetPublished(selectedExam.id, publish, out var error)) Save();
            SetStatus(error ?? (publish ? "Examen publicado." : "Examen despublicado."));
        }

        private void SelectTeacherExam(int offset)
        {
            var all = repository.Catalog.subjects.SelectMany(subject =>
                subject.exams.Select(exam => (subject, exam))).ToArray();
            SelectNext(all, offset);
        }

        private void SelectNext((SubjectRecord subject, ExamRecord exam)[] all, int offset)
        {
            if (all.Length == 0) { selectedExam = null; SetStatus("No hay exámenes disponibles."); return; }
            var index = System.Array.FindIndex(all, item => item.exam == selectedExam);
            if (index < 0) index = offset > 0 ? -1 : 0;
            var next = all[(index + offset + all.Length) % all.Length];
            selectedSubject = next.subject;
            selectedExam = next.exam;
            RefreshSelectionStatus();
        }

        private void StartSelectedExam()
        {
            if (selectedSubject == null || selectedExam == null) { SetStatus("Selecciona un examen disponible."); return; }
            if (!CatalogRules.TryValidateExam(selectedExam, selectedSubject.id, true, out var error) ||
                !game.ConfigureExternalBank(selectedExam.ToQuizBank(selectedSubject.name), out error))
            {
                SetStatus(error);
                return;
            }
            DisableCurrentPanel();
            if (!game.StartQuiz())
            {
                panel.gameObject.SetActive(true);
                panelGroup.interactable = true;
                panelGroup.blocksRaycasts = true;
                SetStatus("No se pudo iniciar el cuestionario.");
                return;
            }
            CurrentScreen = PortalScreen.Quiz;
        }

        private void ShowQuestionEditor()
        {
            if (selectedExam == null) { SetStatus("Selecciona o crea un examen."); return; }
            selectedQuestionIndex = Mathf.Clamp(selectedQuestionIndex, 0, Mathf.Max(0, selectedExam.questions.Count - 1));
            CreatePanel("Editor de preguntas", PortalScreen.ExamEditor, new Vector2(1120f, 900f));
            questionPrompt = CreateInput("Enunciado", new Vector2(0f, 260f), new Vector2(980f, 72f));
            for (var index = 0; index < 4; index++)
                answerInputs[index] = CreateInput($"Opción {(char)('A' + index)}",
                    new Vector2(index % 2 == 0 ? -250f : 250f, 165f - (index / 2) * 90f), new Vector2(470f, 68f));
            explanationInput = CreateInput("Explicación opcional", new Vector2(0f, -20f), new Vector2(980f, 68f));
            CreateButton("Anterior", new Vector2(-350f, -110f), () => SelectQuestion(-1), new Vector2(270f, 64f));
            CreateButton("Nueva", new Vector2(0f, -110f), AddQuestion, new Vector2(270f, 64f));
            CreateButton("Siguiente", new Vector2(350f, -110f), () => SelectQuestion(1), new Vector2(270f, 64f));
            CreateButton("Correcta: sin marcar", new Vector2(-355f, -195f), CycleCorrectAnswer,
                new Vector2(300f, 64f)).name = "Correct Answer";
            CreateButton("Guardar borrador", new Vector2(0f, -195f), SaveCurrentQuestion, new Vector2(300f, 64f));
            CreateButton("Eliminar", new Vector2(355f, -195f), ConfirmDeleteQuestion,
                new Vector2(300f, 64f), true).name = "Delete Question";
            CreateButton("Subir", new Vector2(-355f, -275f), () => MoveCurrent(-1), new Vector2(260f, 60f));
            CreateButton("Bajar", new Vector2(-65f, -275f), () => MoveCurrent(1), new Vector2(260f, 60f));
            CreateButton("Volver", new Vector2(300f, -275f), ShowTeacherPanel, new Vector2(360f, 60f), true);
            LoadCurrentQuestion();
        }

        private void AddQuestion()
        {
            var question = draftEditor.AddQuestion(selectedExam, out var error);
            if (question != null) { selectedQuestionIndex = selectedExam.questions.Count - 1; deleteArmed = false; LoadCurrentQuestion(); }
            SetStatus(error ?? "Pregunta nueva añadida al borrador.");
        }

        private void SaveCurrentQuestion()
        {
            var current = CurrentQuestion();
            if (current == null) { SetStatus("Añade una pregunta antes de guardar."); return; }
            var answers = answerInputs.Select(input => input.text).ToArray();
            if (!draftEditor.UpdateQuestion(selectedExam, current.id, questionPrompt.text, answers,
                    selectedCorrectIndex, explanationInput.text, out var error) || !repository.SaveExam(selectedExam, out error))
            { SetStatus(error); return; }
            Save();
            deleteArmed = false;
            SetStatus($"Borrador guardado · pregunta {selectedQuestionIndex + 1}/{selectedExam.questions.Count}.");
        }

        private void SelectQuestion(int offset)
        {
            if (selectedExam.questions.Count == 0) { SetStatus("El examen todavía no tiene preguntas."); return; }
            selectedQuestionIndex = (selectedQuestionIndex + offset + selectedExam.questions.Count) % selectedExam.questions.Count;
            deleteArmed = false;
            LoadCurrentQuestion();
        }

        private void CycleCorrectAnswer()
        {
            selectedCorrectIndex = (selectedCorrectIndex + 2) % 5 - 1;
            RefreshCorrectButton();
        }

        private void ConfirmDeleteQuestion()
        {
            var current = CurrentQuestion();
            if (current == null) { SetStatus("No hay una pregunta que eliminar."); return; }
            if (!deleteArmed) { deleteArmed = true; SetStatus("Pulsa Eliminar otra vez para confirmar."); return; }
            if (!draftEditor.RemoveQuestion(selectedExam, current.id, true, out var error) ||
                !repository.SaveExam(selectedExam, out error)) { SetStatus(error); return; }
            selectedQuestionIndex = Mathf.Clamp(selectedQuestionIndex, 0, Mathf.Max(0, selectedExam.questions.Count - 1));
            Save();
            deleteArmed = false;
            LoadCurrentQuestion();
            SetStatus("Pregunta eliminada del borrador.");
        }

        private void MoveCurrent(int offset)
        {
            var current = CurrentQuestion();
            var error = current == null ? "No hay una pregunta seleccionada." : null;
            if (current == null || !draftEditor.MoveQuestion(selectedExam, current.id, offset, out error)) { SetStatus(error); return; }
            selectedQuestionIndex += offset;
            if (!repository.SaveExam(selectedExam, out error)) { SetStatus(error); return; }
            Save();
            LoadCurrentQuestion();
            SetStatus(error ?? "Orden actualizado.");
        }

        private CatalogQuestion CurrentQuestion() => selectedExam?.questions != null && selectedExam.questions.Count > 0
            ? selectedExam.questions[Mathf.Clamp(selectedQuestionIndex, 0, selectedExam.questions.Count - 1)] : null;

        private void LoadCurrentQuestion()
        {
            var current = CurrentQuestion();
            questionPrompt.text = current?.prompt ?? string.Empty;
            for (var index = 0; index < 4; index++)
                answerInputs[index].text = current?.answers != null && current.answers.Length == 4 ? current.answers[index] : string.Empty;
            explanationInput.text = current?.explanation ?? string.Empty;
            selectedCorrectIndex = current?.correctIndex ?? -1;
            RefreshCorrectButton();
            SetStatus(current == null ? "Sin preguntas. Pulsa Nueva." :
                $"Pregunta {selectedQuestionIndex + 1}/{selectedExam.questions.Count} · borrador");
        }

        private void RefreshCorrectButton()
        {
            var label = panel.Find("Correct Answer")?.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = selectedCorrectIndex < 0 ? "Correcta: sin marcar" : $"Correcta: {(char)('A' + selectedCorrectIndex)}";
        }

        private void RefreshSelectionStatus() => SetStatus(selectedExam == null ? "No hay examen seleccionado." :
            $"{selectedSubject.name} · {selectedExam.title} · {selectedExam.questions.Count} preguntas · {selectedExam.status}");

        private void Save()
        {
            if (!CatalogPersistence.TrySave(CatalogPersistence.DefaultPath, repository.Catalog, out var error)) SetStatus(error);
        }

        private void CreateKeyboard()
        {
            var root = new GameObject("Teclado virtual", typeof(RectTransform), typeof(Image), typeof(WorldSpaceKeyboard));
            Keyboard = root.GetComponent<WorldSpaceKeyboard>();
            Keyboard.Initialize(transform);
        }

        private void CreatePanel(string title, PortalScreen screen, Vector2 size)
        {
            if (Keyboard != null && Keyboard.IsOpen) Keyboard.Close(true);
            DisableCurrentPanel();
            var root = new GameObject($"Pantalla {screen}", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            root.transform.SetParent(transform, false);
            panel = root.GetComponent<RectTransform>();
            panelGroup = root.GetComponent<CanvasGroup>();
            panel.sizeDelta = size;
            root.GetComponent<Image>().color = new Color(.025f, .055f, .105f, .99f);
            var heading = CreateText(title, new Vector2(0f, size.y * .5f - 58f), 43f, new Vector2(size.x - 100f, 70f));
            heading.transform.SetParent(panel, false);
            status = CreateText(string.Empty, new Vector2(0f, -size.y * .5f + 52f), 23f, new Vector2(size.x - 100f, 72f));
            status.transform.SetParent(panel, false);
            panel.SetAsLastSibling();
            CurrentScreen = screen;
        }

        private void DisableCurrentPanel()
        {
            if (panel == null) return;
            panelGroup.interactable = false;
            panelGroup.blocksRaycasts = false;
            panel.gameObject.SetActive(false);
            Destroy(panel.gameObject);
        }

        private Button CreateButton(string caption, Vector2 position, UnityEngine.Events.UnityAction action,
            Vector2? size = null, bool secondary = false)
        {
            var go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(panel, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size ?? new Vector2(380f, 72f);
            var normal = secondary ? new Color(.30f, .20f, .25f) : new Color(.09f, .42f, .76f);
            go.GetComponent<Image>().color = normal;
            var button = go.GetComponent<Button>();
            button.onClick.AddListener(action);
            var colors = button.colors;
            colors.normalColor = normal;
            colors.highlightedColor = new Color(.18f, .64f, .94f);
            colors.pressedColor = new Color(.04f, .23f, .42f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;
            var label = CreateText(caption, Vector2.zero, 26f, rect.sizeDelta);
            label.raycastTarget = false;
            label.transform.SetParent(go.transform, false);
            return button;
        }

        private TMP_InputField CreateInput(string placeholder, Vector2 position, Vector2? size = null)
        {
            var go = new GameObject(placeholder, typeof(RectTransform), typeof(Image), typeof(TMP_InputField));
            go.transform.SetParent(panel, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size ?? new Vector2(430f, 68f);
            go.GetComponent<Image>().color = new Color(.12f, .17f, .24f);
            var text = CreateText(string.Empty, Vector2.zero, 24f, new Vector2(rect.sizeDelta.x - 34f, rect.sizeDelta.y - 8f));
            text.alignment = TextAlignmentOptions.MidlineLeft;
            text.transform.SetParent(go.transform, false);
            var hint = CreateText(placeholder, Vector2.zero, 22f, text.rectTransform.sizeDelta);
            hint.color = new Color(.72f, .76f, .82f);
            hint.alignment = TextAlignmentOptions.MidlineLeft;
            hint.transform.SetParent(go.transform, false);
            var input = go.GetComponent<TMP_InputField>();
            input.textComponent = text;
            input.placeholder = hint;
            input.shouldHideSoftKeyboard = true;
            input.shouldHideMobileInput = true;
            input.onSelect.AddListener(_ => Keyboard.Open(input, panelGroup));
            return input;
        }

        private TMP_Text CreateTextOnPanel(string value, Vector2 position, float size, Vector2 dimensions)
        {
            var text = CreateText(value, position, size, dimensions);
            text.transform.SetParent(panel, false);
            return text;
        }

        private static TextMeshProUGUI CreateText(string value, Vector2 position, float size, Vector2 dimensions)
        {
            var go = new GameObject("Texto", typeof(RectTransform), typeof(TextMeshProUGUI));
            var text = go.GetComponent<TextMeshProUGUI>();
            text.text = value;
            text.fontSize = size;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            text.rectTransform.anchoredPosition = position;
            text.rectTransform.sizeDelta = dimensions;
            text.textWrappingMode = TextWrappingModes.Normal;
            return text;
        }

        private void SetStatus(string message)
        {
            if (status != null) status.text = message ?? string.Empty;
        }
    }
}
