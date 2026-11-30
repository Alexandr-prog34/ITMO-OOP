using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Interfacesunits;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Table;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.SpellsTests;

public class MagicMirrorSpellTests
{
    [Fact]
    public void MagicMirror_AppliedOnTableOnly_EffectTransfersToBattle()
    {
        var catalog = new CreatureCatalog();
        ICreature prototype = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();
        catalog.Add("analyst", prototype);

        var playerTable = new PlayerTable(catalog);
        playerTable.AddCreatureFromCatalog("analyst");

        playerTable.ApplySpell(0, c => new MagicMirrorSpell(c));

        ITableCreature onTable = playerTable[0];
        Assert.Equal(4, onTable.Attack);
        Assert.Equal(2, onTable.Health);

        IBattleCreature inBattle = playerTable.GetBattleCreature(0);

        Assert.Equal(4, inBattle.Attack);
        Assert.Equal(2, inBattle.Health);
    }
}
