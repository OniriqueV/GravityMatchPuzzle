using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelSelectManager : MonoBehaviour
{
    public GameObject levelButtonPrefab; // prefab nút màn chơi
    public Transform buttonContainer;    // Grid/Layout group chứa các nút

    void Start()
    {
        if (LevelManager.Instance == null) return;
        
        for (int i = 0; i < LevelManager.Instance.TotalLevels; i++)
        {
            int index = i; // capture cho lambda
            GameObject btn = Instantiate(levelButtonPrefab, buttonContainer);

            // Số màn
            btn.GetComponentInChildren<TextMeshProUGUI>().text = (i + 1).ToString();

            // Sao đã đạt
            int stars = SaveSystem.GetStars(i);
            // Nếu prefab có Image[] cho sao thì set ở đây
            // (xem hướng dẫn tạo prefab bên dưới)

            // Khóa/mở
            bool unlocked = LevelManager.Instance.IsLevelUnlocked(i);
            btn.GetComponent<Button>().interactable = unlocked;

            // Tối màu nút bị khóa
            if (!unlocked)
            {
                var img = btn.GetComponent<Image>();
                if (img != null) img.color = new Color(0.4f, 0.4f, 0.4f);
            }

            btn.GetComponent<Button>().onClick.AddListener(() =>
            {
                LevelManager.CurrentLevelIndex = index;
                SceneManager.LoadScene("GameScene");
            });
        }
        AudioManager.Instance?.PlayMenuMusic();
    }

    public void GoBack()
    {
        SceneManager.LoadScene("MainMenu");
    }
}