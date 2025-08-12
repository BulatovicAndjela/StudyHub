using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using StudyHub.Enums;
using StudyHub.Interfaces;
using StudyHub.JsonConverters;
using StudyHub.Repositories;

namespace StudyHub.Models;

public class Exam(int id, Professor professor, Language language, DateTime date, LanguageLevel level, int capacity) : IIdentity
{
    public int Id { get; set; } = id;
    [JsonConverter(typeof(IdConverter<Professor, UserRepository<Professor>>))]
    public Professor Professor { get; set; } = professor;

    [JsonConverter(typeof(LanguageIdConverter))]
    public Language Language { get; set; } = language;

    public DateTime Date { get; set; } = date;

    [JsonConverter(typeof(StringEnumConverter))]
    public LanguageLevel Level { get; set; } = level;

    public int Capacity { get; set; } = capacity;

    public override bool Equals(object? obj)
    {
        return obj is Exam exam && Id == exam.Id;
    }

}