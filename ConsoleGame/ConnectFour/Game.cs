namespace ConnectFour;

public class Game {
    public static void Main(String[] args) {
        Console.Clear();

        const int rows = 6;
        const int cols = 7;

        string[] players = { "R", "Y" };
        int p = 0;

        // inizializzazione grid
        string[][] grid = new string[rows][];

        InitBoard(grid, rows, cols);

        bool endGame = false;
        int turn = 0;
        while (!endGame) {
            
            int input = -1;
            bool validInput = false;

            while (!validInput) {
                PrintBoard(grid, players[p]);

                Console.WriteLine("\nInserisci una colonna dove inserire il gettone... ");
                if (!int.TryParse(Console.ReadKey().KeyChar.ToString(), out input)) continue;
                if (input > cols || input <= 0) continue;
                input--;

                if (grid[0][input] != " ") continue;

                validInput = true;
            }

            // inserimento in grid
            int currentRow = 0;
            for (int i = rows - 1; i >= 0; i--) {
                if (grid[i][input] == " ") {
                    grid[i][input] = players[p].ToString();
                    currentRow = i;
                    break;
                }
            }

            // controllo vittoria

            // controllo verticale
            for (int i = currentRow, counter = 0; i < rows && i <= currentRow + 3; i++) {
                if (grid[i][input] != players[p]) break;

                if (++counter >= 4) {
                    endGame = true;
                    PrintBoard(grid, players[p]);
                    Console.WriteLine($"\n\nIl Player: {players[p]} HA VINTO!");
                    break;
                }
            }

            //controllo orizzontale
            for (int j = 1, counter = 0; j < cols; j++) {
                if (grid[currentRow][j] == grid[currentRow][j - 1] && grid[currentRow][j] != " " &&
                    grid[currentRow][j] != players[1 - p]) {
                    counter++;
                }
                else {
                    counter = 0;
                }

                if (counter >= 3) {
                    endGame = true;
                    PrintBoard(grid, players[p]);
                    Console.WriteLine($"\n\nIl Player: {players[p]} HA VINTO!");
                    break;
                }
            }

            // controllo diagonale \
            int c = 1;
            for (int i = currentRow - 1, j = input - 1; i >= 0 && j >= 0; i--, j--) {
                if (grid[i][j] != players[p]) break;
                c++;
            }

            for (int i = currentRow + 1, j = input + 1; i < rows && j < cols; i++, j++) {
                if (grid[i][j] != players[p]) break;
                c++;
            }

            if (c >= 4) {
                endGame = true;
            }

            // controllo diagonale /
            c = 1;

            for (int i = currentRow - 1, j = input + 1; i >= 0 && j < cols; i--, j++) {
                if (grid[i][j] != players[p]) break;
                c++;
            }

            for (int i = currentRow + 1, j = input - 1; i < rows && j >= 0; i++, j--) {
                if (grid[i][j] != players[p]) break;
                c++;
            }

            if (c >= 4) {
                endGame = true;
            }


            if (++turn >= rows * cols && !endGame) {
                PrintBoard(grid, players[p]);
                Console.WriteLine("Avete Pareggiato");
                endGame = true;
            }  
            if (endGame) {
                PrintBoard(grid, players[p]);
                Console.WriteLine($"\n\nIl Player: {players[p]} HA VINTO!");
            }

            // retry
            string ans;
            if (endGame) {
                do {
                    Console.WriteLine("\n\nVuoi rigiocare? [Y/N]");
                    ans = Console.ReadLine().ToLower();
                } while (ans != "y" && ans != "n");

                if (ans == "y") {
                    InitBoard(grid, rows, cols);
                    endGame = false;
                }
            }

            // cambio giocatore
            if (!endGame) p = p == 0 ? 1 : 0;
        }
    }

    static void PrintBoard(string[][] grid, string currentPlayer) {
        Console.Clear();
        Console.WriteLine($"TURNO Player: {currentPlayer}");

        for (int i = 0; i < grid.Length; i++) {
            for (int j = 0; j < grid[i].Length; j++) {
                Console.Write($"|{grid[i][j]}");
            }

            Console.Write("|\n");
        }
    }

    static void InitBoard(string[][] grid, int rows, int cols) {
        for (int i = 0; i < rows; i++) {
            grid[i] = new string[cols];
        }

        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                grid[i][j] = " ";
            }
        }
    }
}