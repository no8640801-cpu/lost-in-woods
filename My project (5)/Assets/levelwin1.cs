using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelWin1 : MonoBehaviour
{
    [Header("References")]
    public Life player;                  // الأوبجكت اللي عليه سكريبت Life
    public int sticksRequired = 5;

    [Header("Win UI")]
    public GameObject winPanel;
    public TMP_Text winText;
    public string message = "You Won! Level Complete";
    public string nextSceneName;

    bool finished;

    void Start()
    {
        Time.timeScale = 1f;
        if (winPanel != null) winPanel.SetActive(false);
    }

    void Update()
    {
        if (finished || player == null) return;
        if (player.isDead) return;       // ما يكسبش وهو ميت

        bool sticksOk = WoodCollector1.sharedCollectedWood >= sticksRequired;
        bool healthOk = player.goalReached;

        if (sticksOk && healthOk) Win();
    }

    void Win()
    {
        finished = true;

        if (winText != null) winText.text = message;
        if (winPanel != null)
        {
            winPanel.SetActive(true);
            winPanel.transform.SetAsLastSibling();   // قدام بانل الجيم أوفر
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // اربطيها بزرار Next Level
    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}