using Microsoft.AspNetCore.Mvc;
using Wybod.TaskTest.Data.Models;
using Wybod.TaskTest.Data.Repositories;

namespace Wybod.TaskTest.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _repository;

    public TasksController(ITaskRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public ActionResult<IEnumerable<TaskItem>> GetTasks()
    {
        return Ok(_repository.GetAll());
    }

    // GET api/tasks/{id}
    [HttpGet("{id:guid}")]
    public ActionResult<TaskItem> GetTask(Guid id)
    {
        var task = _repository.GetById(id);
        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    //POST api/tasks
    [HttpPost]
    public ActionResult<TaskItem> CreateTask(TaskItem task)
    {
		if (task == null)
		return BadRequest();

		_repository.Create(task);

		// Matches test expectation
		return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
	}

	[HttpPut("{id:guid}")]
    public IActionResult UpdateTask(Guid id, TaskItem task)
    {
        var updateTask = _repository.GetById(id);
        if (updateTask == null)
        {
            return NotFound();
        }

        updateTask.Title = task.Title;
        updateTask.Description = task.Description;
        updateTask.IsCompleted = task.IsCompleted;

        if (task.IsCompleted == true)
        {
            updateTask.CompletedAt = DateTime.Now;
        }

        var updated = _repository.Update(id, updateTask);
        if(!updated)
        {
            return StatusCode(500, "Failed to update task.");
        }

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public IActionResult DeleteTask(Guid id)
    {
        var task = _repository.GetById(id);
        if (task == null)
        {
            return NotFound();
        }

        _repository.Delete(id);
        return NoContent();
    }
}
