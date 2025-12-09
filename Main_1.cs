using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Thread numbersThread = new Thread(PrintNumbers);
        Thread lettersThread = new Thread(PrintLetters);
        numbersThread.Start();
        lettersThread.Start();
        numbersThread.Join();
        lettersThread.Join();
        Console.ReadLine();
    }

    static void PrintNumbers()
    {
        for (int i = 1; i <= 100; i++)
        {
            Console.WriteLine($"Цифра: {i}");
            Thread.Sleep(10);
        }
    }

    static void PrintLetters()
    {
        for (char c = 'a'; c <= 'z'; c++)
        {
            Console.WriteLine($"Буква: {c}");
            Thread.Sleep(30);
        }
    }
}

