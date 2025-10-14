using Wybod.TaskTest.Data.Models;
using Wybod.TaskTest.Data.Repositories;

namespace Wybod.TaskTest.Services
{
    public class TaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<TaskItem> GetAllTasks()
        {
            return _repository.GetAll();
        }

        public TaskItem? GetTaskById(Guid id)
        {
            return _repository.GetById(id);
        } 
        public TaskItem CreateTask(TaskItem task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));
            if (string.IsNullOrWhiteSpace(task.Title))
                throw new ArgumentException("Task title can't be null or empty");

            task.Id = Guid.NewGuid();
            task.IsCompleted = false;
            task.CreatedAt = DateTime.UtcNow;
            return _repository.Create(task);
        }

        public bool UpdateTask(Guid id, TaskItem task)
        {
            ArgumentNullException.ThrowIfNull(task);
            if (id == Guid.Empty)
                throw new ArgumentException("Task id can't be empty.");

            var existing = _repository.GetById(id);
            if (existing == null) return false;

            // business logic
            if (task.IsCompleted && existing.CompletedAt == null)
                existing.CompletedAt = DateTime.UtcNow;
            else if (!task.IsCompleted)
                existing.CompletedAt = null;

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.IsCompleted = task.IsCompleted;
            existing.Priority = task.Priority;

            return _repository.Update(id, existing);
        }

        public bool DeleteTask(Guid id)
        {
            if (id == Guid.Empty) throw new ArgumentException("Task id can't be empty.");
            return _repository.Delete(id);
        }
    }
}
