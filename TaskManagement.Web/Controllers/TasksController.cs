using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;
using TaskManagement.Web.DTOs;

namespace TaskManagement.Web.Controllers;

public class TasksController : Controller
{
    private readonly ITaskRepository _taskRepository;

    public TasksController(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IActionResult> Index(bool? isCompleted = null, bool sortByDueDate = false)
    {
        ViewBag.IsCompleted = isCompleted;
        ViewBag.SortByDueDate = sortByDueDate;
        var tasks = await _taskRepository.GetAllAsync(isCompleted, sortByDueDate);
        return View(tasks);
    }

    public async Task<IActionResult> Details(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null) return NotFound();
        return View(task);
    }

    public IActionResult Create()
    {
        return View(new CreateTaskDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTaskDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            IsCompleted = dto.IsCompleted,
            DueDate = dto.DueDate
        };

        await _taskRepository.AddAsync(task);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null) return NotFound();

        var dto = new UpdateTaskDto
        {
            Title = task.Title,
            Description = task.Description,
            IsCompleted = task.IsCompleted,
            DueDate = task.DueDate
        };
        ViewBag.TaskId = id;
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateTaskDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.TaskId = id;
            return View(dto);
        }

        var updated = await _taskRepository.UpdateAsync(new TaskItem
        {
            Id = id,
            Title = dto.Title,
            Description = dto.Description,
            IsCompleted = dto.IsCompleted,
            DueDate = dto.DueDate
        });

        if (updated is null) return NotFound();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null) return NotFound();
        return View(task);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _taskRepository.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
