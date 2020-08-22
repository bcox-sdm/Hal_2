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
using Essentium3D.HAL.Builder.Products.HSE_Components;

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




                product.StartABL();

                product.ZSpeed = 5;
                product.XYSpeed = 100;
                product.MoveToPoint(0, 0, 50);
                
                while(product.IsMoving)
                {
                    if (!product.IsSynchronized)
                        throw new Exception("Lost Z Axes Synchronization");
                    if(product.CheckAxesErrors())
                        throw new Exception(product.ReportAxisError());

                    Logger.WriteLine($"X Pos:{product.ToolHeads[0].X.Position:00.00} Vel:{product.ToolHeads[0].X.Velocity:00.00}," +
                                    $"  Y Pos:{product.ToolHeads[0].Y.Position:00.00} Vel:{product.ToolHeads[0].Y.Velocity:00.00}" +
                                    $"  Z Pos:{product.ToolHeads[0].Z.Position:00.00} Vel:{product.ToolHeads[0].Z.Velocity:00.00}");
                    Thread.Sleep(500);
                    Logger.ClearLastLine();
                }
                Logger.WriteLine($"Z Pos:{product.ToolHeads[0].Z.Position:00.00} Vel:{product.ToolHeads[0].Z.Velocity:00.00}");

                //product.ToolHeads[0].Z.SetPosition(40);

                //Configure and Prepare CNC
                product.SetCNCStepMode(ON_OFF.OFF);
                product.SetFeedRateOverride(100);

                product.EnableHeater(HSE_HeaterID.H0);
                product.SetHeaterTemp(220, HSE_HeaterID.H0);
                product.FileDirectory = "Gcodes\\";
                product.FileName = "Test06 -SingleHead_Square_RealPrint.gcode";
                product.StartCNC();
                while (product.IsPrinting)
                {
                    //Logger.WriteLine($"{product.ReportExtruderRegisters()}");
                    Logger.WriteLine($"X Pos:{product.ToolHeads[0].X.Position:00.00} Vel:{product.ToolHeads[0].X.Velocity:00.00}," +
                                    $"  Y Pos:{product.ToolHeads[0].Y.Position:00.00} Vel:{product.ToolHeads[0].Y.Velocity:00.00}" +
                                    $"  Z Pos:{product.ToolHeads[0].Z.Position:00.00} Vel:{product.ToolHeads[0].Z.Velocity:00.00}" +
                                    $"  H Temp:{product.GetHeaterTemp(HSE_HeaterID.H0)}");
                    Logger.WriteLine($"Print Progress: {product.ReportPrintProgress()}");
                    Thread.Sleep(500);
                    Logger.ClearLastLine();
                    Logger.ClearLastLine();


                }

                product.DisableHeater(HSE_HeaterID.H0);
                Logger.WriteLine($"X Pos:{product.ToolHeads[0].X.Position:00.00} Vel:{product.ToolHeads[0].X.Velocity:00.00}," +
                                 $"  Y Pos:{product.ToolHeads[0].Y.Position:00.00} Vel:{product.ToolHeads[0].Y.Velocity:00.00}" +
                                 $"  Z Pos:{product.ToolHeads[0].Z.Position:00.00} Vel:{product.ToolHeads[0].Z.Velocity:00.00}");

                Logger.WriteLine(product.ReportAxisError());

                Logger.WriteLine($"Finished");

                product.StopRefreshData();
                

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            if(product.IsConnected)
            {
                product.Disconnect();
            }
            Console.ReadKey();


        }
    }
}
