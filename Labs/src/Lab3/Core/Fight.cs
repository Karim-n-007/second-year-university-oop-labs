using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.Extensions;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core;

public class Fight : IFight
{
    private readonly ITable _tableFirstPlayer;

    private readonly ITable _tableSecondPlayer;

    public Fight(ITable tableFirstPlayer, ITable tableSecondPlayer)
    {
        _tableFirstPlayer = tableFirstPlayer;
        _tableSecondPlayer = tableSecondPlayer;
    }

    public ResultOfFight StartFight()
    {
        ICreature? firstPlayerAttackingCreature = _tableFirstPlayer.GetAttacker();
        ICreature? secondPlayerAttackingCreature = _tableSecondPlayer.GetAttacker();
        if (firstPlayerAttackingCreature == null || secondPlayerAttackingCreature == null)
        {
            return new ResultOfFight.Draw();
        }

        var fightOutComeResolver = new FightOutcomeResolver(firstPlayerAttackingCreature, secondPlayerAttackingCreature);
        while (fightOutComeResolver.BothStillAlive())
        {
            ICreature? firstPlayerDefendingCreature = _tableFirstPlayer.GetDefender();
            ICreature? secondPlayerDefendingCreature = _tableSecondPlayer.GetDefender();
            if (firstPlayerDefendingCreature == null || secondPlayerDefendingCreature == null) continue;

            firstPlayerAttackingCreature.Attack(secondPlayerAttackingCreature);
            secondPlayerAttackingCreature.Attack(firstPlayerAttackingCreature);

            fightOutComeResolver = new FightOutcomeResolver(firstPlayerDefendingCreature, secondPlayerDefendingCreature);
        }

        return fightOutComeResolver.GetFightResult();
    }
}
