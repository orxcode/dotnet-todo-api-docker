using NtierDemo.Domain;
using NtierDemo.Domain.Abstractions;
using System.Collections.Concurrent;

namespace NtierDemo.Infrastructure.Persistence;

public sealed class InMemoryTodoRepository : ITodoRepository
{
    private static readonly ConcurrentDictionary<Guid, TodoItem> _store = new();

    public Task AddAsync(TodoItem item, CancellationToken cancellationToken = default)
    {
        _store[item.Id] = item;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _store.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TodoItem> items = [.. _store.Values];
        return Task.FromResult(items);
    }

    public Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(id, out var item);
        return Task.FromResult(item);
    }

    public Task UpdateAsync(TodoItem item, CancellationToken cancellationToken = default)
    {
        _store[item.Id] = item;
        return Task.CompletedTask;
    }
}