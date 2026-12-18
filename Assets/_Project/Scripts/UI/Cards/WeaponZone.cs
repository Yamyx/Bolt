// Zone des armes : 5 cartes maximum
public class WeaponZone : CardZone
{
    protected override int Capacity => 5;                                  // 5 armes
    public override bool Accepts(CardData card) => card is WeaponCard;      // que des armes
    protected override int Lifetime(CardData card) => ((WeaponCard)card).damage >= 5 ? 3 : -1; // les 5 durent 3 tours
}
