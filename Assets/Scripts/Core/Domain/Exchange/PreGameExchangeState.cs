using System;
using System.Collections.Generic;
using System.Linq;

namespace Psycko.Core.Domain.Exchange
{
    /// <summary>État immuable de la phase d'échange pré-partie.</summary>
    public sealed class PreGameExchangeState
    {
        private readonly List<Player> _players;
        private readonly List<Card> _drawPile;
        private readonly HashSet<int> _readyIds;

        public IReadOnlyList<Player> Players => _players.AsReadOnly();
        public IReadOnlyList<Card> DrawPile => _drawPile.AsReadOnly();
        public IReadOnlyCollection<int> ReadyPlayerIds => _readyIds;
        public bool IsClosed { get; }
        public bool IsReady(int playerId) => _readyIds.Contains(playerId);
        public bool AllReady => _players.All(player => _readyIds.Contains(player.Id));

        public PreGameExchangeState(
            IEnumerable<Player> players,
            IEnumerable<Card> drawPile,
            IEnumerable<int> readyPlayerIds = null,
            bool isClosed = false)
        {
            if (players == null) throw new ArgumentNullException(nameof(players));
            if (drawPile == null) throw new ArgumentNullException(nameof(drawPile));
            _players = players.ToList();
            _drawPile = drawPile.ToList();
            _readyIds = new HashSet<int>(readyPlayerIds ?? Enumerable.Empty<int>());
            IsClosed = isClosed;
        }

        public PreGameExchangeState WithPlayers(IEnumerable<Player> players)
            => new PreGameExchangeState(players, _drawPile, _readyIds, IsClosed);

        public PreGameExchangeState WithReady(int playerId)
        {
            var ready = new HashSet<int>(_readyIds) { playerId };
            return new PreGameExchangeState(_players, _drawPile, ready, IsClosed);
        }

        public PreGameExchangeState WithClosed()
            => new PreGameExchangeState(_players, _drawPile, _readyIds, true);
    }
}
