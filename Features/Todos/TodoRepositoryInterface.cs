using Api.Features.Todos.DTOs;
using Api.Features.Todos;

namespace Api.Features.Todos;

public interface TodoRepositoryInterface
{
    Task<IEnumerable<Todo>> ListTodos(CancellationToken ct = default);
    Task<Todo> CreateTodo(CreateTodoPayload payload, CancellationToken ct = default);
    Task<Todo?> GetTodo(int id, CancellationToken ct = default);
    Task<Todo> UpdateTodo(int id, UpdateTodoPayload payload, CancellationToken ct = default);
    Task DeleteTodo(int id, CancellationToken ct = default);
}