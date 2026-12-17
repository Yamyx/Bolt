using UnityEngine; // fonctions de base de Unity

public enum ItemType { Objet1, Objet2 } // les 2 types d'objet

[CreateAssetMenu(fileName = "NouvelObjet", menuName = "Jeu/Carte Objet")] // menu Create
public class ItemCard : CardData // un objet est aussi une carte
{
    public ItemType type; // type de l'objet

    public override string GetStats() => $"{type}\nCoût : {PA} PA"; // texte du zoom
}
