using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages the player's hand of cards - selection, arrangement, and interaction
/// </summary>
public class HandManager : MonoBehaviour
{
    [Header("UI References")]
    public Transform handContainer;    // Parent for card UI elements
    public GameObject cardPrefab;      // Prefab for card UI

    [Header("Hand Layout")]
    public float cardSpacing = 120f;
    public float cardArcHeight = 30f;  // Slight arc like holding cards
    public float cardArcRotation = 3f; // Slight rotation for arc effect

    [Header("State")]
    public List<Card> handCards = new List<Card>();
    public List<CardUI> cardUIs = new List<CardUI>();

    public int HandCount => handCards.Count;

    /// <summary>
    /// Add cards to the player's hand
    /// </summary>
    public void AddCardsToHand(List<Card> cards)
    {
        handCards.AddRange(cards);
        RefreshHandDisplay();
    }

    /// <summary>
    /// Remove specific cards from hand
    /// </summary>
    public void RemoveCards(List<Card> cards)
    {
        foreach (Card card in cards)
        {
            handCards.Remove(card);
        }
        RefreshHandDisplay();
    }

    /// <summary>
    /// Clear entire hand
    /// </summary>
    public void ClearHand()
    {
        handCards.Clear();
        ClearCardUIs();
    }

    /// <summary>
    /// Get all currently selected cards
    /// </summary>
    public List<Card> GetSelectedCards()
    {
        return handCards.Where(c => c.isSelected).ToList();
    }

    /// <summary>
    /// Get all cards in hand
    /// </summary>
    public List<Card> GetAllCards()
    {
        return new List<Card>(handCards);
    }

    /// <summary>
    /// Sort hand by rank
    /// </summary>
    public void SortByRank()
    {
        handCards = handCards.OrderByDescending(c => c.rank).ToList();
        RefreshHandDisplay();
    }

    /// <summary>
    /// Sort hand by suit
    /// </summary>
    public void SortBySuit()
    {
        handCards = handCards.OrderBy(c => c.suit).ThenByDescending(c => c.rank).ToList();
        RefreshHandDisplay();
    }

    /// <summary>
    /// Rebuild the visual display of the hand
    /// </summary>
    public void RefreshHandDisplay()
    {
        ClearCardUIs();

        if (handContainer == null || cardPrefab == null) return;

        int count = handCards.Count;
        float totalWidth = (count - 1) * cardSpacing;
        float startX = -totalWidth / 2f;

        for (int i = 0; i < count; i++)
        {
            GameObject cardObj = Instantiate(cardPrefab, handContainer);
            CardUI cardUI = cardObj.GetComponent<CardUI>();

            if (cardUI != null)
            {
                cardUI.Setup(handCards[i], this);
                cardUIs.Add(cardUI);
            }

            // Position with slight arc
            RectTransform rt = cardObj.GetComponent<RectTransform>();
            if (rt != null)
            {
                float normalizedPos = count > 1 ? (float)i / (count - 1) - 0.5f : 0f;
                float xPos = startX + i * cardSpacing;
                float yPos = -Mathf.Abs(normalizedPos) * cardArcHeight * 2f + cardArcHeight;
                float rotation = -normalizedPos * cardArcRotation * 2f;

                rt.anchoredPosition = new Vector2(xPos, yPos);
                rt.localRotation = Quaternion.Euler(0, 0, rotation);
            }
        }
    }

    private void ClearCardUIs()
    {
        foreach (CardUI cardUI in cardUIs)
        {
            if (cardUI != null)
                Destroy(cardUI.gameObject);
        }
        cardUIs.Clear();
    }

    /// <summary>
    /// Called when any card's selection state changes
    /// </summary>
    public void OnCardSelectionChanged()
    {
        // Preview the hand type if cards are selected
        List<Card> selected = GetSelectedCards();
        if (selected.Count > 0)
        {
            PokerHandResult result = PokerHandEvaluator.EvaluateHand(selected);
            Debug.Log($"Xem trước: {result.handName}");

            if (GameManager.Instance != null && GameManager.Instance.uiManager != null)
            {
                GameManager.Instance.uiManager.UpdateHandPreview(result);
            }
        }
        else
        {
            if (GameManager.Instance != null && GameManager.Instance.uiManager != null)
            {
                GameManager.Instance.uiManager.ClearHandPreview();
            }
        }
    }

    /// <summary>
    /// Deselect all cards
    /// </summary>
    public void DeselectAll()
    {
        foreach (Card card in handCards)
        {
            card.isSelected = false;
        }
        foreach (CardUI cardUI in cardUIs)
        {
            if (cardUI != null)
                cardUI.Deselect();
        }
    }
}
