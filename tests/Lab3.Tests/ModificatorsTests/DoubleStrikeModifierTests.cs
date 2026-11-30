using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Interfacesunits;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiicators;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiicators.AplyModifer;
using Itmo.ObjectOrientedProgramming.Lab3.Table;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.ModificatorsTests;

public class DoubleStrikeModifierTests
{
    [Fact]
    public void DoubleStrike_ApplyInBuilder_DoesDoubleAttack()
    {
        ICreature attacker = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();

        var applier = new DoubleStrikeApplier();
        ICreature withStrike = applier.Apply(attacker);

        ICreature enemy = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .SetHealth(10)
            .Build();

        withStrike.AttackTarget(enemy);
        Assert.True(enemy.Health < 10);
    }

    [Fact]
    public void DoubleStrike_ApplyOnTable_Works()
    {
        ICreature creaturewithstrike = new CreatureBuilder()
            .SetType(new ChestMimicFactory())
            .AddModifier(c => new DoubleStrikeModifier(c))
            .Build();

        ICreature target = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .SetHealth(6)
            .Build();

        creaturewithstrike.AttackTarget(target);
        Assert.True(target.Health < 6);
    }

    [Fact]
    public void DoubleStrike_ApplyInBattle_Works()
    {
        ICreature attacker = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .Build();

        var applier = new DoubleStrikeApplier();
        ICreature withStrike = applier.Apply(attacker);

        ICreature target = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .SetHealth(10)
            .Build();

        withStrike.AttackTarget(target);
        Assert.True(target.Health <= 8);
    }

    [Fact]
    public void DoubleStrike_TransferFromTableToBattle_PreservesEffect()
    {
        var catalog = new CreatureCatalog();
        ICreature prototype = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .Build();
        catalog.Add("fighter", prototype);

        var playerTable = new PlayerTable(catalog);
        playerTable.AddCreatureFromCatalog("fighter");

        var applier = new DoubleStrikeApplier();
        playerTable.ApplyModifier(0, applier);

        IBattleCreature battleCreature = playerTable.GetBattleCreature(0);

        ICreature target = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .SetHealth(10)
            .Build();

        battleCreature.AttackTarget(target);
        Assert.True(target.Health < 10);
    }
}
