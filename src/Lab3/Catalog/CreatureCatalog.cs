using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class CreatureCatalog : ICreatureCatalog
{
    private readonly Dictionary<string, ICreature> _prototypes = new();

    public void Add(string name, ICreature creature)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));

        ArgumentNullException.ThrowIfNull(creature);

        _prototypes[name] = creature;
    }

    public ICreature Create(string name)
    {
        if (!_prototypes.ContainsKey(name))
            throw new InvalidOperationException($"Creature '{name}' not found in catalog.");

        return _prototypes[name].Clone();
    }

    public bool Contains(string name)
    {
        return _prototypes.ContainsKey(name);
    }

    public void Remove(string name)
    {
        if (!_prototypes.ContainsKey(name))
            throw new InvalidOperationException($"Creature '{name}' not found in catalog.");

        _prototypes.Remove(name);
    }
}
