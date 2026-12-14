using Api.Features.Todos.DTOs;

namespace Api.Features.Todos;

public interface TodoServiceInterface
{
    Task<IEnumerable<TodoResponse>> Index(CancellationToken ct);
    Task<TodoResponse> Store(CreateTodoRequest req, CancellationToken ct);
    Task<TodoResponse?> Show(int id, CancellationToken ct);
    Task<TodoResponse> Update(int id, UpdateTodoRequest req, CancellationToken ct);
    Task Destroy(int id, CancellationToken ct);
    
}