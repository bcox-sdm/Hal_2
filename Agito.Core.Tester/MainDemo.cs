using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Agito.Core.Tester;
using Essentium3D.Agito.Core.Enum;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;

namespace Essentium3D.Agito.Core.ConsoleTester
{
    class Program
    {
        
        static void Main(string[] args)
        {
            string val;
            Console.WriteLine("HSE Agito Demos:");
            Console.WriteLine("Demo1- Single Head X, Y Home JogVel PTP_Relative");
            Console.WriteLine("Demo2- Single Head X, Y, Z Home JogVel PTP_Relative");
            Console.Write("Enter Demo: ");
            val = Console.ReadLine();
            int a = Convert.ToInt32(val);
            switch(a)
            {
                case 1:
                    Demo1_XY_Motion.Run();
                    break;
                case 2:
                    Demo2_XYZ_Motion.Run();
                    break;
            }
            
        }

       

    }
}
