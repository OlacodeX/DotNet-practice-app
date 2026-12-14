namespace Api.Features.Todos.DTOs;

public record TodoResponse(
    int Id,
    string Title,
    bool IsCompleted,
    int UserId,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? DeletedAt
);