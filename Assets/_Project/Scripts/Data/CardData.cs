using UnityEngine; // fonctions de base de Unity

// Base commune : on ne crée plus de "carte" générique
public abstract class CardData : ScriptableObject // ScriptableObject = fiche de données enregistrée dans Project
{
    public string cardName;                // nom de la carte
    public Sprite artwork;                 // illustration
    public int apCost;                     // coût en PA
    [TextArea] public string description;  // texte, avec une grande case dans l'Inspector

    public abstract string GetStats(); // chaque type de carte écrit ses propres stats
}
