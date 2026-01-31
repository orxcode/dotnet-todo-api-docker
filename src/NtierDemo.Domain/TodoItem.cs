namespace NtierDemo.Domain;

public sealed class TodoItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public bool IsDone { get; private set; } = false;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; private set; }

    private TodoItem()
    { }

    public TodoItem(Guid id, string title, bool isDone)
    {
        Id = id;
        SetTitle(title);
        IsDone = isDone;
    }

    public void SetTitle(string title)
    {
        var normalized = (title ?? throw new ArgumentNullException(nameof(title))).Trim();
        if (normalized.Length == 0)
        {
            throw new ArgumentException("Title cannot be empty or whitespace.", nameof(title));
        }

        Title = normalized;
    }

    public void Complete(DateTimeOffset completedAtUtc)
    {
        if (IsDone)
        {
            return;
        }
        IsDone = true;
        CompletedAtUtc = completedAtUtc;
    }
}