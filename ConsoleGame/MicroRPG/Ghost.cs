namespace MicroRPFG;

public class Ghost : Enemy {
    public Ghost(string sprite, string escapeCode) : base(sprite, escapeCode) {
        this.sprite = sprite;
        EscapeCode = escapeCode;
        Name = "Fantasma";
        Health = 40f;
        Strength = 10f;
    }
}