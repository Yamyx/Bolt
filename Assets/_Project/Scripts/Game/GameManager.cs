using System.Collections; // coroutines
using UnityEngine;        // fonctions de base de Unity

// Chef d'orchestre : fait jouer chacun à son tour sans savoir qui est joueur ou PNJ
public class GameManager : MonoBehaviour
{
    [SerializeField] private Participant player;      // le joueur
    [SerializeField] private Participant npc;         // l'adversaire
    [SerializeField] private ShieldCard startShield;  // bouclier de départ (sans faiblesse)
    [SerializeField] private EndGamePanel endPanel;   // panneau de fin de partie

    private IEnumerator Start()
    {
        player.Setup(npc, startShield);
        npc.Setup(player, startShield);

        Participant[] order = { player, npc }; // ordre des tours
        while (true)
        {
            foreach (Participant p in order)
            {
                yield return StartCoroutine(p.PlayTurn()); // attend qu'il ait fini
                p.EndTurn();                               // pioche et attaque automatiques

                if (player.IsDead || npc.IsDead)           // quelqu'un a perdu ?
                {
                    endPanel.Show(npc.IsDead);                 // affiche le panneau de fin
                    yield break;                           // fin de partie
                }
                yield return new WaitForSeconds(0.5f);     // petite pause entre les tours
            }
        }
    }
}
