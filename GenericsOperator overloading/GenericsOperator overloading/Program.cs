using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GenericsOperator_overloading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // simple

            Simple<int> numberBox = new Simple<int>(42);
            numberBox.Show();

            // Toplama

            Toplama p1 = new Toplama(2, 3);
            Toplama p2 = new Toplama(4, 1);
            Toplama sum = p1 + p2;

            Console.WriteLine($"X={sum.X}, Y={sum.Y}");

            // Beraberlik

            Beraberlik n1 = new Beraberlik(5);
            Beraberlik n2 = new Beraberlik(5);
            Console.WriteLine(n1 == n2);

            // OvGen

            OvGen<int> calc1 = new OvGen<int>();
            Console.WriteLine(calc1.Add(5, 7));  

            OvGen<double> calc2 = new OvGen<double>();
            Console.WriteLine(calc2.Add(2.5, 3.1));

            // Iki deyerli

            TwoValues<string, int> person = new TwoValues<string, int>("Abbas", 21);
            Console.WriteLine($"{person.First} - {person.Second}");
        }
    }
}
