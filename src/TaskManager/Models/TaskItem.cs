namespace TaskManager.Models;

/// <summary>
/// Представляет задачу в системе управления задачами.
/// </summary>
public class TaskItem
{
    /// <summary>
    /// Получает или задает уникальный идентификатор задачи.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Получает или задает заголовок задачи.
    /// </summary>
    /// <value>Строка длиной от 1 до 200 символов. Не может быть <c>null</c>.</value>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Получает или задает флаг выполнения задачи.
    /// </summary>
    public bool IsCompleted { get; set; }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TaskItem"/> с указанным заголовком.
    /// </summary>
    /// <param name="title">Заголовок задачи длиной от 1 до 200 символов.</param>
    /// <exception cref="ArgumentNullException">Если <paramref name="title"/> равен <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Если <paramref name="title"/> пустой или > 200 символов.</exception>
    public TaskItem(string title)
    {
        Title = title ?? throw new ArgumentNullException(nameof(title));
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Заголовок не может быть пустым.", nameof(title));
        if (title.Length > 200)
            throw new ArgumentException("Заголовок не может превышать 200 символов.", nameof(title));
    }
}