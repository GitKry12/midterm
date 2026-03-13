namespace TaskService.Models;

public abstract class BaseTask
{
    public Guid Id { get; }
    public string Title { get; set; }
    public DateTime CreatedAt { get; }
    public bool IsCompleted { get; private set; }

    public delegate void TaskCompletedHandler(BaseTask task);
    public event TaskCompletedHandler? OnTaskCompleted;

    protected BaseTask(string title)
    {
        Id = Guid.NewGuid();
        Title = title;
        CreatedAt = DateTime.UtcNow;
    }

    public void CompleteTask()
    {
        if (IsCompleted)
        {
            return;
        }

        IsCompleted = true;
        OnTaskCompleted?.Invoke(this);
    }
}
