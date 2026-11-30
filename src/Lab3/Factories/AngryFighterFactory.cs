using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Factories;

public class AngryFighterFactory : ICreatureFactory
{
    public int DefaultAttack => 1;

    public int DefaultHealth => 6;

    public ICreature Create(int attack, int health)
    {
        return AngryFighterCreature.Create(attack, health);
    }
}