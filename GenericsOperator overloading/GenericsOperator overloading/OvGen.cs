using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsOperator_overloading
{
    public class OvGen<T>
    {
        public T Add(dynamic a, dynamic b)
        {
            return a + b;
        }
    }
}
