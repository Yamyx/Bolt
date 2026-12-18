using System.Collections;  // IEnumerator
using UnityEngine;         // fonctions de base de Unity

// Le joueur : glisse des cartes depuis sa main, pioche en cliquant sur la pioche
public class PlayerParticipant : Participant
{
    [SerializeField] private HandZone hand;             // sa main
    [SerializeField] private CanvasGroup endTurnGroup;  // groupe du bouton "Fin de tour"

    private bool myTurn;       // c'est mon tour ?
    private bool turnDone;     // j'ai fini ?
    private CardView kitItem;  // kit de programmation en cours
    private CardView kitFirst; // première carte choisie pour l'échange

    protected override void Awake()
    {
        base.Awake();
        GroupUtil.SetInteractable(endTurnGroup, false); // bouton bloqué au départ
    }

    private void OnEnable() // s'abonne aux événements
    {
        CardView.Clicked += OnCardClicked;
        CardView.DroppedOn += OnCardDropped;
        deck.Clicked += OnDeckClicked;
    }

    private void OnDisable() // se désabonne
    {
        CardView.Clicked -= OnCardClicked;
        CardView.DroppedOn -= OnCardDropped;
        deck.Clicked -= OnDeckClicked;
    }

    // À relier au bouton "Fin de tour"
    public void EndTurnButton() => turnDone = true;

    public override IEnumerator PlayTurn()
    {
        StartTurn();
        myTurn = true;
        turnDone = false;
        SetInput(true);                          // débloque main, pioche et bouton
        yield return new WaitUntil(() => turnDone); // attend "Fin de tour"
        CancelKit();
        myTurn = false;
        SetInput(false);                         // bloque tout
    }

    private void SetInput(bool on)
    {
        hand.SetInteractable(on);
        deck.SetInteractable(on);
        GroupUtil.SetInteractable(endTurnGroup, on);
    }

    protected override void ReceiveCard(CardData card) => hand.Add(card); // la carte va dans la main

    private void OnDeckClicked() // pioche : coûte 1 PA
    {
        if (!myTurn || Ap < 1 || deck.Count == 0) return;
        Ap--;
        DrawCard();
        Refresh();
    }

    public override void OnDroppedOnZone(CardView card, CardZone zone) // arme ou bouclier lâché sur une zone
    {
        Debug.Log($"Drop: myTurn={myTurn}, zoneOwner={zone.Owner}, hand={card.Hand}, accepts={zone.Accepts(card.Data)}, canAdd={zone.CanAdd}, ap={Ap}/{card.Data.apCost}");
        
        if (!myTurn || zone.Owner != this || card.Hand == null) return; // ma zone, ma main, mon tour
        CardData data = card.Data;
        if (!zone.Accepts(data) || !zone.CanAdd || data.apCost > Ap) return; // type, place, PA
        zone.Add(data);
        Ap -= data.apCost;
        hand.Remove(card);
        Refresh();
    }

    private void OnCardDropped(CardView dragged, CardView target) // carte lâchée sur une autre carte
    {
        if (!myTurn || dragged.Hand == null) return;
        CardZone zone = target.GetComponentInParent<CardZone>();
        if (zone == null) return; // cible dans la main : ignorée

        ItemCard item = dragged.Data as ItemCard;
        if (item == null) { OnDroppedOnZone(dragged, zone); return; } // arme ou bouclier : se pose dans la zone
        if (item.apCost > Ap) return;

        if (item.type == ItemType.Laser) // laser : retire la carte visée
        {
            zone.Remove(zone.Find(target));
            Spend(dragged, item.apCost);
        }
        else // kit : retient la première carte, attend la deuxième
        {
            CancelKit();
            kitItem = dragged;
            kitFirst = target;
            Highlight(kitFirst, true);
        }
    }

    private void OnCardClicked(CardView clicked) // deuxième carte du kit
    {
        if (!myTurn || kitFirst == null) return;
        CardView item = kitItem;
        CardView first = kitFirst;
        CancelKit();

        CardZone zone = first.GetComponentInParent<CardZone>();
        if (clicked == first || zone == null || clicked.GetComponentInParent<CardZone>() != zone) return; // même zone obligatoire
        zone.Swap(zone.Find(first), zone.Find(clicked));
        Spend(item, item.Data.apCost);
    }

    private void Spend(CardView itemView, int cost) // paie et consomme l'objet
    {
        Ap -= cost;
        hand.Remove(itemView);
        Refresh();
    }

    private void CancelKit() // abandonne le kit
    {
        Highlight(kitFirst, false);
        kitItem = null;
        kitFirst = null;
    }

    private void Highlight(CardView view, bool on) // agrandit la carte choisie
    {
        if (view != null) view.transform.localScale = Vector3.one * (on ? 1.15f : 1f);
    }
}
