using Moq;
using Wybod.TaskTest.Data.Models;
using Wybod.TaskTest.Data.Repositories;
using Wybod.TaskTest.Services;
using Xunit;

namespace Wybod.TaskTest.UnitTests;

public class TaskServiceTests
{
    [Fact]
    public void CreateTaskTest()
    {
        var taskRepository = new Mock<ITaskRepository>();
        var taskService = new TaskService(taskRepository.Object);

        taskRepository.Setup(tr => tr.Create(It.IsAny<TaskItem>()));
        
        taskService.CreateTask("Test", "Task description");
        
        taskRepository.Verify(tr => tr.Create(It.IsAny<TaskItem>()), Times.Once);
    }

	[Fact]
	public void GetTasks_ShouldReturnAllTasks()
	{
		var tasks = new List<TaskItem>
			{
				new() { Title = "Task 1" },
				new() { Title = "Task 2" }
			};

		var taskRepository = new Mock<ITaskRepository>();
		taskRepository.Setup(r => r.GetAll()).Returns(tasks);

		var taskService = new TaskService(taskRepository.Object);

		var result = taskService.GetTasks();

		Assert.Equal(2, result.Count());
		Assert.Contains(result, t => t.Title == "Task 1");
	}

	[Fact]
	public void CompleteTask_ShouldUpdateStatus_WhenTaskExists()
	{
		var taskId = Guid.NewGuid();
		var task = new TaskItem { Id = taskId, Title = "Test", IsCompleted = false };

		var taskRepository = new Mock<ITaskRepository>();
		taskRepository.Setup(r => r.GetById(taskId)).Returns(task);
		taskRepository.Setup(r => r.Update(taskId, It.IsAny<TaskItem>())).Returns(true);

		var taskService = new TaskService(taskRepository.Object);

		var result = taskService.CompleteTask(taskId);

		Assert.True(result);
		taskRepository.Verify(r => r.Update(taskId, It.Is<TaskItem>(t => t.IsCompleted)), Times.Once);
	}

	[Fact]
	public void DeleteTask_ShouldCallRepositoryDelete()
	{
		var taskId = Guid.NewGuid();
		var taskRepository = new Mock<ITaskRepository>();
		taskRepository.Setup(r => r.Delete(taskId)).Returns(true);

		var taskService = new TaskService(taskRepository.Object);

		var result = taskService.DeleteTask(taskId);

		Assert.True(result);
		taskRepository.Verify(r => r.Delete(taskId), Times.Once);
	}
}