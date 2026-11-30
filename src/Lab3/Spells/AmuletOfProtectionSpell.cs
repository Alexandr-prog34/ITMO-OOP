using Itmo.ObjectOrientedProgramming.Lab3.Modifiicators;
using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class AmuletOfProtectionSpell : SpellBase
{
    internal AmuletOfProtectionSpell(ICreature inner) : base(new MagicShieldModifier(inner)) { }

    public override ICreature Clone()
        => new AmuletOfProtectionSpell(Inner.Clone());
}
