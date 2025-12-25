using System;
using System.Threading;

class Program
{
    static bool stopRequested = false;

    static void Main()
    {
        Console.Write("Введіть нижню межу для простих чисел (або Enter для 2): ");
        string lowerInput = Console.ReadLine();
        int lower = 2;
        if (!string.IsNullOrEmpty(lowerInput) && !int.TryParse(lowerInput, out lower))
        {
            Console.WriteLine("Некоректне число, використовую 2.");
            lower = 2;
        }
        else if (lower < 2) lower = 2;

        Console.Write("Введіть верхню межу для простих чисел (або Enter для нескінченності): ");
        string upperInput = Console.ReadLine();
        int upper = int.MaxValue;
        if (!string.IsNullOrEmpty(upperInput) && !int.TryParse(upperInput, out upper))
        {
            Console.WriteLine("Некоректне число, використовую нескінченність.");
            upper = int.MaxValue;
        }

        Thread primesThread = new Thread(() => GeneratePrimes(lower, upper));
        Thread fibThread = new Thread(GenerateFibonacci);

        primesThread.IsBackground = true;
        fibThread.IsBackground = true;

        primesThread.Start();
        fibThread.Start();

        Console.WriteLine("Генерація почалася. Натисніть Enter, щоб зупинити...");
        Console.ReadLine();

        stopRequested = true;

        primesThread.Join();
        fibThread.Join();
    }

    static void GeneratePrimes(int lower, int upper)
    {
        for (int num = lower; num <= upper && !stopRequested; num++)
        {
            if (IsPrime(num))
            {
                Console.WriteLine($"Просте число: {num}");
                Thread.Sleep(200);
            }
        }
    }

    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;

        int limit = (int)Math.Sqrt(n);
        for (int i = 3; i <= limit; i += 2)
            if (n % i == 0) return false;

        return true;
    }

    static void GenerateFibonacci()
    {
        long a = 0;
        long b = 1;

        while (!stopRequested)
        {
            Console.WriteLine($"Фібоначчі: {a}");
            long next = a + b;
            a = b;
            b = next;

            Thread.Sleep(300);
        }
    }
}
