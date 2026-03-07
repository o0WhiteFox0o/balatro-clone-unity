using UnityEngine;

/// <summary>
/// Represents a playing card's suit
/// </summary>
public enum Suit
{
    Hearts,    // ♥
    Diamonds,  // ♦
    Clubs,     // ♣
    Spades     // ♠
}

/// <summary>
/// Represents a playing card's rank
/// </summary>
public enum Rank
{
    Two = 2,
    Three = 3,
    Four = 4,
    Five = 5,
    Six = 6,
    Seven = 7,
    Eight = 8,
    Nine = 9,
    Ten = 10,
    Jack = 11,
    Queen = 12,
    King = 13,
    Ace = 14
}

/// <summary>
/// Data model for a single playing card (Balatro-style)
/// </summary>
[System.Serializable]
public class Card
{
    public Suit suit;
    public Rank rank;
    public int chipValue;       // Base chip value of this card
    public int bonusChips;      // Any bonus chips from enhancements
    public float bonusMultiplier; // Any bonus multiplier from enhancements
    public bool isSelected;

    public Card(Suit suit, Rank rank)
    {
        this.suit = suit;
        this.rank = rank;
        this.chipValue = GetBaseChipValue();
        this.bonusChips = 0;
        this.bonusMultiplier = 0f;
        this.isSelected = false;
    }

    /// <summary>
    /// Returns the base chip value for this card's rank (Balatro-style scoring)
    /// </summary>
    public int GetBaseChipValue()
    {
        switch (rank)
        {
            case Rank.Two: return 2;
            case Rank.Three: return 3;
            case Rank.Four: return 4;
            case Rank.Five: return 5;
            case Rank.Six: return 6;
            case Rank.Seven: return 7;
            case Rank.Eight: return 8;
            case Rank.Nine: return 9;
            case Rank.Ten: return 10;
            case Rank.Jack: return 10;
            case Rank.Queen: return 10;
            case Rank.King: return 10;
            case Rank.Ace: return 11;
            default: return 0;
        }
    }

    public string GetRankString()
    {
        switch (rank)
        {
            case Rank.Ace: return "A";
            case Rank.King: return "K";
            case Rank.Queen: return "Q";
            case Rank.Jack: return "J";
            case Rank.Ten: return "10";
            default: return ((int)rank).ToString();
        }
    }

    public string GetSuitSymbol()
    {
        switch (suit)
        {
            case Suit.Hearts: return "♥";
            case Suit.Diamonds: return "♦";
            case Suit.Clubs: return "♣";
            case Suit.Spades: return "♠";
            default: return "?";
        }
    }

    public Color GetSuitColor()
    {
        switch (suit)
        {
            case Suit.Hearts: return new Color(0.9f, 0.2f, 0.2f);    // Red
            case Suit.Diamonds: return new Color(0.2f, 0.5f, 0.9f);  // Blue
            case Suit.Clubs: return new Color(0.2f, 0.7f, 0.3f);     // Green
            case Suit.Spades: return new Color(0.2f, 0.2f, 0.2f);    // Dark
            default: return Color.white;
        }
    }

    public override string ToString()
    {
        return $"{GetRankString()}{GetSuitSymbol()}";
    }
}
