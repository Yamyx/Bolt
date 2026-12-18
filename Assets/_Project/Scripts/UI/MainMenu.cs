using UnityEngine;                  // fonctions de base de Unity
using UnityEngine.SceneManagement;  // permet de changer de scène

public class MainMenu : MonoBehaviour // MonoBehaviour = script posable sur un objet
{
    // À relier au bouton "Jouer"
    public void Play() // public = visible par le bouton
    {
        SceneManager.LoadScene("Game"); // charge la scène nommée "Game"
    }
}
