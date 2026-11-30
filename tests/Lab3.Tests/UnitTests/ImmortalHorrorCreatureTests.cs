using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.UnitTests;

public class ImmortalHorrorCreatureTests
{
    [Fact]
    public void ImmortalHorror_CreatedWithCorrectStats()
    {
        ICreature horror = new CreatureBuilder()
            .SetType(new ImmortalHorrorFactory())
            .Build();
        Assert.Equal(4, horror.Attack);
        Assert.Equal(4, horror.Health);
        Assert.True(horror.IsAlive);
    }

    [Fact]
    public void ImmortalHorror_SurvivesFirstLethalHitWithOneHp()
    {
        ICreature horror = new CreatureBuilder()
            .SetType(new ImmortalHorrorFactory())
            .Build();
        horror.TakeDamage(10);
        Assert.True(horror.IsAlive);
        Assert.Equal(1, horror.Health);
    }

    [Fact]
    public void ImmortalHorror_DiesAfterSecondLethalHit()
    {
        ICreature horror = new CreatureBuilder()
            .SetType(new ImmortalHorrorFactory())
            .Build();
        horror.TakeDamage(10);
        horror.TakeDamage(10);
        Assert.False(horror.IsAlive);
        Assert.Equal(0, horror.Health);
    }

    [Fact]
    public void ImmortalHorror_TakesNonLethalDamageNormally()
    {
        ICreature horror = new CreatureBuilder()
            .SetType(new ImmortalHorrorFactory())
            .Build();
        horror.TakeDamage(2);
        Assert.Equal(2, horror.Health);
        Assert.True(horror.IsAlive);
    }

    [Fact]
    public void ImmortalHorror_CanBeCloned()
    {
        ICreature horror = new CreatureBuilder()
            .SetType(new ImmortalHorrorFactory())
            .Build();
        ICreature clone = horror.Clone();
        clone.TakeDamage(10);
        Assert.Equal(4, horror.Health);
        Assert.Equal(1, clone.Health);
    }
}
