using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Poker hand types, ordered from weakest to strongest
/// </summary>
public enum PokerHandType
{
    HighCard,
    Pair,
    TwoPair,
    ThreeOfAKind,
    Straight,
    Flush,
    FullHouse,
    FourOfAKind,
    StraightFlush,
    RoyalFlush
}

/// <summary>
/// Result of evaluating a poker hand
/// </summary>
public class PokerHandResult
{
    public PokerHandType handType;
    public List<Card> scoringCards;  // Cards that contribute to the hand
    public string handName;
    public int baseChips;
    public float baseMultiplier;

    public PokerHandResult(PokerHandType type, List<Card> scoring, string name, int chips, float mult)
    {
        handType = type;
        scoringCards = scoring;
        handName = name;
        baseChips = chips;
        baseMultiplier = mult;
    }
}

/// <summary>
/// Evaluates poker hands from a set of selected cards (1-5 cards, Balatro-style)
/// </summary>
public static class PokerHandEvaluator
{
    /// <summary>
    /// Evaluate the best poker hand from a set of cards (up to 5)
    /// </summary>
    public static PokerHandResult EvaluateHand(List<Card> cards)
    {
        if (cards == null || cards.Count == 0)
            return new PokerHandResult(PokerHandType.HighCard, new List<Card>(), "Không có bài", 0, 0);

        // Sort by rank descending
        List<Card> sorted = cards.OrderByDescending(c => c.rank).ToList();

        // Check all hand types from strongest to weakest
        PokerHandResult result;

        result = CheckRoyalFlush(sorted);
        if (result != null) return result;

        result = CheckStraightFlush(sorted);
        if (result != null) return result;

        result = CheckFourOfAKind(sorted);
        if (result != null) return result;

        result = CheckFullHouse(sorted);
        if (result != null) return result;

        result = CheckFlush(sorted);
        if (result != null) return result;

        result = CheckStraight(sorted);
        if (result != null) return result;

        result = CheckThreeOfAKind(sorted);
        if (result != null) return result;

        result = CheckTwoPair(sorted);
        if (result != null) return result;

        result = CheckPair(sorted);
        if (result != null) return result;

        // High card - only the highest card scores
        return new PokerHandResult(
            PokerHandType.HighCard,
            new List<Card> { sorted[0] },
            "Bài cao",
            5,       // Base chips for High Card
            1f       // Base multiplier
        );
    }

    private static PokerHandResult CheckRoyalFlush(List<Card> cards)
    {
        if (cards.Count < 5) return null;

        if (IsFlush(cards) && IsStraight(cards))
        {
            if (cards[0].rank == Rank.Ace && cards[1].rank == Rank.King)
            {
                return new PokerHandResult(
                    PokerHandType.RoyalFlush,
                    new List<Card>(cards),
                    "Thùng Phá Sảnh Hoàng Gia",
                    100,    // Base chips
                    8f      // Base multiplier
                );
            }
        }
        return null;
    }

    private static PokerHandResult CheckStraightFlush(List<Card> cards)
    {
        if (cards.Count < 5) return null;

        if (IsFlush(cards) && IsStraight(cards))
        {
            return new PokerHandResult(
                PokerHandType.StraightFlush,
                new List<Card>(cards),
                "Thùng Phá Sảnh",
                80,
                8f
            );
        }
        return null;
    }

    private static PokerHandResult CheckFourOfAKind(List<Card> cards)
    {
        if (cards.Count < 4) return null;

        var groups = cards.GroupBy(c => c.rank).OrderByDescending(g => g.Count());
        var fourGroup = groups.FirstOrDefault(g => g.Count() >= 4);

        if (fourGroup != null)
        {
            return new PokerHandResult(
                PokerHandType.FourOfAKind,
                fourGroup.Take(4).ToList(),
                "Tứ Quý",
                60,
                7f
            );
        }
        return null;
    }

    private static PokerHandResult CheckFullHouse(List<Card> cards)
    {
        if (cards.Count < 5) return null;

        var groups = cards.GroupBy(c => c.rank).OrderByDescending(g => g.Count()).ToList();

        if (groups.Count >= 2 && groups[0].Count() >= 3 && groups[1].Count() >= 2)
        {
            List<Card> scoringCards = new List<Card>();
            scoringCards.AddRange(groups[0].Take(3));
            scoringCards.AddRange(groups[1].Take(2));

            return new PokerHandResult(
                PokerHandType.FullHouse,
                scoringCards,
                "Cù Lũ",
                40,
                4f
            );
        }
        return null;
    }

