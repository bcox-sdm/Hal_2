using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Settings;
using Essentium3D.Hse240.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Settings
{
    public class ToolheadT1Settings : ToolheadSettingsBase<ToolheadT1Settings>, IToolhead240Settings
    {
        public override int Id { get; set; } = 1;

        public override char TouchSensorPort { get; set; } = 'G';

        public override int TouchSensorInputNum { get; set; } = 2;

        public override Dictionary<ParkOptions, double[]> ParkParameters { get; set; } = GetParkParameters();

        public override double G27_P0_1_Z { get; set; } = 8.0;

        public override int HozzleSafetyInputNum { get; set; } = 5;

        public override int HozzleSafetyCloseOutputNum { get; set; } = 1;

        public override int HozzleSafetyOpenOutputNum { get; set; } = 2;

        public override int[] OffsetRTD { get; set; } = { -100 };

        public override double[] GainRTD { get; set; } = { 61.0 };

        public override int HozzleKp { get; set; } = 250;

        public override int HozzleKi { get; set; } = 1000;

        public override int HozzleKd { get; set; } = 4;

        public override int HozzleFFW { get; set; } = 214;

        public override Dictionary<WipeOptions, double[]> WipePositions { get; set; } = GetWipePositions();

        public override Dictionary<WipeOptions, double> WipeFeedrates { get; set; } = GetWipeFeedrates();

        public override Dictionary<WipeOptions, List<double[]>> WipeMovements { get; set; } = GetWipeMovements();

        public override double MappingXStart { get; set; } = 28;

        public override double MaxExtruderErrorMMDefault { get; set; } = 130;

        public override double MaxExtruderErrorMMPrinting { get; set; } = 130;

        public override int Hozzle_CTE_Num { get; set; } = 5;

        public override int Hozzle_CTE_Den { get; set; } = 10000;

        public override double ToolOffset { get; set; } = 0.313;

        public override double TriggerDistance { get; set; } = .3;

        public virtual double LoadToruqeThreshold { get; set; } = .3;

        /// <summary>
        /// Starting point per toolhead defined in X,Y,Z coordiantes
        /// </summary>
        public override double[] CalibrationStartPoints { get; set; } = { 95.0, 366.5, 8.8 };//{ 99.75, 372.2, 4.7 }; Commented out only for Alpha machine, I think these are right for betas.

        private static Dictionary<WipeOptions, List<double[]>> GetWipeMovements()
        {
            return new Dictionary<WipeOptions, List<double[]>>()
            {
                [WipeOptions.Blade] = new List<double[]> {
                    new double[] { 0, 5 }, new double[] { 0, -5 }, new double[] { 20, -5 }, new double[] { 20, 5 } },
                [WipeOptions.Brush] = new List<double[]> {
                    new double[] { 10, 0 }, new double[] { -10, 0 }, new double[] { 10, 0 }, new double[] { -10, 0 }, new double[] { 10, 0 }, new double[] { -10, 0 }  },
                [WipeOptions.Both] = new List<double[]> {
                    new double[] { 0, 5 }, new double[] { 0, -5 }, new double[] { 20, -5 }, new double[] { 20, 5 },
                    new double[] { 68, 13 }, new double[] { 48, 13 }, new double[] { 68, 13 }, new double[] { 48, 13 }, new double[] { 68, 13 }, new double[] { 48, 13 }  },

            };
        }

        private static Dictionary<WipeOptions, double> GetWipeFeedrates()
        {
            return new Dictionary<WipeOptions, double>()
            {
                [WipeOptions.Blade] = 100,
                [WipeOptions.Brush] = 100,
                [WipeOptions.Both] = 100
            };
        }

        private static Dictionary<WipeOptions, double[]> GetWipePositions()
        {
            return new Dictionary<WipeOptions, double[]>()
            {
                [WipeOptions.Blade] = new double[] { 250, 368 },
                [WipeOptions.Brush] = new double[] { 307, 380 },
                [WipeOptions.Both] = new double[] { 250, 368 },
            };
        }

        private static Dictionary<ParkOptions, double[]> GetParkParameters()
        {
            return new Dictionary<ParkOptions, double[]>()
            {
                [ParkOptions.G27_M125] = new double[] { 282, 370, 0, 5, 500, 30, 30 },
                [ParkOptions.Purge] = new double[] { 282, 370, 0, 5, 500, 50, 30 },
                [ParkOptions.Door] = new double[] { 250, 250, 250, 5, 500, 50, 30 },
                [ParkOptions.Bellows] = new double[] { 250, 250, 250, 0, 500, 30, 30 }
            };
        }
    }
}
