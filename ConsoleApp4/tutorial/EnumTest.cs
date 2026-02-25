using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.tutorial
{
    internal class EnumTest
    {
        public enum Days { Sun, Mon, Tue, Wed, Thu, Fri, Sat };
        public static void getDays()
        {
            foreach (Days days in Enum.GetValues(typeof(Days)))
            { Console.WriteLine(days); }

        }

        public enum Status { Off = 0, On = 1 };
        public static void getStatus()
        {
            int value = (int)Status.On;
            Console.WriteLine($"int value:{value}");
            String st = Status.On.ToString();
            Console.WriteLine(st);
            Status S = Status.Off;
            Console.WriteLine(S);


        }
        public static void Enumswitch()
        {
            Console.WriteLine("Enter day");
            //Days d=(Days)Enum.Parse(typeof(Days), Console.ReadLine());
            string input = Console.ReadLine();
            if (Enum.TryParse(input, true, out Days day))
            {

                switch (day)
                {
                    case Days.Sun:
                        Console.WriteLine("Its Weekend");
                        break;
                    case Days.Wed:
                        Console.WriteLine("Its Midweekday");
                        break;
                    case Days.Sat:
                        Console.WriteLine("Its Weekend");
                        break;
                    default:
                        Console.WriteLine("its regular weekday");
                        break;
                }
            }

            else
            {
                Console.WriteLine("Invalid Day");
            }

        }
    }
}

