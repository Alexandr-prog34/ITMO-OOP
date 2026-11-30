namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public abstract class CreatureBase : ICreature
{
    public int Attack { get; protected set; }

    public int Health { get; protected set; }

    public bool IsAlive => Health > 0;

    protected CreatureBase(int attack, int health)
    {
        Attack = attack;
        Health = health;
    }

    public virtual void AttackTarget(ICreature target)
    {
        if (!IsAlive || Attack <= 0) return;
        target.TakeDamage(Attack);
    }

    public virtual void TakeDamage(int amount)
    {
        if (!IsAlive) return;
        if (amount < 0) amount = 0;
        Health = Math.Max(0, Health - amount);
    }

    public virtual void ModifyAttack(int delta)
    {
        Attack = Math.Max(0, Attack + delta);
    }

    public virtual void ModifyHealth(int delta)
    {
        Health = Math.Max(0, Health + delta);
    }

    public abstract ICreature Clone();
}