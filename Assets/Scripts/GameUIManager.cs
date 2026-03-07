using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Manages all game UI elements - score display, buttons, hand info, etc.
/// Balatro-style UI layout
/// </summary>
public class GameUIManager : MonoBehaviour
{
    [Header("Score Panel")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI blindTargetText;
    public TextMeshProUGUI blindNameText;
    public Slider scoreProgressBar;

    [Header("Hand Info Panel")]
    public TextMeshProUGUI handPreviewText;       // Shows what hand would be played
    public TextMeshProUGUI chipsText;
    public TextMeshProUGUI multText;

    [Header("Game Info")]
    public TextMeshProUGUI roundText;
    public TextMeshProUGUI handsRemainingText;
    public TextMeshProUGUI discardsRemainingText;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI deckCountText;

    [Header("Buttons")]
    public Button playHandButton;
    public Button discardButton;
    public Button sortRankButton;
    public Button sortSuitButton;
    public Button newGameButton;

    [Header("Panels")]
    public GameObject gameOverPanel;
    public GameObject victoryPanel;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI victoryText;

    [Header("Score Animation")]
    public TextMeshProUGUI scorePopupText;
    public float scoreAnimDuration = 1.5f;

    private GameManager gm;

    private void Start()
    {
        gm = GameManager.Instance;

        // Wire up buttons
        if (playHandButton != null)
            playHandButton.onClick.AddListener(OnPlayHandClicked);

        if (discardButton != null)
            discardButton.onClick.AddListener(OnDiscardClicked);

        if (sortRankButton != null)
            sortRankButton.onClick.AddListener(OnSortRankClicked);

        if (sortSuitButton != null)
            sortSuitButton.onClick.AddListener(OnSortSuitClicked);

        if (newGameButton != null)
            newGameButton.onClick.AddListener(OnNewGameClicked);

        // Hide end panels
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (scorePopupText != null) scorePopupText.gameObject.SetActive(false);

        UpdateUI();
    }

    /// <summary>
    /// Refresh all UI elements
    /// </summary>
    public void UpdateUI()
    {
        if (gm == null) gm = GameManager.Instance;
        if (gm == null) return;

        // Score
        if (scoreText != null)
            scoreText.text = $"{gm.currentScore}";

        if (blindTargetText != null)
            blindTargetText.text = $"Mục tiêu: {gm.currentBlindTarget}";

        if (blindNameText != null)
            blindNameText.text = gm.currentBlindName;

        if (scoreProgressBar != null)
        {
            scoreProgressBar.maxValue = gm.currentBlindTarget;
            scoreProgressBar.value = Mathf.Min(gm.currentScore, gm.currentBlindTarget);
        }

        // Game info
        if (roundText != null)
            roundText.text = $"Vòng {gm.currentRound}/{gm.maxRounds}";

        if (handsRemainingText != null)
            handsRemainingText.text = $"Tay: {gm.handsRemaining}";

        if (discardsRemainingText != null)
            discardsRemainingText.text = $"Bỏ: {gm.discardsRemaining}";

        if (moneyText != null)
            moneyText.text = $"${gm.totalMoney}";

        if (deckCountText != null && gm.deck != null)
            deckCountText.text = $"Bộ bài: {gm.deck.DrawPileCount}";

        // Button states
        bool canAct = gm.currentState == GameState.SelectingCards;
        if (playHandButton != null)
            playHandButton.interactable = canAct && gm.handsRemaining > 0;
        if (discardButton != null)
            discardButton.interactable = canAct && gm.discardsRemaining > 0;
    }

    /// <summary>
    /// Show hand preview when cards are selected
    /// </summary>
    public void UpdateHandPreview(PokerHandResult result)
    {
        if (handPreviewText != null)
            handPreviewText.text = result.handName;

        if (chipsText != null)
            chipsText.text = $"{result.baseChips}";

        if (multText != null)
            multText.text = $"×{result.baseMultiplier}";
    }

    /// <summary>
    /// Clear the hand preview display
    /// </summary>
    public void ClearHandPreview()
    {
        if (handPreviewText != null)
            handPreviewText.text = "Chọn bài để đánh";

        if (chipsText != null)
            chipsText.text = "";

        if (multText != null)
            multText.text = "";
    }

    /// <summary>
    /// Play the score animation popup
    /// </summary>
    public void ShowScoreAnimation(ScoreResult result)
    {
        StartCoroutine(ScoreAnimationCoroutine(result));
    }

    private IEnumerator ScoreAnimationCoroutine(ScoreResult result)
    {
        if (scorePopupText == null) yield break;

        scorePopupText.gameObject.SetActive(true);
        scorePopupText.text = $"{result.handName}\n{result.chips} × {result.multiplier}\n= {result.finalScore}";

        // Scale in
        scorePopupText.transform.localScale = Vector3.zero;
        float elapsed = 0f;
        float animIn = 0.3f;

        while (elapsed < animIn)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animIn;
            scorePopupText.transform.localScale = Vector3.one * Mathf.LerpUnclamped(0, 1, EaseOutBack(t));
            yield return null;
        }

        yield return new WaitForSeconds(scoreAnimDuration);

        // Fade out
        elapsed = 0f;
        float animOut = 0.3f;
        Color originalColor = scorePopupText.color;

        while (elapsed < animOut)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animOut;
            scorePopupText.color = new Color(originalColor.r, originalColor.g, originalColor.b, 1f - t);
            scorePopupText.transform.localScale = Vector3.one * (1f - t * 0.3f);
            yield return null;
        }

        scorePopupText.color = originalColor;
        scorePopupText.gameObject.SetActive(false);
    }

    private float EaseOutBack(float t)
    {
        float c1 = 1.70158f;
        float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (gameOverText != null)
                gameOverText.text = $"THUA CUỘC!\n\nĐã đến vòng {gm.currentRound}\nĐiểm: {gm.currentScore}/{gm.currentBlindTarget}";
        }
    }

    public void ShowVictory()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            if (victoryText != null)
                victoryText.text = $"CHIẾN THẮNG!\n\nĐã qua {gm.maxRounds} vòng!\nTiền: ${gm.totalMoney}";
        }
    }

    // Button callbacks
    private void OnPlayHandClicked()
    {
        if (gm != null)
        {
            gm.PlayHand();
        }
    }

    private void OnDiscardClicked()
    {
        if (gm != null)
        {
            gm.DiscardSelected();
        }
    }

    private void OnSortRankClicked()
    {
        if (gm != null && gm.handManager != null)
        {
            gm.handManager.SortByRank();
        }
    }

    private void OnSortSuitClicked()
    {
        if (gm != null && gm.handManager != null)
        {
            gm.handManager.SortBySuit();
        }
    }

    private void OnNewGameClicked()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);

        if (gm != null)
        {
            gm.StartNewGame();
        }
    }
}
