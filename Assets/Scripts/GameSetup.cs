using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Automatically sets up the entire Balatro-style game scene with all required UI elements.
/// Attach this to an empty GameObject and press Play - it builds everything automatically!
/// </summary>
public class GameSetup : MonoBehaviour
{
    [Header("Settings")]
    public int screenWidth = 1920;
    public int screenHeight = 1080;

    private GameObject canvasObj;
    private Canvas canvas;
    private GameManager gameManager;
    private GameUIManager uiManager;
    private HandManager handManager;

    void Awake()
    {
        SetupScene();
    }

    void SetupScene()
    {
        // ============================================
        // 1. CREATE CANVAS
        // ============================================
        canvasObj = new GameObject("GameCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(screenWidth, screenHeight);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // ============================================
        // 2. CREATE BACKGROUND
        // ============================================
        GameObject bg = CreatePanel(canvasObj.transform, "Background", new Color(0.12f, 0.15f, 0.22f));
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        // ============================================
        // 3. CREATE GAME MANAGER
        // ============================================
        GameObject gmObj = new GameObject("GameManager");
        gameManager = gmObj.AddComponent<GameManager>();
        gameManager.deck = gmObj.AddComponent<Deck>();
        gameManager.scoringSystem = gmObj.AddComponent<ScoringSystem>();

        // ============================================
        // 4. CREATE CARD PREFAB
        // ============================================
        GameObject cardPrefab = CreateCardPrefab();
        cardPrefab.SetActive(false); // Deactivate template

        // ============================================
        // 5. HAND MANAGER & CONTAINER
        // ============================================
        GameObject handArea = new GameObject("HandArea");
        handArea.transform.SetParent(canvasObj.transform, false);
        RectTransform handAreaRect = handArea.AddComponent<RectTransform>();
        handAreaRect.anchorMin = new Vector2(0.15f, 0.02f);
        handAreaRect.anchorMax = new Vector2(0.85f, 0.38f);
        handAreaRect.sizeDelta = Vector2.zero;
        handAreaRect.anchoredPosition = Vector2.zero;

        handManager = gmObj.AddComponent<HandManager>();
        handManager.handContainer = handArea.transform;
        handManager.cardPrefab = cardPrefab;
        gameManager.handManager = handManager;

        // ============================================
        // 6. UI MANAGER
        // ============================================
        GameObject uiObj = new GameObject("UIManager");
        uiObj.transform.SetParent(canvasObj.transform, false);
        uiManager = uiObj.AddComponent<GameUIManager>();
        gameManager.uiManager = uiManager;

        // ============================================
        // 7. TOP PANEL - Score, Blind, Round info
        // ============================================
        GameObject topPanel = CreatePanel(canvasObj.transform, "TopPanel", new Color(0.08f, 0.1f, 0.18f, 0.9f));
        SetAnchors(topPanel, 0f, 0.88f, 1f, 1f);

        // Blind Name
        uiManager.blindNameText = CreateText(topPanel.transform, "BlindName", "Lá Nhỏ",
            new Vector2(0.02f, 0.5f), new Vector2(0.25f, 1f), 28, TextAlignmentOptions.Left, new Color(1f, 0.85f, 0.4f));

        // Round
        uiManager.roundText = CreateText(topPanel.transform, "Round", "Vòng 1/8",
            new Vector2(0.02f, 0f), new Vector2(0.25f, 0.5f), 22, TextAlignmentOptions.Left, Color.white);

        // Score Display (center)
        uiManager.scoreText = CreateText(topPanel.transform, "Score", "0",
            new Vector2(0.3f, 0.3f), new Vector2(0.7f, 1f), 48, TextAlignmentOptions.Center, new Color(0.3f, 0.9f, 0.5f));

        // Blind Target
        uiManager.blindTargetText = CreateText(topPanel.transform, "BlindTarget", "Mục tiêu: 300",
            new Vector2(0.3f, 0f), new Vector2(0.7f, 0.35f), 20, TextAlignmentOptions.Center, new Color(0.8f, 0.8f, 0.8f));

        // Money
        uiManager.moneyText = CreateText(topPanel.transform, "Money", "$4",
            new Vector2(0.75f, 0.5f), new Vector2(0.98f, 1f), 32, TextAlignmentOptions.Right, new Color(1f, 0.9f, 0.2f));

        // Deck count
        uiManager.deckCountText = CreateText(topPanel.transform, "DeckCount", "Bộ bài: 52",
            new Vector2(0.75f, 0f), new Vector2(0.98f, 0.5f), 18, TextAlignmentOptions.Right, new Color(0.7f, 0.7f, 0.8f));

        // ============================================
        // 8. SCORE PROGRESS BAR
        // ============================================
        GameObject progressBg = CreatePanel(canvasObj.transform, "ProgressBarBg", new Color(0.15f, 0.15f, 0.2f));
        SetAnchors(progressBg, 0.3f, 0.86f, 0.7f, 0.88f);

        GameObject sliderObj = new GameObject("ScoreSlider");
        sliderObj.transform.SetParent(canvasObj.transform, false);
        SetAnchors(sliderObj, 0.3f, 0.86f, 0.7f, 0.88f);

        Slider slider = sliderObj.AddComponent<Slider>();
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;

        // Slider background
        GameObject sliderBg = CreatePanel(sliderObj.transform, "Background", new Color(0.2f, 0.2f, 0.3f));
        RectTransform sliderBgRect = sliderBg.GetComponent<RectTransform>();
        sliderBgRect.anchorMin = Vector2.zero;
        sliderBgRect.anchorMax = Vector2.one;
        sliderBgRect.sizeDelta = Vector2.zero;

        // Slider fill area
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.sizeDelta = Vector2.zero;

        GameObject fill = CreatePanel(fillArea.transform, "Fill", new Color(0.3f, 0.85f, 0.45f));
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;

        slider.fillRect = fillRect;
        uiManager.scoreProgressBar = slider;

        // ============================================
        // 9. HAND PREVIEW PANEL (middle-left)
        // ============================================
        GameObject previewPanel = CreatePanel(canvasObj.transform, "PreviewPanel", new Color(0.1f, 0.12f, 0.2f, 0.95f));
        SetAnchors(previewPanel, 0.02f, 0.42f, 0.2f, 0.6f);

        // Add rounded corners visual
        Outline previewOutline = previewPanel.AddComponent<Outline>();
        previewOutline.effectColor = new Color(0.4f, 0.5f, 0.8f, 0.5f);
        previewOutline.effectDistance = new Vector2(2, 2);

        uiManager.handPreviewText = CreateText(previewPanel.transform, "HandPreview", "Chọn bài để đánh",
            new Vector2(0.05f, 0.5f), new Vector2(0.95f, 0.95f), 24, TextAlignmentOptions.Center, Color.white);

        uiManager.chipsText = CreateText(previewPanel.transform, "Chips", "",
            new Vector2(0.05f, 0.2f), new Vector2(0.45f, 0.5f), 28, TextAlignmentOptions.Center, new Color(0.3f, 0.7f, 1f));

        uiManager.multText = CreateText(previewPanel.transform, "Mult", "",
            new Vector2(0.55f, 0.2f), new Vector2(0.95f, 0.5f), 28, TextAlignmentOptions.Center, new Color(1f, 0.4f, 0.3f));

        // ============================================
        // 10. BUTTONS PANEL (right side)
        // ============================================
        GameObject buttonPanel = CreatePanel(canvasObj.transform, "ButtonPanel", new Color(0.1f, 0.12f, 0.2f, 0.0f));
        SetAnchors(buttonPanel, 0.8f, 0.42f, 0.98f, 0.82f);

        // Play Hand Button
        uiManager.playHandButton = CreateButton(buttonPanel.transform, "PlayHandBtn", "ĐÁNH BÀI",
            new Vector2(0.05f, 0.7f), new Vector2(0.95f, 0.95f),
            new Color(0.2f, 0.65f, 0.35f), Color.white, 22);

        // Discard Button
        uiManager.discardButton = CreateButton(buttonPanel.transform, "DiscardBtn", "BỎ BÀI",
            new Vector2(0.05f, 0.45f), new Vector2(0.95f, 0.67f),
            new Color(0.8f, 0.3f, 0.25f), Color.white, 22);

        // Sort by Rank Button
        uiManager.sortRankButton = CreateButton(buttonPanel.transform, "SortRankBtn", "Xếp theo Số",
            new Vector2(0.05f, 0.22f), new Vector2(0.95f, 0.42f),
            new Color(0.25f, 0.3f, 0.5f), Color.white, 18);

        // Sort by Suit Button
        uiManager.sortSuitButton = CreateButton(buttonPanel.transform, "SortSuitBtn", "Xếp theo Chất",
            new Vector2(0.05f, 0.02f), new Vector2(0.95f, 0.2f),
            new Color(0.25f, 0.3f, 0.5f), Color.white, 18);

        // ============================================
        // 11. HANDS/DISCARDS REMAINING (left of buttons)
        // ============================================
        GameObject infoPanel = CreatePanel(canvasObj.transform, "InfoPanel", new Color(0.1f, 0.12f, 0.2f, 0.0f));
        SetAnchors(infoPanel, 0.02f, 0.62f, 0.2f, 0.82f);

        uiManager.handsRemainingText = CreateText(infoPanel.transform, "HandsRemaining", "Tay: 4",
            new Vector2(0.05f, 0.5f), new Vector2(0.95f, 0.95f), 26, TextAlignmentOptions.Center, new Color(0.3f, 0.7f, 1f));

        uiManager.discardsRemainingText = CreateText(infoPanel.transform, "DiscardsRemaining", "Bỏ: 3",
            new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.5f), 26, TextAlignmentOptions.Center, new Color(1f, 0.4f, 0.3f));

        // ============================================
        // 12. SCORE POPUP (center screen)
        // ============================================
        uiManager.scorePopupText = CreateText(canvasObj.transform, "ScorePopup", "",
            new Vector2(0.25f, 0.4f), new Vector2(0.75f, 0.7f), 40, TextAlignmentOptions.Center, Color.white);
        uiManager.scorePopupText.gameObject.SetActive(false);

        // ============================================
        // 13. GAME OVER PANEL
        // ============================================
        uiManager.gameOverPanel = CreatePanel(canvasObj.transform, "GameOverPanel", new Color(0f, 0f, 0f, 0.85f));
        SetAnchors(uiManager.gameOverPanel, 0f, 0f, 1f, 1f);
        uiManager.gameOverPanel.SetActive(false);

        uiManager.gameOverText = CreateText(uiManager.gameOverPanel.transform, "GameOverText", "THUA CUỘC!",
            new Vector2(0.2f, 0.4f), new Vector2(0.8f, 0.7f), 48, TextAlignmentOptions.Center, new Color(1f, 0.3f, 0.3f));

        uiManager.newGameButton = CreateButton(uiManager.gameOverPanel.transform, "NewGameBtn", "CHƠI LẠI",
            new Vector2(0.35f, 0.2f), new Vector2(0.65f, 0.35f),
            new Color(0.2f, 0.65f, 0.35f), Color.white, 28);

        // ============================================
        // 14. VICTORY PANEL
        // ============================================
        uiManager.victoryPanel = CreatePanel(canvasObj.transform, "VictoryPanel", new Color(0f, 0f, 0f, 0.85f));
        SetAnchors(uiManager.victoryPanel, 0f, 0f, 1f, 1f);
        uiManager.victoryPanel.SetActive(false);

        uiManager.victoryText = CreateText(uiManager.victoryPanel.transform, "VictoryText", "CHIẾN THẮNG!",
            new Vector2(0.2f, 0.4f), new Vector2(0.8f, 0.7f), 48, TextAlignmentOptions.Center, new Color(1f, 0.85f, 0.2f));

        Button victoryNewGame = CreateButton(uiManager.victoryPanel.transform, "VictoryNewGameBtn", "CHƠI LẠI",
            new Vector2(0.35f, 0.2f), new Vector2(0.65f, 0.35f),
            new Color(0.2f, 0.65f, 0.35f), Color.white, 28);

        // Wire victory new game button too
        victoryNewGame.onClick.AddListener(() =>
        {
            uiManager.victoryPanel.SetActive(false);
            gameManager.StartNewGame();
        });

        // ============================================
        // 15. EVENT SYSTEM (required for UI interaction)
        // ============================================
        if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // Wire score animation event
        gameManager.onScoreCalculated.AddListener((result) =>
        {
            uiManager.ShowScoreAnimation(result);
        });

        Debug.Log("✅ Game Balatro đã được thiết lập hoàn tất! Nhấn Play để bắt đầu.");
    }

