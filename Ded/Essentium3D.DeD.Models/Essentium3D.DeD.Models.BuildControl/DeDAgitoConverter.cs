using CommonNet6.Settings;
using Essentium3D.Gnode;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Gcode;

namespace Essentium3D.DeD.Models
{
    public class DeDAgitoConverter : AgitoConverterBase
    {
        public DeDAgitoConverter(List<IToolhead> toolHeads, CncSettingsCommon cncParameters, GnodeFactory gnodeFactory) : base(toolHeads, gnodeFactory)
        {
            _conversionState = new DedConversionState(cncParameters, toolHeads)
            {
                LaserMode = Enumerations.LaserMode.DISABLED
            };
        }

        public override void CreateGCodes()
        {
            base.CreateGCodes();

            // Add machine specific gcodes to dictionary
            var G1 = new Gcode1();
            Codes.Add("G0", G1);
            Codes.Add("G1", G1);
            Codes.Add("G27", new Gcode27());
            Codes.Add("G38", new Gcode38());

            // ------- Create T_codes --------------//
            // Add machine specific tcode to dictionary
            Codes.Add("T0", new TCode0());

            // Add Laser specific m_codes to dictionary
            Codes.Add("M2", new Mcode2());
            Codes.Add("M3", new Mcode3());
            Codes.Add("M4", new Mcode4());
            Codes.Add("M5", new Mcode5());
            Codes.Add("M6", new Mcode6());
            Codes.Add("M7", new Mcode7());
            Codes.Add("M8", new Mcode8());
            Codes.Add("M9", new Mcode9());
            Codes.Add("M10", new Mcode10());
            Codes.Add("M11", new Mcode11());
            Codes.Add("M80", new Mcode80());
            Codes.Add("M81", new Mcode81());
            Codes.Add("M408", new Mcode408());
            Codes.Add("M409", new Mcode409());
        }
    }
}
