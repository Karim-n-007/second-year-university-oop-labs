namespace Atm.Application.Abstractions.Time;

public interface IClock
{
    DateTimeOffset Now { get; }
}