using Newtonsoft.Json;
using StudyHub.Enums;
using StudyHub.JsonConverters;

namespace StudyHub.Models;

public class Professor(
    int id,
    string name,
    string lastName,
    bool isMale,
    DateTime dateOfBirth,
    string phoneNumber,
    string email,
    string password,
    List<Language> languages,
    DateTime hiringDate
    ) : User(id, name, lastName, isMale, dateOfBirth, phoneNumber, email, password, UserRole.Professor)
{
    [JsonConverter(typeof(LanguageListConverter))]
    public List<Language> Languages { get; set; } = languages;
    public DateTime HiringDate { get; set; } = hiringDate;
}