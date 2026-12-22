using TaskManager.Models;
using TaskManager.Repositories;

namespace TaskManager.Services;

/// <summary>
/// Предоставляет бизнес-логику для управления задачами, координируя работу с репозиторием.
/// </summary>
public class TaskService
{
    private readonly ITaskRepository _repository;

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TaskService"/>.
    /// </summary>
    /// <param name="repository">Реализация репозитория задач.</param>
    public TaskService(ITaskRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Создает и асинхронно добавляет новую задачу в систему.
    /// </summary>
    /// <param name="title">Заголовок новой задачи (от 1 до 200 символов).</param>
    /// <returns>Созданная и сохраненная задача с присвоенным ID.</returns>
    /// <example>
    /// <code>
    /// var service = new TaskService(new FileTaskRepository("tasks.json"));
    /// var task = await service.CreateTaskAsync("Купить молоко");
    /// </code>
    /// </example>
    public async Task<TaskItem> CreateTaskAsync(string title)
    {
        var task = new TaskItem(title);
        await _repository.AddAsync(task);
        return task;
    }

    /// <summary>
    /// Асинхронно получает список всех задач из системы.
    /// </summary>
    public async Task<IEnumerable<TaskItem>> GetAllTasksAsync() => await _repository.GetAllAsync();
}