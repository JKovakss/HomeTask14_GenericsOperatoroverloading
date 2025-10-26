using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GenericsOperator_overloading
{
    public class Beraberlik
    {
        public int Value { get; set; }

        public Beraberlik(int value)
        {
            Value = value;
        }

        public static bool operator ==(Beraberlik a, Beraberlik b)
        {
            return a.Value == b.Value;
        }

        public static bool operator !=(Beraberlik a, Beraberlik b)
        {
            return a.Value != b.Value;
        }
    }
}
