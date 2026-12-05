namespace Esercitazione5.Es5;

public class Pianeta : CorpoCeleste {
    private readonly Stella stella;
    private readonly Orbita orbita;

    public Pianeta(float massa, Stella stella, Orbita orbita) : base(massa) {
        this.stella = stella;
        this.orbita = orbita;
    }

    public override Vettore2D GetPosition(float time) {
        float angolo = orbita.angolo_iniziale + orbita.velocita_angolare * time;
        float x = stella.GetPosition(time).x + orbita.raggio * MathF.Cos(angolo);
        float y = stella.GetPosition(time).y + orbita.raggio * MathF.Sin(angolo);
        posizione = new Vettore2D(x, y);
        return posizione;
    }
}