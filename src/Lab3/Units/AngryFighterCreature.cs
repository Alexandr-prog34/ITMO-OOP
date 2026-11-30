namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class AngryFighterCreature : CreatureBase
{
    private AngryFighterCreature(int attack, int health) : base(attack, health) { }

    public static AngryFighterCreature Create(int attack, int health)
    {
        return new AngryFighterCreature(attack, health);
    }

    public override void TakeDamage(int amount)
    {
        if (!IsAlive) return;

        if (Health - amount > 0)
        {
            Attack *= 2;
        }

        base.TakeDamage(amount);
    }

    public override ICreature Clone()
    {
        return new AngryFighterCreature(Attack, Health);
    }
}