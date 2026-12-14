using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Api.Features.Todos;

namespace Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Todo> Todos => Set<Todo>();

}