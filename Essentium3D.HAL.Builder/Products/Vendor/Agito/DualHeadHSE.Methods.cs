using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class DualHeadHSE : SingleHeadHSE
    {

        public override void StartABL()
        {

            Logger.WriteLine($"Starting DualHead Homing");
            X1.Enable();
            Y1.Enable();
            Z1.Enable();

            Logger.WriteLine($"Moving Z down:{this.SafeZDistance}");
            Z1.MoveRelative(Directions.POSITIVE, distance: this.SafeZDistance, speed: this.ZSpeed);

            while (Z1.IsInMotion)
            {
                Logger.WriteLine($"Z Pos:{Z1.Position:00.00} Vel:{Z1.Velocity:00.00}");
                Thread.Sleep(500);
                Logger.ClearLastLine();
            }


            X1.Home();
            Y1.Home();
            Logger.WriteLine($"Moving T1 to home");
            while (X0.IsHomeInProgress || Y0.IsHomeInProgress)
            {
                Logger.WriteLine($"X Pos:{X0.Position:00.00} Vel:{X0.Velocity:00.00}, Y Pos:{Y0.Position:00.00} Vel:{Y0.Velocity:00.00}");
                Thread.Sleep(500);
                Logger.ClearLastLine();
            }

            base.StartABL();

            //TODO: Calibration process
        }

    }

}
