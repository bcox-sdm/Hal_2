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
            presskey();
            process.Homing();
            presskey();

            process.SetVelocity(axis, 100);
            presskey();
            process.SetDistance(axis, 1000);
            presskey();
            Task.Run(() => {
                process.Jog(axis, Domain.JogType.DISTANCE, Domain.Directions.POSITIVE);
            });
            presskey();
            process.Stop(axis);
            presskey();
            Task.Run(()=> {
                process.Jog(axis, Domain.JogType.VELOCITY, Domain.Directions.POSITIVE);
            });
            presskey();
            process.Stop(axis);
            presskey();
            process.SelectFile(@"House.UserProg.txt", "C:/");
            process.Start();

            presskey();
           
        }

        private static void presskey()
        {
            Console.WriteLine("Press enter to next...");
            Console.ReadLine();
        }
    }
}
