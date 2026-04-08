# 🎮 Gravity Match Puzzle  
**Puzzle xoay trọng lực + bi rơi + match 3**  
Unity • Mobile • 2D Physics Puzzle

Gravity Match Puzzle là một trò chơi puzzle nơi người chơi xoay toàn bộ bản đồ để thay đổi hướng rơi của các viên bi. Khi các viên bi cùng màu tụ lại thành nhóm ≥3, chúng sẽ nổ và mang lại điểm. Người chơi phải hoàn thành yêu cầu màn chơi trong giới hạn lượt xoay.

---

## 🧩 Gameplay chính  
- Người chơi **xoay màn chơi 90°/180°/360°** (tùy level).  
- Toàn bộ bi rơi theo **Gravity của Physics2D** và va chạm thật.  
- Khi **≥3 bi cùng màu chạm nhau → Match → Nổ**.  
- Màn chơi yêu cầu:
  - Xóa toàn bộ bi  
  - Xóa đúng số lượng  
  - Hoàn thành trong số lượt xoay giới hạn  
- Có nhiều loại vật cản:
  - Tường cố định  
  - Khối đá/băng  
  - Thanh gỗ  
  - Vật thể không xoay theo map  

---

## ✨ Video Demo  
https://drive.google.com/drive/folders/1ldPphnOsRR3wE4Cw-2YbLOuAx-6IcU7X?hl=vi

---

## 📸 Screenshots  
https://drive.google.com/drive/folders/1ldPphnOsRR3wE4Cw-2YbLOuAx-6IcU7X?hl=vi

---

## ⚙️ Công nghệ & kỹ thuật sử dụng  
### **Unity Systems**
- **Rigidbody2D (Dynamic)** — mô phỏng rơi thực  
- **CircleCollider2D** cho bi  
- **BoxCollider2D / PolygonCollider2D** cho vật cản  
- Xử lý rơi bằng **Physics2D + Gravity Scale**  
- Hiệu ứng:
  - Particle explosion khi bi nổ
  - Tween cho UI (DOTween hoặc Animation)

### **Code Architecture**
- Xoay toàn bản đồ bằng:
  ```csharp
  transform.Rotate(new Vector3(0, 0, rotateAngle));

📱 Build
Platform: Android
Unity Version: 2022.x
APK Download: https://drive.google.com/drive/folders/1ldPphnOsRR3wE4Cw-2YbLOuAx-6IcU7X?hl=vi
Mở → Build Settings → Android → Build
