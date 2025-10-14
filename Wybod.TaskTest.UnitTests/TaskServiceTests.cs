using Moq;
using Wybod.TaskTest.Data.Models;
using Wybod.TaskTest.Data.Repositories;
using Wybod.TaskTest.Services;
using Xunit;

namespace Wybod.TaskTest.UnitTests
{
    public class TaskServiceTests
    {

        private readonly Mock<ITaskRepository> _repositoryMock;
        private readonly TaskService _service;

        public TaskServiceTests()
        {
            _repositoryMock = new Mock<ITaskRepository>();
            _service = new TaskService(_repositoryMock.Object);
        }

        [Fact]
        public void GetAllTasks_ReturnsTasks()
        {
            
            var tasks = new List<TaskItem>
            {
                new TaskItem { Id = Guid.NewGuid(), Title = "Task 1" },
                new TaskItem { Id = Guid.NewGuid(), Title = "Task 2" }
            };
            _repositoryMock.Setup(r => r.GetAll()).Returns(tasks);

             
            var result = _service.GetAllTasks();

             
            Assert.Equal(2, ((List<TaskItem>)result).Count);
        }

        [Fact]
        public void GetTaskById_ReturnsTask()
        {
            var taskId = Guid.NewGuid();
            var task = new TaskItem { Id = taskId, Title = "Task" };
            _repositoryMock.Setup(r => r.GetById(taskId)).Returns(task);

            var result = _service.GetTaskById(taskId);

            Assert.NotNull(result);
            Assert.Equal(taskId, result.Id);
        }

        [Fact]
        public void CreateTask_ValidTask_CreatesTask()
        {
            var task = new TaskItem { Title = "New Task", Description = "Description" };
            _repositoryMock.Setup(r => r.Create(It.IsAny<TaskItem>()))
                .Returns((TaskItem t) => t);

            var result = _service.CreateTask(task);

            _repositoryMock.Verify(r => r.Create(It.IsAny<TaskItem>()), Times.Once);
            Assert.Equal("New Task", result.Title);
            Assert.False(result.IsCompleted);
            Assert.NotEqual(default, result.Id);
            Assert.NotEqual(default, result.CreatedAt);
        }

        [Fact]
        public void CreateTask_NullTask_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => _service.CreateTask(null!));
        }

        [Fact]
        public void CreateTask_EmptyTitle_ThrowsArgumentException()
        {
            var task = new TaskItem { Title = "" };
            Assert.Throws<ArgumentException>(() => _service.CreateTask(task));
        }

        [Fact]
        public void UpdateTask_TaskExists_ReturnsTrue()
        {
            var id = Guid.NewGuid();
            var existingTask = new TaskItem { Id = id, Title = "Old", IsCompleted = false };
            var updatedTask = new TaskItem { Title = "Updated", IsCompleted = true };

            _repositoryMock.Setup(r => r.GetById(id)).Returns(existingTask);
            _repositoryMock.Setup(r => r.Update(id, It.IsAny<TaskItem>())).Returns(true);

            var result = _service.UpdateTask(id, updatedTask);

            Assert.True(result);
            _repositoryMock.Verify(r => r.Update(id, It.IsAny<TaskItem>()), Times.Once);
        }

        [Fact]
        public void UpdateTask_TaskDoesNotExist_ReturnsFalse()
        {
            var id = Guid.NewGuid();
            var task = new TaskItem { Title = "Test" };
            _repositoryMock.Setup(r => r.GetById(id)).Returns((TaskItem)null);

            var result = _service.UpdateTask(id, task);

            Assert.False(result);
        }

        [Fact]
        public void UpdateTask_NullTask_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => _service.UpdateTask(Guid.NewGuid(), null!));
        }

        [Fact]
        public void DeleteTask_ValidId_ReturnsTrue()
        {
            var id = Guid.NewGuid();
            _repositoryMock.Setup(r => r.Delete(id)).Returns(true);

            var result = _service.DeleteTask(id);

            Assert.True(result);
            _repositoryMock.Verify(r => r.Delete(id), Times.Once);
        }

        [Fact]
        public void DeleteTask_EmptyGuid_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _service.DeleteTask(Guid.Empty));
        }

        [Fact]
        public void DeleteTask_TaskDoesNotExist_ReturnsFalse()
        {
            var id = Guid.NewGuid();
            _repositoryMock.Setup(r => r.Delete(id)).Returns(false);

            var result = _service.DeleteTask(id);

            Assert.False(result);
        }



    }
}
 