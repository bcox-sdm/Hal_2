using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Gcodes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240.GcodeClasses.Gcodes
{
    /// <summary>
    /// Park the nozzle at a predefined XYZ position
    /// </summary>
    class Gcode27 : Gcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            throw new NotImplementedException();
        }


        private void _G27_XY_Move(Gnode.Gnode node, List<AgitoToolhead> toolHeads, List<CNCSegment> result)
        {
            throw new NotImplementedException();
        }

        private void _G27_P0(Gnode.Gnode gnode, List<AgitoToolhead> ths, Axis z, List<CNCSegment> results, ConversionState conversionState)
        {
            throw new NotImplementedException();
        }

        private void _G27_P1(Gnode.Gnode gnode, List<AgitoToolhead> ths, Axis z, List<CNCSegment> results, ConversionState conversionState)
        {
            throw new NotImplementedException();
        }

        private void _G27_P2(Gnode.Gnode gnode, List<AgitoToolhead> ths, Axis z, List<CNCSegment> results, ConversionState conversionState)
        {
            throw new NotImplementedException();
        }

        // TODO: Move to General Gcode Utility folder
        private ParkOptions ParkOptions_Scode(Gnode.Gnode node)
        {
            ParkOptions prkOptions = ParkOptions.G27_M125;      // Default park option
            if (node.Arguments.ContainsKey('S'))                // Select park option from configs based on Scode
            {
                int parkAction = (int)node.Arguments['S'];
                switch (parkAction)
                {
                    case 0:
                        prkOptions = ParkOptions.G27_M125;
                        break;
                    case 1:
                        prkOptions = ParkOptions.Purge;
                        break;
                    case 2:
                        prkOptions = ParkOptions.Door;
                        break;
                    case 3:
                        prkOptions = ParkOptions.Bellows;
                        break;
                }
            }

            return prkOptions;
        }
    }
}
