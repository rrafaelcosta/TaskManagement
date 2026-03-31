using Task.Communication.Responses;
namespace Task.Services.Database;

public static class TaskDatabase
{
    public static List<TaskResponse> Tasks { get; } = [];
}
