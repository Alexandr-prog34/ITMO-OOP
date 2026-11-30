using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiicators;

public sealed class MagicShieldModifier : CreatureModifierBase
{
    private bool _isActive;

    public MagicShieldModifier(ICreature inner) : base(inner)
    {
        _isActive = true;
    }

    public override void TakeDamage(int amount)
    {
        if (_isActive)
        {
            _isActive = false;
            return;
        }

        base.TakeDamage(amount);
    }

    public override ICreature Clone()
    {
        ICreature clone = Inner.Clone();
        return new MagicShieldModifier(clone);
    }
}
