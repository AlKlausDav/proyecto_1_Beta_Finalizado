using UnityEngine;

public class GameEnding : MonoBehaviour
{
    [Header("Controles")]
    public KeyCode endGameKey = KeyCode.Alpha1;

    [Header("Panel Final")]
    public GameObject endingPanel;

    private bool endingShown = false;

    void Start()
    {
        if (endingPanel != null)
        {
            endingPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (!endingShown && Input.GetKeyDown(endGameKey))
        {
            ShowEnding();
        }
    }

    void ShowEnding()
    {
        endingShown = true;

        if (endingPanel != null)
        {
            endingPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }
}