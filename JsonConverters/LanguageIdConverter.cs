using Newtonsoft.Json;
using StudyHub.Models;
using StudyHub.Repositories;

namespace StudyHub.JsonConverters;

public class LanguageIdConverter : JsonConverter<Language?>
{
    public override void WriteJson(JsonWriter writer, Language? value, JsonSerializer serializer)
    {
        writer.WriteValue(value?.Id);
    }

    public override Language? ReadJson(JsonReader reader, Type objectType, Language? existingValue,
        bool hasExistingValue, JsonSerializer serializer)
    {
        var id = Convert.ToInt32(reader.Value);
        return new LanguageRepository().GetById(id);
    }
}