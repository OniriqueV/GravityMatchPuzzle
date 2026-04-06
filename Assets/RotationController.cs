using UnityEngine;
using System.Collections;

public class RotationController : MonoBehaviour
{
    public float rotationSpeed = 180f;
    public int movesLeft = 10;

    private bool isRotating = false;

    public bool IsRotating => isRotating;

    public void RotateLeft()
    {
        if (!isRotating && movesLeft > 0)
            StartCoroutine(DoRotate(90f));
    }

    public void RotateRight()
    {
        if (!isRotating && movesLeft > 0)
            StartCoroutine(DoRotate(-90f));
    }

    public void RotateFull180()
    {
        if (!isRotating && movesLeft > 0)
            StartCoroutine(DoRotate(180f));
    }

    public void RotateFull360()
    {
        if (!isRotating && movesLeft > 0)
            StartCoroutine(DoRotate(360f));
    }

    IEnumerator DoRotate(float angle)
    {
        isRotating = true;
        movesLeft--;

        // Cập nhật UI ngay khi trừ lượt
        FindObjectOfType<GameManager>()?.UpdateUI();

        float rotated = 0f;
        float direction = Mathf.Sign(angle);
        float total = Mathf.Abs(angle);

        while (rotated < total)
        {
            float step = rotationSpeed * Time.deltaTime;
            step = Mathf.Min(step, total - rotated);
            transform.Rotate(0, 0, direction * step);
            rotated += step;
            yield return null;
        }

        isRotating = false;

        // Chờ bi ổn định rồi check match
        yield return new WaitForSeconds(1.0f);

        FindObjectOfType<MatchDetector>()?.CheckAllMatches();
    }
}