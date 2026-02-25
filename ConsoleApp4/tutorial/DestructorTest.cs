using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.tutorial
{
    internal class DestructorTest
    {
        private FileStream fs;
        public DestructorTest(String FileName)
        {
            fs = new FileStream(FileName, FileMode.OpenOrCreate);
            Console.WriteLine("File open Successfully");
        }
        ~DestructorTest()
        {
            fs.Close();
            Console.WriteLine("File Closed");

        }
    }
}
