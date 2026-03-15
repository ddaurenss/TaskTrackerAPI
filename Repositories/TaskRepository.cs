using TaskTrackerAPI.Models;

namespace TaskTrackerAPI.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly List<BaseTask> _tasks = new();

    public IEnumerable<BaseTask> GetAll()
    {
        return _tasks;
    }

    public BaseTask GetById(Guid id)
    {
        return _tasks.FirstOrDefault(t => t.Id == id);
    }

    public void Add(BaseTask task)
    {
        _tasks.Add(task);
    }
}