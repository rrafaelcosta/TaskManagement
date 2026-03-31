using Task.Communication.Requests;
using Task.Communication.Responses;
using Task.Services.Database;

namespace Task.Services.UseCases;

public class UpdateTaskUseCase
{
    public TaskResponse? Execute(Guid id, TaskRequest request)
    {
        var task = TaskDatabase.Tasks.FirstOrDefault(task => task.Id == id);

        if (task == null)
        {
            return null;
        }

        task.Name = request.Name;
        task.Description = request.Description;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.Status = request.Status;

        return task;
    }
}
