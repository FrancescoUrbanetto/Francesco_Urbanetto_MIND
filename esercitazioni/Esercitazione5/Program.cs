using System.ComponentModel;
using Esercitazione5.Es1;
using Esercitazione5.Es2;
using Esercitazione5.Es3;
using Esercitazione5.Es4;
using Esercitazione5.Es5;

namespace Esercitazione5;

class Program {
    static void Main(string[] args) {
        Console.Clear();
        Console.WriteLine("Inserisci numero esercizio 1 - 5");
        int input = Int16.Parse(Console.ReadLine());
        switch (input) {
            case 1:
                Es1();
                break;
            case 2:
                Es2();
                break;
            case 3:
                Es3();
                break;
            case 4:
                Es4();
                break;
            case 5:
                Es5();
                break;
            default:
                Console.WriteLine("Errore");
                break;
        }
    }

    static void Es1(bool x = true) {
        if (!x) return;
        Persona p1 = new Persona("Alberto", "Segato", 22);
        Persona p2 = new Persona("Luca", "Vedovato", 22);
        Persona p3 = new Persona("Francesco", "Urbanetto", 22);

        Console.WriteLine(p1.Presentati());
        Console.WriteLine(p2.Presentati());
        Console.WriteLine(p3.Presentati());
    }

    static void Es2(bool x = true) {
        if (!x) return;
        Automobile a1 = new Automobile("Chevrolet", "Spark", 0, false);

        a1.VisualizzaStato();
        a1.Accendi();
        int i = 0;
        while (i < 70) {
            a1.Accelera();
            i += 10;
        }

        a1.VisualizzaStato();
        while (i > 0) {
            a1.Frena();
            i -= 10;
        }

        a1.Spegni();
        a1.VisualizzaStato();
    }

    static void Es3(bool x = true) {
        if (!x) return;
        Vector3D v = new Vector3D(1, 3, 5);        
        Vector3D v2 = new Vector3D(1, 3, 5);
        Console.WriteLine($"Norma: {v.Norma()}");
        Console.WriteLine($"Versore: {v.Versore()}");

        Vector3D vu = Vector3D.VettoreUnitarioX;
        Console.WriteLine($"Vettore: {v}");
        Console.WriteLine($"Vettore unitario: {vu}");
    }

    static void Es4(bool x = true) {
        if (!x) return;
        Dado d = new Dado(6);
        d.Lancia();
        d.ImpostaNumeroFacce(1);
        d.Lancia();
        Dado.Lancia(100);
    }

    static void Es5(bool x = true) {
        if (!x) return;
        Stella sole = new Stella(1000f, new Vettore2D(0f, 0f));
        Pianeta terra = new Pianeta(10f, sole, new Orbita {
            raggio = 10f, velocita_angolare = 0.5f, angolo_iniziale = 0f
        });
        Luna luna = new Luna(1f, terra, new Orbita {
            raggio = 2f, velocita_angolare = 1f, angolo_iniziale = 0f
        });

        const float time = 2f;
        Vettore2D posizioneSole = sole.GetPosition(time);
        Vettore2D posizioneTerra = terra.GetPosition(time);
        Vettore2D posizioneLuna = luna.GetPosition(time);

        Console.WriteLine($"Sole: ({posizioneSole.x}, {posizioneSole.y})");
        Console.WriteLine($"Terra: ({posizioneTerra.x}, {posizioneTerra.y})");
        Console.WriteLine($"Luna: ({posizioneLuna.x}, {posizioneLuna.y})");
        Console.WriteLine($"Distanza Terra-Luna: {terra.Distanza(luna)}");
        Console.WriteLine($"Distanza Terra-Sole: {terra.Distanza(sole)}");
        Console.WriteLine($"Distanza Luna-Sole statico: {CorpoCeleste.Distanza(luna, sole)}");
    }
}