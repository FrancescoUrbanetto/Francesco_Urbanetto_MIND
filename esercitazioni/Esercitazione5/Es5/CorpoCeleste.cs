namespace Esercitazione5.Es5;

public abstract class CorpoCeleste {
    protected float massa;
    protected Vettore2D posizione;

    protected CorpoCeleste(float massa) {
        this.massa = massa;
    }

    public float Distanza(CorpoCeleste other) {
        return (float)Math.Sqrt((other.posizione.x - posizione.x) * (other.posizione.x - posizione.x) +
                                (other.posizione.y - posizione.y) * (other.posizione.y - posizione.y));
    }

    public static float Distanza(CorpoCeleste c1, CorpoCeleste c2) {
        return c1.Distanza(c2);
    }

    public abstract Vettore2D GetPosition(float time);
}