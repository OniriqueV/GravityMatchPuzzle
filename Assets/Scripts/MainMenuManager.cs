using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void StartGame()
    {
        LevelManager.CurrentLevelIndex = 0;
        SceneManager.LoadScene("GameScene");
        AudioManager.Instance?.PlayMenuMusic();
        
    }

    public void OpenLevelSelect()
    {
        SceneManager.LoadScene("LevelSelect");
    }
}