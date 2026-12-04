using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using VRPuzzleAcademy.Authoring;
using VRPuzzleAcademy.Catalog;

namespace VRPuzzleAcademy.Tests
{
    public sealed class CatalogM5Tests
    {
        [Test]
        public void Teacher_CreatesRenamesAndPublishesCompatibleExam()
        {
            var authorization = new LocalRoleAuthorization();
            authorization.Select(UserRole.Teacher);
            var repository = new CatalogRepository(new EducationCatalog(), authorization);
            var subject = repository.CreateSubject("Diseño", "Interfaces", out var error);
            Assert.NotNull(subject, error);
            Assert.IsTrue(repository.RenameSubject(subject.id, "Diseño de Interfaces", out error), error);
            var exam = repository.CreateExam(subject.id, "Parcial", null, out error);
            Assert.NotNull(exam, error);
            exam.questions = Questions(6);
            Assert.IsTrue(repository.SaveExam(exam, out error), error);
            Assert.IsTrue(repository.SetPublished(exam.id, true, out error), error);
            Assert.AreEqual(ExamStatus.Published, exam.status);
            Assert.AreEqual(1, repository.PublishedSubjects().Count);
            Assert.AreEqual(1, repository.PublishedExams(subject.id).Count);
            Assert.AreEqual(6, exam.ToQuizBank(subject.name).questions.Length);
        }

        [Test]
        public void Student_CannotMutateCatalogAndOnlySeesPublishedExams()
        {
            var catalog = CatalogWithPublishedExam();
            catalog.subjects[0].exams.Add(new ExamRecord
            {
                id = "draft", subjectId = "subject", title = "Borrador",
                status = ExamStatus.Draft, questions = Questions(6)
            });
            var authorization = new LocalRoleAuthorization();
            authorization.Select(UserRole.Student);
            var repository = new CatalogRepository(catalog, authorization);
            Assert.IsNull(repository.CreateSubject("No autorizado", null, out var error));
            StringAssert.Contains("profesor", error);
            Assert.IsFalse(repository.SetPublished("draft", true, out error));
            Assert.AreEqual(1, repository.PublishedExams("subject").Count);
            Assert.AreEqual(2, catalog.subjects[0].exams.Count,
                "Una operación no autorizada no debe cambiar el catálogo.");
        }

        [Test]
        public void StudentNavigation_FiltersSubjectsAndSelectsExactExamWithoutMutation()
        {
            var catalog = CatalogWithPublishedExam();
            catalog.subjects[0].exams.Add(new ExamRecord
            {
                id = "exam-second", subjectId = "subject", title = "Segundo publicado",
                status = ExamStatus.Published, questions = Questions(7)
            });
            catalog.subjects[0].exams.Add(new ExamRecord
            {
                id = "draft-hidden", subjectId = "subject", title = "Borrador oculto",
                status = ExamStatus.Draft, questions = Questions(6)
            });
            catalog.subjects.Add(new SubjectRecord
            {
                id = "other-subject", name = "Otra asignatura", exams = new List<ExamRecord>
                {
                    new ExamRecord
                    {
                        id = "other-exam", subjectId = "other-subject", title = "Otro publicado",
                        status = ExamStatus.Published, questions = Questions(6)
                    }
                }
            });
            catalog.subjects.Add(new SubjectRecord
            {
                id = "draft-only", name = "Solo borradores", exams = new List<ExamRecord>
                {
                    new ExamRecord
                    {
                        id = "only-draft", subjectId = "draft-only", title = "No visible",
                        status = ExamStatus.Draft, questions = Questions(6)
                    }
                }
            });
            var before = JsonUtility.ToJson(catalog);
            var authorization = new LocalRoleAuthorization();
            authorization.Select(UserRole.Student);
            var navigator = new StudentCatalogNavigator(new CatalogRepository(catalog, authorization));

            CollectionAssert.AreEquivalent(new[] { "subject", "other-subject" },
                navigator.Subjects.Select(subject => subject.id));
            Assert.IsFalse(navigator.Subjects.Any(subject => subject.id == "draft-only"));
            Assert.IsTrue(navigator.SelectSubject("subject"));
            CollectionAssert.AreEquivalent(new[] { "exam", "exam-second" },
                navigator.Exams.Select(exam => exam.id));
            Assert.IsTrue(navigator.Exams.All(exam => exam.subjectId == "subject" && exam.status == ExamStatus.Published));
            Assert.IsTrue(navigator.SelectExam("exam-second"));
            Assert.AreEqual("exam-second", navigator.SelectedExam.id);
            Assert.IsFalse(navigator.SelectExam("other-exam"),
                "No debe poder elegir un examen perteneciente a otra asignatura.");
            navigator.ReturnToSubjects();
            Assert.IsNull(navigator.SelectedExam);
            Assert.AreEqual(before, JsonUtility.ToJson(catalog), "Navegar no debe modificar el catálogo persistente.");
        }

