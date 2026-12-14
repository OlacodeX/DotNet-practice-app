namespace Api.Features.Todos.DTOs;

public record UpdateTodoPayload(
    int? UserId,
    string? Title,
    bool? Completed
);