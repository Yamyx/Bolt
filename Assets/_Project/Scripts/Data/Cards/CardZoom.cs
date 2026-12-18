using TMPro;          // textes TextMeshPro
using UnityEngine;    // fonctions de base de Unity
using UnityEngine.UI; // composants d'interface

// À placer sur un objet TOUJOURS actif (ex. le Canvas), pas sur le panneau
public class CardZoom : MonoBehaviour
{
    [SerializeField] private CanvasGroup panel;          // le panneau du zoom
    [SerializeField] private Image artwork;             // la grande illustration
    [SerializeField] private TMP_Text nameText;         // texte du nom
    [SerializeField] private TMP_Text statsText;        // texte des stats
    [SerializeField] private TMP_Text descriptionText;  // texte de description

    private void Awake() => Hide(); // cache le zoom dès le lancement

    public void Show(CardData card) // remplit puis affiche le panneau
    {
        artwork.sprite = card.artwork;           // illustration
        nameText.text = card.cardName;           // nom
        statsText.text = card.GetStats();        // stats selon le type de carte
        descriptionText.text = card.description; // description
        
        panel.alpha = 1;
        panel.gameObject.SetActive(true);                   // affiche
    }

    public void Hide()
    {
        panel.alpha = 0;
        panel.gameObject.SetActive(false); 
        // cache
    }
    
    
}