using UnityEngine;
using TMPro;
using DialogueEditor;

public class DialogueManager : MonoBehaviour
{
    [Header("Gameplay")]
    public GameObject fireObject;        // FireOrb
    public GameObject healthBarCanvas;   // HealthBarCanvas
    public GameObject timerCanvas;       // sticks canvas
    public TMP_Text timerText;           // TimerText
    public float timeRemaining = 120f;

    bool timerRunning;

    void Start()
    {
        if (fireObject != null) fireObject.SetActive(false);
        SetCanvasVisible(healthBarCanvas, false);
        SetCanvasVisible(timerCanvas, false);
    }

    // اربطيها بالـ Event بتاع آخر نود في المحادثة
    public void StartGameplay()
    {
        Debug.Log("StartGameplay اشتغلت");

        if (fireObject != null) fireObject.SetActive(true);
        SetCanvasVisible(healthBarCanvas, true);
        SetCanvasVisible(timerCanvas, true);

        timerRunning = true;
    }

    void Update()
    {
        if (!timerRunning) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            timerRunning = false;
            // خلص الوقت
        }

        if (timerText != null)
            timerText.text = Mathf.CeilToInt(timeRemaining).ToString();
    }

    void SetCanvasVisible(GameObject canvasObj, bool visible)
    {
        if (canvasObj == null) return;
        Canvas c = canvasObj.GetComponent<Canvas>();
        if (c != null) c.enabled = visible;
        else canvasObj.SetActive(visible);
    }
}