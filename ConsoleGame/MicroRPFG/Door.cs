namespace MicroRPFG;

public class Door : GameObject {
    private bool isOpen = false;
    private string sprite;

    public Door(string sprite) {
        this.sprite = sprite;
    }

    public override bool IsWalkable() => isOpen ? true : false;

    public override bool CanInteract() => !isOpen;

    public override string ToString() => isOpen ? "·" : sprite;
}
