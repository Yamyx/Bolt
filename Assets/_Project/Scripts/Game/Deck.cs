using System;                     // Action
using System.Collections.Generic; // listes
using UnityEngine;                // fonctions de base de Unity
using UnityEngine.EventSystems;   // clics

[Serializable] // visible dans l'Inspector
public class DeckEntry
{
    public CardData card; // la fiche
    public int copies;    // nombre d'exemplaires
}

// La pioche commune. Besoin d'une Image (Raycast Target coché) et d'un CanvasGroup.
public class Deck : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private List<DeckEntry> entries; // composition des 54 cartes

    private readonly List<CardData> cards = new(); // cartes restantes
    private CanvasGroup group;                     // active ou non le clic

    public event Action Clicked;       // le joueur a cliqué sur la pioche
    public int Count => cards.Count;   // cartes restantes

    private void Awake()
    {
        foreach (DeckEntry e in entries)
            for (int i = 0; i < e.copies; i++) cards.Add(e.card); // construit la pioche
        Debug.Log($"Pioche : {cards.Count} cartes"); // doit afficher 54

        if (!TryGetComponent(out group)) group = gameObject.AddComponent<CanvasGroup>();
        SetInteractable(false);
    }

    public CardData Draw() // tire une carte au hasard
    {
        if (cards.Count == 0) return null;
        int i = UnityEngine.Random.Range(0, cards.Count);
        CardData card = cards[i];
        cards.RemoveAt(i);
        return card;
    }

    public void Remove(CardData card) => cards.Remove(card); // retire une carte précise (bouclier de départ)

    public void SetInteractable(bool on) => GroupUtil.SetInteractable(group, on);

    public void OnPointerClick(PointerEventData e)
    {
        if (group.interactable) Clicked?.Invoke(); // seulement pendant ton tour
    }
}
