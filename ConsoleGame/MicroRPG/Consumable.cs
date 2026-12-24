namespace MicroRPFG;

public abstract class Consumable : GameObject {
    private string sprite;

    protected Consumable(string sprite) {
        this.sprite = sprite;
    }

    // Restituisce true solo se l'effetto è stato applicato.
    public abstract bool Use(Player player, Enemy? enemy = null);

    public override bool IsWalkable() => false;

    public override bool CanInteract() => true;

    public override string ToString() => sprite;
}
