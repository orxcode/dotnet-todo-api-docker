using NtierDemo.Application.Abstractions;
using NtierDemo.Domain;
using NtierDemo.Domain.Abstractions;

namespace NtierDemo.Application.Services;

public sealed class TodoService(
    ITodoRepository repo,
    IClock clock,
    ITodoTitlePolicy titlePolicy
    ) : ITodoService
{
    public async Task<TodoItem> CompleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await repo.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Todo item with ID '{id}' not found.");

        item.Complete(clock.UtcNow);
        await repo.UpdateAsync(item, cancellationToken);

        return item;
    }

    public async Task<TodoItem> CreateAsync(string title, CancellationToken cancellationToken = default)
    {
        titlePolicy.Validate(title);
        var item = new TodoItem(Guid.NewGuid(), title, isDone: false)
        {
            CreatedAtUtc = clock.UtcNow
        };
        await repo.AddAsync(item, cancellationToken);
        return item;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => await repo.DeleteAsync(id, cancellationToken);

    public async Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default)
        => await repo.GetAllAsync(cancellationToken);

    public async Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await repo.GetByIdAsync(id, cancellationToken);
}