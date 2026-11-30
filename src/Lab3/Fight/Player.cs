using Itmo.ObjectOrientedProgramming.Lab3.Interfacesunits;
using Itmo.ObjectOrientedProgramming.Lab3.Table;

namespace Itmo.ObjectOrientedProgramming.Lab3.Fight;

public class Player
{
    private readonly List<IBattleCreature> _creatures;

    public string Name { get; }

    public Player(string name, PlayerTable table)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        ArgumentNullException.ThrowIfNull(table);

        _creatures = new List<IBattleCreature>();
        for (int i = 0; i < table.Count; i++)
        {
            _creatures.Add(table.GetBattleCreature(i));
        }
    }

    public IBattleCreature? GetAliveCreature()
    {
        return _creatures.FirstOrDefault(c => c.IsAlive);
    }

    public bool HasAliveCreatures()
    {
        return _creatures.Any(c => c.IsAlive);
    }
}
