using System;                   // Action
using System.Collections.Generic; // listes
using UnityEngine;              // fonctions de base de Unity
using UnityEngine.EventSystems; // IDropHandler

// Base des zones de cartes (armes, boucliers).
// Besoin d'une Image sur l'objet (peut être transparente, Raycast Target coché) pour recevoir les cartes lâchées.
public abstract class CardZone : MonoBehaviour, IDropHandler
{
    [SerializeField] private CardView cardPrefab; // modèle de carte ajouté en enfant

    private readonly List<PlayedCard> cards = new(); // cartes de gauche à droite

    public IReadOnlyList<PlayedCard> Cards => cards; // lecture seule pour les autres scripts
    public Participant Owner { get; set; }           // à qui appartient la zone
    public event Action Changed;                     // prévient quand le contenu change

    protected abstract int Capacity { get; }              // nombre maximum de cartes
    public abstract bool Accepts(CardData card);          // type de carte accepté
    protected abstract int Lifetime(CardData card);       // durée de vie, -1 = permanente

    public bool CanAdd => cards.Count < Capacity; // reste-t-il de la place ?

    private void Awake()
    {
        // Nettoie les cartes posées dans l'éditeur pour visualiser le rendu
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
            child.SetActive(false); // disparaît tout de suite (le layout se met à jour)
            Destroy(child);
        }
    }

    public PlayedCard Add(CardData card) // crée la carte en enfant de la zone
    {
        CardView view = Instantiate(cardPrefab, transform);
        view.Setup(card);
        PlayedCard played = new PlayedCard { data = card, view = view, turnsLeft = Lifetime(card) };
        cards.Add(played);
        Changed?.Invoke();
        return played;
    }

    public void Remove(PlayedCard card) // retire une carte de la zone
    {
        if (card == null) return;
        cards.Remove(card);
        card.view.gameObject.SetActive(false); // libère la place tout de suite
        Destroy(card.view.gameObject);
        Changed?.Invoke();
    }

    public PlayedCard Find(CardView view) => cards.Find(c => c.view == view); // retrouve une carte par son image

    public void Swap(PlayedCard a, PlayedCard b) // échange deux cartes de place
    {
        if (a == null || b == null) return;
        int i = cards.IndexOf(a);
        int j = cards.IndexOf(b);
        cards[i] = b;
        cards[j] = a;
        for (int k = 0; k < cards.Count; k++)
            cards[k].view.transform.SetSiblingIndex(k); // même ordre à l'écran
        Changed?.Invoke();
    }

    public void Age() // fait vieillir les cartes temporaires
    {
        foreach (PlayedCard c in cards.ToArray())
            if (c.turnsLeft > 0 && --c.turnsLeft == 0) Remove(c);
    }

    public void OnDrop(PointerEventData e) // une carte est lâchée sur la zone
    {
        Debug.Log($"OnDrop sur {name}, pointerDrag={(e.pointerDrag ? e.pointerDrag.name : "null")}, owner={Owner}");
        
        CardView dropped = e.pointerDrag != null ? e.pointerDrag.GetComponent<CardView>() : null;
        if (dropped != null && Owner != null) Owner.OnDroppedOnZone(dropped, this);
    }
}
