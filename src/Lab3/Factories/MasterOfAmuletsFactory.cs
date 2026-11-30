using Itmo.ObjectOrientedProgramming.Lab3.Modifiicators;
using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Factories;

public class MasterOfAmuletsFactory : ICreatureFactory
{
    public int DefaultAttack => 5;

    public int DefaultHealth => 2;

    public ICreature Create(int attack, int health)
    {
        ICreature baseCreature = MasterOfAmuletsCreature.Create(attack, health);
        ICreature withShield = new MagicShieldModifier(baseCreature);
        ICreature withMastery = new DoubleStrikeModifier(withShield);
        return withMastery;
    }
}