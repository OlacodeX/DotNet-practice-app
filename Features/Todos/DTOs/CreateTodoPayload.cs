namespace Api.Features.Todos.DTOs;

public record CreateTodoPayload(
    int UserId,
    string Title,
    bool Completed = false
);