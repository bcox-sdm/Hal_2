using Essentium3D.Agito.Domain;
using Essentium3D.DeD.Interfaces;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Settings;
using System.Collections.Generic;

namespace Essentium3D.DeD.Settings
{
    public class ToolheadT0Settings : ToolheadSettingsBase<ToolheadT0Settings>, IToolheadDeDSettings
    {
        public override int Id { get; set; } = 0;

        public string WireContactInputPort { get; set; } = "G";

        public int WireContactInputNum { get; set; } = 9;

        public string EStopPressedInputPort { get; set; } = "G";    // Needs to be assigned

        public int EStopPressedInputNum { get; set; } = 8;          // Needs to be assigned

        public override char TouchSensorPort { get; set; } = 'A';

        public override int TouchSensorInputNum { get; set; } = 8;

        public override Dictionary<ParkOptions, double[]> ParkParameters { get; set; } = GetParkParameters();

        public override double G27_P0_1_Z { get; set; } = 3.0;

        public override int HozzleSafetyInputNum { get; set; } = 5;

        public override int HozzleSafetyCloseOutputNum { get; set; } = 1;

        public override int HozzleSafetyOpenOutputNum { get; set; } = 2;

        public override int[] OffsetRTD { get; set; } = { -43 };

        public override double[] GainRTD { get; set; } = { 1000 };

        public override int HozzleKp { get; set; } = 250;

        public override int HozzleKi { get; set; } = 1000;

        public override int HozzleKd { get; set; } = 4;

        public override int HozzleFFW { get; set; } = 214;

        public override Dictionary<WipeOptions, double[]> WipePositions { get; set; } = GetWipePositions();

        public override Dictionary<WipeOptions, double> WipeFeedrates { get; set; } = GetWipeFeedrates();

        public override Dictionary<WipeOptions, List<double[]>> WipeMovements { get; set; } = GetWipeMovements();

        public override double MappingXStart { get; set; } = 96;

        public override double MaxExtruderErrorMMDefault { get; set; } = 130;

        public override double MaxExtruderErrorMMPrinting { get; set; } = 130;

        public override int Hozzle_CTE_Num { get; set; } = 1;

        public override int Hozzle_CTE_Den { get; set; } = 2;

        public override double ToolOffset { get; set; } = 0.313;

        public override double TriggerDistance { get; set; } = .3;

        public override double[] CalibrationStartPoints { get; set; } = { 145.55, 369.45, 8.00 };// { 152.25, 372.25, 4.65 }; Commented out only for Alpha machine, I think these are right for betas.

        private static Dictionary<WipeOptions, List<double[]>> GetWipeMovements()
        {
            return new Dictionary<WipeOptions, List<double[]>>()
            {
                [WipeOptions.Blade] = new List<double[]> { new double[] { 43, 0 }, new double[] { 43, -30 } },
                [WipeOptions.Brush] = new List<double[]> { new double[] { 43, 0 }, new double[] { 43, -30 } },
                [WipeOptions.Both] = new List<double[]> { new double[] { 43, 0 }, new double[] { 43, -30 } }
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
                [WipeOptions.Blade] = new double[] { 215, 383 },
                [WipeOptions.Brush] = new double[] { 215, 383 },
                [WipeOptions.Both] = new double[] { 215, 383 }
            };
        }

        private static Dictionary<ParkOptions, double[]> GetParkParameters()
        {
            return new Dictionary<ParkOptions, double[]>()
            {
                [ParkOptions.G27_M125] = new double[] { 215, 370, 0, 5, 200, 30, 30 },
                [ParkOptions.Purge] = new double[] { 215, 380, 0, 5, 60, 50, 30 },
                [ParkOptions.Door] = new double[] { 250, 250, 250, 5, 60, 50, 30 },
                [ParkOptions.Bellows] = new double[] { 250, 250, 250, 0, 60, 30, 30 }
            };
        }
    }
}
