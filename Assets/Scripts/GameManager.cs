using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Game states
/// </summary>
public enum GameState
{
    Menu,
    DrawingCards,
    SelectingCards,
    ScoringAnimation,
    RoundComplete,
    GameOver,
    Victory
}

/// <summary>
/// Main game controller - manages rounds, blinds, and game flow (Balatro-style)
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Components")]
    public Deck deck;
    public ScoringSystem scoringSystem;
    public HandManager handManager;
    public GameUIManager uiManager;

    [Header("Game Settings")]
    public int handSize = 8;           // Cards in hand
    public int maxHandsPerRound = 4;   // Number of hands you can play per round
    public int maxDiscardsPerRound = 3; // Number of discards allowed per round
    public int maxSelectedCards = 5;    // Max cards to select for a hand

    [Header("Game State")]
    public GameState currentState = GameState.Menu;
    public int currentScore = 0;
    public int currentRound = 1;
    public int maxRounds = 8;
    public int handsRemaining;
    public int discardsRemaining;
    public int totalMoney = 4;         // Starting money ($)

    [Header("Blind System")]
    public int currentBlindTarget;     // Score needed to beat this blind
    public string currentBlindName;

    // Blind targets scale up each round (Balatro-style)
    private int[] blindTargets = new int[]
    {
        300,    // Round 1 - Small Blind
        450,    // Round 2 - Big Blind
        600,    // Round 3 - Boss Blind
        900,    // Round 4
        1200,   // Round 5
        1800,   // Round 6
        2400,   // Round 7
        3600    // Round 8
    };

    private string[] blindNames = new string[]
    {
        "Lá Nhỏ",      // Small Blind
        "Lá Lớn",      // Big Blind
        "Lá Trùm",     // Boss Blind
        "Lá Nhỏ II",
        "Lá Lớn II",
        "Lá Trùm II",
        "Lá Nhỏ III",
        "Lá Trùm Cuối" // Final Boss
    };

    // Events
    public UnityEvent onGameStart = new UnityEvent();
    public UnityEvent onRoundStart = new UnityEvent();
    public UnityEvent onHandPlayed = new UnityEvent();
    public UnityEvent onRoundComplete = new UnityEvent();
    public UnityEvent onGameOver = new UnityEvent();
    public UnityEvent onVictory = new UnityEvent();
    public UnityEvent<ScoreResult> onScoreCalculated = new UnityEvent<ScoreResult>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Auto-find components if not assigned
        if (deck == null) deck = GetComponent<Deck>();
        if (scoringSystem == null) scoringSystem = GetComponent<ScoringSystem>();
        if (handManager == null) handManager = GetComponent<HandManager>();
    }

    private void Start()
    {
        StartNewGame();
    }

    /// <summary>
    /// Start a brand new game/run
    /// </summary>
    public void StartNewGame()
    {
        currentRound = 1;
        totalMoney = 4;
        currentScore = 0;

        deck.InitializeDeck();
        scoringSystem.ResetLevels();

        currentState = GameState.Menu;
        onGameStart.Invoke();

        StartRound();
    }

    /// <summary>
    /// Begin a new round
    /// </summary>
    public void StartRound()
    {
        if (currentRound > maxRounds)
        {
            WinGame();
            return;
        }

        currentScore = 0;
        handsRemaining = maxHandsPerRound;
        discardsRemaining = maxDiscardsPerRound;

        // Set blind target
        int blindIndex = Mathf.Min(currentRound - 1, blindTargets.Length - 1);
        currentBlindTarget = blindTargets[blindIndex];
        currentBlindName = blindNames[blindIndex];

        // Deal initial hand
        handManager.ClearHand();
        List<Card> drawnCards = deck.DrawCards(handSize);
        handManager.AddCardsToHand(drawnCards);

        currentState = GameState.SelectingCards;
        onRoundStart.Invoke();

        if (uiManager != null)
            uiManager.UpdateUI();

        Debug.Log($"=== Vòng {currentRound}: {currentBlindName} - Cần {currentBlindTarget} điểm ===");
    }

    /// <summary>
    /// Play the currently selected cards as a poker hand
    /// </summary>
    public void PlayHand()
    {
        if (currentState != GameState.SelectingCards) return;
        if (handsRemaining <= 0) return;

        List<Card> selectedCards = handManager.GetSelectedCards();
        if (selectedCards.Count == 0)
        {
            Debug.Log("Hãy chọn ít nhất 1 lá bài!");
            return;
        }
        if (selectedCards.Count > maxSelectedCards)
        {
            Debug.Log($"Chỉ được chọn tối đa {maxSelectedCards} lá!");
            return;
        }

        handsRemaining--;
        currentState = GameState.ScoringAnimation;

        // Evaluate the poker hand
        PokerHandResult handResult = PokerHandEvaluator.EvaluateHand(selectedCards);

        // Calculate score
        ScoreResult scoreResult = scoringSystem.CalculateScore(handResult);
        currentScore += scoreResult.finalScore;

        Debug.Log($"Đã đánh: {scoreResult}");
        Debug.Log($"Tổng điểm: {currentScore}/{currentBlindTarget}");

        onScoreCalculated.Invoke(scoreResult);
        onHandPlayed.Invoke();

        // Discard played cards and draw new ones
        handManager.RemoveCards(selectedCards);
        deck.Discard(selectedCards);

        int cardsToDraw = Mathf.Min(selectedCards.Count, handSize - handManager.HandCount);
        if (cardsToDraw > 0)
        {
            List<Card> newCards = deck.DrawCards(cardsToDraw);
            handManager.AddCardsToHand(newCards);
        }

        // Check if we beat the blind
        if (currentScore >= currentBlindTarget)
        {
            CompleteRound();
        }
        else if (handsRemaining <= 0)
        {
            // No more hands and didn't beat the blind
            LoseGame();
        }
        else
        {
            currentState = GameState.SelectingCards;
        }

        if (uiManager != null)
            uiManager.UpdateUI();
    }

    /// <summary>
    /// Discard selected cards and draw new ones
    /// </summary>
    public void DiscardSelected()
    {
        if (currentState != GameState.SelectingCards) return;
        if (discardsRemaining <= 0)
        {
            Debug.Log("Không còn lượt bỏ bài!");
            return;
        }

        List<Card> selectedCards = handManager.GetSelectedCards();
        if (selectedCards.Count == 0)
        {
            Debug.Log("Hãy chọn bài để bỏ!");
            return;
        }
        if (selectedCards.Count > maxSelectedCards)
        {
            Debug.Log($"Chỉ được bỏ tối đa {maxSelectedCards} lá!");
            return;
        }

        discardsRemaining--;

        // Remove and discard
        handManager.RemoveCards(selectedCards);
        deck.Discard(selectedCards);

        // Draw replacements
        List<Card> newCards = deck.DrawCards(selectedCards.Count);
        handManager.AddCardsToHand(newCards);

        Debug.Log($"Đã bỏ {selectedCards.Count} lá, rút {newCards.Count} lá mới");

        if (uiManager != null)
            uiManager.UpdateUI();
    }

    /// <summary>
    /// Successfully beat the blind
    /// </summary>
    private void CompleteRound()
    {
        currentState = GameState.RoundComplete;

        // Award money
        int moneyEarned = 3 + handsRemaining; // Bonus for remaining hands
        totalMoney += moneyEarned;

        Debug.Log($"=== Vòng {currentRound} hoàn thành! Nhận ${moneyEarned} ===");

        // Return all hand cards to discard
        deck.Discard(handManager.GetAllCards());
        handManager.ClearHand();

        onRoundComplete.Invoke();

        currentRound++;

        if (currentRound > maxRounds)
        {
            WinGame();
        }
        else
        {
            // Auto start next round after a delay
            StartCoroutine(StartNextRoundDelayed());
        }
    }

    private IEnumerator StartNextRoundDelayed()
    {
        yield return new WaitForSeconds(2f);
        StartRound();
    }

    private void LoseGame()
    {
        currentState = GameState.GameOver;
        Debug.Log("=== THUA CUỘC! ===");
        onGameOver.Invoke();

        if (uiManager != null)
            uiManager.ShowGameOver();
    }

    private void WinGame()
    {
        currentState = GameState.Victory;
        Debug.Log("=== CHIẾN THẮNG! ===");
        onVictory.Invoke();

        if (uiManager != null)
            uiManager.ShowVictory();
    }
}
