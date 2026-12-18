using UnityEngine; // fonctions de base de Unity

[CreateAssetMenu(fileName = "NouveauBouclier", menuName = "Jeu/Carte Bouclier")] // menu Create
public class ShieldCard : CardData // un bouclier est aussi une carte
{
    public WeaponType weakness; // Aucun = sans faiblesse, dure 2 tours

    public override string GetStats() => weakness == WeaponType.Aucun // condition : sans faiblesse ?
        ? $"Sans faiblesse (2 tours)\nCoût : {apCost} PA"            // texte si oui
        : $"Faiblesse : {weakness}\nCoût : {apCost} PA";             // texte si non
    
    [Tooltip("Nombre de tours avant disparition. 0 = illimitée")]
    [Min(0)] public int durability;
}
