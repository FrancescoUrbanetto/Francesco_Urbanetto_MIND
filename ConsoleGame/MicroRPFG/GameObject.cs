namespace MicroRPFG;

public abstract class GameObject {
    public override string ToString() => "?";
    public abstract bool IsWalkable();

    public abstract bool CanInteract();
}
