namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class ImmortalHorrorCreature : CreatureBase
{
    private bool _hasResurrected;

    private ImmortalHorrorCreature(int attack, int health) : base(attack, health)
    {
        _hasResurrected = false;
    }

    private ImmortalHorrorCreature(int attack, int health, bool hasResurrected) : base(attack, health)
    {
        _hasResurrected = hasResurrected;
    }

    public static ImmortalHorrorCreature Create(int attack, int health)
    {
        return new ImmortalHorrorCreature(attack, health);
    }

    public override void TakeDamage(int amount)
    {
        if (!IsAlive) return;

        if (!_hasResurrected && Health - amount <= 0)
        {
            _hasResurrected = true;
            Health = 1;
            return;
        }

        base.TakeDamage(amount);
    }

    public override ICreature Clone()
    {
        return new ImmortalHorrorCreature(Attack, Health, _hasResurrected);
    }
}
