using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System;
using System.Threading;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Products.HSE_Components;

namespace Essentium3D.HAL.Builder.ConsoleTester
{
    internal class Demo_CNCLongFile
    {
        public static void Run()
        {
            IProduct product = new DualHeadHSE();

            try
            {
                product.Connect();
                if (!product.IsConnected)
                    throw new Exception("Communication Failed");
                product.StopRefreshData();
                //product.StartRefreshData(500);
                product.PrepareMachine();
                product.CheckSystem();

                //product.StartABL();
                product.ToolHeads[0].Z.SetPosition(0);

                //Configure and Prepare CNC
                product.SetCNCStepMode(ON_OFF.OFF);
                product.SetFeedRateOverride(100);

                product.FileDirectory = "Gcodes\\";
                product.FileName = "Test11-Square_LargeFile.gcode";
                product.StartCNC();
                bool noMoreCommands = false;
                while (product.IsPrinting)
                {
                    if (!product.FillBuffer() && !noMoreCommands)
                    {
                        noMoreCommands = true;
                        Logger.WriteLine("No More Commands to Send");
                    }
                    //Logger.WriteLine($"{product.ReportExtruderRegisters()}");
                    Logger.WriteLine($" X0 Pos:{product.ToolHeads[0].X.Position:00.00} Vel:{product.ToolHeads[0].X.Velocity:00.00}," +
                                    $"  Y0 Pos:{product.ToolHeads[0].Y.Position:00.00} Vel:{product.ToolHeads[0].Y.Velocity:00.00}" +
                                    $"  Z0 Pos:{product.ToolHeads[0].Z.Position:00.00} Vel:{product.ToolHeads[0].Z.Velocity:00.00}" +
                                    $"  H0 Temp:{product.GetHeaterTemp(0)}");
                    Logger.WriteLine($"Print Progress: {product.ReportPrintProgress()}");
                    Thread.Sleep(500);
                    Logger.ClearLastLine();
                    Logger.ClearLastLine();
                }

                product.DisableHeater();
                Logger.WriteLine($"X Pos:{product.ToolHeads[0].X.Position:00.00} Vel:{product.ToolHeads[0].X.Velocity:00.00}," +
                                 $"  Y Pos:{product.ToolHeads[0].Y.Position:00.00} Vel:{product.ToolHeads[0].Y.Velocity:00.00}" +
                                 $"  Z Pos:{product.ToolHeads[0].Z.Position:00.00} Vel:{product.ToolHeads[0].Z.Velocity:00.00}");

                Logger.WriteLine(product.ReportAxisError());

                Logger.WriteLine($"Finished");


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            if (product.IsConnected)
            {
                product.Disconnect();
            }
            Console.ReadKey();


        }
    }
}
