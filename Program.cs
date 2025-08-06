namespace Asignment5._3._2
{
    internal class Program
    {

        static int Fib_StairStepper(int n)
        {
            if (n <= 2) return n;

            int a = 1, b = 2;
            for (int i = 3; i <= n; i++)
            {
                int temp = a + b;
                a = b;
                b = temp;
            }
            return b;
        }
        static void Main(string[] args)
        {
            int n = 3;
            Console.WriteLine(Fib_StairStepper(n));
        }
    }
}
