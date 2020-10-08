using Essentium3D.Agito.StateMachine.ConsoleTeser.Tests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.StateMachine.ConsoleTeser
{
    class Program
    {
        static void Main(string[] args)
        {
            PrintProcessBasicTests.Run();

            Console.WriteLine("\n\n\nPRESS *ENTER* TO CLOSE");
            Console.ReadLine();
        }
    }
}
