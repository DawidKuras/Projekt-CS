using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class Repository<T> where T : BaseEntity
{
    private string fileName;

    public Repository(string fileName)
    {
        this.fileName = fileName;
    }

    public List<T> GetAll()
    {
        if (File.Exists(fileName))
        {
            var json = File.ReadAllText(fileName);
            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
        return new List<T>();
    }

    public void Add(T entity)
    {
        var entities = GetAll();
        entity.Id = entities.Count + 1;
        entities.Add(entity);
        Save(entities);
    }

    public void Update(T entity)
    {
        var entities = GetAll();
        var index = entities.FindIndex(e => e.Id == entity.Id);
        if (index >= 0)
        {
            entities[index] = entity;
            Save(entities);
        }
    }

    public void Delete(int id)
    {
        var entities = GetAll();
        var entityToRemove = entities.FirstOrDefault(e => e.Id == id);
        if (entityToRemove != null)
        {
            entities.Remove(entityToRemove);
            Save(entities);
        }
    }

    private void Save(List<T> entities)
    {
        var json = JsonSerializer.Serialize(entities);
        File.WriteAllText(fileName, json);
    }
}
