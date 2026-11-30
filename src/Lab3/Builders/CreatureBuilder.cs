using Itmo.ObjectOrientedProgramming.Lab3.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

public class CreatureBuilder
{
    private readonly List<Func<ICreature, ICreature>> _modifiers = new();
    private ICreatureFactory? _factory;
    private int? _attack;
    private int? _health;

    public CreatureBuilder SetType(ICreatureFactory factory)
    {
        _factory = factory;
        return this;
    }

    public CreatureBuilder SetAttack(int attack)
    {
        _attack = attack;
        return this;
    }

    public CreatureBuilder SetHealth(int health)
    {
        _health = health;
        return this;
    }

    public CreatureBuilder AddModifier(Func<ICreature, ICreature> modifier)
    {
        _modifiers.Add(modifier);
        return this;
    }

    public ICreature Build()
    {
        if (_factory == null)
            throw new InvalidOperationException("Type must be specified with SetType.");

        int finalAttack = _attack ?? _factory.DefaultAttack;
        int finalHealth = _health ?? _factory.DefaultHealth;

        ICreature creature = _factory.Create(finalAttack, finalHealth);

        foreach (Func<ICreature, ICreature> modifier in _modifiers)
            creature = modifier(creature);

        return creature;
    }
}