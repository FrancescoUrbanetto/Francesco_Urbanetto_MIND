
using System.Reflection;

class Esercitazione1_Urbanetto
{
    static void Main(String[] args)
    {
        Es10();
        //reflectionTest(); //  Qui volevo studiarmi e capire come funzionasse la reflection su c# rispetto java per fare in maniera alternativa es10. Lo so benissimo che è inefficente per questo scopo ma volevo studiarmela. 
    }

    static float Es1()
    {
        float a, b, c;
        Random r = new Random();
        a = r.NextSingle() * 20 - 10; // r * (max - min) + min, => [min, max[ -> [-10, 10[
        b = r.NextSingle() * 20 - 10;
        c = r.NextSingle() * 20 - 10; // a,b,c € [-10,10[
        System.Console.WriteLine($"a: {a}, b: {b}, c: {c}");

        return (a + b + c) / 3;
    }
    static (float, float) Es2()
    {
        float r = 0; bool isN = false;
        while (!isN)
        {
            Console.Write("Inserisci un numero: ");
            try
            {
                string? input = Console.ReadLine();

                if (!float.TryParse(input, out r))
                {
                    throw new Exception("Inserisci un numero float valido.\n\n");
                }

                isN = !isN;
            }
            catch (System.Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        System.Console.WriteLine("raggio della circonferenza: " + r + "\n");

        return (2 * (float)Math.PI * r, (float)Math.PI * r * r);
    }
    static bool Es3()
    {
        bool p, q, r;
        p = true; q = true; r = false;
        System.Console.WriteLine($"p: {p}, q: {q}, r: {r}");

        return (p && q) || (p && r) || (r && q);
    }
    static int Es4()
    {
        int a = 0; bool isN = false;
        while (!isN)
        {
            Console.WriteLine("Inserisci un numero Z € [0,10]:");
            try
            {
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out a))
                {
                    throw new Exception("Inserisci un numero intero valido.\n\n");
                }

                if (a < 0 || a > 10)
                {
                    throw new System.Exception("Il numero deve essere compreso tra 0 e 10.\n");
                }

                isN = !isN;
            }
            catch (System.Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        return a;
    }
    static String Es5()
    {
        int a = 0; bool isN = false;
        while (!isN)
        {
            Console.WriteLine("Inserisci un numero Z:");
            try
            {
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out a))
                {
                    throw new Exception("Inserisci un numero intero valido.\n\n");
                }
                isN = !isN;
            }
            catch (System.Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        return a % 2 == 0 ? "pari" : "dispari";
    }
    static String Es6()
    {
        int a = 0; int b = 0; bool isN = false;
        while (!isN)
        {
            try
            {
                Console.WriteLine("1) Inserisci un numero Z:");
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out a))
                {
                    throw new Exception("Inserisci un numero intero valido.\n\n");
                }

                Console.WriteLine("2) Inserisci un numero Z:");
                input = Console.ReadLine();
                if (!int.TryParse(input, out b))
                {
                    throw new Exception("Inserisci un numero intero valido.\n\n");
                }
                if (b == 0)
                {
                    throw new Exception("Il divisore non puo essere 0\n\n");
                }
                isN = !isN;
            }
            catch (System.Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        return a % b == 0 ? $"{a} è multiplo di {b}" : $"{a} non è multiplo di {b}";

    }
    static bool Es7()
    {
        int a = 0; int b = 0; int x = 0; bool isN = false;
        while (!isN)
        {
            try
            {
                Console.WriteLine("1) Inserisci un numero Z:");
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out x))
                {
                    throw new Exception("Inserisci un numero intero valido.\n\n");
                }

                Console.WriteLine("2) Inserisci un numero Z:");
                input = Console.ReadLine();
                if (!int.TryParse(input, out a))
                {
                    throw new Exception("Inserisci un numero intero valido.\n\n");
                }

                Console.WriteLine("3) Inserisci un numero Z:");
                input = Console.ReadLine();
                if (!int.TryParse(input, out b))
                {
                    throw new Exception("Inserisci un numero intero valido.\n\n");
                }

                if (a > b)
                {
                    throw new Exception($"[{a},{b}] non è un intervallo valido");
                }
                
                System.Console.WriteLine($"Sia: {x}, nell' intervallo [{a},{b}]€Z");
                isN = !isN;
            }
            catch (System.Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        return x >= a && x <= b ? true : false;
    }
    static String Es8()
    {
        uint m = 0; bool isN = false;
        while (!isN)
        {
            try
            {
                Console.WriteLine("Inserisci un numero N € [1,12]:");
                string? input = Console.ReadLine();

                if (!uint.TryParse(input, out m))
                {
                    throw new Exception("Inserisci un numero naturale valido.\n\n");
                }

                isN = !isN;
            }
            catch (System.Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        switch ((Month)m)
        {
            case Month.Gennaio:
                return "Gennaio";
            case Month.Febbraio:
                return "Febbraio";
            case Month.Marzo:
                return "Marzo";
            case Month.Aprile:
                return "Aprile";
            case Month.Maggio:
                return "Maggio";
            case Month.Giugno:
                return "Giugno";
            case Month.Luglio:
                return "Luglio";
            case Month.Agosto:
                return "Agosto";
            case Month.Settembre:
                return "Settembre";
            case Month.Ottobre:
                return "Ottobre";
            case Month.Novembre:
                return "Novembre";
            case Month.Dicembre:
                return "Dicembre";
            default:
                return "Mese non valido";
        }
    }
    static float Es9()
    {
        float a = 0; float b = 0; uint operation = 0; bool isN = false;
        while (!isN)
        {
            try
            {
                Console.WriteLine("1) Inserisci un numero Z:");
                string? input = Console.ReadLine();

                if (!float.TryParse(input, out a))
                {
                    throw new Exception("Inserisci un numero float valido.\n\n");
                }

                Console.WriteLine("2) Inserisci un numero Z:");
                input = Console.ReadLine();
                if (!float.TryParse(input, out b))
                {
                    throw new Exception("Inserisci un numero flaot valido.\n\n");
                }

                Console.WriteLine("\nScegli un'operazione:\n1) Somma\n2) Sottrazione\n3) Moltiplicazione\n4) Divisione"); input = Console.ReadLine();
                if (!uint.TryParse(input, out operation))
                {
                    throw new Exception("Inserisci un numero naturale valido.\n\n");
                }
                if (operation < 1 || operation > 4)
                {
                    throw new Exception("Operazione non valida inserisci un numero N€[1,4]\n\n");
                }
                if ((Arithmetics)operation == Arithmetics.Divisione && b == 0)
                {
                    throw new Exception("Il divisore deve essere diverso da 0\n\n");
                }

                System.Console.WriteLine($"Operazione scelta: {(Arithmetics)operation}, per i numeri: {a} e {b}");
                isN = !isN;
            }
            catch (System.Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        return (Arithmetics)operation switch
        {
            Arithmetics.Somma => a + b,
            Arithmetics.Sottrazione => a - b,
            Arithmetics.Moltiplicazione => a * b,
            Arithmetics.Divisione => a / b,
            _ => -1
        };
    }
    static void Es10()
    {
        Console.WriteLine(
            "Scegli un esercizio precedente:\n" +
            "1) Media aritmetica di tre numeri casuali\n" +
            "2) Circonferenza e area del cerchio\n" +
            "3) Verifica di almeno due proposizioni vere\n" +
            "4) Inserimento di un numero intero tra 0 e 10\n" +
            "5) Verifica numero pari o dispari\n" +
            "6) Verifica se un numero è multiplo di un altro\n" +
            "7) Verifica appartenenza a un intervallo\n" +
            "8) Conversione numero in mese\n" +
            "9) Operazioni aritmetiche"
        );

        uint a = 0; bool isN = false;
        while (!isN)
        {
            try
            {
                string? input = Console.ReadLine();

                if (!uint.TryParse(input, out a))
                {
                    throw new Exception("Inserisci un numero N€[1,9].\n\n");
                }
                if (a < 1 || a > 9)
                {
                    throw new Exception("Inserisci un numero N€[1,9].\n\n");
                }
                isN = !isN;
            }
            catch (System.Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        switch ((Exercises)a)
        {
            case Exercises.MediaAritmetica:
                Console.WriteLine("Media aritmetica: " + Es1());
                break;

            case Exercises.CirconferenzaArea:
                Console.WriteLine("Corrispettivamente circonferenza e area del cerchio: " + Es2());
                break;

            case Exercises.Proposizioni:
                Console.WriteLine(Es3() ? "Almeno 2 proposizioni sono vere" : "Non esistono almeno 2 proposizioni vere");
                break;

            case Exercises.NumeroIntero:
                Console.WriteLine("Numero intero correttamente inserito: " + Es4());
                break;

            case Exercises.PariDispari:
                Console.WriteLine("Il numero inserito è: " + Es5());
                break;

            case Exercises.Multiplo:
                Console.WriteLine(Es6());
                break;

            case Exercises.Intervallo:
                Console.WriteLine(Es7() ? "È compreso" : "Non è compreso");
                break;

            case Exercises.Mese:
                Console.WriteLine("Mese scelto: " + Es8());
                break;

            case Exercises.OperazioniAritmetiche:
                Console.WriteLine("Risultato operazione: " + Es9());
                break;

            default:
                Console.WriteLine("Esercizio non valido.");
                break;
        }
    }

    static void reflectionTest()
    {
        for (int i = 1; i <= 9; i++)
        {
            string methodName = $"Es{i}";

            MethodInfo? method = typeof(Esercitazione1_Urbanetto)
                .GetMethod(methodName, BindingFlags.Static | BindingFlags.NonPublic); // BindingFlags enum fatto di potenze di 2, eseguendo operazioni binarie puoi ottenere tutte le combinazioni possibili per rilevare cosa cerchi  

            if (method != null)
            {
                object? result = method.Invoke(null, null); // invoke(Istanza oggetto su cui chiamare, params)

                if (result != null)
                {
                    Console.WriteLine($"{methodName} -> {result}\n\n-------------------------\n\n");
                }
            }
        }
        /* Analogamente in java
        try{
            Method method = Esercitazione1_Urbanetto.class
                    .getDeclaredMethod(methodName);

            method.setAccessible(true);

            Object result = method.invoke(null);
        }catch(){} 
        */
    }
}
enum Exercises
{
    MediaAritmetica = 1,
    CirconferenzaArea,
    Proposizioni,
    NumeroIntero,
    PariDispari,
    Multiplo,
    Intervallo,
    Mese,
    OperazioniAritmetiche
}
enum Month
{
    Gennaio = 1,
    Febbraio,
    Marzo,
    Aprile,
    Maggio,
    Giugno,
    Luglio,
    Agosto,
    Settembre,
    Ottobre,
    Novembre,
    Dicembre
}

enum Arithmetics
{
    Somma = 1,
    Sottrazione,
    Moltiplicazione,
    Divisione
}