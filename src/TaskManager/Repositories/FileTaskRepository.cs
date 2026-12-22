using System.Text.Json;
using TaskManager.Models;

namespace TaskManager.Repositories;

/// <summary>
/// Реализация <see cref="ITaskRepository"/> для сохранения и загрузки задач из JSON-файла.
/// </summary>
public class FileTaskRepository : ITaskRepository
{
    private readonly string _filePath;

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="FileTaskRepository"/>.
    /// </summary>
    /// <param name="filePath">Путь к JSON-файлу для хранения задач.</param>
    public FileTaskRepository(string filePath)
    {
        _filePath = string.IsNullOrWhiteSpace(filePath) 
            ? throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath)) 
            : filePath;
    }

    /// <inheritdoc />
    public async Task AddAsync(TaskItem task)
    {
        ArgumentNullException.ThrowIfNull(task);
        var tasks = (await GetAllAsync()).ToList();
        task.Id = tasks.Any() ? tasks.Max(t => t.Id) + 1 : 1;
        tasks.Add(task);
        await File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true }));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        if (!File.Exists(_filePath)) return Enumerable.Empty<TaskItem>();
        var json = await File.ReadAllTextAsync(_filePath);
        return JsonSerializer.Deserialize<IEnumerable<TaskItem>>(json) ?? Enumerable.Empty<TaskItem>();
    }
}