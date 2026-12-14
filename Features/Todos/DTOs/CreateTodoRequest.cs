using System.ComponentModel.DataAnnotations;

namespace Api.Features.Todos.DTOs;

public record CreateTodoRequest(
    [param: Required, StringLength(200, MinimumLength = 3)]
    string Title,
    bool IsCompleted = false
);