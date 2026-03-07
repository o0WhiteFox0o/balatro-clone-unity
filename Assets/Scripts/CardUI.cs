using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Visual representation of a card in the UI (Balatro-style card appearance)
/// Attach this to a card prefab with Image, TextMeshProUGUI children
/// </summary>
public class CardUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI References")]
    public Image cardBackground;
    public Image cardBorder;
    public TextMeshProUGUI rankText;
    public TextMeshProUGUI suitText;
    public TextMeshProUGUI centerRankText;
    public Image suitIcon;

    [Header("Visual Settings")]
    public Color normalColor = new Color(0.95f, 0.93f, 0.88f);
    public Color selectedColor = new Color(0.7f, 0.85f, 1f);
    public Color hoverColor = new Color(1f, 0.97f, 0.9f);
    public float selectedYOffset = 30f;
    public float hoverScale = 1.05f;

    [Header("State")]
    public Card cardData;
    public bool isSelected = false;

    private Vector3 originalPosition;
    private Vector3 originalScale;
    private RectTransform rectTransform;
    private HandManager handManager;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = transform.localScale;

        if (cardBackground == null)
            cardBackground = GetComponent<Image>();
    }

    /// <summary>
    /// Set up this card UI with card data
    /// </summary>
    public void Setup(Card card, HandManager manager)
    {
        cardData = card;
        handManager = manager;
        isSelected = false;

        // Save original position after layout
        Invoke(nameof(SaveOriginalPosition), 0.1f);

        UpdateVisuals();
    }

    private void SaveOriginalPosition()
    {
        originalPosition = transform.localPosition;
    }

    public void UpdateVisuals()
    {
        if (cardData == null) return;

        Color suitColor = cardData.GetSuitColor();

        if (rankText != null)
        {
            rankText.text = cardData.GetRankString();
            rankText.color = suitColor;
        }

        if (suitText != null)
        {
            suitText.text = cardData.GetSuitSymbol();
            suitText.color = suitColor;
        }

        if (centerRankText != null)
        {
            centerRankText.text = cardData.GetSuitSymbol();
            centerRankText.color = suitColor;
            centerRankText.fontSize = 48;
        }

        if (cardBackground != null)
        {
            cardBackground.color = isSelected ? selectedColor : normalColor;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        ToggleSelection();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isSelected)
        {
            transform.localScale = originalScale * hoverScale;
            if (cardBackground != null)
                cardBackground.color = hoverColor;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isSelected)
        {
            transform.localScale = originalScale;
            if (cardBackground != null)
                cardBackground.color = normalColor;
        }
    }

    public void ToggleSelection()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.currentState != GameState.SelectingCards)
            return;

        // Check max selection
        if (!isSelected && handManager != null)
        {
            int currentSelected = handManager.GetSelectedCards().Count;
            if (currentSelected >= GameManager.Instance.maxSelectedCards)
            {
                Debug.Log($"Đã chọn tối đa {GameManager.Instance.maxSelectedCards} lá!");
                return;
            }
        }

        isSelected = !isSelected;
        cardData.isSelected = isSelected;

        // Animate card up/down
        if (isSelected)
        {
            transform.localPosition = originalPosition + Vector3.up * selectedYOffset;
            transform.localScale = originalScale * 1.08f;
        }
        else
        {
            transform.localPosition = originalPosition;
            transform.localScale = originalScale;
        }

        UpdateVisuals();

        // Update hand preview
        if (handManager != null)
            handManager.OnCardSelectionChanged();
    }

    public void Deselect()
    {
        isSelected = false;
        if (cardData != null)
            cardData.isSelected = false;
        transform.localPosition = originalPosition;
        transform.localScale = originalScale;
        UpdateVisuals();
    }
}
