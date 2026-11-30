using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiicators;

public sealed class DoubleStrikeModifier : CreatureModifierBase
{
    public DoubleStrikeModifier(ICreature inner) : base(inner) { }

    public override void AttackTarget(ICreature target)
    {
        if (!IsAlive || Attack <= 0) return;

        Inner.AttackTarget(target);

        if (Inner.IsAlive && Inner.Attack > 0)
            Inner.AttackTarget(target);
    }

    public override ICreature Clone()
    {
        ICreature clone = Inner.Clone();
        return new DoubleStrikeModifier(clone);
    }
}