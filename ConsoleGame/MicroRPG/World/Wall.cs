namespace MicroRPFG;

public class Wall : GameObject {
    public override string ToString() => "█";
    public override bool IsWalkable() => false;

    public override bool CanInteract() => false;
}
