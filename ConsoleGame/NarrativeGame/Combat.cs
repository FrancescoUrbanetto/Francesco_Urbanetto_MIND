namespace NarrativeGame;

public static class Combat {
    public static void BlackKnight(Player player) {
        int k = 0;
        // devi colpirlo 5 volte facendo perry e repost con una probabilita del 70% di successo
        while (player.GetHealth() > 0 && k < 5) {
            if (Random.Shared.Next(100) < 70) {
                k++;
                Console.WriteLine($"Parata e contrattacco! Colpi riusciti: {k}/5.");
            } else {
                Console.WriteLine("La lama passa sotto la tua guardia. Perdi 50 vita.");
                player.Hurt(50);
            }
        }

        if (player.GetHealth() > 0) {
            Console.WriteLine("Il cavaliere cade. Sfili il suo anello: sotto il 20% di vita raddoppia il danno.");
            player.AddItem(Objects.BlackKnightRing);
            player.GainSouls(6);
        }
    }

    public static void Fight(Player player, int enemyHealth, int enemyDamage) {
        while (player.GetHealth() > 0 && enemyHealth > 0) {
            int damage = player.Damage();
            enemyHealth = Math.Max(0, enemyHealth - damage);
            Console.WriteLine($"Colpisci per {damage}. Vita del nemico: {enemyHealth}.");
            if (enemyHealth > 0) player.Hurt(enemyDamage);
        }
    }
}
