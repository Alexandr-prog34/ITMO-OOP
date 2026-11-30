using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Fight;
using Itmo.ObjectOrientedProgramming.Lab3.Table;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.BattleTests;

public class BattleDrawTests
{
    [Fact]
    public void Battle_BothPlayersHaveNoCreatures_ResultsInDraw()
    {
        var catalog = new CreatureCatalog();

        var player1Table = new PlayerTable(catalog);
        var player2Table = new PlayerTable(catalog);

        var battle = new Battle(player1Table, player2Table);
        Player? winner = battle.Fight();

        Assert.Null(winner);
    }
}
