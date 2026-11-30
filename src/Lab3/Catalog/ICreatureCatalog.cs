using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public interface ICreatureCatalog
{
    void Add(string name, ICreature creature);

    ICreature Create(string name);

    bool Contains(string name);

    void Remove(string name);
}
