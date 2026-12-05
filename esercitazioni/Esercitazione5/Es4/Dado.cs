namespace Esercitazione5.Es4;

public struct Dado {
    private int numeroFacce;
    private int ultimoRisultato;
    private Random rnd;

    public Dado(int numeroFacce) {
        if (numeroFacce <= 0) {
            throw new Exception("Inserisci un numero di facce positivo");
        }

        this.numeroFacce = numeroFacce;
        rnd = new Random();
        ultimoRisultato = -1;
    }

    public void Lancia() {
        ultimoRisultato = rnd.Next(1, numeroFacce + 1);
        Console.WriteLine($"Risultato lancio: {VisualizzaUltimoRisultato()}");
    }

    public static void Lancia(int facce) {
        new Dado(facce).Lancia();
    }

    public void ImpostaNumeroFacce(int facce) {
        if (facce <= 0) {
            throw new Exception("Inserisci un numero di facce positivo");
        }
        numeroFacce = facce;
    }

    public int VisualizzaUltimoRisultato() {
        if (ultimoRisultato != -1)
            return ultimoRisultato;
        return -1;
    }
}