using System.ComponentModel.DataAnnotations;

namespace Api.Features.Todos.DTOs;

public record UpdateTodoRequest(
    int? UserId,
    [param: StringLength(200, MinimumLength = 3)]
    string? Title,
    // IsCompleted is used here because that's the key exposed to the client via the response dto
    bool? IsCompleted
);