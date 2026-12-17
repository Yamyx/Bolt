using System.Collections.Generic; // listes
using TMPro;                      // textes TextMeshPro
using UnityEngine;                // fonctions de base de Unity

public class GameManager : MonoBehaviour // gère les règles et les tours
{
    [SerializeField] private PlayerState player;   // toi
    [SerializeField] private PlayerState opponent; // l'adversaire
    [SerializeField] private Transform handZone;   // ta main
    [SerializeField] private CardView cardPrefab;  // modèle de carte à copier
    [SerializeField] private CardZoom zoom;        // affichage en grand
    [SerializeField] private TMP_Text damageText;  // dégâts prévus ou résultat
    [SerializeField] private TMP_Text opponentDamageText;  //

    private readonly List<CardData> opponentHand = new(); // main de l'adversaire (invisible)
    private bool gameOver;                                // vrai quand la partie est finie

    private const int StartHp = 50;  // PV de départ
    private const int ApPerTurn = 4; // PA par tour

    private void Start() // préparation de la partie
    {
        player.hp = opponent.hp = StartHp;   // PV des deux joueurs
        player.ap = opponent.ap = ApPerTurn; // PA des deux joueurs
        for (int i = 0; i < 5; i++)          // répète 5 fois
        {
            DrawForPlayer();   // une carte pour toi
            DrawForOpponent(); // une carte pour l'adversaire
        }
        Refresh(); // met l'écran à jour
    }

    // À relier au bouton de la pioche (coûte 1 PA)
    public void DrawButton()
    {
        if (gameOver || player.ap < 1 || player.deck.Count == 0) return; // impossible de piocher
        player.ap--;     // paie 1 PA
        DrawForPlayer(); // pioche
        Refresh();       // met l'écran à jour
    }

    private void DrawForPlayer()
    {
        CardData card = player.Draw();             // tire une carte
        if (card != null) Spawn(card, handZone);   // l'affiche dans ta main
    }

    private void DrawForOpponent()
    {
        CardData card = opponent.Draw();               // tire une carte
        if (card != null) opponentHand.Add(card);      // la garde sans l'afficher
    }

    public void TryPlay(CardData card, CardView view) // appelé par un appui court
    {
        // Seules les cartes de la main sont jouables
        if (gameOver || view.transform.parent != handZone) return;
        if (!Place(player, card, view)) return; // pose refusée : on s'arrête
        Refresh();                              // met l'écran à jour
    }

    private bool Place(PlayerState who, CardData card, CardView view) // renvoie vrai si la carte est jouée
    {
        if (card.PA > who.ap) return false; // pas assez de PA

        if (card is WeaponCard weapon) // si c'est une arme
        {
            if (who.weapons.Count >= 5) return false; // 5 armes maximum
            who.weapons.Add(new PlayedCard { data = card, view = view, turnsLeft = weapon.damage >= 5 ? 3 : -1 }); // les armes à 5 durent 3 tours
            view.transform.SetParent(who.weaponZone, false); // déplace l'image dans la zone
        }
        else if (card is ShieldCard shield) // sinon si c'est un bouclier
        {
            if (who.shields.Count >= 2) return false; // 2 boucliers maximum
            who.shields.Add(new PlayedCard { data = card, view = view, turnsLeft = shield.weakness == WeaponType.Aucun ? 2 : -1 }); // sans faiblesse : 2 tours
            view.transform.SetParent(who.shieldZone, false); // déplace l'image dans la zone
        }
        else // sinon c'est un objet
        {
            // TODO : effet des objets
            Destroy(view.gameObject); // la carte disparaît
        }

        who.ap -= card.PA; // paie le coût
        return true;           // carte jouée
    }

    private CardView Spawn(CardData card, Transform parent) // crée une carte à l'écran
    {
        CardView view = Instantiate(cardPrefab, parent); // copie le prefab dans la zone
        view.Setup(card, zoom, this);                    // lui donne ses informations
        return view;                                     // la renvoie
    }

