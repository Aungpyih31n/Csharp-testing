using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.tutorial
{
    internal class ModifyValuesTest
    {
        public static void ModifyValues(ref int intialnum1, ref int intialnum2)
        {
            intialnum1 *= 3;
            intialnum2 += 5;
        }
    }
}
