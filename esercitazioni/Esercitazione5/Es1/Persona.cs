namespace Esercitazione5.Es1;

public class Persona {
    String nome;
    String cognome;
    int eta;

    public String Nome {
        get { return nome; }
        set { nome = value; }
    }

    public String Cognome {
        get { return cognome; }
        set { cognome = value; }
    }

    public int Eta {
        get { return eta; }
        set { eta = value; }
    }

    public Persona(string nome, string cognome, int eta) {
        this.nome = nome;
        this.cognome = cognome;
        this.eta = eta;
    }

    public String Presentati() {
        return $"Ciao mi chiamo {nome} {cognome} e ho {eta} anni";
    }
}