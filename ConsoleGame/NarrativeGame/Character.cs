namespace NarrativeGame;

public class Character {
    string name;
    string[] lines; // ["ciao!", "come stai?"]
    string[][] response; // [ [ ], ["sto bene", "sto male"] ] 

    int lineNumber = 0;

    public Character(string name, string[] lines, string[][] response) {
        this.name = name;
        this.lines =
            (string[])lines.Clone(); // copio l'array passato come parametro senza passare direttamente la refernce

        this.response = new string[response.Length][];
        for (int i = 0; i < response.Length; i++) {
            this.response[i] = (string[])response[i].Clone();
        }
    }

    public void Dialog() {
        Console.WriteLine(lines[lineNumber]);

        Console.WriteLine("\nRisposte: ");
        for (int i = 0; i < response[lineNumber].Length; i++) {
            Console.WriteLine($"{i + 1}) {response[lineNumber][i]}");
        }
    }

    public void NextLine(int i = 1) {
        lineNumber += i;
    }

    public void FormatDialog(string tag, string text) {
        for (int i = 0; i < lines.Length; i++) {
            lines[i] = lines[i].Replace(tag, text);
        }
    }

    public int GetDialogLines() {
        return lines.Length;
    }

    public int GetLineNumber() {
        return lineNumber;
    }

    public int GetResponse() {
        return response[lineNumber].Length;
    }
}