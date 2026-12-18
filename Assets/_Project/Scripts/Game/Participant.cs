using System.Collections;         // IEnumerator
using System.Collections.Generic; // listes
using TMPro;                      // textes
using UnityEngine;                // fonctions de base de Unity

// Base commune au joueur et au PNJ : PV, PA, boucliers, armes, attaque
public abstract class Participant : MonoBehaviour
{
    [SerializeField] protected WeaponZone weapons;  // ses armes
    [SerializeField] protected ShieldZone shields;  // ses boucliers
    [SerializeField] protected Deck deck;           // pioche commune
    [SerializeField] private TMP_Text hpText;       // facultatif
    [SerializeField] private TMP_Text apText;       // facultatif
    [SerializeField] private TMP_Text damageText;   // facultatif : dégâts prévus
    [SerializeField] private int maxHp = 50;        // PV de départ
    [SerializeField] protected int maxAp = 4;       // PA par tour
    [SerializeField] private int startHandSize = 5; // cartes au départ

    public int Hp { get; private set; }             // PV actuels
    public int Ap { get; protected set; }           // PA actuels
    public bool IsDead => Hp <= 0;                  // vrai à 0 PV

    protected Participant opponent; // l'autre joueur

    protected virtual void Awake()
    {
        if (deck == null) Debug.LogError($"{name} : Deck non assigné", this);
        if (weapons == null) Debug.LogError($"{name} : Weapons non assignées", this);
        if (shields == null) Debug.LogError($"{name} : Shields non assignés", this);
        weapons.Owner = this;
        shields.Owner = this;
    }

    public void Setup(Participant other, ShieldCard startShield) // mise en place
    {
        opponent = other;
        Hp = maxHp;
        Ap = maxAp;

        weapons.Changed += Refresh;        // l'affichage suit les changements
        shields.Changed += Refresh;
        other.weapons.Changed += Refresh;
        other.shields.Changed += Refresh;

        deck.Remove(startShield);          // le bouclier de départ quitte la pioche
        shields.Add(startShield);          // et est posé gratuitement
        for (int i = 0; i < startHandSize; i++) DrawCard();
        Refresh();
    }

    protected void StartTurn() // début de tour
    {
        Ap = maxAp;
        Refresh();
    }

    protected void DrawCard() // pioche une carte pour ce participant
    {
        CardData card = deck.Draw();
        if (card != null) ReceiveCard(card);
    }

    public void EndTurn() // fin de tour : pioche et attaque automatiques
    {
        DrawCard();
        opponent.TakeDamage(Attack(true));
        weapons.Age();           // les armes à 5 vieillissent
        opponent.shields.Age();  // les boucliers sans faiblesse aussi
        Refresh();
    }

    public void TakeDamage(int amount)
    {
        Hp = Mathf.Max(0, Hp - amount);
        Refresh();
    }

    // apply = false : simple prévision, rien n'est détruit
    public int Attack(bool apply)
    {
        List<PlayedCard> targets = new(opponent.shields.Cards); // copie des boucliers adverses
        IReadOnlyList<PlayedCard> list = weapons.Cards;
        int total = 0;
        bool comboDone = false;

        for (int i = 0; i < list.Count; i++) // armes de gauche à droite
        {
            WeaponCard w = (WeaponCard)list[i].data;
            bool sameAsLeft = i > 0 && ((WeaponCard)list[i - 1].data).type == w.type;
            bool sameAsRight = i + 1 < list.Count && ((WeaponCard)list[i + 1].data).type == w.type;
            if (!sameAsLeft) comboDone = false; // nouveau groupe

            if (targets.Count > 0) // il reste un bouclier
            {
                ShieldCard s = (ShieldCard)targets[0].data;
                if (s.weakness == w.type) // faible face à cette arme : il disparaît
                {
                    if (apply) opponent.shields.Remove(targets[0]);
                    targets.RemoveAt(0);
                }
                continue; // l'arme est arrêtée
            }

            total += w.damage;
            if ((sameAsLeft || sameAsRight) && !comboDone) // combo : +1 par groupe
            {
                total++;
                comboDone = true;
            }
        }
        return total;
    }

    public void Refresh() // met à jour les textes
    {
        if (hpText != null) hpText.text = $"PV : {Hp}";
        if (apText != null) apText.text = $"PA : {Ap}";
        if (damageText != null && opponent != null) damageText.text = $"Dégâts prévus : {Attack(false)}";
    }

    protected abstract void ReceiveCard(CardData card);  // où va une carte piochée
    public abstract IEnumerator PlayTurn();               // le tour, propre à chaque type
    public virtual void OnDroppedOnZone(CardView card, CardZone zone) { } // carte lâchée sur une zone
}
