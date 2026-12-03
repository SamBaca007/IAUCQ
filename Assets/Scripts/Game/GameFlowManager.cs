using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    [Header("Paneles UI")]
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    [Header("Audio de Fin de Partida")]
    public AudioClip gameOverSFX;
    public AudioClip victorySFX;

    public bool IsGameEnded { get; private set; } = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        Time.timeScale = 1f;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
    }

    public void TriggerGameOver()
    {
        if (IsGameEnded) return;
        IsGameEnded = true;

        EndMatch(gameOverPanel, gameOverSFX);
    }

    public void TriggerVictory()
    {
        if (IsGameEnded) return;
        IsGameEnded = true;

        EndMatch(victoryPanel, victorySFX);
    }

    private void EndMatch(GameObject panelToShow, AudioClip endClip)
    {
        AudioManager.Instance?.StopMusic();
        AudioManager.Instance?.PlaySFX(endClip);

        if (panelToShow != null) panelToShow.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}