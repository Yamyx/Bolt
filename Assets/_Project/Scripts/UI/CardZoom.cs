using TMPro;          // textes TextMeshPro
using UnityEngine;    // fonctions de base de Unity
using UnityEngine.UI; // Image

// À placer sur un objet TOUJOURS actif (ex. le Canvas)
public class CardZoom : MonoBehaviour
{
    public static CardZoom Instance { get; private set; } // accès facile depuis les cartes

    [SerializeField] private GameObject panel;         // panneau du zoom (avec un CanvasGroup)
    [SerializeField] private Image artwork;            // grande illustration
    [SerializeField] private TMP_Text nameText;        // nom
    [SerializeField] private TMP_Text statsText;       // stats
    [SerializeField] private TMP_Text descriptionText; // description

    private CanvasGroup group; // sert à afficher / cacher le panneau

    private void Awake()
    {
        Instance = this;                              // se rend accessible
        panel.SetActive(true);                        // le panneau reste actif, on joue sur la transparence
        group = panel.GetComponent<CanvasGroup>();    // son CanvasGroup
        if (group == null) group = panel.AddComponent<CanvasGroup>();
        Hide();
    }

    public void Show(CardData card) // remplit puis affiche
    {
        artwork.sprite = card.artwork;
        nameText.text = card.cardName;
        statsText.text = card.GetStats();
        descriptionText.text = card.description;
        GroupUtil.SetVisible(group, true);
    }

    public void Hide() => GroupUtil.SetVisible(group, false); // cache
}
