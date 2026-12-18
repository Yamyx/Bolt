using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private CanvasGroup pausePanel;

    private void Start()
    {
        Hide();
        Time.timeScale = 1f;
    }


    public void Pause()
    {
        Show();
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        Hide();
        Time.timeScale = 1f;
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f; // sinon le temps reste figé
        SceneManager.LoadScene("MainMenu");
    }

    private void Show()
    {
        pausePanel.alpha = 1f;
        pausePanel.gameObject.SetActive(true);
        
    }
    private void Hide()
    {
        pausePanel.alpha = 0;
        pausePanel.gameObject.SetActive(false);
    }
}
