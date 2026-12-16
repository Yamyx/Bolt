using UnityEngine;

[CreateAssetMenu(fileName = "NouvelleCarte", menuName = "Jeu/Carte")]
public class CardData : ScriptableObject
{
    public string cardName;
    public Sprite artwork;
    public int nbrTurn;
    public int PA;       // coût en PA
    public string weakness;  // vide = aucune faiblesse
    public string type;
    public int damage;    
    [TextArea] public string description;
}
