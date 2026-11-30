using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Fight;
using Itmo.ObjectOrientedProgramming.Lab3.Table;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.BattleTests;

public class BattlePlayer2WinsTests
{
    [Fact]
    public void Battle_TwoPlayers_OneCreatureEach_Player2Wins()
    {
        var catalog = new CreatureCatalog();

        ICreature weakCreature = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();
        catalog.Add("analyst", weakCreature);

        ICreature strongCreature = new CreatureBuilder()
            .SetType(new MasterOfAmuletsFactory())
            .Build();
        catalog.Add("master", strongCreature);

        var player1Table = new PlayerTable(catalog);
        player1Table.AddCreatureFromCatalog("analyst");

        var player2Table = new PlayerTable(catalog);
        player2Table.AddCreatureFromCatalog("master");

        var battle = new Battle(player1Table, player2Table);
        Player? winner = battle.Fight();

        Assert.NotNull(winner);
        Assert.Equal("Player 2", winner.Name);
        Assert.True(winner.HasAliveCreatures());
    }
}