        [Test]
        public void InitialMenuPose_IsHorizontalInFrontAndFacesCamera()
        {
            var cameraPosition = new Vector3(3.2f, 1.68f, -4.5f);
            var cameraForward = new Vector3(-.72f, .34f, -.55f).normalized;
            var pose = InitialMenuPlacement.CalculatePose(cameraPosition, cameraForward, 1.7f);
            var horizontalForward = Vector3.ProjectOnPlane(cameraForward, Vector3.up).normalized;
            var cameraToMenu = pose.Position - cameraPosition;

            Assert.AreEqual(1.7f, cameraToMenu.magnitude, .0001f);
            Assert.AreEqual(cameraPosition.y, pose.Position.y, .0001f);
            Assert.Greater(Vector3.Dot(cameraToMenu.normalized, horizontalForward), .999f,
                "El menú debe quedar delante de la dirección horizontal de la cabeza.");
            var canvasFrontTowardUser = -(pose.Rotation * Vector3.forward);
            Assert.Greater(Vector3.Dot(canvasFrontTowardUser, -horizontalForward), .999f,
                "La cara visible del Canvas debe mirar hacia el usuario.");
            Assert.Greater(Vector3.Dot(pose.Rotation * Vector3.up, Vector3.up), .999f,
                "El panel debe permanecer vertical.");
        }

        [TestCase(5)]
        [TestCase(13)]
        public void Publish_RejectsQuestionCountsOutsidePuzzleRange(int count)
        {
            var authorization = new LocalRoleAuthorization();
            authorization.Select(UserRole.Teacher);
            var catalog = CatalogWithPublishedExam();
            var repository = new CatalogRepository(catalog, authorization);
            var exam = catalog.subjects[0].exams[0];
            exam.status = ExamStatus.Draft;
            exam.questions = Questions(count);
            Assert.IsFalse(repository.SetPublished(exam.id, true, out var error));
            StringAssert.Contains("entre 6 y 12", error);
            Assert.AreEqual(ExamStatus.Draft, exam.status);
        }

        [Test]
        public void Persistence_RoundTripsBacksUpAndExportsWithoutReplacingInitialData()
        {
            var directory = Path.Combine(Path.GetTempPath(), "vrpa-catalog-tests", System.Guid.NewGuid().ToString("N"));
            var path = Path.Combine(directory, CatalogPersistence.FileName);
            var export = Path.Combine(directory, "export.json");
            try
            {
                var initial = CatalogWithPublishedExam();
                Assert.IsTrue(CatalogPersistence.TryLoadOrCreate(path, initial, out var loaded, out var error), error);
                Assert.AreEqual("Asignatura inicial", loaded.subjects[0].name);
                loaded.subjects[0].name = "Datos del profesor";
                Assert.IsTrue(CatalogPersistence.TrySave(path, loaded, out error), error);
                Assert.IsTrue(File.Exists(path + ".backup"));

                var changedInitial = CatalogWithPublishedExam();
                changedInitial.subjects[0].name = "Ejemplo actualizado del APK";
                Assert.IsTrue(CatalogPersistence.TryLoadOrCreate(path, changedInitial, out var reloaded, out error), error);
                Assert.AreEqual("Datos del profesor", reloaded.subjects[0].name,
                    "Actualizar ejemplos no debe sobrescribir datos persistentes.");
                Assert.IsTrue(CatalogPersistence.TryExport(path, export, out error), error);
                Assert.IsTrue(File.Exists(export));
            }
            finally
            {
                if (Directory.Exists(directory)) Directory.Delete(directory, true);
            }
        }

