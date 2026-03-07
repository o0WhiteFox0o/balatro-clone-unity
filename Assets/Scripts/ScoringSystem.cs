using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Balatro-style scoring system.
/// Score = (Base Chips + Card Chips + Bonus Chips) × (Base Mult + Bonus Mult)
/// </summary>
public class ScoringSystem : MonoBehaviour
{
    [Header("Hand Level Bonuses (upgradeable per hand type)")]
    public int[] handLevelChipsBonus;    // Extra chips earned per hand level
    public float[] handLevelMultBonus;   // Extra mult per hand level
    public int[] handLevels;             // Current level for each hand type

    private void Awake()
    {
        int handCount = System.Enum.GetValues(typeof(PokerHandType)).Length;
        handLevelChipsBonus = new int[handCount];
        handLevelMultBonus = new float[handCount];
        handLevels = new int[handCount];

        // All hands start at level 1
        for (int i = 0; i < handCount; i++)
        {
            handLevels[i] = 1;
            handLevelChipsBonus[i] = 0;
            handLevelMultBonus[i] = 0f;
        }
    }

    /// <summary>
    /// Calculate final score for a played hand (Balatro formula)
    /// </summary>
    public ScoreResult CalculateScore(PokerHandResult handResult)
    {
        int handIndex = (int)handResult.handType;

        // 1. Start with base hand chips & mult
        int totalChips = handResult.baseChips + handLevelChipsBonus[handIndex];
        float totalMult = handResult.baseMultiplier + handLevelMultBonus[handIndex];

        // 2. Add chip values from scoring cards
        foreach (Card card in handResult.scoringCards)
        {
            totalChips += card.GetBaseChipValue() + card.bonusChips;
            totalMult += card.bonusMultiplier;
        }

        // 3. Final score
        int finalScore = Mathf.RoundToInt(totalChips * totalMult);

        return new ScoreResult
        {
            handName = handResult.handName,
            chips = totalChips,
            multiplier = totalMult,
            finalScore = finalScore,
            handLevel = handLevels[handIndex]
        };
    }

    /// <summary>
    /// Level up a hand type (like Planet cards in Balatro)
    /// </summary>
    public void LevelUpHand(PokerHandType handType, int chipsIncrease, float multIncrease)
    {
        int index = (int)handType;
        handLevels[index]++;
        handLevelChipsBonus[index] += chipsIncrease;
        handLevelMultBonus[index] += multIncrease;
    }

    /// <summary>
    /// Reset all hand levels for a new run
    /// </summary>
    public void ResetLevels()
    {
        int handCount = System.Enum.GetValues(typeof(PokerHandType)).Length;
        for (int i = 0; i < handCount; i++)
        {
            handLevels[i] = 1;
            handLevelChipsBonus[i] = 0;
            handLevelMultBonus[i] = 0f;
        }
    }
}

/// <summary>
/// Stores the result of a score calculation
/// </summary>
[System.Serializable]
public class ScoreResult
{
    public string handName;
    public int chips;
    public float multiplier;
    public int finalScore;
    public int handLevel;

    public override string ToString()
    {
        return $"{handName} (Lv.{handLevel}) - {chips} × {multiplier} = {finalScore}";
    }
}
