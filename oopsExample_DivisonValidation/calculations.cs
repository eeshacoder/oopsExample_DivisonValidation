using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_DivisonValidation
{
    internal class calculations
    {
        public int Add(int a, int b)
        {//int return type method will return int value
            int c = a + b;
            return c;
        }
        public int Sub(int a, int b)
        {//int return type method will return int value
            int c = a - b;
            return c;
        }
        public int mul(int a, int b)
        {//int return type method will return int value
            int c = a * b;
            return c;
        }
//        Method syantax:
//accessmodifier retruntype methodname(datatype variablename,....)
//{
//statments
//}

        public double div(int a, int b)
        {//double  return type method will return double value
            if (b == 0)
            {
                Console.WriteLine("pls enter other than zero");
                b = int.Parse(Console.ReadLine());
            }
            double c = a / b;
            return c;
        }
    }
}
