using Microsoft.AspNetCore.Mvc;
using Task.Communication.Requests;
using Task.Communication.Responses;
using Task.Services.UseCases;
using Task.Services.Validators;

namespace Task.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorsResponse), StatusCodes.Status400BadRequest)]
    public IActionResult Create([FromBody] TaskRequest request)
    {
        var validationResult = TaskValidator.Validate(request);

        if (validationResult.Errors.Count > 0)
        {
            return BadRequest(validationResult);
        }

        var task = new CreateTaskUseCase().Execute(request);

        return Created(string.Empty, task);
    }

    [HttpGet]
    [ProducesResponseType(typeof(AllTasksResponse), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        var tasks = new GetAllTasksUseCase().Execute();

        return Ok(tasks);
    }

    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById([FromRoute] Guid id)
    {
        var task = new GetTaskByIdUseCase().Execute(id);

        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorsResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorsResponse), StatusCodes.Status404NotFound)]
    public IActionResult Update([FromRoute] Guid id, [FromBody] TaskRequest request)
    {
        var validationResult = TaskValidator.Validate(request);

        if (validationResult.Errors.Count > 0)
            return BadRequest(validationResult);

        var task = new UpdateTaskUseCase().Execute(id, request);

        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete([FromRoute] Guid id)
    {
        if (!new DeleteTaskUseCase().Execute(id))
        {
            return NotFound();
        }

        return NoContent();
    }
}
