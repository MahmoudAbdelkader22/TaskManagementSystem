using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Entities;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Tests;

public class TaskRepositoryTests
{
    private static AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task AddAsync_ShouldPersistTask()
    {
        await using var context = CreateInMemoryContext();
        var repository = new TaskRepository(context);

        var task = new TaskItem
        {
            Title = "Write unit tests",
            Description = "Test all CRUD operations",
            IsCompleted = false
        };

        var created = await repository.AddAsync(task);

        Assert.True(created.Id > 0);
        Assert.Equal("Write unit tests", created.Title);
        Assert.Equal(1, await context.Tasks.CountAsync());
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnTask_WhenExists()
    {
        await using var context = CreateInMemoryContext();
        var repository = new TaskRepository(context);
        var added = await repository.AddAsync(new TaskItem { Title = "Task 1" });

        var fetched = await repository.GetByIdAsync(added.Id);

        Assert.NotNull(fetched);
        Assert.Equal("Task 1", fetched!.Title);
    }

    [Fact]
    public async Task GetAllAsync_ShouldFilterByIsCompleted_AndSortByDueDate()
    {
        await using var context = CreateInMemoryContext();
        var repository = new TaskRepository(context);

        await repository.AddAsync(new TaskItem
        {
            Title = "Later Task",
            IsCompleted = false,
            DueDate = new DateTime(2026, 12, 20)
        });
        await repository.AddAsync(new TaskItem
        {
            Title = "Earlier Task",
            IsCompleted = false,
            DueDate = new DateTime(2026, 12, 10)
        });
        await repository.AddAsync(new TaskItem
        {
            Title = "Completed Task",
            IsCompleted = true,
            DueDate = new DateTime(2026, 12, 5)
        });

        var pendingSorted = (await repository.GetAllAsync(isCompleted: false, sortByDueDate: true)).ToList();

        Assert.Equal(2, pendingSorted.Count);
        Assert.Equal("Earlier Task", pendingSorted[0].Title);
        Assert.Equal("Later Task", pendingSorted[1].Title);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyExistingTask()
    {
        await using var context = CreateInMemoryContext();
        var repository = new TaskRepository(context);
        var added = await repository.AddAsync(new TaskItem { Title = "Old Title", IsCompleted = false });

        var updated = await repository.UpdateAsync(new TaskItem
        {
            Id = added.Id,
            Title = "New Title",
            Description = "Updated",
            IsCompleted = true
        });

        Assert.NotNull(updated);
        Assert.Equal("New Title", updated!.Title);
        Assert.True(updated.IsCompleted);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveTask_WhenExists()
    {
        await using var context = CreateInMemoryContext();
        var repository = new TaskRepository(context);
        var added = await repository.AddAsync(new TaskItem { Title = "To Delete" });

        var deleted = await repository.DeleteAsync(added.Id);

        Assert.True(deleted);
        Assert.Null(await repository.GetByIdAsync(added.Id));
    }
}

