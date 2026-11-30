using Itmo.ObjectOrientedProgramming.Lab3.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.UnitTests;

public class ChestMimicCreatureTests
{
    [Fact]
    public void Chest_With_Correct_Stats()
    {
        ICreature chest = new CreatureBuilder()
        .SetType(new ChestMimicFactory())
        .Build();
        Assert.Equal(1, chest.Attack);
        Assert.Equal(1, chest.Health);
    }

    [Fact]
    public void ChestMimic_CopiesStrongerTargetStats()
    {
        ICreature chest = new CreatureBuilder()
            .SetType(new ChestMimicFactory())
            .Build();
        ICreature target = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .SetAttack(5)
            .SetHealth(7)
            .Build();

        chest.AttackTarget(target);

        Assert.Equal(5, chest.Attack);
        Assert.Equal(7, chest.Health);
    }

    [Fact]
    public void ChestMimic_DoesNotCopyWeakerTargetStats()
    {
        ICreature chest = new CreatureBuilder()
            .SetType(new ChestMimicFactory())
            .SetAttack(8)
            .SetHealth(10)
            .Build();
        ICreature target = new CreatureBuilder()
            .SetType(new AngryFighterFactory())
            .SetAttack(2)
            .SetHealth(5)
            .Build();

        chest.AttackTarget(target);

        Assert.Equal(8, chest.Attack);
        Assert.Equal(10, chest.Health);
    }

    [Fact]
    public void ChestMimic_CanBeCloned()
    {
        ICreature chest = new CreatureBuilder()
            .SetType(new ChestMimicFactory())
            .Build();

        ICreature clone = chest.Clone();
        clone.TakeDamage(1);
        Assert.Equal(1, chest.Health);
        Assert.Equal(0, clone.Health);
    }
}