namespace NtierDemo.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}