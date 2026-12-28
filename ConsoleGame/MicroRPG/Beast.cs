namespace MicroRPFG;

public class Beast : Enemy {
    public Beast(string sprite, string escapeCode) : base(sprite, escapeCode) {
        this.sprite = sprite;
        EscapeCode = escapeCode;
        Name = "Bestia";
        Health = 50f;
        Strength = 8f;
    }
}