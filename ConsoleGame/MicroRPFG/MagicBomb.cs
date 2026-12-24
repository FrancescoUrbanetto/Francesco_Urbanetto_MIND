namespace MicroRPFG;

public class MagicBomb : Consumable {
    public float Damage { get; private set; }

    public MagicBomb(string sprite) : base(sprite) {
    }

    public override bool Use(Player player, Enemy? enemy = null) {
        enemy.Health -= Damage;
        return true;
    }
}