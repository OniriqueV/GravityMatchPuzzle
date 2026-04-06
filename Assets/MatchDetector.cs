using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MatchDetector : MonoBehaviour
{
    // Nhân với radius của bi để xác định "chạm nhau"
    // 2.05 = 2 * radius + margin nhỏ (đủ để bắt bi sát cạnh, không bắt bi xa)
    [SerializeField] private float overlapMultiplier = 2.05f;

    private bool isChecking = false;

    public void CheckAllMatches()
    {
        if (!isChecking)
            StartCoroutine(CheckRoutine());
    }

    IEnumerator CheckRoutine()
    {
        isChecking = true;

        // Có thể có chain reaction: nổ xong bi rơi → tạo nhóm mới
        // Lặp cho đến khi không còn match nữa
        bool foundMatch = true;
        while (foundMatch)
        {
            foundMatch = false;

            BallColor[] allBalls = GetComponentsInChildren<BallColor>();
            if (allBalls.Length == 0) break;

            HashSet<BallColor> visited = new HashSet<BallColor>();
            List<List<BallColor>> matchGroups = new List<List<BallColor>>();

            foreach (BallColor ball in allBalls)
            {
                if (visited.Contains(ball)) continue;

                List<BallColor> group = BFS(ball, visited);

                if (group.Count >= 3)
                    matchGroups.Add(group);
            }

            if (matchGroups.Count > 0)
            {
                foundMatch = true;
                yield return StartCoroutine(ExplodeBalls(matchGroups));
                // Chờ bi rơi sau khi nổ
                yield return new WaitForSeconds(0.8f);
            }
        }

        isChecking = false;

        // Kiểm tra win/lose sau khi hết match
        FindObjectOfType<GameManager>()?.CheckWinLose();
    }

    List<BallColor> BFS(BallColor start, HashSet<BallColor> visited)
    {
        List<BallColor> group = new List<BallColor>();
        Queue<BallColor> queue = new Queue<BallColor>();

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            BallColor current = queue.Dequeue();
            group.Add(current);

            CircleCollider2D col = current.GetComponent<CircleCollider2D>();
            if (col == null) continue;

            float worldRadius = col.radius * current.transform.lossyScale.x;

            Collider2D[] hits = Physics2D.OverlapCircleAll(
                current.transform.position,
                worldRadius * overlapMultiplier
            );

            foreach (Collider2D hit in hits)
            {
                if (hit.gameObject == current.gameObject) continue;

                BallColor other = hit.GetComponent<BallColor>();
                if (other == null) continue;
                if (visited.Contains(other)) continue;
                if (other.colorIndex != current.colorIndex) continue;

                visited.Add(other);
                queue.Enqueue(other);
            }
        }

        return group;
    }

    IEnumerator ExplodeBalls(List<List<BallColor>> groups)
    {
        List<GameObject> toDestroy = new List<GameObject>();

        foreach (var group in groups)
            foreach (BallColor ball in group)
                if (ball != null) toDestroy.Add(ball.gameObject);

        // Chạy animation tất cả cùng lúc
        foreach (GameObject ball in toDestroy)
            if (ball != null) StartCoroutine(PopBall(ball));

        yield return new WaitForSeconds(0.3f);
    }

    IEnumerator PopBall(GameObject ball)
    {
        if (ball == null) yield break;

        float duration = 0.25f;
        float t = 0f;
        Vector3 originalScale = ball.transform.localScale;

        while (t < duration)
        {
            if (ball == null) yield break;
            t += Time.deltaTime;
            float ratio = t / duration;
            // Phình to rồi thu nhỏ dần
            float s = 1f + Mathf.Sin(ratio * Mathf.PI) * 0.6f;
            ball.transform.localScale = originalScale * s;
            yield return null;
        }

        if (ball != null) Destroy(ball);
    }
}