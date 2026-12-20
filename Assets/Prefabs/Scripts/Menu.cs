using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Кнопки головного меню
public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider speedSlider;

    private void Start()
    {
        Time.timeScale = 1f;
        speedSlider.value = PlayerPrefs.GetFloat("Speed", 12f);
    }

    public void StartButton() => SceneManager.LoadScene(1);
    public void SettingsButton() => Show(true);
    public void BackButton() => Show(false);
    public void SetSpeed(float value) => PlayerPrefs.SetFloat("Speed", value);

    public void ExitButton()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void Show(bool settings)
    {
        mainPanel.SetActive(!settings);
        settingsPanel.SetActive(settings);
    }
}