        [Test]
        public void CurrentSixQuestionBanksRemainPuzzleCompatible()
        {
            var catalog = CatalogWithPublishedExam();
            Assert.IsTrue(CatalogRules.TryValidate(catalog, out var error), error);
            Assert.IsTrue(CatalogRules.TryValidateExam(catalog.subjects[0].exams[0], "subject", true, out error), error);
        }

        [Test]
        public void DraftEditor_CreatesUpdatesMovesAndRequiresDeleteConfirmation()
        {
            var authorization = new LocalRoleAuthorization();
            authorization.Select(UserRole.Teacher);
            var editor = new ExamDraftEditor(authorization);
            var exam = new ExamRecord { id = "draft", subjectId = "subject", title = "Borrador" };
            var first = editor.AddQuestion(exam, out var error);
            var second = editor.AddQuestion(exam, out error);
            Assert.NotNull(first, error);
            Assert.IsTrue(editor.UpdateQuestion(exam, first.id, "Enunciado",
                new[] { "A", "B", "C", "D" }, 2, "Explicación", out error), error);
            Assert.AreEqual("C", first.answers[first.correctIndex]);
            Assert.IsTrue(editor.MoveQuestion(exam, second.id, -1, out error), error);
            Assert.AreEqual(second.id, exam.questions[0].id);
            Assert.IsFalse(editor.RemoveQuestion(exam, second.id, false, out error));
            StringAssert.Contains("Confirma", error);
            Assert.IsTrue(editor.RemoveQuestion(exam, second.id, true, out error), error);
            Assert.AreEqual(1, exam.questions.Count);
            Assert.AreEqual(ExamStatus.Draft, exam.status);
        }

        [Test]
        public void Draft_AllowsManualCorrectionButPublicationRequiresCompleteQuestions()
        {
            var catalog = CatalogWithPublishedExam();
            var exam = catalog.subjects[0].exams[0];
            exam.status = ExamStatus.Draft;
            exam.questions[0].prompt = string.Empty;
            exam.questions[0].correctIndex = -1;
            Assert.IsTrue(CatalogRules.TryValidateExam(exam, "subject", false, out var error), error);
            Assert.IsFalse(CatalogRules.TryValidateExam(exam, "subject", true, out error));
            StringAssert.Contains("falta enunciado", error);
        }

        [Test]
        public void JsonImporter_AcceptsCatalogExamAndRejectsMalformedJson()
        {
            var document = new ExamImportDocument
            {
                subjectName = "Interfaces", exam = CatalogWithPublishedExam().subjects[0].exams[0]
            };
            var valid = CatalogJsonImporter.Parse(JsonUtility.ToJson(document));
            Assert.IsTrue(valid.CanSaveDraft, string.Join("; ", valid.Errors));
            Assert.AreEqual(6, valid.Exam.questions.Count);
            Assert.AreEqual(ExamStatus.Draft, valid.Exam.status);

            var invalid = CatalogJsonImporter.Parse("{ esto no es JSON");
            Assert.IsFalse(invalid.CanSaveDraft);
            Assert.IsNotEmpty(invalid.Errors);
        }

