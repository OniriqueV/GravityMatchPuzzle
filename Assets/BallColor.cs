using UnityEngine;

public class BallColor : MonoBehaviour
{
    public int colorIndex;
    public Sprite[] colorSprites;  // gán trong Inspector

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void SetColor(int index)
    {
        colorIndex = index;

        if (colorSprites != null && index < colorSprites.Length)
        {
            sr.sprite = colorSprites[index];
            sr.color = Color.white; // reset tint về trắng
        }
    }
}