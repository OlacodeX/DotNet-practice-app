using Microsoft.AspNetCore.Mvc;
using Api.Features.Todos.DTOs;

namespace Api.Features.Todos;

[ApiController]
[Route("api/[controller]")]
public class TodosController(TodoServiceInterface todoService) : ControllerBase
{
    private readonly TodoServiceInterface _todoSx = todoService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoResponse>>> GetAll(CancellationToken ct)
    {
        var res = await _todoSx.Index(ct);
        return Ok(res);
    }

    [HttpPost]
    public async Task<ActionResult<TodoResponse>> Create(CreateTodoRequest req, CancellationToken ct)
    {
        var res = await _todoSx.Store(req, ct);
        var locationUri = Url.ActionLink(
            action: "GetById",
            values: new { id = res.Id }
        );
        return Created(locationUri, res);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TodoResponse>> GetById(int id, CancellationToken ct)
    {
        var res = await _todoSx.Show(id, ct);
        if (res is null)
            return NotFound();

        return Ok(res);
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult<TodoResponse>> Update(int id, UpdateTodoRequest req, CancellationToken ct)
    {
        var res = await _todoSx.Update(id, req, ct);
        return Ok(res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _todoSx.Destroy(id, ct);
        return NoContent();
    }

}