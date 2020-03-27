using System;
using System.Threading.Tasks;
using Essentium3D.Agito.Product;
using Essentium3D.Agito.StateMachine;
using Essentium3D.Agito.StateMachine.Process;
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
            presskey();
            process.Connect();
            process.Home();
            //  process.SetVelocity("X", 10000);
            //  process.SetDistance("X", 50000);
            //  process.Jog("X", Domain.JogType.DISTANCE, Domain.Directions.POSITIVE);
            //  presskey();
            //  process.Jog("X", Domain.JogType.DISTANCE,Domain.Directions.POSITIVE);
            //   presskey();
              process.SelectFile(@"Test01-SolidCube_RoomTemp.nc", @"C:\GcodeFiles\");
              process.Start();
            //  presskey();
            process.TurnOff();
        }

        private static void presskey()
        {
            Console.WriteLine("Press enter to next...");
            Console.ReadLine();
        }
    }
}
