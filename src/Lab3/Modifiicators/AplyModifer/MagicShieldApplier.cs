using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiicators.AplyModifer;

public class MagicShieldApplier : IModifierApplier
{
    public ICreature Apply(ICreature creature)
    {
        return new MagicShieldModifier(creature);
    }
}