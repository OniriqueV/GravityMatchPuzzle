using UnityEngine;

// Singleton — tồn tại giữa các scene
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    public LevelData[] allLevels; // kéo tất cả LevelData vào đây trong Inspector

    // Màn đang chơi (set từ LevelSelect)
    public static int CurrentLevelIndex = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public LevelData GetCurrentLevel()
    {
        if (allLevels == null || allLevels.Length == 0) return null;
        return allLevels[Mathf.Clamp(CurrentLevelIndex, 0, allLevels.Length - 1)];
    }

    public int TotalLevels => allLevels != null ? allLevels.Length : 0;

    public bool IsLevelUnlocked(int index)
    {
        // Màn 0 luôn mở, các màn sau cần hoàn thành màn trước
        return index <= SaveSystem.GetHighestUnlockedLevel();
    }
}