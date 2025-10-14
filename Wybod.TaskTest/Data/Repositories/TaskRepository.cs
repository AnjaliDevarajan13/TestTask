using Wybod.TaskTest.Data.Models;

namespace Wybod.TaskTest.Data.Repositories;

public interface ITaskRepository
{
    IEnumerable<TaskItem> GetAll();
    TaskItem? GetById(Guid id);
    TaskItem Create(TaskItem task);
    bool Update(Guid id, TaskItem task);
    bool Delete(Guid id);
}

public class TaskRepository : ITaskRepository
{
    private readonly IDataContext _dataContext;

    public TaskRepository(IDataContext dataContext)
    {
        _dataContext = dataContext;
    }
    public IEnumerable<TaskItem> GetAll()
    {
        return _dataContext.Tasks;
    }

    public TaskItem? GetById(Guid Id)
    {
        return _dataContext.Tasks.FirstOrDefault(t => t.Id == Id);
    }


    public TaskItem Create(TaskItem task)
    {
        _dataContext.Tasks.Add(task);
        _dataContext.Save();
        return task;
    }

    public bool Update(Guid Id, TaskItem task)
    {
        var existing = _dataContext.Tasks.FirstOrDefault(t => t.Id == Id);
        if (existing == null)
            return false;

        existing.Title = task.Title;
        existing.Description = task.Description;
        existing.IsCompleted = task.IsCompleted;
        existing.Priority = task.Priority;
        existing.CompletedAt = task.CompletedAt;

        _dataContext.Save();

        return true;
    }

    public bool Delete(Guid Id)
    {
        var existing = _dataContext.Tasks.FirstOrDefault(t => t.Id == Id);
        if (existing == null)
            return false;

        _dataContext.Tasks.Remove(existing);
        _dataContext.Save();
        return true;

    }
}