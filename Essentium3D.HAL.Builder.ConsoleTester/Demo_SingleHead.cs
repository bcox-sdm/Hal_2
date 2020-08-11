using Essentium3D.Agito.Domain;
using Essentium3D.Agito;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Essentium3D.Agito.Domain.Utilities;
using System.Security.Cryptography.X509Certificates;

namespace Essentium3D.HAL.Builder.ConsoleTester
{
    internal class Demo_SingleHead
    {
        public static void Run()
        {
            IProduct product = new SingleHeadHSE();

            try
            {
                product.Connect();
                if (!product.IsConnected)
                    throw new Exception("Communication Failed");
                product.PrepareMachine();
                product.CheckSystem();
                product.HomeAll();
                while (product.IsHoming)
                {
                    Logger.WriteLine("Homing...");
                    Thread.Sleep(200);
                    Logger.ClearLastLine();
                }
                if (!product.IsHomeSuccessful)
                    throw new Exception("Homing Sequence was not successful");
                Logger.WriteLine("Home Done");
                product.SetHomePositions(); //Home and SetOffsets
                product.EnableAll();
                product.DisableAll();

                //Configure and Prepare CNC
                product.SetCNCStepMode(ON_OFF.OFF);
                product.SetFeedRateOverride(100);
                //
                product.FileDirectory = "Gcodes\\";
                product.FileName = "Test02-SingleHead_Square_OnlyXY.gcode";
                product.StartCNC();
                while (product.IsPrinting)
                {
                    Logger.WriteLine($"X Pos:{product.ToolHeads[0].X.Position:00.00} Vel:{product.ToolHeads[0].X.Velocity:00.00}," +
                                    $"  Y Pos:{product.ToolHeads[0].Y.Position:00.00} Vel:{product.ToolHeads[0].Y.Velocity:00.00}");
                    Logger.WriteLine($"Buffer Size: {product.CNCFreeSpace}");
                    Thread.Sleep(100);

                    Logger.ClearLastLine();
                    Logger.ClearLastLine();

                }

                Logger.WriteLine($"X Pos:{product.ToolHeads[0].X.Position:00.00} Vel:{product.ToolHeads[0].X.Velocity:00.00}," +
                                 $"  Y Pos:{product.ToolHeads[0].Y.Position:00.00} Vel:{product.ToolHeads[0].Y.Velocity:00.00}");
                Logger.WriteLine($"Buffer Size: {product.CNCFreeSpace}");

                Logger.WriteLine($"Finished");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            product.Disconnect();
            Console.ReadKey();


        }
    }
}
