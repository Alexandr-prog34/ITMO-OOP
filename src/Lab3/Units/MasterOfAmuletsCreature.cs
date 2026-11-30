namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class MasterOfAmuletsCreature : CreatureBase
{
    private MasterOfAmuletsCreature(int attack, int health) : base(attack, health) { }

    public static MasterOfAmuletsCreature Create(int attack, int health)
    {
        return new MasterOfAmuletsCreature(attack, health);
    }

    public override ICreature Clone()
    {
        return new MasterOfAmuletsCreature(Attack, Health);
    }
}
