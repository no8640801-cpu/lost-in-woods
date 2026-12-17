using TMPro;
using UnityEngine;

public class ResourceCollector : MonoBehaviour
{
    [Header("Wooden Blocks Settings")]
    public string blockTag = "wood";
    public int requiredBlocks = 5;
    public TMP_Text blocksCounterText;

    [Header("Ropes Settings")]
    public string ropeTag = "rope";
    public int requiredRopes = 3;
    public TMP_Text ropesCounterText;

    [Header("Bridge Settings")]
    public GameObject bridgeObject;
    public string buildZoneTag = "BridgeZone";


    [SerializeField] private int collectedBlocks = 0;
    [SerializeField] private int collectedRopes = 0;

    private bool blocksCompleted = false;
    private bool ropesCompleted = false;
    private bool allObjectivesCompleted = false;
    private bool bridgeBuilt = false;

    void Start()
    {
        bridgeObject.SetActive(false);
        UpdateAllUI();
        CheckObjectives(logMessages: false);
    }

    public void ResetLevel3Progress()
    {
        collectedBlocks = 0;
        collectedRopes = 0;
        blocksCompleted = false;
        ropesCompleted = false;
        allObjectivesCompleted = false;
        bridgeBuilt = false;
        if (bridgeObject != null)
        {
            bridgeObject.SetActive(false);
        }
        UpdateAllUI();

    }

    public bool hasAllResources()
    {
        return collectedBlocks >= requiredBlocks && collectedRopes >= requiredRopes;
    }

    public void BuildBridge()
    {
        if (hasAllResources() && !bridgeBuilt)
        {
            bridgeObject.SetActive(true);
            bridgeBuilt = true;
            Debug.Log("Bridge built successfully!");
        }
        else if (bridgeBuilt)
        {
            Debug.Log("Bridge has already been built.");
        }
        else
        {
            Debug.Log("Not enough resources to build the bridge.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(blockTag))
        {
            Destroy(other.gameObject);

            if (collectedBlocks < requiredBlocks)
            {
                collectedBlocks++;
                UpdateBlocksUI();
                CheckObjectives(logMessages: true);
            }
        }
        else if (other.CompareTag(ropeTag))
        {
            Destroy(other.gameObject);

            if (collectedRopes < requiredRopes)
            {
                collectedRopes++;
                UpdateRopesUI();
                CheckObjectives(logMessages: true);
            }
        }
    }

    private void CheckObjectives(bool logMessages)
    {
        if (!blocksCompleted && collectedBlocks >= requiredBlocks)
        {
            blocksCompleted = true;
            if (logMessages)
                Debug.Log("Wooden Blocks objective completed!");
        }

        if (!ropesCompleted && collectedRopes >= requiredRopes)
        {
            ropesCompleted = true;
            if (logMessages)
                Debug.Log("Ropes objective completed!");
        }

        if (!allObjectivesCompleted && blocksCompleted && ropesCompleted)
        {
            allObjectivesCompleted = true;
            if (logMessages)
                Debug.Log("Level 3 collection mission completed!");
        }
    }

    private void UpdateAllUI()
    {
        UpdateBlocksUI();
        UpdateRopesUI();
    }

    private void UpdateBlocksUI()
    {
        if (blocksCounterText != null)
            blocksCounterText.text = "Blocks: " + collectedBlocks + "/" + requiredBlocks;
    }

    private void UpdateRopesUI()
    {
        if (ropesCounterText != null)
            ropesCounterText.text = "Ropes: " + collectedRopes + "/" + requiredRopes;
    }
}