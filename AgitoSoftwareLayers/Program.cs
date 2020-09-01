using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AgitoSoftwareLayers
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Enter Demo Number: ");
            var val = Console.ReadLine();
            bool ok = Int32.TryParse(val, out int a);
            if (ok)
            {
                switch (a)
                {
                    case 1:
                        Demo1_AACommDemo.Run();
                        break;
                    case 2:
                        Demo2_AgitoCore.Run();
                        break;
                    case 3:
                        Demo3_HAL.Run();
                        break;
                    case 4:
                        Demo4_StateMachine.Run();
                        break;

                }
            }



        }
    }
}
