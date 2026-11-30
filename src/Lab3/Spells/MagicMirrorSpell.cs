using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class MagicMirrorSpell : SpellBase
{
    internal MagicMirrorSpell(ICreature inner) : base(inner) { }

    public override int Attack => Inner.Health;

    public override int Health => Inner.Attack;

    public override ICreature Clone() => new MagicMirrorSpell(Inner.Clone());
}
