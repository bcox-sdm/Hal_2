using System;
using System.IO;
using Essentium3D.Agito.StateMachine.Process;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;

namespace Essentium3D.Agito.StateMachine.GraphGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            //PrintProcessBasicTests.Run();

            var product = new Hse280iProduct();
            var process = new PrintProcess(product);

            File.WriteAllText("state_graph.dot", process.UmlGraph);

            Console.WriteLine("\n\n\nPRESS *ENTER* TO CLOSE");
            Console.ReadLine();
        }
    }
}
