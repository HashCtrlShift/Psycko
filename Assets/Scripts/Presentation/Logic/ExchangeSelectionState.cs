using System;
using System.Collections.Generic;
using System.Linq;
using Psycko.Core.Domain;
using Psycko.Core.Domain.Exchange;

namespace Psycko.Presentation.Logic
{
    /// <summary>État local pur C# de sélection et de présentation des échanges pré-partie.</summary>
    public sealed class ExchangeSelectionState
    {
        private readonly List<Card> _hand;
        private readonly List<Card> _faceUp;
        private readonly List<ExchangeChoice> _completed = new List<ExchangeChoice>();
        private Card _pendingHand;
        private Card _pendingFaceUp;

        /// <summary>Émis immédiatement après chaque permutation locale validée.</summary>
        public event Action<ExchangeChoice> ExchangeApplied;

        public ExchangeSelectionState(IEnumerable<Card> hand, IEnumerable<Card> faceUp)
        {
            _hand = new List<Card>(hand ?? Enumerable.Empty<Card>());
            _faceUp = new List<Card>(faceUp ?? Enumerable.Empty<Card>());
        }

        public IReadOnlyList<Card> Hand => _hand.AsReadOnly();
        public IReadOnlyList<Card> FaceUp => _faceUp.AsReadOnly();
        public IReadOnlyList<ExchangeChoice> Completed => _completed.AsReadOnly();
        public Card PendingHand => _pendingHand;
        public Card PendingFaceUp => _pendingFaceUp;

        public bool SelectHand(Card card)
        {
            if (card == null || IndexOf(_hand, card) < 0) return false;
            if (_pendingFaceUp != null) return Swap(card, _pendingFaceUp);
            _pendingHand = ReferenceEquals(_pendingHand, card) ? null : card;
            return true;
        }

        public bool SelectFaceUp(Card card)
        {
            if (card == null || IndexOf(_faceUp, card) < 0) return false;
            if (_pendingHand != null) return Swap(_pendingHand, card);
            _pendingFaceUp = ReferenceEquals(_pendingFaceUp, card) ? null : card;
            return true;
        }

        /// <summary>Annule la sélection partielle, sans annuler les échanges effectués.</summary>
        public void AbandonPendingSelection()
        {
            _pendingHand = null;
            _pendingFaceUp = null;
        }

        public IReadOnlyList<ExchangeChoice> GetCompletedExchanges()
            => _completed.ToList().AsReadOnly();

        private bool Swap(Card handCard, Card faceUpCard)
        {
            int handIndex = IndexOf(_hand, handCard);
            int faceUpIndex = IndexOf(_faceUp, faceUpCard);
            if (handIndex < 0 || faceUpIndex < 0) return false;

            var choice = new ExchangeChoice(handCard, faceUpCard);
            _completed.Add(choice);
            _hand[handIndex] = faceUpCard;
            _faceUp[faceUpIndex] = handCard;
            AbandonPendingSelection();
            var handler = ExchangeApplied;
            if (handler != null) handler(choice);
            return true;
        }

        private static int IndexOf(IReadOnlyList<Card> cards, Card card)
        {
            for (int i = 0; i < cards.Count; i++)
                if (ReferenceEquals(cards[i], card)) return i;
            return -1;
        }
    }
}
