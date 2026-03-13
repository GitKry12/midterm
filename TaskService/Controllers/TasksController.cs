using Microsoft.AspNetCore.Mvc;
using TaskService.Dtos;
using TaskService.Models;
using TaskService.Repositories;

namespace TaskService.Controllers;

[ApiController]
[Route("api/tasks")]
public sealed class TasksController : ControllerBase
{
    private readonly ITaskRepository _repository;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskRepository repository, ILogger<TasksController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<IEnumerable<BaseTask>> GetAll()
    {
        return Ok(_repository.GetAll());
    }

    [HttpPost("bug")]
    public ActionResult<BugReportTask> CreateBug([FromBody] CreateBugReportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest("Title is required.");
        }

        var bug = new BugReportTask(request.Title, request.SeverityLevel);
        _repository.Add(bug);

        return CreatedAtAction(nameof(GetAll), new { id = bug.Id }, bug);
    }

    [HttpPut("{id:guid}/complete")]
    public ActionResult<BaseTask> CompleteTask(Guid id)
    {
        var task = _repository.GetById(id);
        if (task is null)
        {
            return NotFound();
        }

        BaseTask.TaskCompletedHandler? handler = completedTask =>
            _logger.LogInformation("Task {TaskId} completed at {CompletedAt}", completedTask.Id, DateTime.UtcNow);

        task.OnTaskCompleted += handler;
        task.CompleteTask();
        task.OnTaskCompleted -= handler;

        return Ok(task);
    }
}
