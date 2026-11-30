using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Interfacesunits;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Table;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.SpellsTests;

public class StaminaPotionSpellTests
{
    [Fact]
    public void StaminaPotion_AppliedOnTableOnly_EffectTransfersToBattle()
    {
        var catalog = new CreatureCatalog();
        ICreature prototype = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .Build();
        catalog.Add("fighter", prototype);

        var playerTable = new PlayerTable(catalog);
        playerTable.AddCreatureFromCatalog("fighter");

        playerTable.ApplySpell(0, c => new StaminaPotionSpell(c));

        ITableCreature onTable = playerTable[0];
        Assert.Equal(1, onTable.Attack);
        Assert.Equal(11, onTable.Health);

        IBattleCreature inBattle = playerTable.GetBattleCreature(0);

        Assert.Equal(1, inBattle.Attack);
        Assert.Equal(11, inBattle.Health);
    }
}
