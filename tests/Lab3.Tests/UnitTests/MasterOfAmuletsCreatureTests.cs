using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.UnitTests;

public class MasterOfAmuletsCreatureTests
{
    [Fact]
    public void MasterOfAmulets_CreatedWithCorrectStats_AndModifiers()
    {
        ICreature master = new CreatureBuilder()
            .SetType(new MasterOfAmuletsFactory())
            .Build();

        Assert.Equal(5, master.Attack);
        Assert.Equal(2, master.Health);
        Assert.True(master.IsAlive);

        master.TakeDamage(100);
        Assert.Equal(2, master.Health);

        master.TakeDamage(1);
        Assert.Equal(1, master.Health);
    }

    [Fact]
    public void MasterOfAmulets_DoubleStrike_ModifierWorksOnAttack()
    {
        ICreature master = new CreatureBuilder()
            .SetType(new MasterOfAmuletsFactory())
            .Build();

        ICreature enemy = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .SetHealth(20)
            .Build();

        master.AttackTarget(enemy);

        Assert.Equal(10, enemy.Health);

        master.AttackTarget(enemy);

        Assert.Equal(0, enemy.Health);
    }

    [Fact]
    public void MasterOfAmulets_AttackTwice_KillsLowHpTarget()
    {
        ICreature master = new CreatureBuilder()
            .SetType(new MasterOfAmuletsFactory())
            .Build();

        ICreature enemy = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .SetHealth(6)
            .Build();

        master.TakeDamage(1);
        master.AttackTarget(enemy);

        Assert.False(enemy.IsAlive);
        Assert.Equal(0, enemy.Health);
    }

    [Fact]
    public void MasterOfAmulets_Clone_PreservesModifiers()
    {
        ICreature master = new CreatureBuilder()
            .SetType(new MasterOfAmuletsFactory())
            .Build();
        ICreature clone = master.Clone();

        clone.TakeDamage(100);
        Assert.Equal(2, clone.Health);

        clone.TakeDamage(2);
        Assert.Equal(0, clone.Health);
        Assert.False(clone.IsAlive);
    }
}
