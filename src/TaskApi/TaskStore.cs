namespace TaskApi;

public record TaskItem(int Id, string Title, bool IsCompleted, DateTime CreatedUtc);

public record CreateTaskRequest(string Title);

public interface ITaskStore
{
    IReadOnlyList<TaskItem> GetAll();
    TaskItem? GetById(int id);
    TaskItem Add(string title);
    TaskItem? Complete(int id);
    bool Remove(int id);
}

/// <summary>
/// Simple in-memory store. Good enough for a demo API; swap this
/// implementation for EF Core when persistence is needed.
/// </summary>
public class InMemoryTaskStore : ITaskStore
{
    private readonly List<TaskItem> _tasks = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public IReadOnlyList<TaskItem> GetAll()
    {
        lock (_lock) return _tasks.ToList();
    }

    public TaskItem? GetById(int id)
    {
        lock (_lock) return _tasks.FirstOrDefault(t => t.Id == id);
    }

    public TaskItem Add(string title)
    {
        lock (_lock)
        {
            var task = new TaskItem(_nextId++, title, false, DateTime.UtcNow);
            _tasks.Add(task);
            return task;
        }
    }

    public TaskItem? Complete(int id)
    {
        lock (_lock)
        {
            var index = _tasks.FindIndex(t => t.Id == id);
            if (index < 0) return null;
            _tasks[index] = _tasks[index] with { IsCompleted = true };
            return _tasks[index];
        }
    }

    public bool Remove(int id)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            return task is not null && _tasks.Remove(task);
        }
    }
}
