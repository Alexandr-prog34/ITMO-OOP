using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiicators.AplyModifer;

public class DoubleStrikeApplier : IModifierApplier
{
    public ICreature Apply(ICreature creature)
    {
        return new DoubleStrikeModifier(creature);
    }
}