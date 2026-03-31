using Task.Communication.Requests;
using Task.Communication.Responses;

namespace Task.Services.Validators;

public class TaskValidator
{
    public static ErrorsResponse Validate(TaskRequest request)
    {
        var errorsResponse = new ErrorsResponse();
        var validPriorities = new[] { "high", "medium", "low" };
        var validStatus = new[] { "pending", "inProgress", "completed" };

        if (request == null)
        {
            errorsResponse.Errors.Add("Request must not be empty");

            return errorsResponse;
        }

        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length > 100)
        {
            errorsResponse.Errors.Add("Name can't be empty and maximum of 100 characters");
        }

        if (request.Description != null && request.Description.Length > 500)
        {
            errorsResponse.Errors.Add("Description can have a maximum of 500 characters");
        }

        if (!validPriorities.Contains(request.Priority, StringComparer.OrdinalIgnoreCase))
        {
            errorsResponse.Errors.Add("Priority must be high, medium or low");
        }

        if (request.DueDate < DateTime.UtcNow)
        {
            errorsResponse.Errors.Add("DueDate must be in the future");
        }

        if (!validStatus.Contains(request.Status, StringComparer.OrdinalIgnoreCase))
        {
            errorsResponse.Errors.Add("Status must be pending, inProgress or completed");
        }

        return errorsResponse;
    }
}
