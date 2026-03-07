using UnityEngine;

/// <summary>
/// Entry point - Attach this script to any empty GameObject in your scene.
/// It will automatically set up the complete Balatro-style poker card game.
/// 
/// CÁCH SỬ DỤNG:
/// 1. Tạo một Empty GameObject trong Scene
/// 2. Kéo script "ga" vào GameObject đó
/// 3. Nhấn Play
/// 
/// PHÍM TẮT:
/// Space/Enter = Đánh bài
/// D = Bỏ bài
/// S = Xếp theo số
/// A = Xếp theo chất
/// Esc = Bỏ chọn tất cả
/// R = Chơi lại (khi thua/thắng)
/// </summary>
public class ga : MonoBehaviour
{
    void Awake()
    {
        // Add the auto-setup component that builds the entire game
        if (FindFirstObjectByType<GameSetup>() == null)
        {
            gameObject.AddComponent<GameSetup>();
        }

        // Add keyboard shortcuts
        if (FindFirstObjectByType<KeyboardShortcuts>() == null)
        {
            gameObject.AddComponent<KeyboardShortcuts>();
        }
    }
}
