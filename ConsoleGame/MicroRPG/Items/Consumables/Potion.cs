namespace MicroRPFG;

public class Potion : Consumable {
    public float GainHealth => 20f;

    public Potion(string sprite) : base(sprite) {
    }

    public override bool Use(Player player, Enemy? enemy = null) {
        if (player.Health >= 100) {
            return false;
        }
        player.Health += GainHealth;
        return true;
    }
}
