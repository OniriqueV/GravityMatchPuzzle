using UnityEngine;

/// <summary>
/// Gắn vào GameObject con của Canvas (tạo 1 Panel bọc toàn bộ UI).
/// Tự động thu nhỏ UI tránh vùng notch / home bar / camera punch-hole
/// trên các điện thoại hiện đại.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class SafeAreaHandler : MonoBehaviour
{
    private RectTransform rect;
    private Rect lastSafeArea = Rect.zero;
    private ScreenOrientation lastOrientation = ScreenOrientation.Unknown;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    void Update()
    {
        // Chỉ update khi safe area hoặc orientation thay đổi (tránh mỗi frame)
        Rect safeArea = Screen.safeArea;
        if (safeArea == lastSafeArea && Screen.orientation == lastOrientation) return;

        lastSafeArea    = safeArea;
        lastOrientation = Screen.orientation;
        ApplySafeArea(safeArea);
    }

    void ApplySafeArea(Rect safe)
    {
        if (rect == null) return;

        Vector2 screenSize = new Vector2(Screen.width, Screen.height);

        // Convert pixel → normalized (0..1)
        Vector2 anchorMin = safe.position / screenSize;
        Vector2 anchorMax = (safe.position + safe.size) / screenSize;

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}