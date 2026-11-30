namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public interface ICreature : IPrototype<ICreature>
{
    int Attack { get; }

    int Health { get; }

    bool IsAlive { get; }

    void AttackTarget(ICreature target);

    void TakeDamage(int amount);

    void ModifyAttack(int delta);

    void ModifyHealth(int delta);
}