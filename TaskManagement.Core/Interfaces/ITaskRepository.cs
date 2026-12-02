using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

/// <summary>
/// Defines the repository contract for CRUD operations on TaskItem entities.
/// </summary>
public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync(bool? isCompleted = null, bool sortByDueDate = false);
    Task<TaskItem?> GetByIdAsync(int id);
    Task<TaskItem> AddAsync(TaskItem task);
    Task<TaskItem?> UpdateAsync(TaskItem task);
    Task<bool> DeleteAsync(int id);
}

