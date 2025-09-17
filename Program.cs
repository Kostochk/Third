namespace sync_dz
{
    internal class Program
    {
        static int[] numbers = new int[1000];
        static ManualResetEvent generationDone = new ManualResetEvent(false);
        static Random r = new Random();
        static object locker = new object();

        static void Main(string[] args)
        {
            // генератор чисел
            Thread generatorNumbers = new Thread(GenerateNumbers);
            generatorNumbers.Start();

            // макс чисел
            Thread maxNumber = new Thread(MaxNumber);
            maxNumber.Start();

            // мін чисел
            Thread minNumber = new Thread(MinNumber);
            minNumber.Start();

            // середнє значення
            Thread avgNumber = new Thread(FindAVG);
            avgNumber.Start();

            // завершення потоків
            generatorNumbers.Join();
            maxNumber.Join();
            minNumber.Join();
            avgNumber.Join();

            Console.WriteLine("Analys ended");
        }

        static void GenerateNumbers()
        {
            // Генератор чисел
            lock (locker)
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    numbers[i] = r.Next(0, 5001);
                }
            }
            Console.WriteLine("Generation ended");
            generationDone.Set();
        }

        static void MaxNumber()
        {
            //знаходження максимуму
            generationDone.WaitOne();
            int max = 0;

            foreach (int i in numbers)
            {
                if (i > max)
                {
                    max = i;
                }
            }

            Console.WriteLine($"max : {max}");
        }

        // знаходження мінімуму
        static void MinNumber()
        {
            generationDone.WaitOne();
            int min = 5000;
            foreach (int i in numbers)
            {
                if (i > min)
                {
                    min = i;
                }
            }

            Console.WriteLine($"min : {min}");
        }

        // обчислення середнього
        static void FindAVG()
        {
            generationDone.WaitOne();
            long sum = 0;
            foreach (int i in numbers)
            {
                sum += i;
            }
            double avg = (double)sum / numbers.Length;

            Console.WriteLine($"avg : {avg}");
        }

    }
}