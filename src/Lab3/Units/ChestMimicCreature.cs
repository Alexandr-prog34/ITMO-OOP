namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class ChestMimicCreature : CreatureBase
{
    private ChestMimicCreature(int attack, int health) : base(attack, health) { }

    public static ChestMimicCreature Create(int attack, int health)
    {
        return new ChestMimicCreature(attack, health);
    }

    public override void AttackTarget(ICreature target)
    {
        if (!IsAlive || Attack <= 0) return;

        int newAttack = Math.Max(Attack, target.Attack);
        int newHealth = Math.Max(Health, target.Health);

        ModifyAttack(newAttack - Attack);
        ModifyHealth(newHealth - Health);

        base.AttackTarget(target);
    }

    public override ICreature Clone()
    {
        return new ChestMimicCreature(Attack, Health);
    }
}
