using Newtonsoft.Json;
using StudyHub.Models;
using StudyHub.Repositories;

namespace StudyHub.JsonConverters;

public class LanguageListConverter : JsonConverter<List<Language>>
{
    public override void WriteJson(JsonWriter writer, List<Language>? value, JsonSerializer serializer)
    {
        // Write list of Language IDs
        writer.WriteStartArray();
        if (value != null)
            foreach (var language in value)
            {
                writer.WriteValue(language.Id);
            }

        writer.WriteEndArray();
    }

    public override List<Language> ReadJson(JsonReader reader, Type objectType, List<Language>? existingValue,
        bool hasExistingValue, JsonSerializer serializer)
    {
        var languages = new List<Language>();
        var repo = new LanguageRepository();

        if (reader.TokenType != JsonToken.StartArray) return languages;
        while (reader.Read())
        {
            if (reader.TokenType == JsonToken.EndArray)
                break;

            if (reader.TokenType != JsonToken.Integer) continue;
            var id = Convert.ToInt32(reader.Value);
            var lang = repo.GetById(id);
            if (lang != null) languages.Add(lang);
        }

        return languages;
    }
}