using StudyHub.Models;

namespace StudyHub.Repositories;

public class ExamRepository() : JsonRepositoryBase<Exam>(FileName)
{
    private const string FileName = "exams.json";
}
