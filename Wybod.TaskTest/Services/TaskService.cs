using Wybod.TaskTest.Data.Models;
using Wybod.TaskTest.Data.Repositories;

namespace Wybod.TaskTest.Services;

public class TaskService
{
	private readonly ITaskRepository _taskRepository;

	public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public void CreateTask(string title, string description)
    {
		var task = new TaskItem
		{
			Title = title,
			Description = description 
		};

		_taskRepository.Create(task);
    }

	public IEnumerable<TaskItem> GetTasks()
	{
		return _taskRepository.GetAll();
	}

	public bool CompleteTask(Guid taskId)
	{
		var task = _taskRepository.GetById(taskId);
		if (task == null) return false;

		task.IsCompleted = true;
		return _taskRepository.Update(taskId, task);
	}

	public bool DeleteTask(Guid taskId)
	{
		return _taskRepository.Delete(taskId);
	}
}