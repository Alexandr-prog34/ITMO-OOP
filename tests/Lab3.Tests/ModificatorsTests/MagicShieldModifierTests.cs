using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Interfacesunits;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiicators.AplyModifer;
using Itmo.ObjectOrientedProgramming.Lab3.Table;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.ModificatorsTests;

public class MagicShieldModifierTests
{
    [Fact]
    public void MagicShield_ApplyInBuilder_BlocksFirstDamage()
    {
        ICreature creature = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();

        var applier = new MagicShieldApplier();
        ICreature shielded = applier.Apply(creature);

        shielded.TakeDamage(100);
        Assert.Equal(4, shielded.Health);

        shielded.TakeDamage(2);
        Assert.Equal(2, shielded.Health);
    }

    [Fact]
    public void MagicShield_ApplyOnTable_Works()
    {
        ICreature creature = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .Build();

        var applier = new MagicShieldApplier();
        ICreature onTable = applier.Apply(creature);

        onTable.TakeDamage(50);
        Assert.Equal(6, onTable.Health);

        onTable.TakeDamage(3);
        Assert.Equal(3, onTable.Health);
    }

    [Fact]
    public void MagicShield_ApplyInBattle_BlocksFirstHit()
    {
        ICreature creature = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();

        var applier = new MagicShieldApplier();
        ICreature inBattle = applier.Apply(creature);

        inBattle.TakeDamage(10);
        Assert.Equal(4, inBattle.Health);

        inBattle.TakeDamage(4);
        Assert.Equal(0, inBattle.Health);
        Assert.False(inBattle.IsAlive);
    }

    [Fact]
    public void MagicShield_TransferFromTableToBattle_PreservesEffect()
    {
        var catalog = new CreatureCatalog();
        ICreature prototype = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .Build();
        catalog.Add("fighter", prototype);

        var playerTable = new PlayerTable(catalog);
        playerTable.AddCreatureFromCatalog("fighter");

        var applier = new MagicShieldApplier();
        playerTable.ApplyModifier(0, applier);

        playerTable[0].TakeDamage(99);
        Assert.Equal(6, playerTable[0].Health);

        IBattleCreature battleCreature = playerTable.GetBattleCreature(0);

        battleCreature.TakeDamage(10);
        Assert.Equal(6, battleCreature.Health);

        battleCreature.TakeDamage(6);
        Assert.Equal(0, battleCreature.Health);
        Assert.False(battleCreature.IsAlive);
    }
}
