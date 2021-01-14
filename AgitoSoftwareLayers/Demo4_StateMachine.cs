using System;
using Essentium3D.Agito.StateMachine;
using Essentium3D.Agito.StateMachine.Process;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.StateMachine.States;

namespace AgitoSoftwareLayers
{
    public static class Demo4_StateMachine
    {

        public static void Run()
        {

            PrintProcess process = new PrintProcess(new SingleHeadHSE());
            //Console.WriteLine(process.UmlGraph);
            Console.ReadKey();
            try
            {
                process.Connect();
                Console.ReadKey();
                process.Home();
                Console.ReadKey();
                process.SetJogVelocity(100);
                process.SetJogDistance(100);
                process.Jog(HSE_AxisID.X0, JogType.DISTANCE, Directions.POSITIVE);
                Console.ReadKey();
            }
            finally
            {
                Console.WriteLine("Finalizing Console Tester... ");
                if (!process.IsInState(MainState.OFF))
                    process.TurnOff();
            }
            Console.ReadKey();
        }
    }
}
