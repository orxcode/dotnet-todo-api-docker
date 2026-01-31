using NtierDemo.Application.Abstractions;

namespace NtierDemo.Application.Policies;

public sealed class ProdTodoTitlePolicy : ITodoTitlePolicy
{
    public void Validate(string title)
    {
        var t = (title ?? string.Empty).Trim();
        if (t.Length < 3)
        {
            throw new ArgumentException("Title must be at least 3 characters long.", nameof(title));
        }
    }
}