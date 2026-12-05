namespace Esercitazione5.Es5;

public class Stella : CorpoCeleste {
    public Stella(float massa, Vettore2D posizione) : base(massa) {
        this.posizione = posizione;
    }

    public override Vettore2D GetPosition(float time) {
        return posizione;
    }
}