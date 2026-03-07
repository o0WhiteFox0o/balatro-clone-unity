using UnityEngine;

/// <summary>
/// Keyboard shortcuts for faster gameplay
/// </summary>
public class KeyboardShortcuts : MonoBehaviour
{
    private GameManager gm;

    void Start()
    {
        gm = GameManager.Instance;
    }

    void Update()
    {
        if (gm == null)
        {
            gm = GameManager.Instance;
            return;
        }

        // Space or Enter = Play Hand
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            gm.PlayHand();
        }

        // D = Discard
        if (Input.GetKeyDown(KeyCode.D))
        {
            gm.DiscardSelected();
        }

        // S = Sort by Rank
        if (Input.GetKeyDown(KeyCode.S))
        {
            if (gm.handManager != null)
                gm.handManager.SortByRank();
        }

        // A = Sort by Suit
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (gm.handManager != null)
                gm.handManager.SortBySuit();
        }

        // R = New Game (only if game over or victory)
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (gm.currentState == GameState.GameOver || gm.currentState == GameState.Victory)
            {
                gm.StartNewGame();
            }
        }

        // Escape = Deselect all
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (gm.handManager != null)
                gm.handManager.DeselectAll();
        }
    }
}
