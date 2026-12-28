namespace MicroRPFG;

public class MagicBarrier : Consumable {
    public MagicBarrier(string sprite) : base(sprite) {
    }

    public override bool Use(Player player, Enemy? enemy = null) {
        return true;
    }
}
