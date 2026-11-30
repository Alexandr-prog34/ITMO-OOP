using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Factories;

public class AnalystFactory : ICreatureFactory
{
    public int DefaultAttack => 2;

    public int DefaultHealth => 4;

    public ICreature Create(int attack, int health)
    {
        return AnalystCreature.Create(attack, health);
    }
}