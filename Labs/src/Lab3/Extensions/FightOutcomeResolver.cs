using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Extensions;

public class FightOutcomeResolver
{
    private readonly ICreature? _firstPlayerAttackingCreature;
    private readonly ICreature? _secondPlayerAttackingCreature;

    public FightOutcomeResolver(ICreature? firstPlayer, ICreature? secondPlayer)
    {
        _firstPlayerAttackingCreature = firstPlayer;
        _secondPlayerAttackingCreature = secondPlayer;
    }

    public bool BothStillAlive()
    {
        return _firstPlayerAttackingCreature?.IsAlive() is ResultLifeOfCreature.CreatureStillAlive &&
               _secondPlayerAttackingCreature?.IsAlive() is ResultLifeOfCreature.CreatureStillAlive;
    }

    public ResultOfFight GetFightResult()
    {
        if (_firstPlayerAttackingCreature?.IsAlive() is ResultLifeOfCreature.CreatureStillAlive)
        {
            return new ResultOfFight.FirstPlayerWin();
        }
        else if (_secondPlayerAttackingCreature?.IsAlive() is ResultLifeOfCreature.CreatureStillAlive)
        {
            return new ResultOfFight.SecondPlayerWin();
        }
        else
        {
            return new ResultOfFight.Draw();
        }
    }
}