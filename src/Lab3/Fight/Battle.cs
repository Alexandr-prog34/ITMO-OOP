using Itmo.ObjectOrientedProgramming.Lab3.Interfacesunits;
using Itmo.ObjectOrientedProgramming.Lab3.Table;

namespace Itmo.ObjectOrientedProgramming.Lab3.Fight;

public class Battle
{
    private readonly List<Player> _players;

    public Battle(params PlayerTable[] tables)
    {
        if (tables == null || tables.Length < 2)
            throw new ArgumentException("Battle requires at least 2 players");

        _players = new List<Player>();
        for (int i = 0; i < tables.Length; i++)
        {
            _players.Add(new Player($"Player {i + 1}", tables[i]));
        }
    }

    public Player? Fight()
    {
        int currentPlayerIndex = 0;
        int consecutivePasses = 0;

        while (true)
        {
            var activePlayers = _players.Where(p => p.HasAliveCreatures()).ToList();

            if (activePlayers.Count == 0)
                return null;

            if (activePlayers.Count == 1)
                return activePlayers[0];

            Player attacker = _players[currentPlayerIndex];
            IBattleCreature? attackingCreature = attacker.GetAliveCreature();

            Player? defender = GetNextDefender(currentPlayerIndex);

            if (attackingCreature == null)
            {
                consecutivePasses++;

                if (consecutivePasses >= _players.Count)
                {
                    return null;
                }
            }
            else if (defender == null || !defender.HasAliveCreatures())
            {
                return attacker;
            }
            else
            {
                IBattleCreature? defendingCreature = defender.GetAliveCreature();
                if (defendingCreature != null)
                {
                    attackingCreature.AttackTarget(defendingCreature);
                }

                consecutivePasses = 0;
            }

            currentPlayerIndex = (currentPlayerIndex + 1) % _players.Count;
        }
    }

    private Player? GetNextDefender(int attackerIndex)
    {
        for (int i = 1; i < _players.Count; i++)
        {
            int defenderIndex = (attackerIndex + i) % _players.Count;
            Player defender = _players[defenderIndex];
            if (defender.HasAliveCreatures())
                return defender;
        }

        return null;
    }
}
