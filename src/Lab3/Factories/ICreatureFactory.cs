using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Factories;

public interface ICreatureFactory
{
    int DefaultAttack { get; }

    int DefaultHealth { get; }

    ICreature Create(int attack, int health);
}