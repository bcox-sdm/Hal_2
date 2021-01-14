using Essentium3D.Agito.StateMachine.Process;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.StateMachine.ConsoleTester.Tests
{
    public static class PrintProcessBasicTests
    {

        public static void Run()
        {
            PrintProcess testProcess = new PrintProcess(new DualHeadHSE());

            Console.WriteLine("\n\nCONNECTING STATE TEST\n\n");
            testProcess.Connect();

            Console.WriteLine("\n\nJOGVEL STATE TEST\n\n");

            testProcess.Jog(4, true);
        }
    }
}
