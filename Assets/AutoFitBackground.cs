using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AutoFitBackground : MonoBehaviour
{
    void Start()
    {
        Fit();
    }

    void Fit()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;

        Sprite sprite = sr.sprite;
        if (sprite == null) return;

        float spriteW = sprite.bounds.size.x;
        float spriteH = sprite.bounds.size.y;

        float camH = Camera.main.orthographicSize * 2f;
        float camW = camH * Camera.main.aspect;

        float scaleX = camW / spriteW;
        float scaleY = camH / spriteH;
        float scale = Mathf.Max(scaleX, scaleY); // đảm bảo phủ FULL màn hình

        transform.localScale = new Vector3(scale, scale, 1);
    }
}