using System;

namespace LabDelegatesEvents
{
    delegate int SumDelegate(int[,] array);

    public class OverflowEventArgs : EventArgs
    {
        public int Sum { get; set; }
        public OverflowEventArgs(int sum) => Sum = sum;
    }

    public class Arithmetic
    {
        public event EventHandler<OverflowEventArgs>? OverflowOccurred;

        public int CalculateSum(int[,] array)
        {
            int sum = 0;
            foreach (int value in array)
            {
                sum += value;

                if (sum > 1000)
                {
                    OverflowOccurred?.Invoke(this, new OverflowEventArgs(sum));
                    break;
                }
            }
            return sum;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int[,] array = {
                { 10, 20, 30 },
                { 100, 200, 300 },
                { 400, 50, 25 }
            };

            Arithmetic arith = new Arithmetic();

            arith.OverflowOccurred += OnOverflow;

            SumDelegate sumAnon = delegate (int[,] arr)
            {
                int sum = 0;
                foreach (int val in arr) sum += val;
                return sum;
            };

            int sum1 = sumAnon(array);
            Console.WriteLine($"Сума (анонімний метод): {sum1}");

            SumDelegate sumLambda = arr =>
            {
                int s = 0;
                foreach (int v in arr) s += v;
                return s;
            };

            int sum2 = sumLambda(array);
            Console.WriteLine($"Сума (лямбда-вираз): {sum2}");

            Console.WriteLine("\nПеревірка на переповнення...");
            arith.CalculateSum(array);

            Console.WriteLine("\nРоботу завершено.");
        }

        static void OnOverflow(object? sender, OverflowEventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Переповнення розрядної сітки. Сума = {e.Sum}");
            Console.ResetColor();
        }
    }
}

