using System.Collections;       // nécessaire pour les coroutines
using UnityEngine;              // fonctions de base de Unity
using UnityEngine.EventSystems; // détection des clics et du toucher
using UnityEngine.UI;           // composants d'interface (Image...)

public class CardView : MonoBehaviour, // la carte visible à l'écran
    IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerClickHandler // appui, relâchement, sortie, clic
{
    [SerializeField] private Image artworkImage;        // image qui montre l'illustration
    [SerializeField] private float holdDuration = 0.4f; // durée d'un appui long, en secondes

    private CardData data;     // fiche de cette carte
    private CardZoom zoom;     // panneau d'affichage en grand
    private GameManager game;  // chef d'orchestre de la partie
    private Coroutine hold;    // minuteur en cours
    private bool zoomed;       // vrai si le zoom s'est ouvert pendant cet appui

    public void Setup(CardData card, CardZoom cardZoom, GameManager manager) // appelé à la création
    {
        data = card;                        // mémorise la fiche
        zoom = cardZoom;                    // mémorise le zoom
        game = manager;                     // mémorise le GameManager
        artworkImage.sprite = card.artwork; // affiche l'illustration
    }

    public void OnPointerDown(PointerEventData e) // le doigt se pose
    {
        Release();                            // annule un éventuel minuteur
        zoomed = false;                       // pas encore de zoom
        hold = StartCoroutine(WaitThenShow()); // lance le minuteur
    }

    public void OnPointerUp(PointerEventData e) => Release();   // le doigt se lève
    public void OnPointerExit(PointerEventData e) => Release(); // le doigt sort de la carte

    // Appui court = jouer la carte
    public void OnPointerClick(PointerEventData e)
    {
        if (!zoomed) game.TryPlay(data, this); // ne joue pas la carte après un zoom
    }

    private IEnumerator WaitThenShow() // coroutine : fonction qui peut attendre
    {
        yield return new WaitForSeconds(holdDuration); // attend la durée de l'appui long
        zoomed = true;                                 // note que le zoom est ouvert
        zoom.Show(data);                               // affiche la carte en grand
    }

    private void Release() // fin de l'appui
    {
        if (hold != null) StopCoroutine(hold); // arrête le minuteur s'il existe
        hold = null;                           // plus de minuteur
        zoom.Hide();                           // ferme le zoom
    }
}
