using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System;
using System.Threading;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Products.HSE_Components;

namespace Essentium3D.HAL.Builder.ConsoleTester
{
    internal class Demo_DualHead
    {
        public static void Run()
        {
            IProduct product = new DualHeadHSE();

            try
            {
                product.Connect();
                if (!product.IsConnected)
                    throw new Exception("Communication Failed");
                product.StartRefreshData(500);
                product.PrepareMachine();
                product.CheckSystem();
                product.HomeAll();
                Logger.WriteLine("Homing...");
                while (product.IsHoming)
                    Thread.Sleep(500);
                if (!product.IsHomeSuccessful)
                    throw new Exception($"Homing Sequence was not successful!\n {product.ReportHomeError()}");
                Logger.WriteLine("Home Done");
                product.SetHomePositions(); //Home and SetOffsets
                product.EnableAll();


                //product.StartABL();
                product.ToolHeads[0].Z.SetPosition(100);

                product.ZSpeed = 25;
                product.XYSpeed = 100;
                product.MoveToPoint(0, 0, 50);

                while (product.IsMoving)
                {
                    if (!product.IsSynchronized)
                        throw new Exception("Lost Z Axes Synchronization");
                    if (product.CheckAxesErrors())
                        throw new Exception(product.ReportAxisError());

                    Logger.WriteLine($" X Pos:{product.ToolHeads[0].X.Position:00.00} Vel:{product.ToolHeads[0].X.Velocity:00.00}," +
                                    $"  Y Pos:{product.ToolHeads[0].Y.Position:00.00} Vel:{product.ToolHeads[0].Y.Velocity:00.00}" +
                                    $"  Z Pos:{product.ToolHeads[0].Z.Position:00.00} Vel:{product.ToolHeads[0].Z.Velocity:00.00}");
                    Thread.Sleep(500);
                    Logger.ClearLastLine();
                }
                Logger.WriteLine($"Z Pos:{product.ToolHeads[0].Z.Position:00.00} Vel:{product.ToolHeads[0].Z.Velocity:00.00}");

                //

                //Configure and Prepare CNC
                product.SetCNCStepMode(ON_OFF.OFF);
                product.SetFeedRateOverride(100);
                product.ActiveToolHead = 0;
                product.EnableHeater();
                product.SetHeaterTemp(220);
                product.ActiveToolHead = 1;
                product.EnableHeater();
                product.SetHeaterTemp(220);
                product.FileDirectory = "Gcodes\\";
                product.FileName = "Test10-Square_NoHOffset_ToolChangeScript.gcode";
                product.ToolHeads[0].X.SetPositionLimits(-5, 750);
                product.ToolHeads[1].X.SetPositionLimits(150, 905);
                product.StartCNC();
                while (product.IsPrinting)
                {
                    Logger.WriteLine($" X0 Pos:{product.ToolHeads[0].X.Position:00.00} Vel:{product.ToolHeads[0].X.Velocity:00.00}," +
                                    $"  Y0 Pos:{product.ToolHeads[0].Y.Position:00.00} Vel:{product.ToolHeads[0].Y.Velocity:00.00}" +
                                    $"  Z0 Pos:{product.ToolHeads[0].Z.Position:00.00} Vel:{product.ToolHeads[0].Z.Velocity:00.00}" +
                                    $"  H0 Temp:{product.GetHeaterTemp(0)}");
                    Logger.WriteLine($" X1 Pos:{product.ToolHeads[1].X.Position:00.00} Vel:{product.ToolHeads[1].X.Velocity:00.00}," +
                                    $"  Y1 Pos:{product.ToolHeads[1].Y.Position:00.00} Vel:{product.ToolHeads[1].Y.Velocity:00.00}" +
                                    $"  H1 Temp:{product.GetHeaterTemp(1)}");
                    Logger.WriteLine($"Print Progress: {product.ReportPrintProgress()}, CNCSpeed: {product.Feedrate}");
                    Thread.Sleep(500);
                    Logger.ClearLastLine();
                    Logger.ClearLastLine();
                    Logger.ClearLastLine();

                }

                product.ActiveToolHead = 0;
                product.DisableHeater();
                product.ActiveToolHead = 1;
                product.DisableHeater();

                Logger.WriteLine($" X0 Pos:{product.ToolHeads[0].X.Position:00.00} Vel:{product.ToolHeads[0].X.Velocity:00.00}," +
                                $"  Y0 Pos:{product.ToolHeads[0].Y.Position:00.00} Vel:{product.ToolHeads[0].Y.Velocity:00.00}" +
                                $"  Z0 Pos:{product.ToolHeads[0].Z.Position:00.00} Vel:{product.ToolHeads[0].Z.Velocity:00.00}" +
                                $"  H0 Temp:{product.GetHeaterTemp(0)}");
                Logger.WriteLine($" X1 Pos:{product.ToolHeads[1].X.Position:00.00} Vel:{product.ToolHeads[1].X.Velocity:00.00}," +
                                $"  Y1 Pos:{product.ToolHeads[1].Y.Position:00.00} Vel:{product.ToolHeads[1].Y.Velocity:00.00}" +
                                $"  H1 Temp:{product.GetHeaterTemp(1)}");

                Logger.WriteLine(product.ReportAxisError());

                Logger.WriteLine($"Finished");

                product.StopRefreshData();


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
