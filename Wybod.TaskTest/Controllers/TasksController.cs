using Wybod.TaskTest.Data.Models;
using Wybod.TaskTest.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly TaskService _service;

    public TasksController(TaskService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<IEnumerable<TaskItem>> GetTasks()
    {   
        var all_tasks = _service.GetAllTasks();
        return Ok(all_tasks);
    }
      

    [HttpGet("{id:guid}")]
    public ActionResult<TaskItem> GetTask(Guid id)
    {
        var task = _service.GetTaskById(id);
        if (task == null) return NotFound("Task not found.");
        return Ok(task);
    }

    [HttpPost]
    public ActionResult<TaskItem> Create(TaskItem task)
    {
        try
        {
            var created = _service.CreateTask(task);
            return CreatedAtAction(nameof(GetTask), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, TaskItem task)
    {
        var updated = _service.UpdateTask(id, task);
        if (!updated) return NotFound("Task not found.");
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var deleted = _service.DeleteTask(id);
        if (!deleted) return NotFound("Task not found.");
        return Ok(deleted);
    }
}
