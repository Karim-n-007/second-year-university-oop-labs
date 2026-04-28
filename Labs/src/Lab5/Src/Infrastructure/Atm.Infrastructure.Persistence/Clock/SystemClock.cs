using Atm.Application.Abstractions.Time;

namespace Atm.Infrastructure.Persistence.Clock;

public sealed class SystemClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.UtcNow;
}