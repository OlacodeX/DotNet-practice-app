using Api.Features.Todos.DTOs;
using Api.Features.Todos;
using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Todos;

public class TodoRepository(IHttpClientFactory httpClientFactory, AppDbContext appDbContext) : TodoRepositoryInterface
{
    private const string Url = "https://jsonplaceholder.typicode.com/todos";
    private readonly HttpClient _http = httpClientFactory.CreateClient();
    private readonly AppDbContext _ctx = appDbContext;
    public async Task<IEnumerable<Todo>> ListTodos(CancellationToken ct = default)
    {
        // var data = await _http.GetFromJsonAsync<IEnumerable<Todo>>(Url, ct);
        // return data ?? [];

        return await _ctx.Todos.ToListAsync(ct);
    }

    public async Task<Todo> CreateTodo(CreateTodoPayload payload, CancellationToken ct = default)
    {
        // var res = await _http.PostAsJsonAsync(Url, payload, ct);

        // if (!res.IsSuccessStatusCode)
        //     throw new HttpRequestException();

        // var data = await res.Content.ReadFromJsonAsync<Todo>(ct);

        // return data ?? throw new InvalidOperationException();

        var todo = new Todo
        {
            UserId = payload.UserId,
            Title = payload.Title,
            Completed = payload.Completed
        };

        _ctx.Todos.Add(todo);
        await _ctx.SaveChangesAsync(ct);

        return todo;
    }

    public async Task<Todo?> GetTodo(int id, CancellationToken ct = default)
    {
        // var res = await _http.GetAsync($"{Url}/{id}", ct);

        // if (res.StatusCode == System.Net.HttpStatusCode.NotFound)
        //     return null;

        // if (!res.IsSuccessStatusCode)
        //     throw new HttpRequestException();

        // var data = await res.Content.ReadFromJsonAsync<Todo>(ct);
        // return data ?? throw new InvalidOperationException();

        return await _ctx.Todos.FindAsync([id], ct);
    }

    public async Task<Todo> UpdateTodo(int id, UpdateTodoPayload payload, CancellationToken ct = default)
    {
        // var res = await _http.PatchAsJsonAsync($"{Url}/{id}", payload, ct);
        // if (!res.IsSuccessStatusCode)
        //     throw new HttpRequestException();

        // var data = await res.Content.ReadFromJsonAsync<Todo>(ct);
        // return data ?? throw new InvalidOperationException();
        var todo = await _ctx.Todos.FindAsync([id], ct) ?? throw new InvalidOperationException();
        if (payload.UserId is int userId)
            todo.UserId = userId;
        if (payload.Title is not null)
            todo.Title = payload.Title;
        if (payload.Completed is bool completed)
            todo.Completed = completed;
        todo.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);
        return todo;
    }

    public async Task DeleteTodo(int id, CancellationToken ct = default)
    {
        // var res = await _http.DeleteAsync($"{Url}/{id}", ct);
        // if (!res.IsSuccessStatusCode)
        //     throw new HttpRequestException();

        var todo = await _ctx.Todos.FindAsync([id], ct) ?? throw new InvalidOperationException();
        _ctx.Todos.Remove(todo);
        await _ctx.SaveChangesAsync(ct);
    }
}