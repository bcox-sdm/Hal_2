using Essentium.Control;
using System;
using System.Numerics;

namespace Essentium.Debugger
{
    class Program
    {
        static void Main(string[] args)
        {
            // arrange
            HSE_Master master = new HSE_Master(AAControllerType.Ci_Master, 101);
            HSE_Slave slave = new HSE_Slave(AAControllerType.Ci_Master, 102);
            float shim = 0.35f;
            Vector2 p1 = new Vector2(50000, 50000);
            Vector2 p2 = new Vector2(200000, 300000);
            Vector2 p3 = new Vector2(300000, 50000);
            Vector2 home = new Vector2(0, 0); //Values come from solidworks
            float safeDistance = 20;
            BedLeveler bedLeveler = new BedLeveler(shim, p1, p2, p3, home, safeDistance, master, slave);

           

            bedLeveler.P1_Z = 1000;
            bedLeveler.P2_Z = -1000;
            bedLeveler.P3_Z = 2000;
            bedLeveler.Shim = 350f;

            bedLeveler.CalculateBedLevel();

            Console.WriteLine($"{bedLeveler.Z1_Offset},{bedLeveler.Z2_Offset},{bedLeveler.Z3_Offset}");
            Console.ReadKey();

        }
    }
}
