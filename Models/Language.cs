using StudyHub.Interfaces;

namespace StudyHub.Models;

public class Language(int id, string name) : IIdentity
{
    public int Id { get; set; } = id;
    public string Name { get; set; } = name;

    public override bool Equals(object? obj)
    {
        return obj is Language language && (Id == language.Id || Name == language.Name);
    }
}