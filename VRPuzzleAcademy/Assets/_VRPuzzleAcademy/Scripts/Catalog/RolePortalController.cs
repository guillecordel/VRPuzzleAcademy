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
            CreateButton("Probar examen", new Vector2(-190f, -155f), StartSelectedExam);
            CreateButton("Cambiar rol", new Vector2(190f, -155f), ShowRoleSelection);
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
            panel.sizeDelta = new Vector2(760f, 560f);
            root.GetComponent<Image>().color = new Color(.035f, .06f, .12f, .98f);
            var heading = CreateText(title, new Vector2(0f, 220f), 42f);
            heading.transform.SetParent(panel, false);
            status = CreateText(string.Empty, new Vector2(0f, -235f), 23f);
            status.rectTransform.sizeDelta = new Vector2(700f, 70f);
            status.transform.SetParent(panel, false);
            panel.SetAsLastSibling();
        }

        private Button CreateButton(string caption, Vector2 position, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(panel, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(320f, 72f);
            go.GetComponent<Image>().color = new Color(.12f, .42f, .78f);
            var button = go.GetComponent<Button>();
            button.onClick.AddListener(action);
            var label = CreateText(caption, Vector2.zero, 25f);
            label.rectTransform.sizeDelta = rect.sizeDelta;
            label.raycastTarget = false;
            label.transform.SetParent(go.transform, false);
            return button;
        }

        private TMP_InputField CreateInput(string placeholder, Vector2 position)
        {
            var go = new GameObject(placeholder, typeof(RectTransform), typeof(Image), typeof(TMP_InputField));
            go.transform.SetParent(panel, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(330f, 60f);
            go.GetComponent<Image>().color = new Color(.15f, .18f, .24f);
            var text = CreateText(string.Empty, Vector2.zero, 22f);
            text.rectTransform.sizeDelta = new Vector2(300f, 55f);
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
