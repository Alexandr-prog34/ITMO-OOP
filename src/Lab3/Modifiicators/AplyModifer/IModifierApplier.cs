using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiicators.AplyModifer;

public interface IModifierApplier
{
    ICreature Apply(ICreature creature);
}