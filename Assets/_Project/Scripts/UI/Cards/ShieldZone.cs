// Zone des boucliers : 2 cartes maximum
public class ShieldZone : CardZone
{
    protected override int Capacity => 2;                                  // 2 boucliers
    public override bool Accepts(CardData card) => card is ShieldCard;      // que des boucliers
    protected override int Lifetime(CardData card) => ((ShieldCard)card).weakness == WeaponType.Aucun ? 2 : -1; // sans faiblesse : 2 tours
}