    private static PokerHandResult CheckFlush(List<Card> cards)
    {
        if (cards.Count < 5) return null;

        if (IsFlush(cards))
        {
            return new PokerHandResult(
                PokerHandType.Flush,
                new List<Card>(cards),
                "Thùng",
                35,
                4f
            );
        }
        return null;
    }

    private static PokerHandResult CheckStraight(List<Card> cards)
    {
        if (cards.Count < 5) return null;

        if (IsStraight(cards))
        {
            return new PokerHandResult(
                PokerHandType.Straight,
                new List<Card>(cards),
                "Sảnh",
                30,
                4f
            );
        }
        return null;
    }

    private static PokerHandResult CheckThreeOfAKind(List<Card> cards)
    {
        if (cards.Count < 3) return null;

        var groups = cards.GroupBy(c => c.rank).OrderByDescending(g => g.Count());
        var threeGroup = groups.FirstOrDefault(g => g.Count() >= 3);

        if (threeGroup != null)
        {
            return new PokerHandResult(
                PokerHandType.ThreeOfAKind,
                threeGroup.Take(3).ToList(),
                "Bộ Ba",
                30,
                3f
            );
        }
        return null;
    }

    private static PokerHandResult CheckTwoPair(List<Card> cards)
    {
        if (cards.Count < 4) return null;

        var pairs = cards.GroupBy(c => c.rank)
                        .Where(g => g.Count() >= 2)
                        .OrderByDescending(g => g.Key)
                        .ToList();

        if (pairs.Count >= 2)
        {
            List<Card> scoringCards = new List<Card>();
            scoringCards.AddRange(pairs[0].Take(2));
            scoringCards.AddRange(pairs[1].Take(2));

            return new PokerHandResult(
                PokerHandType.TwoPair,
                scoringCards,
                "Hai Đôi",
                20,
                2f
            );
        }
        return null;
    }

    private static PokerHandResult CheckPair(List<Card> cards)
    {
        if (cards.Count < 2) return null;

        var pairs = cards.GroupBy(c => c.rank)
                        .Where(g => g.Count() >= 2)
                        .OrderByDescending(g => g.Key)
                        .ToList();

        if (pairs.Count >= 1)
        {
            return new PokerHandResult(
                PokerHandType.Pair,
                pairs[0].Take(2).ToList(),
                "Đôi",
                10,
                2f
            );
        }
        return null;
    }

    /// <summary>
    /// Check if all cards share the same suit
    /// </summary>
    private static bool IsFlush(List<Card> cards)
    {
        if (cards.Count < 5) return false;
        return cards.All(c => c.suit == cards[0].suit);
    }

    /// <summary>
    /// Check if cards form a consecutive sequence
    /// </summary>
    private static bool IsStraight(List<Card> cards)
    {
        if (cards.Count < 5) return false;

        var sorted = cards.OrderByDescending(c => c.rank).ToList();

        // Normal straight check
        bool isNormalStraight = true;
        for (int i = 0; i < sorted.Count - 1; i++)
        {
            if ((int)sorted[i].rank - (int)sorted[i + 1].rank != 1)
            {
                isNormalStraight = false;
                break;
            }
        }

        if (isNormalStraight) return true;

        // Check for Ace-low straight (A-2-3-4-5)
        if (sorted[0].rank == Rank.Ace &&
            sorted[1].rank == Rank.Five &&
            sorted[2].rank == Rank.Four &&
            sorted[3].rank == Rank.Three &&
            sorted[4].rank == Rank.Two)
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Get a description of the hand level and its scoring values
    /// </summary>
    public static string GetHandDescription(PokerHandType handType)
    {
        switch (handType)
        {
            case PokerHandType.RoyalFlush: return "Thùng Phá Sảnh Hoàng Gia - 100 chips × 8 mult";
            case PokerHandType.StraightFlush: return "Thùng Phá Sảnh - 80 chips × 8 mult";
            case PokerHandType.FourOfAKind: return "Tứ Quý - 60 chips × 7 mult";
            case PokerHandType.FullHouse: return "Cù Lũ - 40 chips × 4 mult";
            case PokerHandType.Flush: return "Thùng - 35 chips × 4 mult";
            case PokerHandType.Straight: return "Sảnh - 30 chips × 4 mult";
            case PokerHandType.ThreeOfAKind: return "Bộ Ba - 30 chips × 3 mult";
            case PokerHandType.TwoPair: return "Hai Đôi - 20 chips × 2 mult";
            case PokerHandType.Pair: return "Đôi - 10 chips × 2 mult";
            case PokerHandType.HighCard: return "Bài Cao - 5 chips × 1 mult";
            default: return "Không xác định";
        }
    }
}
