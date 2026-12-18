using System;                     // Action
using System.Collections;         // IEnumerator
using System.Collections.Generic; // listes
using UnityEngine;                // fonctions de base de Unity

// L'adversaire : joue au hasard pour l'instant
public class NpcParticipant : Participant
{
    [SerializeField] private float thinkDelay = 0.6f; // pause entre deux actions

    private readonly List<CardData> hand = new(); // sa main (invisible)

    protected override void ReceiveCard(CardData card) => hand.Add(card);

    public override IEnumerator PlayTurn()
    {
        StartTurn();
        yield return new WaitForSeconds(thinkDelay);

        while (true)
        {
            List<Action> options = new(); // actions possibles

            foreach (CardData card in hand)
            {
                CardData c = card;
                if (c.apCost > Ap) continue; // trop cher
                if (c is WeaponCard && weapons.CanAdd) options.Add(() => Play(c, weapons));
                else if (c is ShieldCard && shields.CanAdd) options.Add(() => Play(c, shields));
                // les objets ne sont pas encore joués par le PNJ
            }
            if (Ap >= 1 && deck.Count > 0) options.Add(DrawOne); // piocher coûte 1 PA

            if (options.Count == 0) break;               // plus rien à faire
            options[UnityEngine.Random.Range(0, options.Count)](); // action au hasard
            Refresh();
            yield return new WaitForSeconds(thinkDelay);
        }
    }

    private void Play(CardData card, CardZone zone) // pose une carte
    {
        zone.Add(card);
        Ap -= card.apCost;
        hand.Remove(card);
    }

    private void DrawOne() // pioche en payant
    {
        Ap--;
        DrawCard();
    }
}
