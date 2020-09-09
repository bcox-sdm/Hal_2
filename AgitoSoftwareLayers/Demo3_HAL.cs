using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AgitoSoftwareLayers
{
    public static class Demo3_HAL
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
                Logger.WriteLine("Homing...");
                while (product.IsHoming)
                    Thread.Sleep(500);
                if (!product.IsHomeSuccessful)
                    throw new Exception($"Homing Sequence was not successful!\n {product.ReportHomeError()}");
                Logger.WriteLine("Home Done");
                product.SetHomePositions(); //Home and SetOffsets
                //product.StartABL();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                if (product.IsConnected)
                    product.Disconnect();
            }
        }
    }
}
