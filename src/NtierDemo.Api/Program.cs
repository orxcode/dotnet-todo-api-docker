using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using NtierDemo.Api.Models;
using NtierDemo.Api.Services;
using NtierDemo.Application;
using NtierDemo.Application.Abstractions;
using NtierDemo.Application.Policies;
using NtierDemo.Application.Services;
using NtierDemo.Domain.Abstractions;
using NtierDemo.Infrastructure.Persistence;
using NtierDemo.Infrastructure.Time;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IClock, SystemClock>();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddSingleton<ITodoTitlePolicy, DevTodoTitlePolicy>();
    builder.Services.AddSingleton<ITodoRepository, InMemoryTodoRepository>();
}
else
{
    builder.Services.AddSingleton<ITodoTitlePolicy, ProdTodoTitlePolicy>();
    var dbPath = builder.Configuration.GetValue<string>("DatabasePath") ?? "/app/data/todos.db";
    builder.Services.AddDbContext<TodoDbContext>(options =>
    {
        options.UseSqlite($"Data Source={dbPath}");
    });

    builder.Services.AddScoped<ITodoRepository, EfTodoRepository>();
}

builder.Services.AddScoped<TodoService>();

builder.Services.AddScoped<ITodoService>(sp =>
{
    var innerService = sp.GetRequiredService<TodoService>();
    var logger = sp.GetRequiredService<ILogger<LoggingTodoServiceDecorator>>();

    return new LoggingTodoServiceDecorator(innerService, logger);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(errorApp =>
        errorApp.Run(async context =>
        {
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new { Error = "An unexpected error occurred." });
        })
    );
}

app.Use(async (ctx, next) =>
{
    try
    {
        await next();
    }
    catch (ArgumentException argEx)
    {
        ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
        var payload = app.Environment.IsDevelopment()
            ? new { error = argEx.Message, type = argEx.GetType().Name }
            : new { error = "Invalid request.", type = "" };

        await ctx.Response.WriteAsJsonAsync(payload);
    }
});

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/debug/env", () => Results.Ok(new
{
    env = app.Environment.EnvironmentName,
    machine = Environment.MachineName,
    time = DateTimeOffset.UtcNow
}));

app.MapGet("/api/todos/{id:guid}", async (Guid id, ITodoService service, CancellationToken ct) =>
{
    var todo = await service.GetByIdAsync(id, ct);
    return todo is null ? Results.NotFound() : Results.Ok(todo);
});

app.MapPost("/api/todos", async (
    [FromBody] CreateTodoRequest request,
    ITodoService service,
    CancellationToken ct) =>
{
    var created = await service.CreateAsync(request.Title, ct);
    return Results.Created($"/api/todos/{created.Id}", created);
});


/*
app.MapPut("/api/todos/{id:guid}", async (
    Guid id,
    UpdateTodoRequest request,
    ITodoService service,
    CancellationToken ct) =>
{
    var ok = await service.UpdateAsync(id, request, ct);
    return ok ? Results.NoContent() : Results.NotFound();
}); */

app.MapGet("/api/todos", async (ITodoService service, CancellationToken ct) =>
{
    var todos = await service.GetAllAsync(ct);
    return Results.Ok(todos);
});

app.MapDelete("/api/todos/{id:guid}", async (Guid id, ITodoService service, CancellationToken ct) =>
{
    await service.DeleteAsync(id, ct);
    return Results.NoContent();
});


await app.RunAsync();