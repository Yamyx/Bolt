using UnityEngine; // fonctions de base de Unity

// 3 types x 3 puissances (1, 3, 5) = 9 cartes
public enum WeaponType { Aucun, Tranchant, Contondant, Perforant} // renomme avec tes 3 types

[CreateAssetMenu(fileName = "NouvelleArme", menuName = "Jeu/Carte Arme")] // ajoute l'entrée dans le menu Create
public class WeaponCard : CardData // une arme est une carte : elle hérite de CardData
{
    public WeaponType type; // type de l'arme
    public int damage;      // dégâts : 1, 3 ou 5

    // Texte affiché dans le zoom ($ permet d'insérer des variables, \n = retour à la ligne)
    public override string GetStats() => $"{type}\nDégâts : {damage}\nCoût : {apCost} PA" + (durability > 0 ? $"\nDurée : {durability} tours" : "");
    
    [Tooltip("Nombre de tours avant disparition. 0 = illimitée")]
    [Min(0)] public int durability;
}
