using TMPro;                    // textes
using UnityEngine;              // fonctions de base de Unity
using UnityEngine.SceneManagement; // changement de scène

// Panneau de fin de partie. À poser sur le panneau lui-même (avec un CanvasGroup).
public class EndGamePanel : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText; // affiche "Victoire" ou "Défaite"

    private CanvasGroup group; // sert à afficher / cacher le panneau

    private void Awake()
    {
        if (!TryGetComponent(out group)) group = gameObject.AddComponent<CanvasGroup>();
        SetShown(false); // caché au lancement
    }

    // Appelé par le GameManager
    public void Show(bool victory)
    {
        titleText.text = victory ? "Victoire" : "Défaite";
        SetShown(true);
    }

    // À relier au bouton "Menu principal"
    public void BackToMenu()
    {
        Time.timeScale = 1f;                // au cas où le jeu était en pause
        SceneManager.LoadScene("MainMenu"); // retourne à l'accueil
    }

    private void SetShown(bool on) // visible et cliquable, ou invisible et traversable
    {
        group.alpha = on ? 1f : 0f;
        group.interactable = on;
        group.blocksRaycasts = on; // visible = bloque les clics sur le plateau derrière
    }
}
