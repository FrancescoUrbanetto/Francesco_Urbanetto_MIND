namespace Esercotazione4;

class Program {
    static void afsd(string[] args) {
        Console.Clear();
        Console.WriteLine("Inserisci numero esercizio (1-5): ");
        int es = int.Parse(Console.ReadLine());

        switch (es) {
            case 1: Es1(); break;
            case 2: Es2(); break;
            case 3: Es3(); break;
            case 4: Es4(); break;
            case 5: Es5(); break;
            default:
                Console.WriteLine("err");
                break;
        }
    }

    static void Es1() {
        Random rnd = new Random();
        int[] a = new int[rnd.Next(1, 10)];
        int[] b = new int[rnd.Next(1, 10)];
        for (int i = 0; i < a.Length; i++) {
            a[i] = rnd.Next(0, 10);
            Console.Write($"{a[i],3}, ");
        }

        Console.WriteLine();
        for (int i = 0; i < b.Length; i++) {
            b[i] = rnd.Next(0, 10);
            Console.Write($"{b[i],3}, ");
        }

        int[] c = new int[a.Length + b.Length];
        int j = 0;
        for (int i = 0; i < a.Length; i++) {
            c[i] = a[i];
            j++;
        }

        for (int i = 0; i < b.Length; i++) {
            c[j] = b[i];
            j++;
        }

        Console.WriteLine();
        for (int i = 0; i < c.Length; i++) {
            Console.Write($"{c[i],3}, ");
        }
    }

    static void Es2() {
        bool hasValue(int[] a, int j) {
            for (int i = 0; i < a.Length; i++) {
                if (a[i] == j) return true;
            }

            return false;
        }

        Random r = new Random();
        int[] a = new int[10];
        int[] b = new int[0];
        for (int i = 0; i < a.Length; i++) {
            a[i] = r.Next(0, 10);
        }

        int j = 0;
        while (j < a.Length) {
            if (!hasValue(b, a[j])) {
                int[] temp = new int[b.Length + 1];

                for (int i = 0; i < b.Length; i++) {
                    temp[i] = b[i];
                }

                temp[^1] = a[j];
                b = temp;
            }

            j++;
        }

        for (int i = 0; i < a.Length; i++) {
            Console.Write($"{a[i],3}, ");
        }

        Console.WriteLine();
        for (int i = 0; i < b.Length; i++) {
            Console.Write($"{b[i],3}, ");
        }
    }

    static void Es3() {
        void Shift(int[] a, int shift) {
            shift = ((shift % a.Length) + a.Length) % a.Length;

            for (int i = 0; i < shift; i++) {
                int last = a[a.Length - 1];

                for (int j = a.Length - 1; j > 0; j--) {
                    a[j] = a[j - 1];
                }

                a[0] = last;
            }
        }

        Random rnd = new Random();
        const int size = 10;
        int[] a = new int[size];

        for (int i = 0; i < a.Length; i++) {
            a[i] = rnd.Next(1, 8);
        }

        Console.WriteLine(string.Join(", ", a));

        Console.Write("Inserisci un numero intero per shiftare l'array: ");
        int shift = int.Parse(Console.ReadLine());

        Shift(a, shift);
        Console.WriteLine();
        Console.WriteLine(string.Join(", ", a));
    }

    static void Es4() {
        int[] a = [2, 3, 4, 7];
        int[] b = [1, 5, 5, 9];
        int[] c = new int[a.Length + b.Length];

        int i = 0, j = 0, k = 0;

        while (j < a.Length && k < b.Length) {
            if (a[j] <= b[k]) {
                c[i++] = a[j++];
            }
            else {
                c[i++] = b[k++];
            }
        }

        while (j < a.Length) {
            c[i++] = a[j++];
        }

        while (k < b.Length) {
            c[i++] = b[k++];
        }

        Console.WriteLine();
        for (int x = 0; x < c.Length; x++) {
            Console.Write($"{c[x],2}, ");
        }
    }

    static void Es5() {
        const int size = 7;
        Random rnd = new Random();
        int[] a = new int[size];

        Console.WriteLine("Array:");
        for (int i = 0; i < size; i++) {
            a[i] = rnd.Next(-9, 10);
            Console.Write($"{a[i]}, ");
        }

        int bestStart = 0;
        int bestEnd = 0;
        int maxSum = a[0];

        GreaterSeq(a, 0, 0, ref bestStart, ref bestEnd, ref maxSum);

        Console.WriteLine("\nSequenza trovata:");
        for (int i = bestStart; i <= bestEnd; i++) {
            Console.Write($"{a[i]}, ");
        }

        Console.WriteLine($"\nSomma massima: {maxSum}");
    }

    static int PrefixSum(int[] x, int start, int end) {
        int sum = 0;
        for (int i = start; i <= end; i++) {
            sum += x[i];
        }

        return sum;
    }

    static void GreaterSeq(int[] a, int start, int end, ref int bestStart, ref int bestEnd, ref int maxSum) {
        // caso base
        if (start >= a.Length) return;

        // alla fine la sequenza occupa l intero array allora passo al prossimo indice, start + 1
        if (end >= a.Length) {
            GreaterSeq(a, start + 1, start + 1, ref bestStart, ref bestEnd, ref maxSum);
            return;
        }

        int sum = PrefixSum(a, start, end);

        if (sum > maxSum) {
            maxSum = sum;
            bestStart = start;
            bestEnd = end;
        }

        // allungo di 1 e faccio i controlli della prossima seq
        GreaterSeq(a, start, end + 1, ref bestStart, ref bestEnd, ref maxSum);
    }
}