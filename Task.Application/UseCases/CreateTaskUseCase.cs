using Task.Communication.Requests;
using Task.Communication.Responses;
using Task.Services.Database;

namespace Task.Services.UseCases;

public class CreateTaskUseCase
{
    public TaskResponse Execute(TaskRequest request)
    {
        var task = new TaskResponse
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            DueDate = request.DueDate,
            Priority = request.Priority,
            Status = request.Status
        };

        TaskDatabase.Tasks.Add(task);

        return task;
    }
}
