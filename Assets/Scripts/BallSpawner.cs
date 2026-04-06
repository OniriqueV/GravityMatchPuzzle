using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class BallSpawner : MonoBehaviour
{
    public GameObject ballPrefab;
    public int colorCount = 3;
    public int ballsPerColor = 4;
    public BoxCollider2D gameArea;

    // Khoảng cách tối thiểu giữa tâm 2 bi (diameter 1.0 + buffer 0.2)
    private const float MIN_DISTANCE = 1.2f;

    // Chiều cao spawn (bi rơi xuống từ trên)
    private const float SPAWN_HEIGHT_OFFSET = 0.6f;

    void Start()
    {
        transform.rotation = Quaternion.identity;

        LevelData level = LevelManager.Instance?.GetCurrentLevel();
        if (level != null)
        {
            colorCount    = level.colorCount;
            ballsPerColor = level.ballsPerColor;
        }

        StartCoroutine(SpawnThenWake());
    }

    IEnumerator SpawnThenWake()
    {
        SpawnBalls();

        // Đợi 1 frame để Unity khởi tạo collider xong
        yield return null;

        // Bật gravity từng bi với delay nhỏ để tránh overlap burst
        Rigidbody2D[] allRbs = GetBallRigidbodies();

        // Phase 1: enable gravity đồng loạt nhưng velocity = 0
        foreach (Rigidbody2D rb in allRbs)
        {
            rb.gravityScale = 1f;
            rb.velocity     = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.WakeUp();
        }

        // Phase 2: chờ physics ổn định (3 fixed frames)
        for (int i = 0; i < 3; i++)
            yield return new WaitForFixedUpdate();

        // Phase 3: nếu bi nào vẫn suspended, nudge nhẹ xuống
        foreach (Rigidbody2D rb in GetBallRigidbodies())
        {
            if (rb == null) continue;
            if (Mathf.Abs(rb.velocity.y) < 0.05f)
                rb.AddForce(Vector2.down * 0.5f, ForceMode2D.Impulse);
        }
    }

    Rigidbody2D[] GetBallRigidbodies()
    {
        List<Rigidbody2D> list = new List<Rigidbody2D>();
        foreach (Transform child in transform)
        {
            Rigidbody2D rb = child.GetComponent<Rigidbody2D>();
            if (rb != null && child.CompareTag("Ball"))
                list.Add(rb);
        }
        return list.ToArray();
    }

    public void SpawnBalls()
    {
        LevelData level = LevelManager.Instance?.GetCurrentLevel();

        if (level != null)
            SpawnObstacles(level);

        if (level != null && level.fixedBalls != null && level.fixedBalls.Length > 0)
            SpawnFixed(level.fixedBalls);
        else
            SpawnRandom();
    }

    void SpawnFixed(BallPlacement[] placements)
    {
        foreach (BallPlacement bp in placements)
        {
            GameObject ball = Instantiate(ballPrefab,
                new Vector3(bp.position.x, bp.position.y, 0), Quaternion.identity);

            ball.transform.SetParent(transform, true);

            Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
            rb.gravityScale    = 0f;
            rb.velocity        = Vector2.zero;
            rb.angularVelocity = 0f;

            ball.GetComponent<BallColor>().SetColor(bp.colorIndex);
        }
    }

    void SpawnRandom()
    {
        List<int> colorList = new List<int>();
        for (int c = 0; c < colorCount; c++)
            for (int i = 0; i < ballsPerColor; i++)
                colorList.Add(c);

        Shuffle(colorList);

        List<Vector2> usedPos = new List<Vector2>();
        GetBounds(out float minX, out float maxX, out float minY, out float maxY);

        foreach (int color in colorList)
        {
            Vector2 pos = FindFreePosition(usedPos, minX, maxX, minY, maxY);
            usedPos.Add(pos);

            // Spawn bi ở vị trí tính được (gravity off, sẽ bật ở SpawnThenWake)
            GameObject ball = Instantiate(ballPrefab,
                new Vector3(pos.x, pos.y, 0), Quaternion.identity);

            ball.transform.SetParent(transform, true);

            Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
            rb.gravityScale    = 0f;
            rb.velocity        = Vector2.zero;
            rb.angularVelocity = 0f;

            ball.GetComponent<BallColor>().SetColor(color);
        }
    }

    void GetBounds(out float minX, out float maxX, out float minY, out float maxY)
    {
        minX = float.MaxValue; maxX = float.MinValue;
        minY = float.MaxValue; maxY = float.MinValue;

        foreach (Transform child in transform)
        {
            if (!child.name.StartsWith("Wall")) continue;
            Collider2D col = child.GetComponent<Collider2D>();
            if (col == null) continue;
            Bounds b = col.bounds;
            if (b.min.x < minX) minX = b.min.x;
            if (b.max.x > maxX) maxX = b.max.x;
            if (b.min.y < minY) minY = b.min.y;
            if (b.max.y > maxY) maxY = b.max.y;
        }
    }

    Vector2 FindFreePosition(List<Vector2> used,
        float minX, float maxX, float minY, float maxY)
    {
        float centerX = (minX + maxX) / 2f;
        float centerY = (minY + maxY) / 2f;

        // margin 0.8 để bi không spawn sát tường
        float halfW = (maxX - minX) / 2f - 0.8f;
        float halfH = (maxY - minY) / 2f - 0.8f;

        for (int i = 0; i < 500; i++)
        {
            float x = Random.Range(centerX - halfW, centerX + halfW);
            float y = Random.Range(centerY - halfH, centerY + halfH);
            Vector2 candidate = new Vector2(x, y);

            // Kiểm tra khoảng cách với bi đã đặt
            bool tooClose = false;
            foreach (Vector2 p in used)
            {
                if (Vector2.Distance(candidate, p) < MIN_DISTANCE)
                { tooClose = true; break; }
            }
            if (tooClose) continue;

            // Kiểm tra không overlap obstacle (bán kính 0.55 để có buffer)
            Collider2D hit = Physics2D.OverlapCircle(candidate, 0.55f);
            if (hit != null && hit.GetComponent<BallColor>() == null)
                continue;

            return candidate;
        }

        // Fallback: trả về center (không lý tưởng nhưng tránh crash)
        return new Vector2(centerX, centerY + Random.Range(-halfH * 0.5f, halfH * 0.5f));
    }

    void Shuffle(List<int> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    void SpawnObstacles(LevelData level)
    {
        if (level.obstacles == null) return;

        foreach (ObstaclePlacement op in level.obstacles)
        {
            if (op.prefab == null) continue;

            GameObject obs = Instantiate(
                op.prefab,
                new Vector3(op.position.x, op.position.y, 0),
                Quaternion.Euler(0, 0, op.rotation)
            );

            obs.transform.SetParent(transform, true);

            if (op.scale != Vector2.zero)
                obs.transform.localScale = new Vector3(op.scale.x, op.scale.y, 1);
        }
    }
}