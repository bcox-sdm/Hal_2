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

            }
            catch (Exception ex)
            {

            }

            product.Disconnect();
            

        }
    }
}
