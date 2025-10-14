using System;
using Microsoft.AspNetCore.Http.HttpResults;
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

    public TaskItem? GetById(Guid id)
    {
		return _dataContext.Tasks.FirstOrDefault(t => t.Id == id);
    }

    public TaskItem Create(TaskItem task)
    {
        var NewTask = task;
        
        // For clarity of field matching.
        NewTask.Id = Guid.NewGuid();
        NewTask.Title = task.Title;
        NewTask.Description = task.Description;
        NewTask.IsCompleted = task.IsCompleted;
        NewTask.CreatedAt = DateTime.UtcNow;
        NewTask.CompletedAt = task.CompletedAt;

        _dataContext.Tasks.Add(NewTask);
        return task;

    }

    public bool Update(Guid  id, TaskItem task)
    {
        var updateTask = _dataContext.Tasks.FirstOrDefault(t => t.Id == id);
        if (updateTask == null)
            return false;

        updateTask.Title = task.Title;
        updateTask.Description = task.Description;
        updateTask.IsCompleted = task.IsCompleted;

        //Only update CompletedAt if IsCompleted is marked true.
        if(task.IsCompleted == true)
            updateTask.CompletedAt = DateTime.UtcNow;

        return true;
	}

    public bool Delete(Guid id)
    {
        var task = _dataContext.Tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
            return false;

        _dataContext.Tasks.Remove(task);
        return true;
    }
}