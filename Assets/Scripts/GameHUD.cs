using TMPro;
using UnityEngine;

// HUD prefab that goes in all 5 levels
// has the score/lives/time texts and the win and game over screens
public class GameHUD : MonoBehaviour
{
    [Header("HUD texts")]
    public TMP_Text levelText;
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public TMP_Text timeText;

    [Header("Win screen")]
    public GameObject winPanel;
    public GameObject winFirstButton;
    public TMP_Text winInfoText;
    public TMP_Text nextButtonText;

    [Header("Game over screen")]
    public GameObject gameOverPanel;
    public GameObject gameOverFirstButton;

    public PauseMenu pauseMenu;

    LevelLoader loader;

    void Awake()
    {
        loader = FindFirstObjectByType<LevelLoader>();
        winPanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    // these used to be "Time: " + time.ToString(...) which made a new string every
    // single frame (76 B a frame in FrameStats). TMP's SetText with {0} puts the
    // number straight into its own buffer, so nothing is allocated
    public void SetLevel(int level) { levelText.SetText("Level {0}", level); }
    public void SetScore(int score) { scoreText.SetText("Score: {0}", score); }
    public void SetLives(int lives) { livesText.SetText("Lives: {0}", lives); }

    int shownTenths = -1;

    public void SetTime(float time)
    {
        // the label only shows tenths, so only touch it when the tenth changes
        int tenths = Mathf.FloorToInt(time * 10f);
        if (tenths == shownTenths) return;
        shownTenths = tenths;
        timeText.SetText("Time: {0:1} s", tenths / 10f);
    }

    public void ShowWinScreen(float time, bool newBest, float bestTime, bool lastLevel)
    {
        pauseMenu.canPause = false;
        winPanel.SetActive(true);

        string info = "Your time: " + time.ToString("0.0") + " s\n";
        if (newBest) info += "New best time!";
        else info += "Best time: " + bestTime.ToString("0.0") + " s";
        winInfoText.text = info;

        // after level 5 the next scene is the credits
        nextButtonText.text = lastLevel ? "Credits" : "Next level";
        PauseMenu.SelectButton(winFirstButton);
    }

    public void ShowGameOver()
    {
        pauseMenu.canPause = false;
        gameOverPanel.SetActive(true);
        PauseMenu.SelectButton(gameOverFirstButton);
    }

    // buttons
    public void NextLevel() { loader.LoadNext(); }
    public void RestartLevel() { loader.Reload(); }
    public void MainMenu() { loader.LoadMenu(); }
}
