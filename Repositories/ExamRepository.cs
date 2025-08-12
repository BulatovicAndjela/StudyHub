using StudyHub.Models;

namespace StudyHub.Repositories;

public class ExamRepository() : JsonRepositoryBase<Exam>(FileName)
{
    private const string FileName = "exams.json";

    public List<Exam> GetExamsByProfessorId(int professorId)
    {
        return GetAll().Where(exam => exam.Professor.Id == professorId).ToList();
    }

    public void DeleteExamsByProfessorId(int professorId)
    {
        var examsToDelete = GetExamsByProfessorId(professorId);
        foreach (var exam in examsToDelete)
        {
            Delete(exam.Id);
        }
    }
}
