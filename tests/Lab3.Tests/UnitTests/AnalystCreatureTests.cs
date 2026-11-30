using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.UnitTests;

public class AnalystCreatureTests
{
    [Fact]
    public void Analyst_CreatedWithCorrectStats()
    {
        ICreature analyst = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();

        Assert.Equal(2, analyst.Attack);
        Assert.Equal(4, analyst.Health);
        Assert.True(analyst.IsAlive);
    }

    [Fact]
    public void Analyst_FirstAttack_IncreasesAttackBy2()
    {
        ICreature analyst = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();

        ICreature target = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .SetHealth(10)
            .Build();

        analyst.AttackTarget(target);

        Assert.Equal(4, analyst.Attack);
        Assert.Equal(6, target.Health);
    }

    [Fact]
    public void Analyst_SecondAttack_IncreasesAttackAgain()
    {
        ICreature analyst = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();

        ICreature target = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .SetHealth(20)
            .Build();

        analyst.AttackTarget(target);
        analyst.AttackTarget(target);

        Assert.Equal(6, analyst.Attack);
        Assert.Equal(10, target.Health);
    }

    [Fact]
    public void Analyst_TakesLethalDamage_Dies()
    {
        ICreature analyst = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();

        analyst.TakeDamage(10);

        Assert.False(analyst.IsAlive);
        Assert.Equal(0, analyst.Health);
    }

    [Fact]
    public void Analyst_TakesPartialDamage_StaysAlive()
    {
        ICreature analyst = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();

        analyst.TakeDamage(2);

        Assert.True(analyst.IsAlive);
        Assert.Equal(2, analyst.Health);
    }

    [Fact]
    public void Analyst_DeadCreature_CannotAttack()
    {
        ICreature analyst = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();

        ICreature target = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .SetHealth(10)
                .Build();

        analyst.TakeDamage(10);
        analyst.AttackTarget(target);

        Assert.False(analyst.IsAlive);
        Assert.Equal(10, target.Health);
    }

    [Fact]
    public void Analyst_MultipleAttacks_IncreasesAttackCorrectly()
    {
        ICreature analyst = new CreatureBuilder()
            .SetType(new AnalystFactory())
            .Build();

        ICreature target = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .SetHealth(50)
            .Build();

        analyst.AttackTarget(target);
        analyst.AttackTarget(target);
        analyst.AttackTarget(target);

        Assert.Equal(8, analyst.Attack);
        Assert.Equal(32, target.Health);
    }
}
