using Domain.Entities;

namespace Application.Tasks.Services;

public interface ITaskService
{
    Task<(IEnumerable<TaskItem> Items, int TotalCount)> GetTasksAsync(int pageNumber, int pageSize);
    Task<TaskItem?> GetTaskByIdAsync(int id);
    Task<TaskItem> CreateTaskAsync(TaskItem task);
    Task<bool> UpdateTaskAsync(TaskItem task);
    Task<bool> DeleteTaskAsync(int id);
}
