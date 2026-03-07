using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages a deck of 52 playing cards with shuffle, draw, and discard functionality
/// </summary>
public class Deck : MonoBehaviour
{
    public List<Card> drawPile = new List<Card>();
    public List<Card> discardPile = new List<Card>();

    public int DrawPileCount => drawPile.Count;
    public int DiscardPileCount => discardPile.Count;

    /// <summary>
    /// Creates a standard 52-card deck
    /// </summary>
    public void InitializeDeck()
    {
        drawPile.Clear();
        discardPile.Clear();

        foreach (Suit suit in System.Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank rank in System.Enum.GetValues(typeof(Rank)))
            {
                drawPile.Add(new Card(suit, rank));
            }
        }

        Shuffle();
    }

    /// <summary>
    /// Fisher-Yates shuffle
    /// </summary>
    public void Shuffle()
    {
        for (int i = drawPile.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Card temp = drawPile[i];
            drawPile[i] = drawPile[j];
            drawPile[j] = temp;
        }
    }

    /// <summary>
    /// Draw a single card from the top of the draw pile
    /// </summary>
    public Card DrawCard()
    {
        if (drawPile.Count == 0)
        {
            // Reshuffle discard pile into draw pile
            if (discardPile.Count > 0)
            {
                drawPile.AddRange(discardPile);
                discardPile.Clear();
                Shuffle();
            }
            else
            {
                Debug.LogWarning("No cards left to draw!");
                return null;
            }
        }

        Card card = drawPile[0];
        drawPile.RemoveAt(0);
        return card;
    }

    /// <summary>
    /// Draw multiple cards
    /// </summary>
    public List<Card> DrawCards(int count)
    {
        List<Card> cards = new List<Card>();
        for (int i = 0; i < count; i++)
        {
            Card card = DrawCard();
            if (card != null)
                cards.Add(card);
        }
        return cards;
    }

    /// <summary>
    /// Add cards to the discard pile
    /// </summary>
    public void Discard(List<Card> cards)
    {
        foreach (Card card in cards)
        {
            card.isSelected = false;
            discardPile.Add(card);
        }
    }

    /// <summary>
    /// Reset entire deck for a new run
    /// </summary>
    public void ResetDeck()
    {
        InitializeDeck();
    }
}
