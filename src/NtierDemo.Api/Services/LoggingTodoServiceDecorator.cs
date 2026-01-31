using NtierDemo.Application.Abstractions;
using NtierDemo.Domain;

namespace NtierDemo.Api.Services;

public sealed class LoggingTodoServiceDecorator(
    ITodoService todoService,
    ILogger<LoggingTodoServiceDecorator> logger)
    : ITodoService
{
    public async Task<TodoItem> CompleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Completing todo item with ID: {TodoId}", id);
        var todoItem = await todoService.CompleteAsync(id, cancellationToken);
        logger.LogInformation("Completed todo item with ID: {TodoId}", id);
        return todoItem;
    }

    public async Task<TodoItem> CreateAsync(string title, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Creating todo item with title: {Title}", title);
        var todoItem = await todoService.CreateAsync(title, cancellationToken);
        logger.LogInformation("Created todo item with ID: {TodoId}", todoItem.Id);
        return todoItem;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Deleting todo item with ID: {TodoId}", id);
        await todoService.DeleteAsync(id, cancellationToken);
        logger.LogInformation("Deleted todo item with ID: {TodoId}", id);
    }

    public async Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Retrieving all todo items");
        var todoItems = await todoService.GetAllAsync(cancellationToken);
        logger.LogInformation("Retrieved {Count} todo items", todoItems.Count);
        return todoItems;
    }

    public async Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Retrieving todo item with ID: {TodoId}", id);
        var todoItem = await todoService.GetByIdAsync(id, cancellationToken);
        if (todoItem is not null)
        {
            logger.LogInformation("Retrieved todo item with ID: {TodoId}", id);
        }
        else
        {
            logger.LogWarning("Todo item with ID: {TodoId} not found", id);
        }
        return todoItem;
    }
}