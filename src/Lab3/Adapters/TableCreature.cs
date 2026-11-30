using Itmo.ObjectOrientedProgramming.Lab3.Interfacesunits;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Adapters;

public class TableCreature : CreatureAdapter, ITableCreature
{
    public TableCreature(ICreature creature) : base(creature) { }

    public void ApplySpell(SpellBase spell)
    {
        ArgumentNullException.ThrowIfNull(spell);
        Inner = spell;
    }

    public override ICreature Clone()
    {
        return new TableCreature(Inner.Clone());
    }
}