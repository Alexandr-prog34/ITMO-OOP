using Itmo.ObjectOrientedProgramming.Lab3.Adapters;
using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Interfacesunits;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiicators.AplyModifer;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Table;

public class PlayerTable
{
    private const int MaxCreatures = 7;
    private readonly List<ITableCreature> _creatures = new();
    private readonly ICreatureCatalog _catalog;

    public PlayerTable(ICreatureCatalog catalog)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    }

    public void AddCreatureFromCatalog(string creatureName)
    {
        if (_creatures.Count >= MaxCreatures)
            throw new InvalidOperationException($"Cannot add more than {MaxCreatures} creatures.");

        ICreature creature = _catalog.Create(creatureName);
        _creatures.Add(new TableCreature(creature));
    }

    public void ApplySpell(int index, Func<ICreature, SpellBase> spellFactory)
    {
        ICreature current = _creatures[index];
        SpellBase spell = spellFactory(current);

        _creatures[index] = new TableCreature(spell);
    }

    public IBattleCreature GetBattleCreature(int index)
    {
        if (index < 0 || index >= _creatures.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        return new BattleCreature(_creatures[index].Clone());
    }

    public void ApplyModifier(int index, IModifierApplier applier)
    {
        if (index < 0 || index >= _creatures.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        ICreature current = _creatures[index];
        ICreature modified = applier.Apply(current);
        _creatures[index] = new TableCreature(modified);
    }

    public ITableCreature this[int index] => _creatures[index];

    public int Count => _creatures.Count;
}
