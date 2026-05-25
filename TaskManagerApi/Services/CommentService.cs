using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;

namespace TaskManagerApi.Services;

public class CommentService
{
    private readonly AppDbContext _db;

    public CommentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(bool ok, string msg, CommentResponse? result)> AddCommentAsync(
        int taskId, AddCommentRequest req, int userId)
    {
        var taskExists = await _db.Tasks
            .AnyAsync(t => t.Id == taskId && t.UserId == userId);

        if (!taskExists)
            return (false, "Задача не найдена", null);

        var comment = new Comment
        {
            Text = req.Text,
            TaskId = taskId,
            UserId = userId
        };

        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();

        return (true, "OK", new CommentResponse
        {
            Id = comment.Id,
            Text = comment.Text,
            CreatedAt = comment.CreatedAt,
            UserId = comment.UserId
        });
    }

    public async Task<(bool ok, List<CommentResponse> comments)> GetCommentsAsync(
        int taskId, int userId)
    {
        var taskExists = await _db.Tasks
            .AnyAsync(t => t.Id == taskId && t.UserId == userId);

        if (!taskExists)
            return (false, new());

        var comments = await _db.Comments
            .Where(c => c.TaskId == taskId)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new CommentResponse
            {
                Id = c.Id,
                Text = c.Text,
                CreatedAt = c.CreatedAt,
                UserId = c.UserId
            })
            .ToListAsync();

        return (true, comments);
    }
}
