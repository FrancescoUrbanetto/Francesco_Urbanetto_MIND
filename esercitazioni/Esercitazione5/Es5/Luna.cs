namespace Esercitazione5.Es5;

public class Luna : CorpoCeleste {
    private readonly Pianeta pianeta;
    private readonly Orbita orbita;

    public Luna(float massa, Pianeta pianeta, Orbita orbita) : base(massa) {
        this.pianeta = pianeta;
        this.orbita = orbita;
    }

    public override Vettore2D GetPosition(float time) {
        float angolo = orbita.angolo_iniziale + orbita.velocita_angolare * time;
        float x = pianeta.GetPosition(time).x + orbita.raggio * MathF.Cos(angolo);
        float y = pianeta.GetPosition(time).y + orbita.raggio * MathF.Sin(angolo);
        posizione = new Vettore2D(x, y);
        return posizione;
    }
}