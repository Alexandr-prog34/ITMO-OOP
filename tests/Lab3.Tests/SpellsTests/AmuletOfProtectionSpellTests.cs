using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Interfacesunits;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Table;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.SpellsTests;

public class AmuletOfProtectionSpellTests
{
    [Fact]
    public void AmuletOfProtection_AppliedOnTableOnly_EffectTransfersToBattle()
    {
        var catalog = new CreatureCatalog();
        ICreature prototype = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();
        catalog.Add("analyst", prototype);

        var playerTable = new PlayerTable(catalog);
        playerTable.AddCreatureFromCatalog("analyst");

        playerTable.ApplySpell(0, c => new AmuletOfProtectionSpell(c));

        ITableCreature onTable = playerTable[0];
        onTable.TakeDamage(99);
        Assert.Equal(4, onTable.Health);

        IBattleCreature inBattle = playerTable.GetBattleCreature(0);

        inBattle.TakeDamage(2);
        Assert.Equal(4, inBattle.Health);
    }
}
