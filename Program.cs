namespace MostFrequentDigit;

public class Program
{
    public static int MestFrekventSiffra(int[] arr)
    {
        if (arr.Length == 0)
            throw new ArgumentException("Arrayen kan inte vara tom.");

        // Räkna förekomster med Dictionary (nyckel = tal, värde = antal)
        var frekvens = new Dictionary<int, int>();

        foreach (int tal in arr)
        {
            if (frekvens.ContainsKey(tal))
                frekvens[tal]++;
            else
                frekvens[tal] = 1;
        }

        // Hitta talet med högst frekvens, lägst tal vid lika
        int resultat = arr[0];
        int maxAntal = 0;

        foreach (var par in frekvens)
        {
            if (par.Value > maxAntal || (par.Value == maxAntal && par.Key < resultat))
            {
                resultat = par.Key;
                maxAntal = par.Value;
            }
        }

        return resultat;
    }

    public static void Main()
    {
        Console.WriteLine("=== Testfall ===\n");

        int[] test1 = new int[] { 1, 3, 2, 3, 4, 1, 3, 2, 2, 2, 5 };
        Console.WriteLine($"Test 1: [{string.Join(", ", test1)}]");
        Console.WriteLine($"Förväntat: 2, Resultat: {MestFrekventSiffra(test1)}\n");

        int[] test2 = new int[] { 7, 7, 5, 5, 1, 1, 1, 2, 2, 2 };
        Console.WriteLine($"Test 2: [{string.Join(", ", test2)}]");
        Console.WriteLine($"Förväntat: 1, Resultat: {MestFrekventSiffra(test2)}\n");

        int[] test3 = new int[] { -3, -3, -3, 5, 5, 10 };
        Console.WriteLine($"Test 3: [{string.Join(", ", test3)}]");
        Console.WriteLine($"Förväntat: -3, Resultat: {MestFrekventSiffra(test3)}\n");

        int[] test4 = new int[] { 9, 3, 7, 1 };
        Console.WriteLine($"Test 4: [{string.Join(", ", test4)}]");
        Console.WriteLine($"Förväntat: 1, Resultat: {MestFrekventSiffra(test4)}\n");

        int[] test5 = new int[] { 42 };
        Console.WriteLine($"Test 5: [{string.Join(", ", test5)}]");
        Console.WriteLine($"Förväntat: 42, Resultat: {MestFrekventSiffra(test5)}\n");

        Console.WriteLine("Alla tester klara!");
    }
}
