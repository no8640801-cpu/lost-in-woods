using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelWin : MonoBehaviour
{
    public GameObject winPanel;      // بانل الفوز
    public TMP_Text winText;         // اختياري: النص اللي هتكتبيه
    public string message = "You Won! Level Complete";
    public string nextSceneName;     // اسم الليفل اللي بعده

    bool finished;

    void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (finished || !other.CompareTag("Player")) return;
        finished = true;

        if (winText != null) winText.text = message;
        if (winPanel != null) winPanel.SetActive(true);

        Time.timeScale = 0f;                 // يوقف اللعبة
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;               // يظهر الماوس عشان يدوس الزرار
    }

    // اربطيها بزرار Next Level
    public void LoadNextLevel()
    {
        Time.timeScale = 1f;                 // مهم جدا قبل تحميل المشهد
        SceneManager.LoadScene(nextSceneName);
    }

}
