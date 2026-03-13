using System.Collections.Concurrent;
using TaskService.Models;

namespace TaskService.Repositories;

public sealed class InMemoryTaskRepository : ITaskRepository
{
    private readonly ConcurrentDictionary<Guid, BaseTask> _tasks = new();

    public IEnumerable<BaseTask> GetAll()
    {
        return _tasks.Values;
    }

    public BaseTask? GetById(Guid id)
    {
        _tasks.TryGetValue(id, out var task);
        return task;
    }

    public void Add(BaseTask task)
    {
        _tasks[task.Id] = task;
    }
}
