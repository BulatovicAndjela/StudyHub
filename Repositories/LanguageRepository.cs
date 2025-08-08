using System.DirectoryServices;
using System.IO;
using Newtonsoft.Json;
using StudyHub.Models;

namespace StudyHub.Repositories;

public class LanguageRepository() : JsonRepositoryBase<Language>(FileName)
{
    private const string FileName = "languages.json";
}