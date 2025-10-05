class Program
{
    static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.Write("введіть початок діапазону: ");
        int start = int.Parse(Console.ReadLine()!);
        Console.Write("введіть кінець діапазону: ");
        int end = int.Parse(Console.ReadLine()!);
        Console.Write("введіть кількість потоків: ");
        int threadCount = int.Parse(Console.ReadLine()!);
        int range = (end - start + 1) / threadCount;
        for (int i = 0; i < threadCount; i++)
        {
            int localStart = start + i * range;
            int localEnd = (i == threadCount - 1) ? end : localStart + range - 1;

            Thread thread = new Thread(() => PrintRange(localStart, localEnd));
            thread.Start();
        }
    }
    static void PrintRange(int from, int to)
    {
        for (int i = from; i <= to; i++)
        {
            Console.WriteLine($"Потік {Thread.CurrentThread.ManagedThreadId}: {i}");
            Thread.Sleep(10);
        }
    }
}
