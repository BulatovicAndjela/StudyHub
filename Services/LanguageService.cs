using StudyHub.Models;
using StudyHub.Repositories;

namespace StudyHub.Services;

public class LanguageService
{
    private readonly LanguageRepository _repository = new ();

    public Language CreateLanguage(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Language name cannot be empty.", nameof(name));

        if (DoesLanguageExist(name))
            throw new InvalidOperationException($"Language '{name}' already exists.");

        var language = new Language(-1, name);
        _repository.Add(language);
        return language;
    }

    private static bool DoesLanguageExist(string name)
    {
        var repository = new LanguageRepository();
        return repository.GetAll().Any(l => l.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    
}