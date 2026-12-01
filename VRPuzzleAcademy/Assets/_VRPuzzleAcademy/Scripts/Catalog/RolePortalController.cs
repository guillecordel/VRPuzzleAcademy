using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VRPuzzleAcademy.Quiz;

namespace VRPuzzleAcademy.Catalog
{
    public sealed class RolePortalController : MonoBehaviour
    {
        private QuizGameController game;
        private LocalRoleAuthorization authorization;
        private CatalogRepository repository;
        private RectTransform panel;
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
            draftEditor = new ExamDraftEditor(authorization);
            if (!CatalogTransfer.TryImportInbox(Application.persistentDataPath, catalog,
                    out var imported, out var importError))
                Debug.LogError($"[CATALOG IMPORT] {importError}", this);
            else if (imported > 0)
                CatalogPersistence.TrySave(CatalogPersistence.DefaultPath, catalog, out _);
            ShowRoleSelection();
        }

        private void ShowRoleSelection()
        {
            CreatePanel("Selecciona tu modo");
            CreateButton("Profesor", new Vector2(0f, 70f), () =>
            {
                authorization.Select(UserRole.Teacher);
                ShowTeacherPanel();
            });
            CreateButton("Alumno", new Vector2(0f, -40f), () =>
            {
                authorization.Select(UserRole.Student);
                ShowStudentPanel();
            });
            SetStatus("La selección local organiza la navegación; no sustituye una autenticación real.");
        }

        private void ShowStudentPanel()
        {
            CreatePanel("Modo Alumno");
            var subjects = repository.PublishedSubjects();
            selectedSubject = subjects.FirstOrDefault();
            selectedExam = selectedSubject == null ? null : repository.PublishedExams(selectedSubject.id).FirstOrDefault();
            CreateButton("Siguiente examen", new Vector2(0f, 70f), SelectNextPublishedExam);
            CreateButton("Elegir y volver a bienvenida", new Vector2(0f, -35f), StartSelectedExam);
            CreateButton("Cambiar rol", new Vector2(0f, -140f), ShowRoleSelection);
            RefreshSelectionStatus();
        }

        private void ShowTeacherPanel()
        {
            CreatePanel("Panel Profesor");
            subjectName = CreateInput("Nombre de asignatura", new Vector2(-190f, 110f));
            examTitle = CreateInput("Título del examen", new Vector2(190f, 110f));
            CreateButton("Crear asignatura", new Vector2(-190f, 25f), CreateSubject);
            CreateButton("Crear examen", new Vector2(190f, 25f), CreateExam);
            CreateButton("Siguiente examen", new Vector2(-190f, -65f), SelectNextTeacherExam);
            CreateButton("Publicar / despublicar", new Vector2(190f, -65f), TogglePublished);
            CreateButton("Editar preguntas", new Vector2(-190f, -155f), ShowQuestionEditor);
            CreateButton("Probar examen", new Vector2(190f, -155f), StartSelectedExam);
            CreateButton("Cambiar rol", new Vector2(0f, -225f), ShowRoleSelection, new Vector2(280f, 54f));
            selectedSubject = repository.Catalog.subjects.FirstOrDefault();
            selectedExam = selectedSubject?.exams.FirstOrDefault();
            RefreshSelectionStatus();
        }

        private void CreateSubject()
        {
            var created = repository.CreateSubject(subjectName.text, null, out var error);
            if (created != null)
            {
                selectedSubject = created;
                selectedExam = null;
                Save();
            }
            SetStatus(error ?? $"Asignatura creada: {created.name}.");
        }

        private void CreateExam()
        {
            if (selectedSubject == null) { SetStatus("Crea o selecciona una asignatura."); return; }
            var created = repository.CreateExam(selectedSubject.id, examTitle.text, null, out var error);
            if (created != null) { selectedExam = created; Save(); }
            SetStatus(error ?? "Examen borrador creado. Importa o edita sus preguntas en la herramienta de autoría.");
        }

        private void TogglePublished()
        {
            if (selectedExam == null) { SetStatus("No hay examen seleccionado."); return; }
            var publish = selectedExam.status != ExamStatus.Published;
            if (repository.SetPublished(selectedExam.id, publish, out var error)) Save();
            SetStatus(error ?? (publish ? "Examen publicado." : "Examen despublicado."));
        }

