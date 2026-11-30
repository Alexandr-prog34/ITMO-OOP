using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class StaminaPotionSpell : SpellBase
{
    private const int HealthBonus = 5;

    public StaminaPotionSpell(ICreature inner) : base(inner) { }

    public override int Health => Inner.Health + HealthBonus;

    public override ICreature Clone() => new StaminaPotionSpell(Inner.Clone());
}
