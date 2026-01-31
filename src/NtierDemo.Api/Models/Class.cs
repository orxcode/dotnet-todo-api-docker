namespace NtierDemo.Api.Models;

public sealed record CreateTodoRequest(string Title);

public sealed record TodoResponse(Guid Id, string Title, bool IsDone, DateTimeOffset CreatedAtUtc, DateTimeOffset? CompletedAtUtc);