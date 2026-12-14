using Api.Features.Todos.DTOs;

namespace Api.Features.Todos;

public class TodoService(TodoRepositoryInterface todoRepository) : TodoServiceInterface
{
    private readonly TodoRepositoryInterface _todoRx = todoRepository;

    public async Task<IEnumerable<TodoResponse>> Index(CancellationToken ct)
    {
        var todos = await _todoRx.ListTodos(ct);
        var res = todos.Select(todo => new TodoResponse
        (
            todo.Id,
            todo.Title,
            todo.Completed,
            todo.UserId,
            todo.CreatedAt,
            todo.UpdatedAt,
            todo.DeletedAt
        ));
        return res;
    }

    public async Task<TodoResponse> Store(CreateTodoRequest req, CancellationToken ct)
    {
        var payload = new CreateTodoPayload(1, req.Title, req.IsCompleted);
        var todo = await _todoRx.CreateTodo(payload, ct);
        var res = new TodoResponse
        (
            todo.Id,
            todo.Title,
            todo.Completed,
            todo.UserId,
            todo.CreatedAt,
            todo.UpdatedAt,
            todo.DeletedAt
        );
        return res;
    }
    public async Task<TodoResponse?> Show(int id, CancellationToken ct)
    {
        var todo = await _todoRx.GetTodo(id, ct);
        if (todo is null)
            return null;

        return new TodoResponse(todo.Id, todo.Title, todo.Completed, todo.UserId, todo.CreatedAt, todo.UpdatedAt, todo.DeletedAt);
    }

    public async Task<TodoResponse> Update(int id, UpdateTodoRequest req, CancellationToken ct)
    {
        var payload = new UpdateTodoPayload(req.UserId, req.Title, req.IsCompleted);
        var todo = await _todoRx.UpdateTodo(id, payload, ct);
        return new TodoResponse(todo.Id, todo.Title, todo.Completed, todo.UserId, todo.CreatedAt, todo.UpdatedAt, todo.DeletedAt);
    }

    public Task Destroy(int id, CancellationToken ct)
    {
        return _todoRx.DeleteTodo(id, ct);
    }

}