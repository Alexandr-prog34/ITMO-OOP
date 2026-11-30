using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Factories;

public class ImmortalHorrorFactory : ICreatureFactory
{
    public int DefaultAttack => 4;

    public int DefaultHealth => 4;

    public ICreature Create(int attack, int health)
    {
        return ImmortalHorrorCreature.Create(attack, health);
    }
}