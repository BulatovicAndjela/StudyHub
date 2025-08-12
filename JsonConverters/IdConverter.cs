using Newtonsoft.Json;
using StudyHub.Interfaces;
using StudyHub.Repositories;

namespace StudyHub.JsonConverters;

public class IdConverter<T, R> : JsonConverter<T>
    where T : IIdentity
    where R : JsonRepositoryBase<T>
{
    public override void WriteJson(JsonWriter writer, T? value, JsonSerializer serializer)
    {
        writer.WriteValue(value?.Id);
    }

    public override T? ReadJson(JsonReader reader, Type objectType, T? existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        var id = Convert.ToInt32(reader.Value);
        var repository = (R)Activator.CreateInstance(typeof(R))!;
        return repository.GetById(id);
    }
}