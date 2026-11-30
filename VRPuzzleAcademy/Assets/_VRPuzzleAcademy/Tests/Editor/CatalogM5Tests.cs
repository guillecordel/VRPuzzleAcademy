using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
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
    }
}
