using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // À relier au bouton "Jouer"
    public void Play()
    {
        SceneManager.LoadScene("Game");
    }
}
