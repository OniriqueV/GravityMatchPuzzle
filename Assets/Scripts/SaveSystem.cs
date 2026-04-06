using UnityEngine;

public static class SaveSystem
{
    private const string KEY_HIGHEST_LEVEL = "highest_unlocked_level";
    private const string KEY_STARS_PREFIX  = "stars_level_";

    // Màn cao nhất đã mở khóa
    public static int GetHighestUnlockedLevel()
    {
        return PlayerPrefs.GetInt(KEY_HIGHEST_LEVEL, 0);
    }

    public static void UnlockNextLevel(int justCompletedIndex)
    {
        int current = GetHighestUnlockedLevel();
        if (justCompletedIndex >= current)
        {
            PlayerPrefs.SetInt(KEY_HIGHEST_LEVEL, justCompletedIndex + 1);
            PlayerPrefs.Save();
        }
    }

    // Lưu số sao từng màn (1-3 sao)
    public static void SaveStars(int levelIndex, int stars)
    {
        int existing = GetStars(levelIndex);
        if (stars > existing)
        {
            PlayerPrefs.SetInt(KEY_STARS_PREFIX + levelIndex, stars);
            PlayerPrefs.Save();
        }
    }

    public static int GetStars(int levelIndex)
    {
        return PlayerPrefs.GetInt(KEY_STARS_PREFIX + levelIndex, 0);
    }

    // Xóa toàn bộ dữ liệu (dùng khi debug)
    public static void ResetAll()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}