using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Interfacesunits;

public interface ITableCreature : ICreature
{
    void ApplySpell(SpellBase spell);
}