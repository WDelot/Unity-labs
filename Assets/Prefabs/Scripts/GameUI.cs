using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Лічильники, меню паузи та екран фінішу
public class GameUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private TMP_Text counter;
    [SerializeField] private TMP_Text result;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject finishPanel;

    private void Start() => Time.timeScale = 1f;

    private void Update()
    {
        counter.text = $"Flips: {player.Flips}   Coins: {player.Collected}";

        if (player.Finished)
        {
            if (!finishPanel.activeSelf)
            {
                result.text = "FINISH!\n" + counter.text +
                    $"\nTotal coins: {SaveSystem.Data.coins}\nBest flips: {SaveSystem.Data.bestFlips}";
                finishPanel.SetActive(true);
                Time.timeScale = 0f;
            }
            return;
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            SetPause(!pausePanel.activeSelf);
    }

    public void Resume() => SetPause(false);
    public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    public void MainMenu() => SceneManager.LoadScene(0);

    private void SetPause(bool paused)
    {
        pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
    }
}