    // apply = false : simple prévision, rien n'est détruit
    private int Attack(PlayerState attacker, PlayerState defender, bool apply)
    {
        List<PlayedCard> shields = new(defender.shields); // copie des boucliers
        int total = 0;          // dégâts sur les PV
        bool comboDone = false; // bonus déjà compté pour ce groupe ?

        for (int i = 0; i < attacker.weapons.Count; i++) // chaque arme, de gauche à droite
        {
            WeaponCard w = (WeaponCard)attacker.weapons[i].data; // l'arme actuelle
            bool sameAsLeft = i > 0 && ((WeaponCard)attacker.weapons[i - 1].data).type == w.type; // même type à gauche ?
            bool sameAsRight = i + 1 < attacker.weapons.Count && ((WeaponCard)attacker.weapons[i + 1].data).type == w.type; // à droite ?
            if (!sameAsLeft) comboDone = false; // nouveau groupe

            if (shields.Count > 0) // il reste un bouclier
            {
                ShieldCard s = (ShieldCard)shields[0].data; // le plus à gauche
                if (s.weakness == w.type) // faible face à cette arme
                {
                    if (apply) Remove(defender.shields, shields[0]); // détruit pour de vrai
                    shields.RemoveAt(0);                             // le retire de la copie
                }
                continue; // l'arme est arrêtée par le bouclier
            }

            total += w.damage; // ajoute les dégâts
            if ((sameAsLeft || sameAsRight) && !comboDone) // combo pas encore compté
            {
                total++;          // bonus de +1
                comboDone = true; // une seule fois par groupe
            }
        }
        return total; // dégâts totaux
    }

    private void Remove(List<PlayedCard> list, PlayedCard card) // enlève une carte de la table
    {
        list.Remove(card);                   // la retire de la liste
        card.view.transform.SetParent(null); // libère la place tout de suite
        Destroy(card.view.gameObject);       // détruit son image
    }

    private void Age(List<PlayedCard> list) // fait vieillir les cartes temporaires
    {
        foreach (PlayedCard c in list.ToArray()) // parcourt une copie, car on peut supprimer
            if (c.turnsLeft > 0 && --c.turnsLeft == 0) Remove(list, c); // un tour de moins, supprime à 0
    }

    private void ResolveAttack(PlayerState attacker, PlayerState defender) // une attaque complète
    {
        defender.hp = Mathf.Max(0, defender.hp - Attack(attacker, defender, true)); // retire les PV, minimum 0
        Age(attacker.weapons);  // armes à 5 : 3 attaques
        Age(defender.shields);  // sans faiblesse : 2 attaques subies
    }

    // À relier au bouton "Fin de tour"
    public void EndTurn()
    {
        if (gameOver) return; // partie finie : rien

        ResolveAttack(player, opponent);          // tes armes attaquent
        DrawForPlayer(); // pioche gratuite de fin de tour
        if (opponent.hp > 0) PlayOpponentTurn(); // l'adversaire joue s'il est vivant

        gameOver = player.hp == 0 || opponent.hp == 0; // quelqu'un est à 0 ?
        if (!gameOver) player.ap = ApPerTurn;          // sinon tes PA reviennent
        Refresh();                                     // met l'écran à jour
        if (gameOver) damageText.text = player.hp == 0 ? "Défaite" : "Victoire"; // résultat
    }

    // Adversaire très simple : il pose ce qu'il peut, puis pioche
    private void PlayOpponentTurn()
    {
        opponent.ap = ApPerTurn; // ses PA reviennent

        foreach (CardData card in opponentHand.ToArray()) // essaie chaque carte de sa main
        {
            CardView view = Spawn(card, opponent.weaponZone);             // crée l'image
            if (Place(opponent, card, view)) opponentHand.Remove(card);   // posée : quitte la main
            else Destroy(view.gameObject);                                // refusée : efface l'image
        }

        while (opponent.ap > 0 && opponent.deck.Count > 0) // tant qu'il peut piocher
        {
            opponent.ap--;     // paie 1 PA
            DrawForOpponent(); // pioche
        }

        ResolveAttack(opponent, player); // il attaque
        DrawForOpponent();               // sa pioche gratuite
    }

    private void Refresh() // met à jour tous les textes
    {
        player.Refresh();   // tes PV et PA
        opponent.Refresh(); // les siens
        damageText.text = $"Dégâts prévus : {Attack(player, opponent, false)}"; // prévision
        opponentDamageText.text = $"Dégâts prévus : {Attack(opponent, player, false)}";
    }
}
