using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;
using TaskManagerApi.Services;

namespace TaskManagerApi.Controllers;

[ApiController]
[Route("tasks")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly TaskService _tasks;
    private readonly CommentService _comments;

    public TasksController(TaskService tasks, CommentService comments)
    {
        _tasks = tasks;
        _comments = comments;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] WorkStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var uid = UserHelper.GetUserId(User);
        var result = await _tasks.GetTasksAsync(uid, status, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var uid = UserHelper.GetUserId(User);
        var task = await _tasks.GetByIdAsync(id, uid);

        if (task == null)
            return NotFound(new { error = "Задача не найдена" });

        return Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest req)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var uid = UserHelper.GetUserId(User);
        var task = await _tasks.CreateAsync(req, uid);

        return CreatedAtAction(nameof(GetOne), new { id = task.Id }, task);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskRequest req)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var uid = UserHelper.GetUserId(User);
        var (ok, result) = await _tasks.UpdateAsync(id, req, uid);

        if (!ok)
            return NotFound(new { error = "Задача не найдена" });

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var uid = UserHelper.GetUserId(User);
        var deleted = await _tasks.DeleteAsync(id, uid);

        if (!deleted)
            return NotFound(new { error = "Задача не найдена" });

        return NoContent();
    }

    [HttpPost("{id}/comments")]
    public async Task<IActionResult> AddComment(int id, [FromBody] AddCommentRequest req)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var uid = UserHelper.GetUserId(User);
        var (ok, msg, comment) = await _comments.AddCommentAsync(id, req, uid);

        if (!ok)
            return NotFound(new { error = msg });

        return Ok(comment);
    }

    [HttpGet("{id}/comments")]
    public async Task<IActionResult> GetComments(int id)
    {
        var uid = UserHelper.GetUserId(User);
        var (ok, comments) = await _comments.GetCommentsAsync(id, uid);

        if (!ok)
            return NotFound(new { error = "Задача не найдена" });

        return Ok(comments);
    }
}
