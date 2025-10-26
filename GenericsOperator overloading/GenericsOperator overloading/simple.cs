using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsOperator_overloading
{
    public class Simple<T>
    {
        public T Value { get; set; }

        public Simple(T value)
        {
            Value = value;
        }

        public void Show()
        {
            Console.WriteLine($"Dəyər: {Value}");
        }
    }
}
