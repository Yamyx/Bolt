using UnityEngine;

public abstract class CardData : ScriptableObject // ScriptableObject = fiche de données enregistrée dans Project
{
    public string cardName;
    public Sprite artwork;
    public int nbrTurn;
    public int PA;       // coût en PA
    public string weakness;  // vide = aucune faiblesse
    public string type;
    public int damage;    
    [TextArea] public string description;
    
    public abstract string GetStats();
}
