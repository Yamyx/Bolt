using TMPro;
using UnityEngine;
using UnityEngine.UI;

// À placer sur un objet TOUJOURS actif (ex. le Canvas), pas sur le panneau
public class CardZoom : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Image artwork;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text statsText;
    [SerializeField] private TMP_Text descriptionText;

    private void Awake() => Hide();

    public void Show(CardData card)
    {
        Debug.Log("Zoom affiché");
        
        artwork.sprite = card.artwork;
        nameText.text = card.cardName;
        string weakness = string.IsNullOrEmpty(card.weakness) ? "aucune" : card.weakness;
        string type = string.IsNullOrEmpty(card.type) ? "aucun" : card.type;
        statsText.text = $"Tours restants : {card.nbrTurn}\nCoût : {card.PA} PA\nFaiblesse : {weakness}\nDégats : {card.damage}";
        descriptionText.text = card.description;
        panel.SetActive(true);
    }

    public void Hide() => panel.SetActive(false);
}
