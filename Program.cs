using Api.Data;
using Api.Features.Todos;
using Microsoft.EntityFrameworkCore;
using Api.Config.Extensions;

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerDocsExtension(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")).UseSnakeCaseNamingConvention());

builder.Services.AddScoped<TodoRepositoryInterface, TodoRepository>();
builder.Services.AddScoped<TodoServiceInterface, TodoService>();

// builder.Configuration["App:Url"];

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseStaticFiles();
app.MapOpenApi();
app.UseSwaggerDocsExtension();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
