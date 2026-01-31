using NtierDemo.Application.Abstractions;

namespace NtierDemo.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}