    // ============================================
    // HELPER METHODS
    // ============================================

    private GameObject CreateCardPrefab()
    {
        GameObject card = new GameObject("CardPrefab");
        card.transform.SetParent(transform, false);

        RectTransform rt = card.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(100, 140);

        // Card background
        Image bg = card.AddComponent<Image>();
        bg.color = new Color(0.95f, 0.93f, 0.88f);

        // Add outline for card border
        Outline outline = card.AddComponent<Outline>();
        outline.effectColor = new Color(0.3f, 0.3f, 0.35f);
        outline.effectDistance = new Vector2(2, 2);

        // Shadow
        Shadow shadow = card.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.4f);
        shadow.effectDistance = new Vector2(3, -3);

        // CardUI component
        CardUI cardUI = card.AddComponent<CardUI>();
        cardUI.cardBackground = bg;

        // Rank text (top-left)
        GameObject rankObj = new GameObject("RankText");
        rankObj.transform.SetParent(card.transform, false);
        TextMeshProUGUI rankTMP = rankObj.AddComponent<TextMeshProUGUI>();
        rankTMP.text = "A";
        rankTMP.fontSize = 24;
        rankTMP.fontStyle = FontStyles.Bold;
        rankTMP.alignment = TextAlignmentOptions.TopLeft;
        RectTransform rankRT = rankObj.GetComponent<RectTransform>();
        rankRT.anchorMin = new Vector2(0.05f, 0.7f);
        rankRT.anchorMax = new Vector2(0.5f, 0.98f);
        rankRT.sizeDelta = Vector2.zero;
        rankRT.anchoredPosition = Vector2.zero;
        cardUI.rankText = rankTMP;

