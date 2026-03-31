using Task.Services.Database;

namespace Task.Services.UseCases;

public class DeleteTaskUseCase
{
    public bool Execute(Guid id)
    {
        var task = TaskDatabase.Tasks.FirstOrDefault(task => task.Id == id);

        if (task == null)
        {
            return false;
        }

        TaskDatabase.Tasks.Remove(task);

        return true;
    }
}
