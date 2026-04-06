using UnityEngine;

public class GameBackground : MonoBehaviour
{
    public SpriteRenderer bgRenderer;

    void Start()
    {
        var level = LevelManager.Instance.GetCurrentLevel();

        if (level != null && level.background != null)
        {
            bgRenderer.sprite = level.background;
        }
    }
}