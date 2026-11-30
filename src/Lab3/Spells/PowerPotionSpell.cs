using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class PowerPotionSpell : SpellBase
{
    private const int AttackBonus = 5;

    public PowerPotionSpell(ICreature inner) : base(inner) { }

    public override int Attack => Inner.Attack + AttackBonus;

    public override ICreature Clone() => new PowerPotionSpell(Inner.Clone());
}