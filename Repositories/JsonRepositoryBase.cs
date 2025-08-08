using System.IO;
using Newtonsoft.Json;
using StudyHub.Interfaces;

namespace StudyHub.Repositories;

public class JsonRepositoryBase<T>(string fileName) where T : IIdentity
{
    private const string RootDirectory = "../../../Data";
    private string FilePath => Path.Combine(RootDirectory, fileName);

    public List<T> GetAll()
    {
        if (!File.Exists(FilePath)) return new List<T>();

        var json = File.ReadAllText(FilePath);
        return JsonConvert.DeserializeObject<List<T>>(json) ?? new List<T>();
    }

    public void Save(List<T> items)
    {
        var json = JsonConvert.SerializeObject(items, Formatting.Indented);
        File.WriteAllText(FilePath, json);
    }

    public virtual void Add(T item)
    {
        item.Id = GenerateId(GetAll());
        var items = GetAll();
        if (GetById(item.Id) != null) return;
        items.Add(item);
        Save(items);
    }


    public void Update(T item)
    {
        Delete(item.Id);
        Add(item);
    }

    public void Delete(int id)
    {
        var items = GetAll();
        var itemToRemove = items.FirstOrDefault(i => i.Id == id);
        if (itemToRemove == null) return;
        items.Remove(itemToRemove);
        Save(items);
    }

    public T? GetById(int id)
    {
        var items = GetAll();
        return items.FirstOrDefault(i => i.Id == id);
    }

    private static int GenerateId(IReadOnlyCollection<T> items)
    {
        if (items.Count == 0) return 1;
        return items.Max(i => i.Id) + 1;
    }

}