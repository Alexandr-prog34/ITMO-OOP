using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Factories;

public class ChestMimicFactory : ICreatureFactory
{
    public int DefaultAttack => 1;

    public int DefaultHealth => 1;

    public ICreature Create(int attack, int health)
    {
        return ChestMimicCreature.Create(attack, health);
    }
}