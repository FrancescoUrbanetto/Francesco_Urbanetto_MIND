namespace Esercitazione5.Es2;

public class Automobile {
    private string marca;
    private string modello;
    private float velocita;
    private bool accesa;

    public Automobile(string marca, string modello, float velocita, bool accesa) {
        if (velocita < 0) {
            throw new Exception("Velocita negativa non valida");
        }

        if (velocita > 0 && !accesa) {
            throw new Exception("Stato incoerente");
        }

        this.marca = marca;
        this.modello = modello;
        this.velocita = velocita;
        this.accesa = accesa;
    }

    public void Accendi() {
        if (accesa) {
            Console.WriteLine("Macchina gia accesa");
            return;
        }

        accesa = true;
        Console.WriteLine("Macchina accesa");
    }

    public void Spegni() {
        if (!accesa) {
            Console.WriteLine("Macchina gia spenta");
            return;
        }

        accesa = false;
        velocita = 0;
        Console.WriteLine("Macchina spenta e arrestata");
    }

    public void Accelera(float incremento = 10) {
        if (!accesa) {
            Console.WriteLine("La machcina è spenta e non puo accelerare");
            return;
        }

        if (incremento <= 0) {
            Console.WriteLine("Non stai accelerando valore nullo o negativo");
            return;
        }

        velocita += incremento;
    }

    public void Frena(float decremento = 10) {
        decremento = Math.Abs(decremento);
        if (velocita - decremento <= 0) {
            velocita = 0;
            Console.WriteLine("Macchina ferma");
            return;
        }

        velocita -= decremento;
    }

    public void VisualizzaStato() {
        Console.WriteLine("//---------------------------");
        Console.WriteLine($"Macchina: {marca};  {modello}; \n\nstato: {accesa}");
        if (accesa) {
            Console.WriteLine($"velocita: {velocita}");
        }

        Console.WriteLine("---------------------------//\n\n\n");
    }
}