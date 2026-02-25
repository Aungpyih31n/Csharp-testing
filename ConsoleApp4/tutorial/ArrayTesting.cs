using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.tutorial
{
    internal class ArrayTesting
    {
        public static void arraytest(){
            int[] numbers = { 1, 2, 3, 4 };
            Console.WriteLine("The starting element at the index[0]" + numbers[0]);
            Console.WriteLine("The starting element at the index[2]" + numbers[2]);
            Console.WriteLine("The last index is" + numbers[3]);
            Console.WriteLine("The complete array");
            for (int index = 0; index < numbers.Length; index++)
            {
                Console.Write(numbers[index] + " ");
            }
            Console.WriteLine();
        }
        public static void ParamTest(params int[] numbers)
        {
            foreach (int num1 in numbers)
            {
                Console.WriteLine($"{num1}");
            }
        }
        public static void ParamTest(params string[] text)
        {
            foreach (string str in text)
            {
                Console.WriteLine($"{str}");
            }
        }
        public static void ParamTest(params object[] obj)

        {
            foreach(object obj2 in obj)
            {
                Console.WriteLine(obj2.ToString());
            }
        }
    }
}
