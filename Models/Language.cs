using StudyHub.Interfaces;

namespace StudyHub.Models;

public class Language(int id, string name) : IIdentity
{
    public string Name { get; set; } = name;
    public int Id { get; set; } = id;

    public override bool Equals(object? obj)
    {
        return obj is Language language && (Id == language.Id || Name == language.Name);
    }

    public override string ToString()
    {
        return name;
    }
}