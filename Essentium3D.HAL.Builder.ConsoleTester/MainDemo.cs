using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.ConsoleTester
{
    class MainDemo
    {

        static void Main(string[] args)
        {
            string val;
            Console.WriteLine("HSE Agito Demos:");
            Console.WriteLine("1: Demo - Single Head");
            Console.WriteLine("2: Demo - Dual Head");
            Console.Write("Enter Demo Number: ");
            val = Console.ReadLine();
            bool ok = Int32.TryParse(val, out int a);
            if (ok)
            {
                switch (a)
                {
                    case 1:
                        Demo_SingleHead.Run();
                        break;
                    case 2:
                        Demo_DualHead.Run();
                        break;
                    case 106:
                        Demo_CNCLongFile.Run();
                        break;
                }
            }

        }



        
    }
}
