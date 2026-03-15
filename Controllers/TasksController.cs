using Microsoft.AspNetCore.Mvc;
using TaskTrackerAPI.Models;
using TaskTrackerAPI.Repositories;

namespace TaskTrackerAPI.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _repository;

    public TasksController(ITaskRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult GetTasks()
    {
        return Ok(_repository.GetAll());
    }

    [HttpPost("bug")]
    public IActionResult CreateBug(string title, int severity)
    {
        var task = new BugReportTask(title, severity);
        _repository.Add(task);

        return Ok(task);
    }

    [HttpPut("{id}/complete")]
    public IActionResult CompleteTask(Guid id)
    {
        var task = _repository.GetById(id);

        if (task == null)
            return NotFound();

        task.CompleteTask();

        return Ok(task);
    }
}