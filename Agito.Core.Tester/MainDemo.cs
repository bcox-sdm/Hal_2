using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Agito.Core.Tester;
using Essentium3D.Agito.Domain.Corner;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;

namespace Essentium3D.Agito.Domain.ConsoleTester
{
    class Program
    {

        static void Main(string[] args)
        {
            bool Run = true;
            do
            {

                string val;
                Console.WriteLine("HSE Agito Demos:");
                Console.WriteLine("1: Demo 1- Single Head X, Y Home JogVel PTP_Relative");
                Console.WriteLine("2: Demo 2- Single Head X, Y, Z Home JogVel PTP_Relative");
                Console.WriteLine("3: Demo 3- Single Head EH Purge Routine ");
                Console.WriteLine("4: Demo 4- Bed Level ");
                Console.WriteLine("5: Demo 5- Slow Data Logger ");
                Console.WriteLine("6: Demo 6- CNC Segments");
                Console.WriteLine("Q: Quit");
                Console.Write("Enter Demo Number: ");
                val = Console.ReadLine();
                bool ok = Int32.TryParse(val, out int a);
                if (ok)
                {
                    switch (a)
                    {
                        case 1:
                            Demo1_XY_Motion.Run();
                            break;
                        case 2:
                            Demo2_XYZ_Motion.Run();
                            break;
                        case 3:
                            Demo3_EH_Purge.Run();
                            break;
                        case 4:
                            Demo4_BedLevel.Run();
                            break;
                        case 5:
                            Demo5_SlowDataLogger.Run();
                            break;
                        case 6:
                            Demo6_CNC_Segments.Run();
                            break;
                    }
                }
                else if (val == "Q" || val == "q")
                {
                    Run = false;
                }
            } while (Run);

        }
    }
}
