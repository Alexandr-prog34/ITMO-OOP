using Itmo.ObjectOrientedProgramming.Lab3.Adapters;
using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public abstract class SpellBase : CreatureAdapter
{
    protected SpellBase(ICreature inner) : base(inner) { }
}