using System;
using System.Collections.Generic;
using System.Linq;
using Psycko.Core.Domain;

namespace Psycko.Core.Domain.Exchange
{
    /// <summary>Décisions métier de la phase d'échange pré-partie.</summary>
    public static class PreGameExchange
    {
        public static PreGameExchangeResolution Swap(
            PreGameExchangeState state, int playerId, ExchangeChoice choice)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            if (state.IsClosed)
                return PreGameExchangeResolution.Rejected(state, ExchangeRejectionReason.ExchangeClosed);

            int index = FindPlayerIndex(state.Players, playerId);
            if (index < 0)
                return PreGameExchangeResolution.Rejected(state, ExchangeRejectionReason.UnknownPlayer);
            if (state.IsReady(playerId))
                return PreGameExchangeResolution.Rejected(state, ExchangeRejectionReason.PlayerAlreadyReady);

            Player player = state.Players[index];
            int handIndex = IndexOf(player.Hand, choice.HandCard);
            if (handIndex < 0)
                return PreGameExchangeResolution.Rejected(state, ExchangeRejectionReason.HandCardNotFound);
            int faceUpIndex = IndexOf(player.FaceUp, choice.FaceUpCard);
            if (faceUpIndex < 0)
                return PreGameExchangeResolution.Rejected(state, ExchangeRejectionReason.FaceUpCardNotFound);

            var hand = player.Hand.ToList();
            var faceUp = player.FaceUp.ToList();
            hand[handIndex] = choice.FaceUpCard;
            faceUp[faceUpIndex] = choice.HandCard;
            var players = state.Players.ToList();
            players[index] = player.WithHand(hand).WithFaceUp(faceUp);
            return PreGameExchangeResolution.Accepted(state.WithPlayers(players));
        }

        public static PreGameExchangeResolution MarkReady(PreGameExchangeState state, int playerId)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            if (state.IsClosed)
                return PreGameExchangeResolution.Rejected(state, ExchangeRejectionReason.ExchangeClosed);
            if (FindPlayerIndex(state.Players, playerId) < 0)
                return PreGameExchangeResolution.Rejected(state, ExchangeRejectionReason.UnknownPlayer);
            if (state.IsReady(playerId))
                return PreGameExchangeResolution.Rejected(state, ExchangeRejectionReason.PlayerAlreadyReady);
            return PreGameExchangeResolution.Accepted(state.WithReady(playerId));
        }

        public static PreGameExchangeState Finish(PreGameExchangeState state)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            return state.WithClosed();
        }

        public static GameState CreateGameState(PreGameExchangeState state)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            if (!state.IsClosed)
                throw new InvalidOperationException("L'échange doit être fermé avant la création de la partie.");
            return GameState.CreateInitial(state.Players, state.DrawPile);
        }

        private static int FindPlayerIndex(IReadOnlyList<Player> players, int playerId)
        {
            for (int i = 0; i < players.Count; i++)
                if (players[i].Id == playerId) return i;
            return -1;
        }

        private static int IndexOf(IReadOnlyList<Card> cards, Card card)
        {
            for (int i = 0; i < cards.Count; i++)
                if (ReferenceEquals(cards[i], card)) return i;
            return -1;
        }
    }

    /// <summary>Résultat immuable d'une opération de phase d'échange.</summary>
    public sealed class PreGameExchangeResolution
    {
        public bool IsAccepted { get; }
        public PreGameExchangeState State { get; }
        public ExchangeRejectionReason RejectionReason { get; }

        private PreGameExchangeResolution(bool isAccepted, PreGameExchangeState state, ExchangeRejectionReason reason)
        {
            IsAccepted = isAccepted;
            State = state;
            RejectionReason = reason;
        }

        internal static PreGameExchangeResolution Accepted(PreGameExchangeState state)
            => new PreGameExchangeResolution(true, state, ExchangeRejectionReason.None);

        internal static PreGameExchangeResolution Rejected(PreGameExchangeState state, ExchangeRejectionReason reason)
            => new PreGameExchangeResolution(false, state, reason);
    }
}
