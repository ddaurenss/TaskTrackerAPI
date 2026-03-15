namespace TaskTrackerAPI.Models;

public abstract class BaseTask
{
    public Guid Id { get; private set; }
    public string Title { get; set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsCompleted { get; private set; }

    public delegate void TaskCompletedHandler(BaseTask task);
    public event TaskCompletedHandler OnTaskCompleted;

    protected BaseTask(string title)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Title = title;
        IsCompleted = false;
    }

    public void CompleteTask()
    {
        if (!IsCompleted)
        {
            IsCompleted = true;
            OnTaskCompleted?.Invoke(this);
        }
    }
}