        // Suit text (below rank)
        GameObject suitObj = new GameObject("SuitText");
        suitObj.transform.SetParent(card.transform, false);
        TextMeshProUGUI suitTMP = suitObj.AddComponent<TextMeshProUGUI>();
        suitTMP.text = "♠";
        suitTMP.fontSize = 18;
        suitTMP.alignment = TextAlignmentOptions.TopLeft;
        RectTransform suitRT = suitObj.GetComponent<RectTransform>();
        suitRT.anchorMin = new Vector2(0.05f, 0.52f);
        suitRT.anchorMax = new Vector2(0.5f, 0.72f);
        suitRT.sizeDelta = Vector2.zero;
        suitRT.anchoredPosition = Vector2.zero;
        cardUI.suitText = suitTMP;

        // Center suit symbol (large)
        GameObject centerObj = new GameObject("CenterSuit");
        centerObj.transform.SetParent(card.transform, false);
        TextMeshProUGUI centerTMP = centerObj.AddComponent<TextMeshProUGUI>();
        centerTMP.text = "♠";
        centerTMP.fontSize = 48;
        centerTMP.alignment = TextAlignmentOptions.Center;
        RectTransform centerRT = centerObj.GetComponent<RectTransform>();
        centerRT.anchorMin = new Vector2(0.1f, 0.1f);
        centerRT.anchorMax = new Vector2(0.9f, 0.6f);
        centerRT.sizeDelta = Vector2.zero;
        centerRT.anchoredPosition = Vector2.zero;
        cardUI.centerRankText = centerTMP;

