using System.Collections.Generic; // listes
using TMPro;                      // textes TextMeshPro
using UnityEngine;                // fonctions de base de Unity

// Une carte posée sur la table
public class PlayedCard
{
    public CardData data;  // sa fiche
    public CardView view;  // son image à l'écran
    public int turnsLeft;  // tours restants, -1 = permanente
}

[System.Serializable] // rend les champs visibles dans l'Inspector
public class PlayerState // tout ce qui concerne un joueur
{
    public List<CardData> deck = new();   // à remplir dans l'Inspector
    public Transform weaponZone;          // emplacement des armes
    public Transform shieldZone;          // emplacement des boucliers
    public TMP_Text hpText;               // affichage des PV
    public TMP_Text apText;               // affichage des PA

    [HideInInspector] public int hp; // points de vie
    [HideInInspector] public int ap; // points d'action
    public readonly List<PlayedCard> weapons = new(); // de gauche à droite
    public readonly List<PlayedCard> shields = new(); // boucliers posés

    public CardData Draw() // pioche une carte au hasard
    {
        if (deck.Count == 0) return null;     // pioche vide : rien
        int i = Random.Range(0, deck.Count);  // position au hasard
        CardData card = deck[i];              // prend la carte
        deck.RemoveAt(i);                     // la retire de la pioche
        return card;                          // la donne
    }

    public void Refresh() // met à jour les textes
    {
        if (hpText != null) hpText.text = $"PV : {hp}"; // seulement si un texte est assigné
        if (apText != null) apText.text = $"PA : {ap}"; // idem
    }
}
