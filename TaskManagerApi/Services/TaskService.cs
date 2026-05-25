using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;

namespace TaskManagerApi.Services;

public class TaskService
{
    private readonly AppDbContext _db;
    private readonly ILogger<TaskService> _log;

    public TaskService(AppDbContext db, ILogger<TaskService> log)
    {
        _db = db;
        _log = log;
    }

    public async Task<PagedResult<TaskResponse>> GetTasksAsync(
        int userId, WorkStatus? statusFilter, int page, int pageSize)
    {
        var query = _db.Tasks
            .Where(t => t.UserId == userId)
            .AsQueryable();

        if (statusFilter.HasValue)
            query = query.Where(t => t.Status == statusFilter.Value);

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => MapToResponse(t))
            .ToListAsync();

        return new PagedResult<TaskResponse>
        {
            Items = items,
            Total = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<TaskResponse?> GetByIdAsync(int id, int userId)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        return task == null ? null : MapToResponse(task);
    }

    public async Task<TaskResponse> CreateAsync(CreateTaskRequest req, int userId)
    {
        var task = new TaskItem
        {
            Title = req.Title,
            Description = req.Description,
            Priority = req.Priority,
            DueDate = req.DueDate,
            UserId = userId
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        _log.LogInformation("Задача #{Id} создана пользователем {UserId}", task.Id, userId);
        return MapToResponse(task);
    }

    public async Task<(bool ok, TaskResponse? result)> UpdateAsync(
        int id, UpdateTaskRequest req, int userId)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null)
            return (false, null);

        if (req.Title != null) task.Title = req.Title;
        if (req.Description != null) task.Description = req.Description;
        if (req.Status.HasValue) task.Status = req.Status.Value;
        if (req.Priority.HasValue) task.Priority = req.Priority.Value;
        if (req.DueDate.HasValue) task.DueDate = req.DueDate;

        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return (true, MapToResponse(task));
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null)
            return false;

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();

        _log.LogInformation("Задача #{Id} удалена", id);
        return true;
    }

    private static TaskResponse MapToResponse(TaskItem t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status.ToString(),
        Priority = t.Priority.ToString(),
        DueDate = t.DueDate,
        CreatedAt = t.CreatedAt,
        UpdatedAt = t.UpdatedAt
    };
}
