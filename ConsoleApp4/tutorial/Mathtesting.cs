using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.tutorial  
{
    public static class Mathtesting
    {
        

        public static void Sqroot(Double number)
        {
           
            double num = Math.Sqrt(number);
            Console.WriteLine("SqRoot of "+number+"is"+num);

        }
        public static void AddNum(int x,int y)
        {
            int sum = x + y;
            Console.WriteLine("Sum=" + sum);
        }
            }
}