        [Test]
        public void StructuredImporter_KeepsMissingCorrectAnswersAsEditableDraft()
        {
            var preview = StructuredQuestionParser.Parse(StructuredExamText(6, false), "Importado", "DOCX");
            Assert.IsTrue(preview.CanSaveDraft, string.Join("; ", preview.Errors));
            Assert.IsFalse(preview.CanPublish);
            Assert.AreEqual(6, preview.Exam.questions.Count);
            Assert.AreEqual(6, preview.Warnings.Count(message => message.Contains("respuesta correcta")));
        }

        [Test]
        public void DocxImporter_ExtractsValidExamAndFlagsAmbiguousOptions()
        {
            var directory = NewTemporaryDirectory();
            try
            {
                var validPath = Path.Combine(directory, "valid.docx");
                WriteDocx(validPath, StructuredExamText(6, true));
                var valid = DocumentExamImporter.Import(validPath);
                Assert.IsTrue(valid.CanPublish, string.Join("; ", valid.Errors.Concat(valid.Warnings)));
                Assert.AreEqual("DOCX", valid.SourceFormat);

                var ambiguousPath = Path.Combine(directory, "ambiguous.docx");
                WriteDocx(ambiguousPath, "1. Pregunta ambigua\nA. Uno\nB. Dos\nCorrecta: A");
                var ambiguous = DocumentExamImporter.Import(ambiguousPath);
                Assert.IsFalse(ambiguous.CanSaveDraft);
                StringAssert.Contains("deben ser cuatro", string.Join("; ", ambiguous.Errors));
                ambiguous.Exam.questions[0].answers = new[] { "Uno", "Dos", "Tres", "Cuatro" };
                CatalogJsonImporter.Revalidate(ambiguous);
                Assert.IsTrue(ambiguous.CanSaveDraft, string.Join("; ", ambiguous.Errors));
                Assert.IsFalse(ambiguous.CanPublish,
                    "Una vista previa corregida sigue sin publicarse si no alcanza seis preguntas.");
            }
            finally { Directory.Delete(directory, true); }
        }

        [Test]
        public void PdfImporter_ExtractsTextAndDetectsScannedDocument()
        {
            if (!File.Exists("/usr/bin/pdftotext")) Assert.Ignore("pdftotext no está instalado en este host.");
            var directory = NewTemporaryDirectory();
            try
            {
                var textual = Path.Combine(directory, "textual.pdf");
                WriteMinimalPdf(textual, StructuredExamText(6, true).Split('\n'));
                var valid = DocumentExamImporter.ImportPdf(textual, "/usr/bin/pdftotext");
                Assert.IsTrue(valid.CanPublish, string.Join("; ", valid.Errors.Concat(valid.Warnings)));

                var empty = Path.Combine(directory, "scan.pdf");
                WriteMinimalPdf(empty, new[] { " " });
                var scanned = DocumentExamImporter.ImportPdf(empty, "/usr/bin/pdftotext");
                Assert.IsFalse(scanned.CanSaveDraft);
                StringAssert.Contains("OCR", string.Join("; ", scanned.Errors));
            }
            finally { Directory.Delete(directory, true); }
        }

        [Test]
        public void Import_DoesNotOverwriteExistingExamWithoutExplicitCopy()
        {
            var authorization = new LocalRoleAuthorization();
            authorization.Select(UserRole.Teacher);
            var catalog = CatalogWithPublishedExam();
            var repository = new CatalogRepository(catalog, authorization);
            var duplicate = CatalogWithPublishedExam().subjects[0].exams[0];
            Assert.IsNull(repository.ImportExam("subject", duplicate, false, out var error));
            StringAssert.Contains("mismo ID", error);
            var copy = repository.ImportExam("subject", duplicate, true, out error);
            Assert.NotNull(copy, error);
            Assert.AreNotEqual("exam", copy.id);
            Assert.AreEqual(ExamStatus.Draft, copy.status);
            Assert.AreEqual(2, catalog.subjects[0].exams.Count);
        }

