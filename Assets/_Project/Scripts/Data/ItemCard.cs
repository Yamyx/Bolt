using UnityEngine; // fonctions de base de Unity

public enum ItemType { KitProgrammation, Laser } // les 2 types d'objet

[CreateAssetMenu(fileName = "NouvelObjet", menuName = "Jeu/Carte Objet")] // menu Create
public class ItemCard : CardData // un objet est aussi une carte
{
    public ItemType type; // type de l'objet

    public override string GetStats() => $"{type}\nCoût : {apCost} PA"; // texte du zoom
}
