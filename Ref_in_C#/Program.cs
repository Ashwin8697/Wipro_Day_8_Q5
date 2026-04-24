using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ref_in_C_
{
    internal class Program
    {
        static void DoubleValue(ref int x)
        {
            x = x * 2;
        }

        static void Main()
        {
            int a = 10;

            DoubleValue(ref a);

            Console.WriteLine(a);
        }
    }
}


