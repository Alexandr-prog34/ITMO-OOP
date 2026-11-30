using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Interfacesunits;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Table;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.SpellsTests;

public class PowerPotionSpellTest
{
    [Fact]
    public void PowerPotion_AppliedOnTableOnly_EffectTransfersToBattle_CannotApplyInBattle()
    {
        var catalog = new CreatureCatalog();
        ICreature prototype = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();
        catalog.Add("analyst", prototype);

        var playerTable = new PlayerTable(catalog);
        playerTable.AddCreatureFromCatalog("analyst");

        playerTable.ApplySpell(0, c => new PowerPotionSpell(c));

        ITableCreature onTable = playerTable[0];
        Assert.Equal(7, onTable.Attack);
        Assert.Equal(4, onTable.Health);

        IBattleCreature inBattle = playerTable.GetBattleCreature(0);

        Assert.Equal(7, inBattle.Attack);
        Assert.Equal(4, inBattle.Health);
    }
}
