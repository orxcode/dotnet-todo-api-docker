using NtierDemo.Domain;

namespace NtierDemo.Application.Abstractions;

public interface ITodoService
{
    Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TodoItem> CreateAsync(string title, CancellationToken cancellationToken = default);

    Task<TodoItem> CompleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}