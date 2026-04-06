using UnityEngine;

[CreateAssetMenu(fileName = "Level", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Thông tin màn")]
    public int levelNumber;
    public string levelName;

    [Header("Cấu hình bi")]
    public int colorCount = 3;
    public int ballsPerColor = 4;
    public int maxMoves = 10;

    [Header("Vị trí bi cố định (bỏ trống = random)")]
    public BallPlacement[] fixedBalls;

    [Header("Vật cản")]
    public ObstaclePlacement[] obstacles;

    [Header("Nút đặc biệt")]
    public bool hasRotate180 = false;
    public bool hasRotate360 = false;

    [Header("Âm thanh")]
    public AudioClip music;

    [Header("Background")]
    public Sprite background;
    }



[System.Serializable]
public class BallPlacement
{
    public int colorIndex;
    public Vector2 position;
}

[System.Serializable]
public class ObstaclePlacement
{
    public GameObject prefab;
    public Vector2 position;
    public Vector2 scale;
    public float rotation;
}