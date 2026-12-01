using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using VRPuzzleAcademy.Catalog;
using VRPuzzleAcademy.Quiz;

namespace VRPuzzleAcademy.Authoring
{
    public sealed class ExamImportWindow : EditorWindow
    {
        private ExamImportPreview preview;
        private EducationCatalog catalog;
        private CatalogRepository repository;
        private LocalRoleAuthorization authorization;
        private int subjectIndex;
        private int questionIndex;
        private Vector2 scroll;
        private bool saveAsCopy;
        private string message;

        [MenuItem("VR Puzzle Academy/M5/Import Exam Documents")]
        private static void Open() => GetWindow<ExamImportWindow>("Importar examen");

        [MenuItem("VR Puzzle Academy/M5/Export Catalog for Quest 2")]
        private static void ExportCatalog()
        {
            var destination = EditorUtility.SaveFilePanel("Exportar catálogo", string.Empty,
                CatalogTransfer.InboxFileName, "json");
            if (destination.Length == 0) return;
            if (!CatalogPersistence.TryExport(CatalogPersistence.DefaultPath, destination, out var error))
                EditorUtility.DisplayDialog("Exportación fallida", error, "Cerrar");
            else EditorUtility.DisplayDialog("Catálogo exportado",
                "Copia el archivo al directorio Import de persistentDataPath en Quest 2.", "Aceptar");
        }

        private void OnEnable() => LoadCatalog();

        private void LoadCatalog()
        {
            var banks = new List<QuizBank>();
            foreach (var asset in Resources.LoadAll<TextAsset>("QuestionBanks"))
                if (QuizBankLoader.TryParse(asset.text, out var bank, out _)) banks.Add(bank);
            if (!CatalogPersistence.TryLoadOrCreate(CatalogPersistence.DefaultPath,
                    CatalogSeed.FromQuizBanks(banks), out catalog, out message)) return;
            authorization = new LocalRoleAuthorization();
            authorization.Select(UserRole.Teacher);
            repository = new CatalogRepository(catalog, authorization);
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Importación M5", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Formatos: JSON, DOCX y PDF con texto. Nunca se deduce una respuesta correcta ausente.", MessageType.Info);
            if (GUILayout.Button("Seleccionar documento…")) SelectDocument();
            if (catalog == null) { EditorGUILayout.HelpBox(message ?? "Catálogo no disponible.", MessageType.Error); return; }
            if (preview == null) return;
            DrawIssues();
            if (preview.Exam == null) return;
            scroll = EditorGUILayout.BeginScrollView(scroll);
            preview.SubjectName = EditorGUILayout.TextField("Asignatura sugerida", preview.SubjectName ?? string.Empty);
            preview.Exam.title = EditorGUILayout.TextField("Título", preview.Exam.title ?? string.Empty);
            preview.Exam.description = EditorGUILayout.TextField("Descripción", preview.Exam.description ?? string.Empty);
            DrawQuestionEditor();
            EditorGUILayout.EndScrollView();
            if (GUILayout.Button("Revalidar correcciones"))
            {
                CatalogJsonImporter.Revalidate(preview);
                message = preview.Errors.Count == 0
                    ? "Correcciones válidas como borrador." : "Todavía hay errores que corregir.";
            }
            var names = catalog.subjects.Select(subject => subject.name).ToArray();
            if (names.Length == 0) EditorGUILayout.HelpBox("Crea una asignatura desde el portal Profesor.", MessageType.Warning);
            else
            {
                subjectIndex = EditorGUILayout.Popup("Guardar en", Mathf.Clamp(subjectIndex, 0, names.Length - 1), names);
                saveAsCopy = EditorGUILayout.Toggle("Guardar como copia si existe", saveAsCopy);
                GUI.enabled = preview.Errors.Count == 0;
                if (GUILayout.Button("Confirmar y guardar como borrador")) SaveDraft(catalog.subjects[subjectIndex]);
                GUI.enabled = true;
            }
            if (!string.IsNullOrEmpty(message)) EditorGUILayout.HelpBox(message, MessageType.None);
        }

        private void SelectDocument()
        {
            var path = EditorUtility.OpenFilePanelWithFilters("Importar examen", string.Empty,
                new[] { "Documentos admitidos", "json,docx,pdf,doc", "Todos", "*" });
            if (path.Length == 0) return;
            preview = DocumentExamImporter.Import(path);
            questionIndex = 0;
            message = $"Origen: {Path.GetFileName(path)}";
        }

        private void DrawIssues()
        {
            foreach (var error in preview.Errors) EditorGUILayout.HelpBox(error, MessageType.Error);
            foreach (var warning in preview.Warnings) EditorGUILayout.HelpBox(warning, MessageType.Warning);
        }

        private void DrawQuestionEditor()
        {
            var questions = preview.Exam.questions;
            if (questions == null || questions.Count == 0) return;
            questionIndex = Mathf.Clamp(questionIndex, 0, questions.Count - 1);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("◀")) questionIndex = (questionIndex - 1 + questions.Count) % questions.Count;
            EditorGUILayout.LabelField($"Pregunta {questionIndex + 1} de {questions.Count}", EditorStyles.boldLabel);
            if (GUILayout.Button("▶")) questionIndex = (questionIndex + 1) % questions.Count;
            EditorGUILayout.EndHorizontal();
            var question = questions[questionIndex];
            question.prompt = EditorGUILayout.TextField("Enunciado", question.prompt ?? string.Empty);
            if (question.answers == null || question.answers.Length != 4)
                question.answers = new[] { string.Empty, string.Empty, string.Empty, string.Empty };
            for (var index = 0; index < 4; index++)
                question.answers[index] = EditorGUILayout.TextField($"{(char)('A' + index)}", question.answers[index] ?? string.Empty);
            question.correctIndex = EditorGUILayout.Popup("Respuesta correcta", question.correctIndex + 1,
                new[] { "Sin marcar", "A", "B", "C", "D" }) - 1;
            question.explanation = EditorGUILayout.TextField("Explicación", question.explanation ?? string.Empty);
        }

        private void SaveDraft(SubjectRecord subject)
        {
            preview.Exam.subjectId = subject.id;
            var imported = repository.ImportExam(subject.id, preview.Exam, saveAsCopy, out var error);
            if (imported == null) { message = error; return; }
            if (!CatalogPersistence.TrySave(CatalogPersistence.DefaultPath, catalog, out error))
            {
                subject.exams.Remove(imported);
                message = error;
                return;
            }
            message = $"Borrador guardado: {imported.title}. Revísalo en modo Profesor antes de publicar.";
            preview = null;
        }
    }
}
