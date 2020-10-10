using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Properties;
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

        double triggerDist0, triggerDist1;
        public async override void StartABL()
        {
            IsABLActive = true;

            LoadTriggerDist();
            ToolHeads[0].TriggerDistance = triggerDist0;
            ToolHeads[1].TriggerDistance = triggerDist1;

            Logger.WriteLine($"Starting DualHead Homing");
            X1.Enable();
            Y1.Enable();
            Z1.Enable();

            Logger.WriteLine($"Moving Z down:{this.SafeZDistance}");

            ActiveToolHead = 1;
            ZSpeed = 40;
            MoveToPoint(900, 0, 50, true);
            Z1.MoveRelative(Directions.POSITIVE, distance: this.SafeZDistance, speed: this.ZSpeed);

            await Task.Run(() =>
            {
                while (Z1.IsInMotion | X1.IsInMotion | Y1.IsInMotion)
                {
                    Thread.Sleep(500);
                }
            });

            ToolHeads[0].X.SetPositionLimits(-5, 675);
            ToolHeads[1].X.SetPositionLimits(825, 905);

            ActiveToolHead = 0;
            ZSpeed = 25;
            base.StartABL();

            //TODO: Calibration process
        }


        private void LoadTriggerDist()
        {
            triggerDist0 = Settings.Default.TriggerDist0;
            triggerDist1 = Settings.Default.TriggerDist1;
        }

    }

}
