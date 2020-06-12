using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Essentium3D.Agito.Product;
using Essentium3D.Agito.StateMachine;
using Essentium3D.Agito.StateMachine.Process;
using Essentium3D.AgitoController.States;
using Essentium3D.Archimedes;

namespace Essentium3D.Agito.ConsoleTest
{
    class Program
    {
        static void Main(string[] args)
        {
            var axis = "X";

            ArchimedesWrapper archimedes = new ProductBuilder().BuildSingleHeadHSE();
            PrintProcess process = new PrintProcess(new Routines(archimedes));
            //Console.WriteLine(process.UmlGraph);
            PressKey();
            try
            {

                process.Connect();
                PressKey();
                process.Home();
                PressKey();
                process.SetVelocity("X", 100);
                process.SetDistance("X", 100);
                process.Jog("X", Domain.JogType.DISTANCE, Domain.Directions.POSITIVE);
                PressKey();
                //  process.Jog("X", Domain.JogType.DISTANCE,Domain.Directions.POSITIVE);
                //   presskey();
                //process.SelectFile(@"Test01-SolidCube_RoomTemp.nc", @"C:\GcodeFiles\");
                //process.Start();
                //  presskey();
            }
            finally
            {
                Console.WriteLine("Finalizing Console Tester... ");
                if(!process.IsInState(MainState.OFF))
                    process.TurnOff();
            }
            PressKey();
            
        }

        private static void PressKey()
        {
            Console.WriteLine("Press enter to next...");
            Console.ReadLine();
        }
    }
}
