using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI movesText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI statusText;
    public Button btnLeft;
    public Button btnRight;
    public Button btnRestart;
    public Button btnNextLevel;
    public GameObject starsPanel;
    public Image[] starImages;

    [Header("Star Colors")]
    public Color starOnColor  = new Color(1f, 0.85f, 0f);
    public Color starOffColor = new Color(0.3f, 0.3f, 0.3f);

    [Header("Special Buttons")]
    public Button btnRotate180;
    public Button btnRotate360;

    private RotationController rotCtrl;

    void Start()
    {
        rotCtrl = GetComponent<RotationController>();

        LevelData level = LevelManager.Instance?.GetCurrentLevel();
        if (level != null)
        {
            rotCtrl.movesLeft = level.maxMoves;
            if (levelText != null)
                levelText.text = "Man " + (LevelManager.CurrentLevelIndex + 1);
        }

        if (statusText   != null) statusText.gameObject.SetActive(false);
        if (btnRestart   != null) btnRestart.gameObject.SetActive(false);
        if (btnNextLevel != null) btnNextLevel.gameObject.SetActive(false);
        if (starsPanel   != null) starsPanel.SetActive(false);
        if (btnRotate180 != null)
            btnRotate180.gameObject.SetActive(level != null && level.hasRotate180);
        if (btnRotate360 != null)
            btnRotate360.gameObject.SetActive(level != null && level.hasRotate360);

        UpdateUI();
        AudioManager.Instance?.PlayLevelMusic(level?.music);
    }

    public void UpdateUI()
    {
        if (movesText != null && rotCtrl != null)
            movesText.text = "Luot con: " + rotCtrl.movesLeft;
    }

    public void CheckWinLose()
    {
        BallColor[] remaining = GetComponentsInChildren<BallColor>();

        if (remaining.Length == 0)
        {
            int stars = CalcStars();
            SaveSystem.SaveStars(LevelManager.CurrentLevelIndex, stars);
            SaveSystem.UnlockNextLevel(LevelManager.CurrentLevelIndex);
            ShowResult("Thang roi!", true, stars);
            return;
        }

        Dictionary<int, int> countPerColor = new Dictionary<int, int>();
        foreach (BallColor ball in remaining)
        {
            if (!countPerColor.ContainsKey(ball.colorIndex))
                countPerColor[ball.colorIndex] = 0;
            countPerColor[ball.colorIndex]++;
        }

        foreach (var kv in countPerColor)
        {
            if (kv.Value < 3)
            {
                ShowResult("Khong the thang!", false, 0);
                return;
            }
        }

        if (rotCtrl.movesLeft <= 0)
            ShowResult("Het luot mat!", false, 0);
    }

    int CalcStars()
    {
        LevelData level = LevelManager.Instance?.GetCurrentLevel();
        if (level == null) return 1;
        float ratio = (float)rotCtrl.movesLeft / level.maxMoves;
        if (ratio > 0.5f) return 3;
        if (ratio > 0.2f) return 2;
        return 1;
    }

    void ShowResult(string message, bool win, int stars)
    {
        if (btnLeft  != null) btnLeft.interactable  = false;
        if (btnRight != null) btnRight.interactable = false;

        if (statusText != null)
        {
            statusText.text = message;
            statusText.gameObject.SetActive(true);
        }

        if (btnRestart != null) btnRestart.gameObject.SetActive(true);

        bool hasNext = LevelManager.Instance != null &&
                       LevelManager.CurrentLevelIndex + 1 < LevelManager.Instance.TotalLevels;
        if (win && hasNext && btnNextLevel != null)
            btnNextLevel.gameObject.SetActive(true);

        if (win && starsPanel != null && starImages != null)
        {
            starsPanel.SetActive(true);
            for (int i = 0; i < starImages.Length; i++)
                starImages[i].color = (i < stars) ? starOnColor : starOffColor;
        }
    }

    public void RestartGame()  { SceneManager.LoadScene("GameScene"); }
    public void GoNextLevel()  { LevelManager.CurrentLevelIndex++; SceneManager.LoadScene("GameScene"); }
    public void GoMainMenu()   { SceneManager.LoadScene("MainMenu"); }
}