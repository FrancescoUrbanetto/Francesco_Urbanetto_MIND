namespace MicroRPFG;

public class LootCrate : GameObject {
    public override bool IsWalkable() => false;
    public override bool CanInteract() => true;
    public override string ToString() => "💰";

    public Consumable GetRandomConsumable() => Random.Shared.Next(3) switch {
        0 => new Potion("🧪"),
        1 => new MagicBarrier("🛡️"),
        _ => new MagicBomb("💣")
    };
}
