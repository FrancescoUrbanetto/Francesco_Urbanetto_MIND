namespace MicroRPFG;

public abstract class Enemy : GameObject {
    protected string sprite;
    public string EscapeCode { get; protected set; }
    public string Name;


    public float Health {
        get;
        set => field = Math.Clamp(value, 0f, 100f);
    }

    public float Strength { get; protected set; }

    public Enemy(string sprite, string escapeCode) {
        this.sprite = sprite;
        this.EscapeCode = escapeCode;
    }

    public float Attack(Player player) {
        if (Random.Shared.NextDouble() < player.Evasion)
            return 0;
        player.Health -= Strength;
        return Strength;
    }

    public override bool IsWalkable() => false;

    public override bool CanInteract() => true;

    public override string ToString() => sprite;
}