using Task.Communication.Responses;
using Task.Services.Database;

namespace Task.Services.UseCases;

public class GetTaskByIdUseCase
{
    public TaskResponse? Execute(Guid id)
    {
        return TaskDatabase.Tasks.FirstOrDefault(task  => task.Id == id);
    }
}
