using UnityEngine;

/// <summary>
/// Gắn vào Main Camera.
///
/// CÁCH DÙNG:
///   Cách A (khuyên dùng): Tạo 1 empty GameObject tên "GameAreaBounds",
///   set position/scale để bao phủ đúng vùng chơi, kéo vào field boundsTarget.
///   Script sẽ dùng lossyScale của object đó làm kích thước vùng fit.
///
///   Cách B: Để boundsTarget trống → script tự tính bounds từ tất cả
///   Collider2D con của gameAreaRoot (không lọc theo tên).
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    [Header("=== Cách A: Dùng Bounds Marker (khuyên dùng) ===")]
    [Tooltip("1 empty GO đặt đúng tâm, scale = kích thước vùng chơi (world units)")]
    public Transform boundsTarget;

    [Header("=== Cách B: Tự tính từ Collider2D ===")]
    [Tooltip("Root chứa các Wall collider (thường là BallSpawner)")]
    public Transform gameAreaRoot;

    [Header("Padding (World Units)")]
    public float paddingTop    = 0.4f;
    public float paddingBottom = 0.4f;
    public float paddingLeft   = 0.3f;
    public float paddingRight  = 0.3f;

    [Header("Debug")]
    public bool showDebugLog = true;

    private Camera cam;

    void Awake() => cam = GetComponent<Camera>();
    void Start() => FitCamera();
    void OnRectTransformDimensionsChange() => FitCamera();

    public void FitCamera()
    {
        if (cam == null) return;

        Bounds bounds = new Bounds();
        bool ok = false;

        // --- Cách A: dùng marker GO ---
        if (boundsTarget != null)
        {
            bounds = new Bounds(
                boundsTarget.position,
                new Vector3(
                    Mathf.Abs(boundsTarget.lossyScale.x),
                    Mathf.Abs(boundsTarget.lossyScale.y), 0));
            ok = true;
            Log($"[CameraFit] Cách A | center={bounds.center} size={bounds.size}");
        }
        // --- Cách B: tự tính từ colliders ---
        else if (gameAreaRoot != null)
        {
            bounds = CalcBoundsFromColliders(gameAreaRoot);
            ok = bounds.size.magnitude > 0.01f;
            Log($"[CameraFit] Cách B | center={bounds.center} size={bounds.size} ok={ok}");
        }
        else
        {
            Debug.LogWarning("[CameraFit] Chưa gán boundsTarget hoặc gameAreaRoot!");
            return;
        }

        if (!ok)
        {
            Debug.LogWarning("[CameraFit] Bounds không hợp lệ. Kiểm tra Wall colliders.");
            return;
        }

        ApplyToCamera(bounds);
    }

    void ApplyToCamera(Bounds bounds)
    {
        float worldW = bounds.size.x + paddingLeft + paddingRight;
        float worldH = bounds.size.y + paddingTop  + paddingBottom;

        // Tâm camera dịch theo padding bất đối xứng
        float cx = bounds.center.x + (paddingRight - paddingLeft) * 0.5f;
        float cy = bounds.center.y + (paddingTop - paddingBottom) * 0.5f;
        transform.position = new Vector3(cx, cy, transform.position.z);

        // aspect = width / height của màn hình thực tế lúc runtime
        float aspect = (float)Screen.width / Screen.height;

        float sizeFromHeight = worldH * 0.5f;
        float sizeFromWidth  = (worldW * 0.5f) / aspect;

        // Lấy cái nào lớn hơn → đảm bảo GameArea không bị cắt
        cam.orthographicSize = Mathf.Max(sizeFromHeight, sizeFromWidth);

        Log($"[CameraFit] Screen={Screen.width}x{Screen.height} aspect={aspect:F3} " +
            $"worldW={worldW:F2} worldH={worldH:F2} orthoSize={cam.orthographicSize:F3}");
    }

    Bounds CalcBoundsFromColliders(Transform root)
    {
        Bounds b = new Bounds(root.position, Vector3.zero);
        bool found = false;

        foreach (Collider2D col in root.GetComponentsInChildren<Collider2D>())
        {
            // Bỏ qua collider của bi
            if (col.GetComponent<BallColor>() != null) continue;
            // Bỏ qua trigger
            if (col.isTrigger) continue;

            if (!found) { b = col.bounds; found = true; }
            else          b.Encapsulate(col.bounds);
        }

        return b;
    }

    void Log(string msg) { if (showDebugLog) Debug.Log(msg); }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Bounds b;
        if (boundsTarget != null)
            b = new Bounds(boundsTarget.position,
                new Vector3(Mathf.Abs(boundsTarget.lossyScale.x),
                            Mathf.Abs(boundsTarget.lossyScale.y), 0));
        else if (gameAreaRoot != null)
            b = CalcBoundsFromColliders(gameAreaRoot);
        else return;

        // Cyan = bounds gốc
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(b.center, b.size);

        // Green = sau padding
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(
            new Vector3(b.center.x + (paddingRight - paddingLeft) * 0.5f,
                        b.center.y + (paddingTop   - paddingBottom) * 0.5f, 0),
            new Vector3(b.size.x + paddingLeft + paddingRight,
                        b.size.y + paddingTop  + paddingBottom, 0));
    }
#endif
}