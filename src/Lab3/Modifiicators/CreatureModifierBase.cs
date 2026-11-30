using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiicators;

public abstract class CreatureModifierBase : ICreature
{
    protected ICreature Inner { get; }

    protected CreatureModifierBase(ICreature inner)
    {
        Inner = inner;
    }

    public virtual int Attack => Inner.Attack;

    public virtual int Health => Inner.Health;

    public virtual bool IsAlive => Inner.IsAlive;

    public virtual void AttackTarget(ICreature target)
    {
        Inner.AttackTarget(target);
    }

    public virtual void TakeDamage(int amount)
    {
        Inner.TakeDamage(amount);
    }

    public virtual void ModifyAttack(int delta)
    {
        Inner.ModifyAttack(delta);
    }

    public virtual void ModifyHealth(int delta)
    {
        Inner.ModifyHealth(delta);
    }

    public abstract ICreature Clone();
}
