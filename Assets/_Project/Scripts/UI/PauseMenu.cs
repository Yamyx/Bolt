using UnityEngine;                  // fonctions de base de Unity
using UnityEngine.SceneManagement;  // permet de changer de scène

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel; // le panneau de pause, à glisser dans l'Inspector

    private void Start() // appelé une fois au lancement de la scène
    {
        pausePanel.SetActive(false); // cache le panneau
        Time.timeScale = 1f;         // le temps s'écoule normalement
    }

    public void Pause() // bouton Pause
    {
        Debug.Log("menu pause");
        pausePanel.SetActive(true); // affiche le panneau
        Time.timeScale = 0f;        // fige le temps
    }

    public void Resume() // bouton Reprendre
    {
        pausePanel.SetActive(false); // cache le panneau
        Time.timeScale = 1f;         // relance le temps
    }

    public void BackToMenu() // bouton Menu
    {
        Time.timeScale = 1f; // sinon le temps reste figé
        SceneManager.LoadScene("MainMenu"); // retourne à l'accueil
    }
}
