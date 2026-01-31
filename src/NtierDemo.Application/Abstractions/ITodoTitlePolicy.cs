namespace NtierDemo.Application.Abstractions;

public interface ITodoTitlePolicy
{
    void Validate(string title);
}