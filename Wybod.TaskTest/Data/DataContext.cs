using System.Text.Json;
using Wybod.TaskTest.Data.Models;

namespace Wybod.TaskTest.Data;

public interface IDataContext
{
    List<TaskItem> Tasks { get; }
    void Save();
}

public class DataContext : IDataContext
{
    private readonly string _filePath = "tasks.json";
    public List<TaskItem> Tasks { get; private set; }

    public DataContext()
    {
        var json = File.ReadAllText(_filePath);
        Tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
    }

    public void Save()
    {
        Console.WriteLine("Save triggered");
        var json = JsonSerializer.Serialize(Tasks, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }
}