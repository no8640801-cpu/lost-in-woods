using TMPro;
using UnityEngine;

public class WoodCollector1 : MonoBehaviour
{
    public static int sharedCollectedWood = 0;

    [Header("Wood Settings")]
    public int requiredWood = 5;

    [Header("UI")]
    public TMP_Text woodCounterText;

    private bool missionCompleted = false;

    void Start()
    {
        if (sharedCollectedWood >= requiredWood)
            missionCompleted = true;

        UpdateCounter();
    }

    public void ResetProgress()
    {
        sharedCollectedWood = 0;
        missionCompleted = false;
        UpdateCounter();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("suitable"))
        {
            Destroy(other.gameObject);

            if (sharedCollectedWood < requiredWood)
            {
                sharedCollectedWood++;
                UpdateCounter();

                if (sharedCollectedWood >= requiredWood && !missionCompleted)
                {
                    missionCompleted = true;
                    Debug.Log("Side Mission Completed!");
                }
            }
        }
        else if (other.CompareTag("unsuitable"))
        {
            Debug.Log("This wood is not suitable!");
        }
    }

    void UpdateCounter()
    {
        if (woodCounterText != null)
            woodCounterText.text = "Wood: " + sharedCollectedWood + "/" + requiredWood;
    }
}