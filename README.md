# 🃏 Balatro Clone - Game Thẻ Bài Poker (Unity)

Một game thẻ bài theo phong cách **Balatro** được xây dựng bằng Unity. Người chơi chọn lá bài để tạo tay poker, ghi điểm bằng hệ thống **Chips × Multiplier**, và vượt qua các vòng Blind với điểm mục tiêu tăng dần.

![Unity](https://img.shields.io/badge/Unity-2021.3%2B-black?logo=unity)
![License](https://img.shields.io/badge/License-MIT-green)

---

## 📖 Mục Lục

- [Giới Thiệu](#-giới-thiệu)
- [Tính Năng](#-tính-năng)
- [Cài Đặt & Chạy Game](#-cài-đặt--chạy-game)
- [Cách Chơi](#-cách-chơi)
- [Hệ Thống Tính Điểm](#-hệ-thống-tính-điểm)
- [Các Tay Poker](#-các-tay-poker)
- [Hệ Thống Blind](#-hệ-thống-blind)
- [Phím Tắt](#-phím-tắt)
- [Cấu Trúc Dự Án](#-cấu-trúc-dự-án)
- [Tùy Chỉnh](#-tùy-chỉnh)

---

## 🎮 Giới Thiệu

Đây là bản clone của game **Balatro** - một roguelike deck-builder dựa trên poker. Game bao gồm:

- Bộ bài 52 lá tiêu chuẩn
- Đánh giá tay poker tự động (từ Bài Cao đến Thùng Phá Sảnh Hoàng Gia)
- Hệ thống tính điểm Chips × Multiplier
- Hệ thống vòng chơi với Blind tăng dần
- UI tự động được tạo khi nhấn Play (không cần setup thủ công)

---

## ✨ Tính Năng

| Tính năng | Mô tả |
|-----------|-------|
| 🃏 Bộ bài 52 lá | Đầy đủ 4 chất × 13 lá |
| 🖱️ Click chọn bài | Chọn tối đa 5 lá để đánh |
| 🧮 Tính điểm tự động | Chips × Mult theo kiểu Balatro |
| 📈 Blind tăng dần | 8 vòng, điểm mục tiêu từ 300 → 3600 |
| 💰 Hệ thống tiền | Nhận tiền thưởng khi thắng vòng |
| 🔄 Bỏ bài & rút mới | 3 lượt bỏ bài mỗi vòng |
| ⌨️ Phím tắt | Chơi nhanh bằng bàn phím |
| 🎨 UI tự động | Toàn bộ giao diện tạo bằng code |
| 📊 Level tay bài | Nâng cấp được từng loại tay poker |
| ✨ Animation điểm | Hiệu ứng popup khi ghi điểm |

---

## 🚀 Cài Đặt & Chạy Game

### Yêu cầu
- **Unity 2021.3 LTS** trở lên
- Package **TextMeshPro** (thường đã có sẵn)

### Các bước

1. **Clone dự án:**
   ```bash
   git clone https://github.com/YOUR_USERNAME/balatro-clone-unity.git
   ```

2. **Mở bằng Unity Hub:**
   - Nhấn **Add** → chọn thư mục dự án
   - Mở project

3. **Cài TextMeshPro** (nếu chưa có):
   - Vào **Window → Package Manager**
   - Tìm **TextMeshPro** → **Install**
   - Khi được hỏi, nhấn **Import TMP Essentials**

4. **Chạy game:**
   - Mở Scene bất kỳ trong `Assets/Scenes/`
   - Tạo **Empty GameObject** trong Hierarchy
   - Kéo script `Assets/ga.cs` vào GameObject đó
   - Nhấn **▶ Play**

> 💡 **Mẹo:** Bạn chỉ cần kéo script `ga.cs` vào 1 GameObject trống - mọi thứ còn lại sẽ tự động được tạo!

---

## 🎯 Cách Chơi

### Luật chơi cơ bản

1. **Bắt đầu vòng:** Bạn được chia **8 lá bài** từ bộ bài 52 lá
2. **Chọn bài:** Click vào các lá bài để chọn (tối đa **5 lá**)
3. **Đánh bài:** Nhấn nút **"ĐÁNH BÀI"** để ghi điểm từ tay poker
4. **Hoặc bỏ bài:** Nhấn **"BỎ BÀI"** để đổi lá bài đã chọn lấy lá mới
5. **Đạt mục tiêu:** Ghi đủ điểm trước khi hết lượt để vượt Blind
6. **Thắng game:** Vượt qua tất cả 8 vòng!

### Mỗi vòng bạn có:
- **4 lượt đánh bài** (hands) - mỗi lượt chọn và đánh 1-5 lá
- **3 lượt bỏ bài** (discards) - đổi lá không cần lấy lá mới
- Sau khi đánh, lá bài đã đánh bị bỏ và bạn được rút bù

### Thắng & Thua
- ✅ **Thắng vòng:** Tổng điểm ≥ điểm mục tiêu Blind
- ❌ **Thua:** Hết 4 lượt đánh mà chưa đạt mục tiêu
- 🏆 **Thắng game:** Vượt qua tất cả 8 vòng

---

## 🧮 Hệ Thống Tính Điểm

Công thức tính điểm theo phong cách Balatro:

```
Điểm = (Base Chips + Card Chips) × Multiplier
```

### Giải thích:
- **Base Chips:** Điểm cơ bản từ loại tay poker (VD: Đôi = 10 chips)
- **Card Chips:** Giá trị chip của từng lá bài trong tay (VD: Ace = 11, King = 10, 7 = 7)
- **Multiplier:** Hệ số nhân từ loại tay poker (VD: Đôi = ×2)

### Ví dụ:
Bạn đánh tay **Đôi** gồm 2 lá **King** (♠K, ♥K):
```
Base chips từ Đôi  = 10
Chip từ K♠         = 10
Chip từ K♥         = 10
Tổng Chips         = 30
Multiplier Đôi     = ×2
Điểm cuối          = 30 × 2 = 60 điểm
```

---

## 🃏 Các Tay Poker

| Tay Poker | Tên Tiếng Việt | Base Chips | Multiplier | Yêu cầu |
|-----------|---------------|------------|------------|----------|
| Royal Flush | Thùng Phá Sảnh Hoàng Gia | 100 | ×8 | 10-J-Q-K-A cùng chất |
| Straight Flush | Thùng Phá Sảnh | 80 | ×8 | 5 lá liên tiếp cùng chất |
| Four of a Kind | Tứ Quý | 60 | ×7 | 4 lá cùng số |
| Full House | Cù Lũ | 40 | ×4 | 3 lá + 2 lá cùng số |
| Flush | Thùng | 35 | ×4 | 5 lá cùng chất |
| Straight | Sảnh | 30 | ×4 | 5 lá liên tiếp |
| Three of a Kind | Bộ Ba | 30 | ×3 | 3 lá cùng số |
| Two Pair | Hai Đôi | 20 | ×2 | 2 cặp lá cùng số |
| Pair | Đôi | 10 | ×2 | 2 lá cùng số |
| High Card | Bài Cao | 5 | ×1 | 1 lá bất kỳ |

### Giá trị chip của từng lá:

| Lá | Chip |
|----|------|
| Ace (A) | 11 |
| King (K) | 10 |
| Queen (Q) | 10 |
| Jack (J) | 10 |
| 10 | 10 |
| 9 | 9 |
| ... | ... |
| 2 | 2 |

---

## 🎰 Hệ Thống Blind

Game có 8 vòng với điểm mục tiêu tăng dần:

| Vòng | Tên Blind | Điểm Mục Tiêu |
|------|-----------|---------------|
| 1 | Lá Nhỏ | 300 |
| 2 | Lá Lớn | 450 |
| 3 | Lá Trùm | 600 |
| 4 | Lá Nhỏ II | 900 |
| 5 | Lá Lớn II | 1,200 |
| 6 | Lá Trùm II | 1,800 |
| 7 | Lá Nhỏ III | 2,400 |
| 8 | Lá Trùm Cuối | 3,600 |

### Thưởng khi thắng vòng:
- **$3 cơ bản** + **$1 cho mỗi lượt đánh còn dư**
- VD: Thắng vòng với 2 lượt đánh còn lại → nhận $5

---

## ⌨️ Phím Tắt

| Phím | Hành động |
|------|-----------|
| `Space` hoặc `Enter` | Đánh bài (Play Hand) |
| `D` | Bỏ bài (Discard) |
| `S` | Xếp bài theo số (Sort by Rank) |
| `A` | Xếp bài theo chất (Sort by Suit) |
| `Escape` | Bỏ chọn tất cả lá bài |
| `R` | Chơi lại (khi thua hoặc thắng) |

---

## 📁 Cấu Trúc Dự Án

```
Assets/
├── ga.cs                          # Entry point - kéo vào GameObject
├── Scenes/                        # Scene Unity
└── Scripts/
    ├── Card.cs                    # Model lá bài (Suit, Rank, chip value)
    ├── CardUI.cs                  # Hiển thị lá bài trên UI (click, hover)
    ├── Deck.cs                    # Quản lý bộ bài 52 lá (rút, bỏ, xáo)
    ├── GameManager.cs             # Điều khiển game (vòng, blind, luật chơi)
    ├── GameSetup.cs               # Tự động tạo toàn bộ UI khi Play
    ├── GameUIManager.cs           # Quản lý hiển thị UI (điểm, nút, thanh)
    ├── HandManager.cs             # Quản lý tay bài (chọn, sắp xếp)
    ├── KeyboardShortcuts.cs       # Phím tắt chơi nhanh
    ├── PokerHandEvaluator.cs      # Đánh giá tay poker
    └── ScoringSystem.cs           # Tính điểm Chips × Multiplier
```

### Mô tả từng script:

| Script | Vai trò |
|--------|---------|
| `ga.cs` | Điểm khởi đầu. Tự động thêm GameSetup và KeyboardShortcuts |
| `Card.cs` | Định nghĩa enum Suit/Rank và class Card với giá trị chip |
| `Deck.cs` | Tạo bộ bài, xáo bài (Fisher-Yates), rút bài, bỏ bài |
| `PokerHandEvaluator.cs` | Nhận danh sách lá bài → trả về loại tay poker tốt nhất |
| `ScoringSystem.cs` | Tính điểm cuối cùng, hỗ trợ nâng cấp hand level |
| `GameManager.cs` | Singleton quản lý toàn bộ flow game, vòng chơi, blind |
| `CardUI.cs` | Component UI cho mỗi lá bài: click chọn, hover, animation |
| `HandManager.cs` | Quản lý tay bài trên tay người chơi, sắp xếp |
| `GameUIManager.cs` | Cập nhật tất cả text, button, thanh tiến trình |
| `GameSetup.cs` | Tạo Canvas, card prefab, panels, buttons tự động |
| `KeyboardShortcuts.cs` | Map phím tắt đến các hành động game |

---

## 🔧 Tùy Chỉnh

### Thay đổi thông số game

Mở script `GameManager.cs` và chỉnh:

```csharp
public int handSize = 8;              // Số lá bài trên tay
public int maxHandsPerRound = 4;      // Số lượt đánh mỗi vòng
public int maxDiscardsPerRound = 3;   // Số lượt bỏ bài mỗi vòng
public int maxSelectedCards = 5;      // Tối đa lá bài được chọn
public int maxRounds = 8;             // Tổng số vòng
```

### Thay đổi mục tiêu Blind

Trong `GameManager.cs`, chỉnh mảng `blindTargets`:

```csharp
private int[] blindTargets = new int[]
{
    300, 450, 600, 900, 1200, 1800, 2400, 3600
};
```

### Thay đổi điểm cơ bản tay poker

Trong `PokerHandEvaluator.cs`, chỉnh giá trị chips và mult trong mỗi hàm Check:

```csharp
// VD: Tăng điểm cho Đôi
return new PokerHandResult(
    PokerHandType.Pair,
    pairs[0].Take(2).ToList(),
    "Đôi",
    10,    // ← Base chips (tăng số này)
    2f     // ← Multiplier (tăng số này)
);
```

### Thay đổi màu sắc lá bài

Trong `Card.cs`, chỉnh hàm `GetSuitColor()`:

```csharp
public Color GetSuitColor()
{
    switch (suit)
    {
        case Suit.Hearts:   return new Color(0.9f, 0.2f, 0.2f);  // Đỏ
        case Suit.Diamonds: return new Color(0.2f, 0.5f, 0.9f);  // Xanh dương
        case Suit.Clubs:    return new Color(0.2f, 0.7f, 0.3f);  // Xanh lá
        case Suit.Spades:   return new Color(0.2f, 0.2f, 0.2f);  // Đen
    }
}
```

---

## 📄 License

MIT License - Tự do sử dụng, chỉnh sửa và phân phối.
