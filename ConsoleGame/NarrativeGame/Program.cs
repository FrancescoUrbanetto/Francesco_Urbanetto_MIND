using System.Text.Json;

namespace NarrativeGame;

class Program {
    static void Main(string[] args) {
        string[] dialoghiPippo = {
            "Ciao mi chiamo pippo, tu come ti chiami?", //1. Francesco e ho 22 anni, 2. Alberto
            "io ho 18 anni! Tu quanti anni hai?",
            "Come stai {PlayerName}?",
            "è stato un piacere conoscorti {PlayerName}"
        };
        string[][] rispostePippo = [
            ["Francesco e ho 22 Anni", "Alberto"],
            ["22"],
            ["Sto bene", "Sto male", "non te lo dico"],
            []
        ];

        Character c1 = new Character("Pippo", dialoghiPippo, rispostePippo);

        // Stiamo scorrendo la storia e narrazione di c1 GAME LOOP
        while (c1.GetLineNumber() < c1.GetDialogLines()) {
            Console.Clear();
            // Disegno a schermo la linea di dialogo e di risposta corrente
            c1.Dialog();

            int input;

            // interazioni dialoghi sul futuro
            // Gestisco tutti i dialoghi e i vari casi 
            switch (c1.GetLineNumber()) {
                case 0:
                    input = GetPlayerInput(c1.GetResponse());
                    if (input == 0) {
                        c1.NextLine(2);
                        c1.FormatDialog("{PlayerName}", "Francesco");
                    }
                    else {
                        c1.NextLine();
                        c1.FormatDialog("{PlayerName}", "Alberto");
                    }
                    break;

                case 1:
                    input = GetPlayerInput(c1.GetResponse());
                    c1.NextLine();
                    break;

                case 2:
                    input = GetPlayerInput(c1.GetResponse());
                    c1.NextLine();
                    break;

                case 3:
                    // input = GetPlayerInput(c1.GetResponse());
                    c1.NextLine();
                    break;

                default:
                    Console.WriteLine("Errore");
                    break;
            }
        }

        // personaggio c2, esclude la possibilita di avere conversazioni intrecciate tra personaggi
        // while() { logica per c2 }
    }

    public static int GetPlayerInput(int bound) {
        int input;
        while (true) {
            input = int.Parse(Console.ReadLine());
            if (input > 0 && input <= bound) {
                break;
            }

            Console.WriteLine("Errore inserisci valore corretto");
        }

        input--;
        return input;
    }
}