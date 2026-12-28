namespace MicroRPFG;

public class AncientWarrior : NPC {
    public AncientWarrior() : base("🪖", "Ancient Warrior", "Buona fortuna! Eheh.",
        """
                          _
                         /-|
                       ___  \
        ______________|  /|--]
                      | / |__|
                       \ /.\ |
                        '|| ||
                        <_'<_'
        """) {
    }

    protected override void FirstDialogue(Player player) {
        Weapon reward = Random.Shared.Next(2) == 0
            ? new Weapon("Spada", 10, "🗡️")
            : new Weapon("Ascia", 15, "🪓");

        Say("Oh, anche tu qui!");
        Say("Questo posto è pericoloso.");
        Say($"Ho un'arma in più per te: {reward.Name}. Prendila!");
        player.EquippedWeapon = reward;
    }
}