        private void SelectNextPublishedExam()
        {
            var all = repository.PublishedSubjects()
                .SelectMany(subject => repository.PublishedExams(subject.id).Select(exam => (subject, exam))).ToArray();
            SelectNext(all);
        }

        private void SelectNextTeacherExam()
        {
            var all = repository.Catalog.subjects
                .SelectMany(subject => subject.exams.Select(exam => (subject, exam))).ToArray();
            SelectNext(all);
        }

        private void SelectNext((SubjectRecord subject, ExamRecord exam)[] all)
        {
            if (all.Length == 0) { selectedExam = null; SetStatus("No hay exámenes disponibles."); return; }
            var index = System.Array.FindIndex(all, item => item.exam == selectedExam);
            var next = all[(index + 1) % all.Length];
            selectedSubject = next.subject;
            selectedExam = next.exam;
            RefreshSelectionStatus();
        }

        private void StartSelectedExam()
        {
            if (selectedSubject == null || selectedExam == null)
            {
                SetStatus("Selecciona un examen disponible.");
                return;
            }
            if (!CatalogRules.TryValidateExam(selectedExam, selectedSubject.id, true, out var error) ||
                !game.ConfigureExternalBank(selectedExam.ToQuizBank(selectedSubject.name), out error))
            {
                SetStatus(error);
                return;
            }
            panel.gameObject.SetActive(false);
        }

        private void ShowQuestionEditor()
        {
            if (selectedExam == null) { SetStatus("Selecciona o crea un examen."); return; }
            selectedQuestionIndex = Mathf.Clamp(selectedQuestionIndex, 0,
                Mathf.Max(0, selectedExam.questions.Count - 1));
            CreatePanel("Editor de preguntas");
            questionPrompt = CreateInput("Enunciado", new Vector2(0f, 145f), new Vector2(690f, 54f));
            for (var index = 0; index < 4; index++)
                answerInputs[index] = CreateInput($"Opción {(char)('A' + index)}",
                    new Vector2(index % 2 == 0 ? -180f : 180f, 78f - (index / 2) * 62f),
                    new Vector2(335f, 50f));
            explanationInput = CreateInput("Explicación opcional", new Vector2(0f, -52f), new Vector2(690f, 50f));
            CreateButton("Anterior", new Vector2(-260f, -120f), () => SelectQuestion(-1), new Vector2(190f, 52f));
            CreateButton("Nueva", new Vector2(0f, -120f), AddQuestion, new Vector2(190f, 52f));
            CreateButton("Siguiente", new Vector2(260f, -120f), () => SelectQuestion(1), new Vector2(190f, 52f));
            CreateButton("Correcta: sin marcar", new Vector2(-250f, -180f), CycleCorrectAnswer,
                new Vector2(230f, 52f)).name = "Correct Answer";
            CreateButton("Guardar borrador", new Vector2(0f, -180f), SaveCurrentQuestion,
                new Vector2(230f, 52f));
            CreateButton("Eliminar", new Vector2(250f, -180f), ConfirmDeleteQuestion,
                new Vector2(230f, 52f)).name = "Delete Question";
            CreateButton("Subir", new Vector2(-225f, -238f), () => MoveCurrent(-1), new Vector2(170f, 46f));
            CreateButton("Bajar", new Vector2(-40f, -238f), () => MoveCurrent(1), new Vector2(170f, 46f));
            CreateButton("Volver", new Vector2(230f, -238f), ShowTeacherPanel, new Vector2(230f, 46f));
            LoadCurrentQuestion();
        }

        private void AddQuestion()
        {
            var question = draftEditor.AddQuestion(selectedExam, out var error);
            if (question != null)
            {
                selectedQuestionIndex = selectedExam.questions.Count - 1;
                deleteArmed = false;
                LoadCurrentQuestion();
            }
            SetStatus(error ?? "Pregunta nueva añadida al borrador.");
        }

