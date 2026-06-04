using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("UI Muerte")]
    public GameObject deathPanel;

    private bool gameOver;

    void Start()
    {
        Time.timeScale = 1f;
        gameOver = false;

        if (deathPanel != null)
        {
            deathPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (gameOver && Input.GetKeyDown(KeyCode.Return))
        {
            RestartLevel();
        }
    }

    public void ShowGameOver()
    {
        gameOver = true;

        if (deathPanel != null)
        {
            deathPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}