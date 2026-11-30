namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class AnalystCreature : CreatureBase
{
    private AnalystCreature(int attack, int health) : base(attack, health) { }

    public static AnalystCreature Create(int attack, int health)
    {
        return new AnalystCreature(attack, health);
    }

    public override void AttackTarget(ICreature target)
    {
        if (!IsAlive || Attack <= 0) return;

        ModifyAttack(2);

        base.AttackTarget(target);
    }

    public override ICreature Clone()
    {
        return new AnalystCreature(Attack, Health);
    }
}
