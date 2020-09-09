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

        public async override void StartABL(ManualResetEvent mre)
        {

            Logger.WriteLine($"Starting DualHead Homing");
            X1.Enable();
            Y1.Enable();
            Z1.Enable();

            Logger.WriteLine($"Moving Z down:{this.SafeZDistance}");
            Z1.MoveRelative(Directions.POSITIVE, distance: this.SafeZDistance, speed: this.ZSpeed);

            await Task.Run(() =>
            {
                while (Z1.IsInMotion)
                {
                    Thread.Sleep(500);
                }
            });

            X1.Home();
            Y1.Home();
            Logger.WriteLine($"Moving T1 to home");

            await Task.Run(() =>
            {
                while (X1.IsHomeInProgress || Y1.IsHomeInProgress)
                {
                    Thread.Sleep(500);
                }
            });

            ToolHeads[0].X.SetPositionLimits(-5, 675);
            ToolHeads[1].X.SetPositionLimits(825, 905);

            base.StartABL(mre);

            //TODO: Calibration process
        }

    }

}
