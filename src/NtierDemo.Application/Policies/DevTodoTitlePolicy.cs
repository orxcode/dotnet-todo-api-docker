using NtierDemo.Application.Abstractions;

namespace NtierDemo.Application.Policies;

public sealed class DevTodoTitlePolicy : ITodoTitlePolicy
{
    public void Validate(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty.", nameof(title));
        }

    }
}