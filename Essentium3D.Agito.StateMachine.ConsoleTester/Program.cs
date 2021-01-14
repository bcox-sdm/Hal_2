using System;
using System.IO;
using Essentium3D.Agito.StateMachine.ConsoleTester.Tests;
using Essentium3D.Agito.StateMachine.Process;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;

namespace Essentium3D.Agito.StateMachine.ConsoleTester
{
    class Program
    {
        static void Main(string[] args)
        {
            //PrintProcessBasicTests.Run();

            var product = new DualHeadHSE();
            var process = new PrintProcess(product);

            File.WriteAllText("state_graph.dot", process.UmlGraph);

            Console.WriteLine("\n\n\nPRESS *ENTER* TO CLOSE");
            Console.ReadLine();
        }
    }
}
