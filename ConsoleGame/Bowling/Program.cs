namespace Bowling;

public class Program {
    public static void Main(string[] args) {
        int[] rolls = new int[21];
        int[] score = new int[21];

        Random r = new Random(8451423);
        int frame = 1;
        int pins = 10;

        Console.WriteLine("========== BOWLING ==========");
        Console.WriteLine("1. Tiri casuali");
        Console.WriteLine("2. Inserimento manuale");
        Console.Write("\nScegli modalità: ");

        bool randomMode = Console.ReadLine() != "2";

        for (int i = 0; i < rolls.Length; i++) {
            Console.Clear();

            if (randomMode) {
                rolls[i] = r.Next(0, pins + 1);
            }
            else {
                Console.Write($"Inserisci birilli colpiti (tiro {i + 1}, frame {frame}): ");
                rolls[i] = int.Parse(Console.ReadLine()!);
            }


            //GESTIONE DEI TURNI E BIRILLI
            pins -= rolls[i];

            // ultimo frame
            if (frame == 10) {
                if (i == 18 && rolls[i] == 10) {
                    pins = 10;
                }
                else if (i == 19) {
                    bool strike = rolls[18] == 10;
                    bool spare = !strike && rolls[18] + rolls[19] == 10;

                    if (spare || rolls[19] == 10)
                        pins = 10;
                }
            }

            // primi 9 frame
            if (frame < 10) {
                // strike
                if (i % 2 == 0 && rolls[i] == 10) {
                    frame++;
                    pins = 10;
                }
                else if (i % 2 != 0) {
                    // secondo tiro
                    frame++;
                    pins = 10;
                }
            }

            // CONTEGGIO PUNTI
            score[i] += rolls[i];

            if (i >= 2) {
                // strike
                if (i % 2 == 0 && i <= 18 && rolls[i - 2] == 10) {
                    score[i - 2] += rolls[i];

                    // strike se ce n'è un altro da sommare
                    if (i >= 4 && rolls[i - 4] == 10) {
                        score[i - 4] += rolls[i];
                    }
                }

                // strike se effettuato al secondo tiro di un frame
                if (i % 2 != 0 && i >= 3 && rolls[i - 3] == 10) {
                    score[i - 3] += rolls[i];
                }

                // Spare
                if (i % 2 == 0 && i <= 18 && rolls[i - 2] != 10 && rolls[i - 2] + rolls[i - 1] == 10) {
                    score[i - 2] += rolls[i];
                }
            }

            PrintBoard(rolls, score, i);

            // ultimo tiro, se non faccio strike o spare partita finita
            if (i == 19 && rolls[18] + rolls[19] < 10) break;

            // se faccio strike al primo colpo skippo, prima del ultimo frame
            if (i < 18 && i % 2 == 0 && rolls[i] == 10) i++;


            Console.WriteLine("\nPremi INVIO per continuare...");
            Console.ReadLine();
        }

        int tot = 0;

        foreach (int p in score) {
            if (p >= 0)
                tot += p;
        }

        Console.WriteLine($"\n\nPunteggio finale: {tot}");
    }

    static void PrintBoard(int[] rolls, int[] score, int currentIndex) {
        string framesRow = "Frame |";
        string rollsRow = "Tiri  |";
        string pointsRow = "Punti |";

        int total = 0;

        for (int f = 0; f < 10; f++) {
            int first = f * 2;

            string firstRoll = "";
            string secondRoll = "";
            string thirdRoll = "";
            string points = "";

            if (first <= currentIndex) {
                firstRoll = rolls[first] == 10
                    ? "X"
                    : rolls[first].ToString();
            }

            if (first + 1 <= currentIndex) {
                if (rolls[first] != 10) {
                    secondRoll = rolls[first] + rolls[first + 1] == 10
                        ? "/"
                        : rolls[first + 1].ToString();
                }
                else if (f == 9) {
                    secondRoll = rolls[first + 1] == 10
                        ? "X"
                        : rolls[first + 1].ToString();
                }
            }

            if (f == 9 && currentIndex == 20) {
                thirdRoll = rolls[20] == 10
                    ? "X"
                    : rolls[20].ToString();

                if (rolls[18] == 10 &&
                    rolls[19] < 10 &&
                    rolls[19] + rolls[20] == 10) {
                    thirdRoll = "/";
                }
            }

            if (first <= currentIndex) {
                int framePoints = score[first] + score[first + 1];

                if (f == 9) {
                    framePoints += score[20];
                }

                points = framePoints.ToString();
                total += framePoints;
            }

            string frameRolls = $"{firstRoll,2} {secondRoll,2}";

            if (f == 9) {
                frameRolls += $" {thirdRoll,2}";
            }

            framesRow += $" {f + 1,8} |";
            rollsRow += $" {frameRolls,8} |";
            pointsRow += $" {points,8} |";
        }

        string separator = new string('-', framesRow.Length);

        Console.WriteLine("\n========== BOWLING ==========\n");
        Console.WriteLine(framesRow);
        Console.WriteLine(separator);
        Console.WriteLine(rollsRow);
        Console.WriteLine(separator);
        Console.WriteLine(pointsRow);
        Console.WriteLine(separator);
        Console.WriteLine($"\nTotale attuale: {total}");
    }
}