        return card;
    }

    private GameObject CreatePanel(Transform parent, string name, Color color)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);

        RectTransform rt = panel.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;

        Image img = panel.AddComponent<Image>();
        img.color = color;

        return panel;
    }

    private void SetAnchors(GameObject obj, float xMin, float yMin, float xMax, float yMax)
    {
        RectTransform rt = obj.GetComponent<RectTransform>();
        if (rt == null) rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(xMin, yMin);
        rt.anchorMax = new Vector2(xMax, yMax);
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;
    }

    private TextMeshProUGUI CreateText(Transform parent, string name, string text,
        Vector2 anchorMin, Vector2 anchorMax, int fontSize, TextAlignmentOptions alignment, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;

        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = alignment;
        tmp.color = color;
        tmp.enableWordWrapping = true;
        tmp.overflowMode = TextOverflowModes.Ellipsis;

        return tmp;
    }

    private Button CreateButton(Transform parent, string name, string label,
        Vector2 anchorMin, Vector2 anchorMax, Color bgColor, Color textColor, int fontSize)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;

        Image img = btnObj.AddComponent<Image>();
        img.color = bgColor;

        // Button outline
        Outline outline = btnObj.AddComponent<Outline>();
        outline.effectColor = new Color(bgColor.r + 0.15f, bgColor.g + 0.15f, bgColor.b + 0.15f);
        outline.effectDistance = new Vector2(1.5f, 1.5f);

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = img;

        // Button color transition
        ColorBlock colors = btn.colors;
        colors.normalColor = bgColor;
        colors.highlightedColor = new Color(bgColor.r + 0.1f, bgColor.g + 0.1f, bgColor.b + 0.1f);
        colors.pressedColor = new Color(bgColor.r - 0.1f, bgColor.g - 0.1f, bgColor.b - 0.1f);
        colors.disabledColor = new Color(0.3f, 0.3f, 0.35f);
        btn.colors = colors;

        // Button text
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);

        RectTransform textRT = textObj.AddComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.sizeDelta = Vector2.zero;

        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = textColor;

        return btn;
    }
}
