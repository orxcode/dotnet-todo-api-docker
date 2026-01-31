using Microsoft.EntityFrameworkCore;
using NtierDemo.Domain;
using NtierDemo.Domain.Abstractions;

namespace NtierDemo.Infrastructure.Persistence;

public sealed class EfTodoRepository(TodoDbContext dbContext) : ITodoRepository
{
    public async Task AddAsync(TodoItem item, CancellationToken cancellationToken = default)
    {
        await dbContext.Todos.AddAsync(item, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await GetByIdAsync(id, cancellationToken);
        if (item is null)
        {
            return;
        }
        dbContext.Todos.Remove(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Todos.ToListAsync(cancellationToken);
    }

    public async Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Todos.FindAsync([id], cancellationToken);
    }

    public async Task UpdateAsync(TodoItem item, CancellationToken cancellationToken = default)
    {
        dbContext.Todos.Update(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}