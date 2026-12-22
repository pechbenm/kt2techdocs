# Консольный менеджер задач

Учебный проект на C# 14 / .NET 10 в соответствии с техническим заданием ТЗ.ПО.001-2026 (ГОСТ 19.201-78).

## Возможности

- Создание задачи (заголовок, описание, срок выполнения)
- Просмотр списка задач с фильтрацией (все / активные / завершённые)
- Завершение задачи
- Удаление задачи с подтверждением
- Автоматическое сохранение и загрузка данных в `tasks.json`

## Требования

- .NET 10 Runtime или SDK
- ОС: Windows 10+, Ubuntu 22.04+, macOS 12+

## Запуск

```bash
dotnet run --project TaskManager
```

или

```bash
cd TaskManager
dotnet run
```

## Структура проекта

```
TaskManager/
├── Models/
│   └── TaskItem.cs          # Модель задачи
├── Interfaces/
│   └── ITaskRepository.cs   # Контракт хранилища
├── Services/
│   ├── JsonTaskRepository.cs # Реализация JSON-хранилища
│   └── TaskService.cs        # Бизнес-логика
├── Program.cs                # Точка входа и консольное меню
├── Diagrams/
│   ├── class-diagram.mmd
│   └── sequence-add-task.mmd
└── TaskManager.csproj
```

## XML-документация

Проект настроен на генерацию XML-файла документации (`GenerateDocumentationFile=true`).

После сборки файл документации находится в:

```
bin/Debug/net10.0/TaskManager.xml
```

Все публичные классы, интерфейсы, методы и свойства снабжены XML-комментариями (`<summary>`, `<param>`, `<returns>`, `<exception>`, `<example>`, `<remarks>`, `<value>`).

## Диаграмма классов

```mermaid
classDiagram
    direction TB

    class Program {
        +Main(string[] args) void
        -PrintMenu() void
        -AddTask(TaskService service) void
        -ShowTasks(TaskService service, string filter) void
        -CompleteTask(TaskService service) void
        -DeleteTask(TaskService service) void
    }

    class TaskItem {
        +int Id
        +string Title
        +string? Description
        +DateOnly? DueDate
        +bool IsCompleted
        +ToString() string
    }

    class ITaskRepository {
        <<interface>>
        +Load() IReadOnlyList~TaskItem~
        +Save(IEnumerable~TaskItem~ tasks) void
    }

    class JsonTaskRepository {
        -string _filePath
        -JsonSerializerOptions SerializerOptions
        +JsonTaskRepository(string? filePath)
        +Load() IReadOnlyList~TaskItem~
        +Save(IEnumerable~TaskItem~ tasks) void
    }

    class TaskService {
        -ITaskRepository _repository
        -List~TaskItem~ _tasks
        -int _nextId
        +TaskService(ITaskRepository repository)
        +AddTask(string title, string? description, DateOnly? dueDate) TaskItem
        +GetTasks(string filter) IReadOnlyList~TaskItem~
        +CompleteTask(int id) bool
        +DeleteTask(int id) bool
        +GetTaskById(int id) TaskItem?
        -Persist() void
    }

    Program --> TaskService : uses
    Program --> ITaskRepository : creates
    Program --> JsonTaskRepository : creates
    TaskService --> ITaskRepository : depends on
    TaskService --> TaskItem : manages
    JsonTaskRepository ..|> ITaskRepository : implements
    JsonTaskRepository --> TaskItem : serializes
    ITaskRepository --> TaskItem : returns
```

## Диаграмма последовательности (сценарий: добавление задачи)

```mermaid
sequenceDiagram
    autonumber
    actor User as Пользователь
    participant Program as Program
    participant Service as TaskService
    participant Repo as JsonTaskRepository
    participant FS as Файловая система

    User->>Program: Выбирает пункт меню «1. Добавить задачу»
    Program->>Program: Запрашивает заголовок, описание, срок
    User->>Program: Вводит данные

    Program->>Service: AddTask(title, description, dueDate)
    activate Service

    Service->>Service: Валидация title (длина 1–200)
    Service->>Service: Создание TaskItem (присвоение Id)
    Service->>Service: _tasks.Add(task)

    Service->>Repo: Save(_tasks)
    activate Repo
    Repo->>Repo: JsonSerializer.Serialize(tasks)
    Repo->>FS: File.WriteAllText("tasks.json", json)
    FS-->>Repo: OK
    Repo-->>Service: void
    deactivate Repo

    Service-->>Program: TaskItem (созданная задача)
    deactivate Service

    Program->>User: Выводит «Задача добавлена: [id] Title (Активная)»
```

## Лицензия

Учебный проект.
