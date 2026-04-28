using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Core;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class GameTests
{
    [Fact]
    public void AmuletMasterShouldDealDoubleDamage()
    {
        ICreature amuletMaster = new AmuletMasterBuilder().Build();
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();
        battleAnalyst.Health = 11;

        amuletMaster.Attack(battleAnalyst);

        Assert.Equal(1, battleAnalyst.Health);
    }

    [Fact]
    public void AmuletMasterShouldNotReceiveDamageTheFirstTime()
    {
        ICreature amuletMaster = new AmuletMasterBuilder().Build();
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();

        battleAnalyst.Attack(amuletMaster);

        Assert.Equal(2, amuletMaster.Health);
    }

    [Fact]
    public void AmuletMasterShouldReceiveDamageTheSecondTime()
    {
        ICreature amuletMaster = new AmuletMasterBuilder()
            .Build();
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();

        battleAnalyst.Attack(amuletMaster);
        battleAnalyst.Attack(amuletMaster);

        Assert.IsType<ResultLifeOfCreature.CreatureWasDefeated>(amuletMaster.IsAlive());
    }

    [Fact]
    public void CreatureShouldDefeated()
    {
        ICreature amuletMaster = new AmuletMasterBuilder().Build();
        ICreature mimicChest = new MimicChestBuilder().Build();

        amuletMaster.Attack(mimicChest);

        Assert.IsType<ResultLifeOfCreature.CreatureWasDefeated>(mimicChest.IsAlive());
    }

    [Fact]
    public void BattleAnalystShouldUpdateDamageAfterAttacking()
    {
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();
        ICreature amuletMaster = new AmuletMasterBuilder().Build();

        battleAnalyst.Attack(amuletMaster);

        Assert.Equal(4, battleAnalyst.Damage);
    }

    [Fact]
    public void BattleAnalystShouldUpdateDamageTwice()
    {
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();
        ICreature amuletMaster = new AmuletMasterBuilder()
            .WithHealth(5)
            .Build();

        battleAnalyst.Attack(amuletMaster);
        battleAnalyst.Attack(amuletMaster);

        Assert.Equal(6, battleAnalyst.Damage);
    }

    [Fact]
    public void EvilFighterShouldUpdateDamageAfterReceivingDamage()
    {
        ICreature evilFighter = new EvilFighterBuilder().Build();
        ICreature amuletMaster = new AmuletMasterBuilder().Build();

        amuletMaster.Attack(evilFighter);

        Assert.Equal(2, evilFighter.Damage);
    }

    [Fact]
    public void EvilFighterShouldNotUpdateDamageAfterReceivingFatalDamage()
    {
        ICreature evilFighter = new EvilFighterBuilder().Build();
        ICreature amuletMaster = new AmuletMasterBuilder().Build();

        amuletMaster.Attack(evilFighter);
        amuletMaster.Attack(evilFighter);

        Assert.Equal(2, evilFighter.Damage);
    }

    [Fact]
    public void MimicChestShouldCopyHealthAndDamageFromEnemy()
    {
        ICreature mimicChest = new MimicChestBuilder().Build();
        ICreature amuletMaster = new AmuletMasterBuilder()
            .WithHealth(52)
            .WithDamage(2)
            .Build();

        mimicChest.Attack(amuletMaster);

        Assert.Equal(52, mimicChest.Health);
        Assert.Equal(2, mimicChest.Damage);
    }

    [Fact]
    public void DeathlessHorrorShouldLiveAfterReceivingFatalDamage()
    {
        ICreature deathlessHorror = new DeathlessHorrorBuilder().Build();
        ICreature battleAnalyst = new BattleAnalystBuilder()
            .WithDamage(239)
            .Build();

        battleAnalyst.Attack(deathlessHorror);

        Assert.IsType<ResultLifeOfCreature.CreatureStillAlive>(deathlessHorror.IsAlive());
    }

    [Fact]
    public void DeathlessHorrorShouldDefeatedAfterReceivingFatalDamageSecondTime()
    {
        ICreature deathlessHorror = new DeathlessHorrorBuilder().Build();
        ICreature battleAnalyst = new BattleAnalystBuilder()
            .WithDamage(239)
            .Build();

        battleAnalyst.Attack(deathlessHorror);
        battleAnalyst.Attack(deathlessHorror);

        Assert.IsType<ResultLifeOfCreature.CreatureWasDefeated>(deathlessHorror.IsAlive());
    }

    [Fact]
    public void MimicChestShouldIncreaseDamageAfterStrengthPotion()
    {
        ICreature mimicChest = new MimicChestBuilder().Build();
        int mimicDamage = mimicChest.Damage;

        var strengthPotion = new StrengthPotion();
        strengthPotion.Apply(mimicChest);

        Assert.Equal(mimicChest.Damage, mimicDamage + 5);
    }

    [Fact]
    public void AmuletShouldIncreaseDamageAfterStrengthPotion()
    {
        ICreature amuletMaster = new AmuletMasterBuilder().Build();
        int amuletDamage = amuletMaster.Damage;

        var strengthPotion = new StrengthPotion();
        strengthPotion.Apply(amuletMaster);

        Assert.Equal(amuletMaster.Damage, amuletDamage + 5);
    }

    [Fact]
    public void DeathlessHorrorShouldIncreaseDamageAfterStrengthPotion()
    {
        ICreature deathlessHorror = new DeathlessHorrorBuilder().Build();
        int deathlessHorrorDamage = deathlessHorror.Damage;

        var strengthPotion = new StrengthPotion();
        strengthPotion.Apply(deathlessHorror);

        Assert.Equal(deathlessHorror.Damage, deathlessHorrorDamage + 5);
    }

    [Fact]
    public void EvilFighterShouldIncreaseDamageAfterStrengthPotion()
    {
        ICreature evilFighter = new EvilFighterBuilder().Build();
        int evilFighterDamage = evilFighter.Damage;

        var strengthPotion = new StrengthPotion();
        strengthPotion.Apply(evilFighter);

        Assert.Equal(evilFighter.Damage, evilFighterDamage + 5);
    }

    [Fact]
    public void BattleAnalystShouldIncreaseDamageAfterStrengthPotion()
    {
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();
        int battleAnalystDamage = battleAnalyst.Damage;

        var strengthPotion = new StrengthPotion();
        strengthPotion.Apply(battleAnalyst);

        Assert.Equal(battleAnalyst.Damage, battleAnalystDamage + 5);
    }

    [Fact]
    public void MimicChestShouldIncreaseHealthAfterStaminaPotion()
    {
        ICreature mimicChest = new MimicChestBuilder().Build();
        int mimicHealth = mimicChest.Health;

        var strengthPotion = new StaminaPotion();
        strengthPotion.Apply(mimicChest);

        Assert.Equal(mimicChest.Health, mimicHealth + 5);
    }

    [Fact]
    public void AmuletShouldIncreaseHealthAfterStaminaPotion()
    {
        ICreature amuletMaster = new AmuletMasterBuilder().Build();
        int amuletHealth = amuletMaster.Health;

        var strengthPotion = new StaminaPotion();
        strengthPotion.Apply(amuletMaster);

        Assert.Equal(amuletMaster.Health, amuletHealth + 5);
    }

    [Fact]
    public void DeathlessHorrorShouldIncreaseHealthAfterStaminaPotion()
    {
        ICreature deathlessHorror = new DeathlessHorrorBuilder().Build();
        int deathlessHorrorHealth = deathlessHorror.Health;

        var strengthPotion = new StaminaPotion();
        strengthPotion.Apply(deathlessHorror);

        Assert.Equal(deathlessHorror.Health, deathlessHorrorHealth + 5);
    }

    [Fact]
    public void EvilFighterShouldIncreaseHealthAfterStaminaPotion()
    {
        ICreature evilFighter = new EvilFighterBuilder().Build();
        int evilFighterHealth = evilFighter.Health;

        var strengthPotion = new StaminaPotion();
        strengthPotion.Apply(evilFighter);

        Assert.Equal(evilFighter.Health, evilFighterHealth + 5);
    }

    [Fact]
    public void BattleAnalystShouldIncreaseDamageAfterStaminaPotion()
    {
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();
        int battleAnalystDamage = battleAnalyst.Damage;

        var strengthPotion = new StaminaPotion();
        strengthPotion.Apply(battleAnalyst);

        Assert.Equal(battleAnalystDamage, battleAnalyst.Damage);
    }

    [Fact]
    public void MimicChestShouldNotReceiveDamageAfterAmuletOfProtection()
    {
        ICreature mimicChest = new MimicChestBuilder().Build();
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();
        int mimicChestHealth = mimicChest.Health;

        var amuletOfProtection = new AmuletOfProtection();
        mimicChest = amuletOfProtection.Apply(mimicChest);

        battleAnalyst.Attack(mimicChest);

        Assert.Equal(mimicChestHealth, mimicChest.Health);
    }

    [Fact]
    public void AmuletMasterShouldNotReceiveDamageAfterAmuletOfProtection()
    {
        ICreature amuletMaster = new AmuletMasterBuilder().Build();
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();
        int amuletMasterHealth = amuletMaster.Health;

        var amuletOfProtection = new AmuletOfProtection();
        amuletMaster = amuletOfProtection.Apply(amuletMaster);

        battleAnalyst.Attack(amuletMaster);
        battleAnalyst.Attack(amuletMaster);

        Assert.Equal(amuletMasterHealth, amuletMaster.Health);
    }

    [Fact]
    public void DeathlessHorrorShouldNotReceiveDamageAfterAmuletOfProtection()
    {
        ICreature deathlessHorror = new DeathlessHorrorBuilder().Build();
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();
        int deathlessHorrorHealth = deathlessHorror.Health;

        var amuletOfProtection = new AmuletOfProtection();
        deathlessHorror = amuletOfProtection.Apply(deathlessHorror);

        battleAnalyst.Attack(deathlessHorror);

        Assert.Equal(deathlessHorrorHealth, deathlessHorror.Health);
    }

    [Fact]
    public void EvilFighterShouldNotReceiveDamageAfterAmuletOfProtection()
    {
        ICreature evilFighter = new EvilFighterBuilder().Build();
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();
        int evilFighterHealth = evilFighter.Health;

        var amuletOfProtection = new AmuletOfProtection();
        evilFighter = amuletOfProtection.Apply(evilFighter);

        battleAnalyst.Attack(evilFighter);

        Assert.Equal(evilFighterHealth, evilFighter.Health);
    }

    [Fact]
    public void BattleAnalystShouldNotReceiveDamageAfterEvilFighter()
    {
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();
        ICreature evilFighter = new EvilFighterBuilder().Build();
        int evilFighterHealth = evilFighter.Health;

        var amuletOfProtection = new AmuletOfProtection();
        battleAnalyst = amuletOfProtection.Apply(battleAnalyst);

        evilFighter.Attack(battleAnalyst);

        Assert.Equal(evilFighterHealth, evilFighter.Health);
    }

    [Fact]
    public void MimicChestShouldSwapHealthAndDamageAfterMagicMirror()
    {
        ICreature mimicChest = new MimicChestBuilder().Build();
        int mimicChestHealth = mimicChest.Health;
        int mimicChestDamage = mimicChest.Damage;

        var magicMirror = new MagicMirror();
        magicMirror.Apply(mimicChest);

        Assert.Equal(mimicChestHealth, mimicChest.Damage);
        Assert.Equal(mimicChestDamage, mimicChest.Health);
    }

    [Fact]
    public void AmuletMaserShouldSwapHealthAndDamageAfterMagicMirror()
    {
        ICreature mimicChest = new MimicChestBuilder().Build();
        int mimicChestHealth = mimicChest.Health;
        int mimicChestDamage = mimicChest.Damage;

        var magicMirror = new MagicMirror();
        magicMirror.Apply(mimicChest);

        Assert.Equal(mimicChestHealth, mimicChest.Damage);
        Assert.Equal(mimicChestDamage, mimicChest.Health);
    }

    [Fact]
    public void DeathlessHorrorShouldSwapHealthAndDamageAfterMagicMirror()
    {
        ICreature deathlessHorror = new DeathlessHorrorBuilder().Build();
        int deathlessHorrorHealth = deathlessHorror.Health;
        int deathlessHorrorDamage = deathlessHorror.Damage;

        var magicMirror = new MagicMirror();
        magicMirror.Apply(deathlessHorror);

        Assert.Equal(deathlessHorrorHealth, deathlessHorror.Damage);
        Assert.Equal(deathlessHorrorDamage, deathlessHorror.Health);
    }

    [Fact]
    public void EvilFighterShouldSwapHealthAndDamageAfterMagicMirror()
    {
        ICreature evilFighter = new EvilFighterBuilder().Build();
        int evilFighterHealth = evilFighter.Health;
        int evilFighterDamage = evilFighter.Damage;

        var magicMirror = new MagicMirror();
        magicMirror.Apply(evilFighter);

        Assert.Equal(evilFighterHealth, evilFighter.Damage);
        Assert.Equal(evilFighterDamage, evilFighter.Health);
    }

    [Fact]
    public void BattleAnalystShouldSwapHealthAndDamageAfterMagicMirror()
    {
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();
        int battleAnalystHealth = battleAnalyst.Health;
        int battleAnalystDamage = battleAnalyst.Damage;

        var magicMirror = new MagicMirror();
        magicMirror.Apply(battleAnalyst);

        Assert.Equal(battleAnalystHealth, battleAnalyst.Damage);
        Assert.Equal(battleAnalystDamage, battleAnalyst.Health);
    }

    [Fact]
    public void CreatureInCatalogShouldBeTheSameAsCreatureWithBuilder()
    {
        ICreature battleAnalyst = new BattleAnalystBuilder().Build();
        var catalog = new CreatureCatalog();
        catalog.AddCreature(battleAnalyst);
        catalog.ChangeDamage(5);
        catalog.ChangeHealth(2);

        ICreatureBuilder builder = new BattleAnalystBuilder()
            .WithDamage(5)
            .WithHealth(2);

        ICreature creatureFromBuilder = builder.Build();
        ICreature creatureFromCatalog = catalog.GetCatalog().First();

        Assert.Equal(creatureFromBuilder.GetType(), creatureFromCatalog.GetType());
        Assert.Equal(creatureFromBuilder.Damage, creatureFromBuilder.Damage);
        Assert.Equal(creatureFromBuilder.Health, creatureFromBuilder.Health);
    }

    [Fact]
    public void FistPlayerShouldWinInSimpleFightWithTableBuilder()
    {
        Table tableFirstPlayer = new TableBuilder()
            .WithCreature(new AmuletMasterBuilder().Build())
            .Build();

        Table tableSecondPlayer = new TableBuilder()
            .WithCreature(new AmuletMasterBuilder().Build())
            .Build();

        var fight = new Fight(tableFirstPlayer, tableSecondPlayer);
        ResultOfFight resultOfFight = fight.StartFight();

        Assert.IsType<ResultOfFight.FirstPlayerWin>(resultOfFight);
    }

    [Fact]
    public void FirstPlayerShouldWinInSimpleFightWithUsingCatalog()
    {
        ICreature creatureFirstPlayer = new AmuletMasterBuilder().Build();
        ICreature creatureSecondPlayer = new AmuletMasterBuilder().Build();

        var catalogFirstPlayer = new CreatureCatalog();
        var catalogSecondPlayer = new CreatureCatalog();

        catalogFirstPlayer.AddCreature(creatureFirstPlayer);
        catalogSecondPlayer.AddCreature(creatureSecondPlayer);

        var tableFirstPlayer = new Table(catalogFirstPlayer.GetCatalog());
        var tableSecondPlayer = new Table(catalogSecondPlayer.GetCatalog());

        var fight = new Fight(tableFirstPlayer, tableSecondPlayer);
        ResultOfFight resultOfFight = fight.StartFight();

        Assert.IsType<ResultOfFight.FirstPlayerWin>(resultOfFight);
    }

    [Fact]
    public void SecondPlayerShouldWinInSimpleFight()
    {
        ICreature creatureFirstPlayer = new AmuletMasterBuilder().Build();
        ICreature creatureSecondPlayer = new AmuletMasterBuilder()
            .WithDamage(52)
            .WithHealth(52)
            .Build();

        var catalogFirstPlayer = new CreatureCatalog();
        var catalogSecondPlayer = new CreatureCatalog();

        catalogFirstPlayer.AddCreature(creatureFirstPlayer);
        catalogSecondPlayer.AddCreature(creatureSecondPlayer);

        var tableFirstPlayer = new Table(catalogFirstPlayer.GetCatalog());
        var tableSecondPlayer = new Table(catalogSecondPlayer.GetCatalog());

        var fight = new Fight(tableFirstPlayer, tableSecondPlayer);
        ResultOfFight resultOfFight = fight.StartFight();

        Assert.IsType<ResultOfFight.SecondPlayerWin>(resultOfFight);
    }

    [Fact]
    public void FirstPlayerShouldWinInFightWithSeveralCreatures()
    {
        ICreature amuletMasterFirstPlayer = new AmuletMasterBuilder().Build();
        ICreature battleAnalystFirstPlayer = new BattleAnalystBuilder().Build();
        ICreature deathlessHorrorFirstPlayer = new DeathlessHorrorBuilder().Build();
        ICreature evilFighterFirstPlayer = new EvilFighterBuilder().Build();
        ICreature mimicChestFirstPlayer = new MimicChestBuilder().Build();

        ICreature amuletMasterSecondPlayer = new AmuletMasterBuilder().Build();
        ICreature battleAnalystSecondPlayer = new BattleAnalystBuilder().Build();
        ICreature deathlessHorrorSecondPlayer = new DeathlessHorrorBuilder().Build();
        ICreature evilFighterSecondPlayer = new EvilFighterBuilder().Build();
        ICreature mimicChestSecondPlayer = new MimicChestBuilder().Build();

        var catalogFirstPlayer = new CreatureCatalog();
        catalogFirstPlayer.AddCreature(amuletMasterFirstPlayer);

        catalogFirstPlayer = new CreatureCatalog();
        catalogFirstPlayer.AddCreature(battleAnalystFirstPlayer);

        catalogFirstPlayer = new CreatureCatalog();
        catalogFirstPlayer.AddCreature(deathlessHorrorFirstPlayer);

        catalogFirstPlayer = new CreatureCatalog();
        catalogFirstPlayer.AddCreature(evilFighterFirstPlayer);

        catalogFirstPlayer = new CreatureCatalog();
        catalogFirstPlayer.AddCreature(mimicChestFirstPlayer);

        var catalogSecondPlayer = new CreatureCatalog();
        catalogSecondPlayer.AddCreature(amuletMasterSecondPlayer);

        catalogSecondPlayer = new CreatureCatalog();
        catalogSecondPlayer.AddCreature(battleAnalystSecondPlayer);

        catalogSecondPlayer = new CreatureCatalog();
        catalogSecondPlayer.AddCreature(deathlessHorrorSecondPlayer);

        catalogSecondPlayer = new CreatureCatalog();
        catalogSecondPlayer.AddCreature(evilFighterSecondPlayer);

        catalogSecondPlayer = new CreatureCatalog();
        catalogSecondPlayer.AddCreature(mimicChestSecondPlayer);

        var tableFirstPlayer = new Table(catalogFirstPlayer.GetCatalog());
        var tableSecondPlayer = new Table(catalogSecondPlayer.GetCatalog());

        var fight = new Fight(tableFirstPlayer, tableSecondPlayer);
        ResultOfFight resultOfFight = fight.StartFight();

        Assert.IsType<ResultOfFight.FirstPlayerWin>(resultOfFight);
    }

    [Fact]
    public void ShouldDrawInFightWithoutCreatures()
    {
        IReadOnlyList<ICreature> creaturesFirstPlayer = [];
        IReadOnlyList<ICreature> creaturesSecondPlayer = [];

        var tableFirstPlayer = new Table(creaturesFirstPlayer);
        var tableSecondPlayer = new Table(creaturesSecondPlayer);

        var fight = new Fight(tableFirstPlayer, tableSecondPlayer);
        ResultOfFight resultOfFight = fight.StartFight();

        Assert.IsType<ResultOfFight.Draw>(resultOfFight);
    }

    [Fact]
    public void FistCreatureShouldGetShieldAndWinAfterAddShieldFromCatalog()
    {
        ICreature creatureFirstPlayer = new EvilFighterBuilder()
            .WithDamage(100)
            .WithHealth(1)
            .Build();
        ICreature creatureSecondPlayer = new EvilFighterBuilder()
            .WithDamage(100)
            .WithHealth(1)
            .Build();

        var catalogFirstPlayer = new CreatureCatalog();
        var catalogSecondPlayer = new CreatureCatalog();

        catalogFirstPlayer.AddCreature(creatureFirstPlayer);
        catalogSecondPlayer.AddCreature(creatureSecondPlayer);
        catalogSecondPlayer.AddMagicShield();

        var tableFirstPlayer = new Table(catalogFirstPlayer.GetCatalog());
        var tableSecondPlayer = new Table(catalogSecondPlayer.GetCatalog());

        var fight = new Fight(tableFirstPlayer, tableSecondPlayer);
        ResultOfFight resultOfFight = fight.StartFight();

        Assert.IsType<ResultOfFight.SecondPlayerWin>(resultOfFight);
    }

    [Fact]
    public void FistCreatureShouldGetDoubleAttackAndWinAfterAddDoubleAttackFromCatalog()
    {
        ICreature creatureFirstPlayer = new EvilFighterBuilder()
            .WithDamage(2)
            .WithHealth(1)
            .Build();
        ICreature creatureSecondPlayer = new EvilFighterBuilder()
            .WithDamage(2)
            .WithHealth(1)
            .Build();

        var catalogFirstPlayer = new CreatureCatalog();
        var catalogSecondPlayer = new CreatureCatalog();

        catalogFirstPlayer.AddCreature(creatureFirstPlayer);
        catalogSecondPlayer.AddCreature(creatureSecondPlayer);
        catalogSecondPlayer.AddDoubleAttack();

        var tableFirstPlayer = new Table(catalogFirstPlayer.GetCatalog());
        var tableSecondPlayer = new Table(catalogSecondPlayer.GetCatalog());

        var fight = new Fight(tableFirstPlayer, tableSecondPlayer);
        ResultOfFight resultOfFight = fight.StartFight();

        Assert.IsType<ResultOfFight.FirstPlayerWin>(resultOfFight);
    }
}
