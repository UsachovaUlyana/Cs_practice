class Program_1
{
    static void Main_1()
    {
            var smallObj = new byte[100];
            Console.WriteLine($"small objects are created SOH: {GC.GetGeneration(smallObj)}");

            var bigObj = new byte[1024 * 1024];
            Console.WriteLine($"big objects are created LOH: {GC.GetGeneration(smallObj)}");

    }
}


