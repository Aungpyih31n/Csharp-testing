using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.tutorial
{
    internal class AgeResException : Exception
    {


        public AgeResException(String msg) : base(msg) { }

        public static void CheckAge()
        {
            try
            {
                Console.WriteLine("Please Enter Your Age:");
                int age = Convert.ToInt32(Console.ReadLine());


                if (age < 18)
                {
                    throw new AgeResException("Your age must be over 18 to vote");
                }
                else Console.WriteLine("You are eligible to vote");

            }
            catch (AgeResException m)
            {
                Console.WriteLine(m.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.WriteLine("Program runs successfully");
            }
        }
    }
}