        [Test]
        public void CatalogTransfer_MergesOnlyNewIdsAndPreservesPublishedVisibility()
        {
            var destination = CatalogWithPublishedExam();
            var incoming = CatalogWithPublishedExam();
            incoming.subjects[0].exams.Add(new ExamRecord
            {
                id = "new-exam", subjectId = "subject", title = "Nuevo",
                status = ExamStatus.Published, questions = Questions(6)
            });
            Assert.IsTrue(CatalogTransfer.TryMerge(destination, incoming, out var count, out var error), error);
            Assert.AreEqual(1, count);
            Assert.AreEqual(2, destination.subjects[0].exams.Count);
        }

        [Test]
        public void QuestImportFile_AddsOnePublishedSubjectAndExamWithoutChangingInitialData()
        {
            var path = FindUpwards(Application.dataPath, "catalog-import.json");
            Assert.IsTrue(File.Exists(path), $"No se encontró el archivo de transferencia: {path}");
            var incoming = JsonUtility.FromJson<EducationCatalog>(File.ReadAllText(path));
            Assert.IsTrue(CatalogRules.TryValidate(incoming, out var error), error);
            Assert.AreEqual(1, incoming.subjects.Count);
            Assert.AreEqual("Prueba de importación M5", incoming.subjects[0].name);
            Assert.AreEqual(1, incoming.subjects[0].exams.Count);
            Assert.AreEqual(ExamStatus.Published, incoming.subjects[0].exams[0].status);
            Assert.AreEqual(6, incoming.subjects[0].exams[0].questions.Count);

            var destination = CatalogWithTwoInitialExams();
            Assert.IsTrue(CatalogTransfer.TryMerge(destination, incoming, out var imported, out error), error);
            Assert.AreEqual(1, imported);
            Assert.AreEqual(3, destination.subjects.Count);
            Assert.AreEqual(3, destination.subjects.Sum(subject => subject.exams.Count));
            Assert.NotNull(destination.subjects.SingleOrDefault(subject => subject.id == "initial-subject-0"));
            Assert.NotNull(destination.subjects.SingleOrDefault(subject => subject.id == "initial-subject-1"));
        }

        private static string FindUpwards(string start, string fileName)
        {
            var directory = new DirectoryInfo(start);
            while (directory != null)
            {
                var candidate = Path.Combine(directory.FullName, fileName);
                if (File.Exists(candidate)) return candidate;
                directory = directory.Parent;
            }
            return Path.Combine(start, fileName);
        }

        [Test]
        public void Inbox_RejectsIndividualExamWithoutRenamingItAsImported()
        {
            var directory = NewTemporaryDirectory();
            var importDirectory = Path.Combine(directory, CatalogTransfer.InboxDirectoryName);
            Directory.CreateDirectory(importDirectory);
            var inbox = Path.Combine(importDirectory, CatalogTransfer.InboxFileName);
            File.WriteAllText(inbox, JsonUtility.ToJson(CatalogWithPublishedExam().subjects[0].exams[0]));
            try
            {
                var destination = CatalogWithTwoInitialExams();
                Assert.IsFalse(CatalogTransfer.TryImportInbox(directory, destination,
                    out var imported, out var error));
                Assert.AreEqual(0, imported);
                Assert.IsTrue(File.Exists(inbox), "Un rechazo debe conservar el archivo original.");
                Assert.IsTrue(File.Exists(inbox + ".error.txt"));
                Assert.AreEqual(2, destination.subjects.Count);
                Assert.AreEqual(2, destination.subjects.Sum(subject => subject.exams.Count));
                Assert.IsFalse(Directory.GetFiles(importDirectory).Any(path => path.Contains(".imported-")));
                StringAssert.Contains("no contiene exámenes nuevos", error);
            }
            finally { Directory.Delete(directory, true); }
        }

