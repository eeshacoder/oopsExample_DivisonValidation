using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_DivisonValidation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            calculations obj = new calculations();
            Console.WriteLine("enter first number");
            int n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("enter second number");
            int n2 = int.Parse(Console.ReadLine());
            int res1 = obj.Add(n1, n2);//here we are reading the data dynamically and passing to the method.
            Console.WriteLine("Addition result is:" + res1);
            res1 = obj.Sub(n1, n2);
            Console.WriteLine("sub result is:" + res1);
            res1 = obj.mul(n1, n2);
            Console.WriteLine("mul result is:" + res1);
            double res2 = obj.div(n1, n2);
            Console.WriteLine("div result is:" + res2);
            Console.ReadLine();
        }
    }
}
