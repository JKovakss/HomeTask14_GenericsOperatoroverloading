using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsOperator_overloading
{
    public class Toplama
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Toplama(int x, int y)
        {
            X = x; Y = y;
        }

        public static Toplama operator +(Toplama a, Toplama b)
        {
            return new Toplama(a.X + b.X, a.Y + b.Y);
        }
    }
}