        private static EducationCatalog CatalogWithPublishedExam() => new EducationCatalog
        {
            subjects = new List<SubjectRecord>
            {
                new SubjectRecord
                {
                    id = "subject", name = "Asignatura inicial", exams = new List<ExamRecord>
                    {
                        new ExamRecord
                        {
                            id = "exam", subjectId = "subject", title = "Examen inicial",
                            status = ExamStatus.Published, questions = Questions(6)
                        }
                    }
                }
            }
        };

        private static EducationCatalog CatalogWithTwoInitialExams()
        {
            var catalog = new EducationCatalog();
            for (var index = 0; index < 2; index++)
                catalog.subjects.Add(new SubjectRecord
                {
                    id = $"initial-subject-{index}", name = $"Inicial {index}",
                    exams = new List<ExamRecord>
                    {
                        new ExamRecord
                        {
                            id = $"initial-exam-{index}", subjectId = $"initial-subject-{index}",
                            title = $"Inicial {index}", status = ExamStatus.Published, questions = Questions(6)
                        }
                    }
                });
            return catalog;
        }

        private static List<CatalogQuestion> Questions(int count)
        {
            var questions = new List<CatalogQuestion>();
            for (var i = 0; i < count; i++)
                questions.Add(new CatalogQuestion
                {
                    id = $"q{i}", prompt = $"Pregunta {i}",
                    answers = new[] { "A", "B", "C", "D" }, correctIndex = i % 4
                });
            return questions;
        }

        private static string StructuredExamText(int count, bool includeAnswers)
        {
            var builder = new StringBuilder();
            for (var index = 1; index <= count; index++)
            {
                builder.AppendLine($"{index}. Enunciado educativo {index}");
                builder.AppendLine("A. Opción uno");
                builder.AppendLine("B. Opción dos");
                builder.AppendLine("C. Opción tres");
                builder.AppendLine("D. Opción cuatro");
                if (includeAnswers) builder.AppendLine("Correcta: B");
            }
            return builder.ToString();
        }

        private static string NewTemporaryDirectory()
        {
            var path = Path.Combine(Path.GetTempPath(), "vrpa-m5-import-tests", System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(path);
            return path;
        }

        private static void WriteDocx(string path, string text)
        {
            using var archive = ZipFile.Open(path, ZipArchiveMode.Create);
            var entry = archive.CreateEntry("word/document.xml");
            using var writer = new StreamWriter(entry.Open());
            writer.Write("<?xml version=\"1.0\"?><w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:body>");
            foreach (var line in text.Replace("&", "&amp;").Replace("<", "&lt;").Split('\n'))
                writer.Write($"<w:p><w:r><w:t>{line}</w:t></w:r></w:p>");
            writer.Write("</w:body></w:document>");
        }

        private static void WriteMinimalPdf(string path, IEnumerable<string> lines)
        {
            var content = new StringBuilder("BT /F1 11 Tf 50 790 Td ");
            foreach (var line in lines)
            {
                var escaped = line.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
                content.Append($"({escaped}) Tj 0 -14 Td ");
            }
            content.Append("ET");
            var objects = new[]
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
                "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>",
                "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>",
                $"<< /Length {Encoding.ASCII.GetByteCount(content.ToString())} >>\nstream\n{content}\nendstream"
            };
            var pdf = new StringBuilder("%PDF-1.4\n");
            var offsets = new List<int> { 0 };
            for (var index = 0; index < objects.Length; index++)
            {
                offsets.Add(Encoding.ASCII.GetByteCount(pdf.ToString()));
                pdf.Append($"{index + 1} 0 obj\n{objects[index]}\nendobj\n");
            }
            var xref = Encoding.ASCII.GetByteCount(pdf.ToString());
            pdf.Append($"xref\n0 {objects.Length + 1}\n0000000000 65535 f \n");
            for (var index = 1; index < offsets.Count; index++) pdf.Append($"{offsets[index]:D10} 00000 n \n");
            pdf.Append($"trailer\n<< /Size {objects.Length + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n");
            File.WriteAllBytes(path, Encoding.ASCII.GetBytes(pdf.ToString()));
        }
    }
}
