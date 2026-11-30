using Itmo.ObjectOrientedProgramming.Lab3.Interfacesunits;
using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Adapters;

public class BattleCreature : CreatureAdapter, IBattleCreature
{
    public BattleCreature(ICreature creature) : base(creature) { }

    public override ICreature Clone() => new BattleCreature(Inner.Clone());
}