using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class ToolHeadParametersType
    {
        public int Id { get; set; }
        public double Offset_X { get; set; }
        public double Offset_Y { get; set; }
        public double Offset_Z { get; set; }
        public double Offset_H { get; set; }
        public double Park_X { get; set; }
        public double Park_Y { get; set; }
        public double Park_Z { get; set; }
        public double Park_E { get; set; }
        public char TouchSensorPort { get; set; }
        public int TouchSensorInputNum { get; set; }
        public int HozzleSafetyInputNum { get; set; }
        public int HozzleSafetyOutputNum { get; set; }
        public int HozzleSafetyOpenOutputNum { get; set; }
        public int OffsetRTD_101 { get; set; }
        public double GainRTD_101 { get; set; }
        public int OffsetRTD_103 { get; set; }
        public double GainRTD_103 { get; set; }
        public int HozzleKp {get; set; }
        public int HozzleKi { get; set; }
        public int HozzleKd { get; set; }
        public int HozzleFFW { get; set; }
        public double[] WipePosition { get; set; }
        public double WipeFeedrate { get; set; }
        public List<double[]> WipeMoves { get; set; }
        public double MappingXStart { get; set; }

    }
}