        private void SaveCurrentQuestion()
        {
            var current = CurrentQuestion();
            if (current == null) { SetStatus("Añade una pregunta antes de guardar."); return; }
            var answers = answerInputs.Select(input => input.text).ToArray();
            if (!draftEditor.UpdateQuestion(selectedExam, current.id, questionPrompt.text, answers,
                    selectedCorrectIndex, explanationInput.text, out var error) ||
                !repository.SaveExam(selectedExam, out error))
            {
                SetStatus(error);
                return;
            }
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
            if (!deleteArmed)
            {
                deleteArmed = true;
                SetStatus("Pulsa Eliminar otra vez para confirmar.");
                return;
            }
            if (!draftEditor.RemoveQuestion(selectedExam, current.id, true, out var error) ||
                !repository.SaveExam(selectedExam, out error))
            {
                SetStatus(error);
                return;
            }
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
            if (current == null || !draftEditor.MoveQuestion(selectedExam, current.id, offset, out error))
            {
                SetStatus(error);
                return;
            }
            selectedQuestionIndex += offset;
            if (!repository.SaveExam(selectedExam, out error))
            {
                SetStatus(error);
                return;
            }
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
                answerInputs[index].text = current?.answers != null && current.answers.Length == 4
                    ? current.answers[index] : string.Empty;
            explanationInput.text = current?.explanation ?? string.Empty;
            selectedCorrectIndex = current?.correctIndex ?? -1;
            RefreshCorrectButton();
            SetStatus(current == null ? "Sin preguntas. Pulsa Nueva." :
                $"Pregunta {selectedQuestionIndex + 1}/{selectedExam.questions.Count} · borrador");
        }

        private void RefreshCorrectButton()
        {
            var button = panel.Find("Correct Answer")?.GetComponent<Button>();
            var label = button?.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = selectedCorrectIndex < 0 ? "Correcta: sin marcar" :
                $"Correcta: {(char)('A' + selectedCorrectIndex)}";
        }

        private void RefreshSelectionStatus() => SetStatus(selectedExam == null ? "No hay examen seleccionado." :
            $"{selectedSubject.name} · {selectedExam.title} · {selectedExam.questions.Count} preguntas · {selectedExam.status}");

        private void Save()
        {
            if (!CatalogPersistence.TrySave(CatalogPersistence.DefaultPath, repository.Catalog, out var error))
                SetStatus(error);
        }

        private void CreatePanel(string title)
        {
            if (panel != null) Destroy(panel.gameObject);
            var root = new GameObject("Role Portal", typeof(RectTransform), typeof(Image));
            root.transform.SetParent(transform, false);
            panel = root.GetComponent<RectTransform>();
            panel.sizeDelta = new Vector2(760f, 660f);
            root.GetComponent<Image>().color = new Color(.035f, .06f, .12f, .98f);
            var heading = CreateText(title, new Vector2(0f, 285f), 42f);
            heading.transform.SetParent(panel, false);
            status = CreateText(string.Empty, new Vector2(0f, -292f), 21f);
            status.rectTransform.sizeDelta = new Vector2(700f, 70f);
            status.transform.SetParent(panel, false);
            panel.SetAsLastSibling();
        }

        private Button CreateButton(string caption, Vector2 position, UnityEngine.Events.UnityAction action,
            Vector2? size = null)
        {
            var go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(panel, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size ?? new Vector2(320f, 72f);
            go.GetComponent<Image>().color = new Color(.12f, .42f, .78f);
            var button = go.GetComponent<Button>();
            button.onClick.AddListener(action);
            var label = CreateText(caption, Vector2.zero, 25f);
            label.rectTransform.sizeDelta = rect.sizeDelta;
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
            rect.sizeDelta = size ?? new Vector2(330f, 60f);
            go.GetComponent<Image>().color = new Color(.15f, .18f, .24f);
            var text = CreateText(string.Empty, Vector2.zero, 22f);
            text.rectTransform.sizeDelta = new Vector2(rect.sizeDelta.x - 30f, rect.sizeDelta.y - 5f);
            text.transform.SetParent(go.transform, false);
            var hint = CreateText(placeholder, Vector2.zero, 20f);
            hint.color = new Color(.7f, .7f, .7f);
            hint.rectTransform.sizeDelta = text.rectTransform.sizeDelta;
            hint.transform.SetParent(go.transform, false);
            var input = go.GetComponent<TMP_InputField>();
            input.textComponent = text;
            input.placeholder = hint;
            return input;
        }

        private static TextMeshProUGUI CreateText(string value, Vector2 position, float size)
        {
            var go = new GameObject("Texto", typeof(RectTransform), typeof(TextMeshProUGUI));
            var text = go.GetComponent<TextMeshProUGUI>();
            text.text = value;
            text.fontSize = size;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            text.rectTransform.anchoredPosition = position;
            text.rectTransform.sizeDelta = new Vector2(680f, 60f);
            return text;
        }

        private void SetStatus(string message)
        {
            if (status != null) status.text = message ?? string.Empty;
        }
    }
}
