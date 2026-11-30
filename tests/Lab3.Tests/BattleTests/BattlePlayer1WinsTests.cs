using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Fight;
using Itmo.ObjectOrientedProgramming.Lab3.Table;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.BattleTests;

public class BattlePlayer1WinsTests
{
    [Fact]
    public void Battle_TwoPlayers_OneCreatureEach_StrongerPlayerWins()
    {
        var catalog = new CreatureCatalog();

        ICreature strongCreature = new CreatureBuilder()
            .SetType(new MasterOfAmuletsFactory())
            .Build();
        catalog.Add("master", strongCreature);

        ICreature weakCreature = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();
        catalog.Add("analyst", weakCreature);

        var player1Table = new PlayerTable(catalog);
        player1Table.AddCreatureFromCatalog("master");

        var player2Table = new PlayerTable(catalog);
        player2Table.AddCreatureFromCatalog("analyst");

        var battle = new Battle(player1Table, player2Table);
        Player? winner = battle.Fight();

        Assert.NotNull(winner);
        Assert.Equal("Player 1", winner.Name);
        Assert.True(winner.HasAliveCreatures());
    }
}
