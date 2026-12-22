using TaskManager.Models;

namespace TaskManager.Repositories;

/// <summary>
/// Определяет контракт для репозитория задач, обеспечивая абстракцию источника данных.
/// </summary>
/// <remarks>
/// Использование интерфейса позволяет легко подменять реализацию хранилища 
/// (например, с JSON-файла на базу данных) без изменения бизнес-логики (принцип DIP).
/// </remarks>
public interface ITaskRepository
{
    /// <summary>
    /// Асинхронно добавляет новую задачу в хранилище.
    /// </summary>
    /// <param name="task">Добавляемая задача. Не может быть <c>null</c>.</param>
    Task AddAsync(TaskItem task);

    /// <summary>
    /// Асинхронно получает все задачи из хранилища.
    /// </summary>
    /// <returns>Перечисление всех задач. Возвращает пустую коллекцию, если задач нет.</returns>
    Task<IEnumerable<TaskItem>> GetAllAsync();
}