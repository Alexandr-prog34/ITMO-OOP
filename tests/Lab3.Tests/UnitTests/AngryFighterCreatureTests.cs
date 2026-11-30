using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.UnitTests;

public class AngryFighterCreatureTests
{
    [Fact]
    public void AngryFighter_CreatedWithCorrectStats()
    {
        ICreature fighter = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .Build();

        Assert.Equal(1, fighter.Attack);
        Assert.Equal(6, fighter.Health);
        Assert.True(fighter.IsAlive);
    }

    [Fact]
    public void AngryFighter_TakesDamageButStaysAlive_DoublesAttack()
    {
        ICreature fighter = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .Build();

        fighter.TakeDamage(3);

        Assert.Equal(2, fighter.Attack);
        Assert.Equal(3, fighter.Health);
        Assert.True(fighter.IsAlive);
    }

    [Fact]
    public void AngryFighter_TakesLethalDamage_DoesNotDoubleAttack()
    {
        ICreature fighter = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .Build();

        fighter.TakeDamage(6);

        Assert.Equal(1, fighter.Attack);
        Assert.Equal(0, fighter.Health);
        Assert.False(fighter.IsAlive);
    }

    [Fact]
    public void AngryFighter_MultipleDamageHits_DoublesAttackOnlyOnce()
    {
        ICreature fighter = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .Build();

        fighter.TakeDamage(2);
        fighter.TakeDamage(1);

        Assert.Equal(4, fighter.Attack);
        Assert.Equal(3, fighter.Health);
    }

    [Fact]
    public void AngryFighter_Clone_CreatesIndependentCopy()
    {
        ICreature fighter = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .Build();

        ICreature clone = fighter.Clone();
        clone.TakeDamage(3);

        Assert.Equal(6, fighter.Health);
        Assert.Equal(1, fighter.Attack);
        Assert.Equal(3, clone.Health);
        Assert.Equal(2, clone.Attack);
    }

    [Fact]
    public void AngryFighter_AttacksNormally()
    {
        ICreature fighter = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .Build();

        ICreature target = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .SetHealth(10)
            .Build();

        fighter.AttackTarget(target);

        Assert.Equal(9, target.Health);
    }
}
