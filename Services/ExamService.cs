using StudyHub.Enums;
using StudyHub.Models;
using StudyHub.Repositories;

namespace StudyHub.Services;

public class ExamService
{
    private readonly ExamRepository _examRepository = new();

    public Exam CreateExam(Language language, LanguageLevel languageLevel, int capacity, DateTime date,
        Professor professor)
    {
        var exam = new Exam(0, professor, language, date, languageLevel, capacity);

        if (!IsDateTimeFree(date, language, professor))
            throw new InvalidOperationException("The selected date and language are already booked for an exam.");

        _examRepository.Add(exam);

        return exam;
    }

    private bool IsDateTimeFree(DateTime newExamDate, Language language, Professor professor)
    {
        var exams = _examRepository.GetExamsByProfessorId(professor.Id);

        var examDuration = TimeSpan.FromHours(4);

        return !exams.Any(e =>
            e.Language.Equals(language) &&
            DoTimesOverlap(e.Date, newExamDate, examDuration)
        );
    }

    private static bool DoTimesOverlap(DateTime existingStart, DateTime newStart, TimeSpan duration)
    {
        var existingEnd = existingStart.Add(duration);
        var newEnd = newStart.Add(duration);

        return existingStart < newEnd && newStart < existingEnd;
    }

    private static bool IsLessThanTwoWeeksAway(DateTime examDate)
    {
        return examDate > DateTime.Now && (examDate - DateTime.Now).TotalDays < 14;
    }


    public Exam UpdateExam(Exam modifiedExam)
    {
        if (!IsLessThanTwoWeeksAway(modifiedExam.Date))
            throw new InvalidOperationException("Exams can only be changed if they are more than two weeks away.");

        if (!IsDateTimeFree(modifiedExam.Date, modifiedExam.Language, modifiedExam.Professor))
            throw new InvalidOperationException("The selected date and language are already booked for an exam.");

        _examRepository.Update(modifiedExam);

        return modifiedExam;
    }

    public void DeleteExamsByProfessorId(int professorId)
    {
        _examRepository.DeleteExamsByProfessorId(professorId);
    }

    public List<Exam> GetExamsByProfessorId(int professorId)
    {
        return _examRepository.GetExamsByProfessorId(professorId);
    }

    public void Delete(Exam exam)
    {
        _examRepository.Delete(exam.Id);
    }
}