using System;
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
            ArchimedesWrapper archimedes = new ProductBuilder().BuildSingleHeadHSE();
            PrintProcess process = new PrintProcess(new Routines(archimedes));
            process.Connect();
            presskey();
            process.Homing();
            presskey();

            process.SetVelocity('X', 15000);
            presskey();
            process.SetDistance('X', 15000);
            presskey();
            process.Jog('X', Domain.JogType.DISTANCE, Domain.Directions.POSITIVE);
            presskey();
            process.Jog('Y',Domain.JogType.DISTANCE,Domain.Directions.POSITIVE);

            //process.SelectFile("House.UserProg.txt", "C:/Users/Developer/Code/Repositorios/Essentium3D.GCodeTestFiles/Agito/House/");
            //process.Start();

            //presskey();
            //process.SetJogXYDistance(20000);
            //process.SetJogZDistance(20000);
            //process.SetJogEDistance(20000);
            //process.SetJogVelocity(15000);
            //process.SetJogZVelocity(15000);
            //process.SetJogEVelocity(15000);
            //presskey();

            //process.XJogVelocity(Directions.POSITIVE);
            //process.YJogVelocity(Directions.POSITIVE);
            //presskey();
            //process.XJogDistance(Directions.NEGATIVE);
            //Console.WriteLine(process.GetCurrentValues().ToString());
            //presskey();
            //process.ZJogDistance(Directions.POSITIVE);
            //Console.WriteLine(process.GetCurrentValues().ToString());
            //presskey();
            //process.ZJogDistance(Directions.NEGATIVE);
            //Console.WriteLine(process.GetCurrentValues().ToString());
            presskey();
            //
            //
            //
            //
        }

        private static void presskey()
        {
            Console.WriteLine("Press enter to next...");
            Console.ReadLine();
        }
    }
}
