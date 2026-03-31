using Task.Communication.Responses;
using Task.Services.Database;

namespace Task.Services.UseCases;

public class GetAllTasksUseCase
{
    public AllTasksResponse Execute()
    {
        var response = new AllTasksResponse
        {
            Tasks = TaskDatabase.Tasks
        };

        return response;
    }
}
