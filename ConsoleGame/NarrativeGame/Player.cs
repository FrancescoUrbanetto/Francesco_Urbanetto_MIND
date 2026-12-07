namespace NarrativeGame;

public class Player {
    private readonly List<Objects> inventory = [Objects.BrokenSword];
    private int health = 100;
    private int maxHealth = 100;
    private int level = 0;
    private int souls = 0;

    public int GetHealth() {
        return health;
    }

    public int GetSouls() {
        return souls;
    }

    public int GetLevelCost() {
        int nextLevel = level + 1;
        return nextLevel * (nextLevel + 1) / 2;
    }

    public void AddItem(Objects item) {
        inventory.Add(item);
    }

    public bool HasItem(Objects item) {
        return inventory.Contains(item);
    }

    public int Damage() {
        int damage = 3;
        if (HasItem(Objects.Sword)) damage = 20;
        damage += 5 * level;
        if (HasItem(Objects.BlackKnightRing) && health * 5 < maxHealth) damage *= 2;
        return damage;
    }

    public void Hurt(int amount) {
        health = Math.Max(0, health - amount);
        Console.WriteLine($"Vita: {health}/{maxHealth}");
    }

    public void Die() {
        Hurt(health);
    }

    public void GainSouls(int amount) {
        souls += amount;
        Console.WriteLine($"Anime raccolte: {amount}. Totale: {souls}.");
    }

    public void Rest() {
        health = maxHealth;
        Console.WriteLine($"Riposi al fuoco. Vita: {health}/{maxHealth}. Anime disponibili: {souls}.");
    }

    public void Train() {
        int nextLevel = level + 1;
        int cost = GetLevelCost();
        if (souls < cost) {
            Console.WriteLine($"Servono {cost} anime per il livello {nextLevel}. Ne hai {souls}.");
            return;
        }

        souls -= cost;
        level = nextLevel;
        health += 15;
        maxHealth += 15;
        Console.WriteLine($"Livello {level}. Vita: {health}/{maxHealth}. Danno: {Damage()}. Anime rimaste: {souls}.");
    }
}