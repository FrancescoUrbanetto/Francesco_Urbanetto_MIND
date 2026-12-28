namespace MicroRPFG;

public class Weapon {
    public string Name { get; }
    public float Damage { get; }

    public string Sprite { get; }

    public Weapon(string name, float damage, string sprite) {
        Name = name;
        Damage = damage;
        Sprite = sprite;
    }
}