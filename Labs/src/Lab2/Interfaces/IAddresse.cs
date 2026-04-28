using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

public interface IAddresse : IEndPoint
{
    void SetImportance(Importance importance);
}