using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Essentium3d.Agito.Segments.Simulators;
using Essentium.Converter;
using Essentium3D.Agito.Domain;

namespace Essentium3d.Agito.Segments
{
    static class GnodeConversionRules
    {
        static void ExampleOfGcodeConversion(string selectedFile)
        {
            List<CNCSegment> SegmentsBuffer = new List<CNCSegment>();

            //  Initialize CNCStatus and Segments as defined here: https://itexico.atlassian.net/wiki/x/9oAJNg

            GnodeConverter GC = new GnodeConverter(); //Similar to a GnodeFactory 
            MotionStatus lastMotion = null; // Similar to CNCStatus but more customized for AMC
            uint i = 0;

            foreach (var line in File.ReadLines(selectedFile))
            {
                i++;
                //We could ignore comments here or inside the Segment Factory
                if ((line.Length == 0 || line[0] == ';'))
                    continue;
                Gnode gnode = GC.ConvertToGnode(line, lastMotion);   //Parse info and update MotionStatus
                //Check that is a valid Gcode Line by checking Code == -1, Temporary patch for unhandled cases. 
                if (gnode.Code != -1)
                {
                    gnode.Line = i;
                    SegmentsBuffer.AddRange(ConvertGnodeToSegment(gnode));   // Could return one or more segments on a list
                    //TODO Add AutoCorner if possible
                    lastMotion = new MotionStatus(gnode.Motion);                     // Remember last motion
                }
            }
        }
        
public static List<CNCSegment> ConvertGnodeToSegment(Gnode gnode)
        {
            /*
             *  Ignore Comments by checking for gnode.Code == 0 and return empty list;
             *  Ignore G90,91 M82,M83 which are already handled on Gnode
             *  Check if gnode.ArgDictionary.Contains('T'), if true:
             *      CNCStatus.ToolId = (int)gnode.ArgDictionary['T']
             *      Update CNCStatus.Toolhead = SingleHead.ToolHead[CNCStatus.ToolId]
             *      //TODO Add Segment Change Head FW routine
             */

            List<CNCSegment> Segments = new List<CNCSegment>();

            switch (gnode.Command)
            {
                case 'G':
                    switch (gnode.Code)
                    {
                        // G0, G1
                        case 0:
                        case 1:
                            /* - ControllerPort assignment should be correct at this point 
                             *
                             * - Check if gnode.IsOnlyEMove, if yes,
                             *      Add Segment as defined in here https://itexico.atlassian.net/wiki/x/TgGqNQ
                             *      return (Exit function)
                             *
                             * - Check if gnode.isMotion
                             *      - Check if gnode.Eratio changed from previous gnode, if yes
                             *              Add Segment as defined in here https://itexico.atlassian.net/wiki/x/-YAJNg
                             *              Update CNCStatus with new ERatio
                             *      - Add Segment as defined in here https://itexico.atlassian.net/wiki/x/AYCCNg
                             * 
                            */
                            break;
                        // G2, G3
                        // G2 [E<pos>] [F<rate>] I<offset> J<offset> R<radius> [X<pos>] [Y<pos>] [Z<pos>]
                        case 2: // G2: CW ARC
                        case 3: // G3: CCW ARC
                            throw new NotImplementedException("Missing to support G2G3 on Gnode"); 
                            break;
                        case 28:
                            throw new NotImplementedException("Missing to implement routine on FW"); //
                            break;
                        case 90:  //Case already handled on gnode;
                        case 91:  //Case already handled on gnode;
                            break;
                        case 92: // G92 - Set current axis position(s)
                            //TODO Set Position Segment
                            break;
                    }
                    break;

                case 'M':
                    switch (gnode.Code)
                    {
                        case 82: 
                        case 83: // Case already handled on gnode
                            break;      

                        case 104: // Set HotEnd temperature M104 [S<temp>],
                            // TODO Set Temp Segment
                            break;

                        case 106: // Set Fan Speed M106 [S<Speed>], Speed 0 - 255;
                            // TODO Set Fan Segment
                            break;

                        case 107: // Turn Fan Off M107
                                //_motion.FanSpeed = 0;
                            break;
                        case 109: // Set HotEnd temperature and wait M109 [S<temp>],  wait for cold too  M109 [R<temp>]
                            if (gnode.ArgsDictionary.ContainsKey('S'))
                            {
                                // TODO Set Temp and Wait for greater than Segment
                            }
                            //_motion.ExtruderTemp = (float)_parser.GetCelsiusVal('S');
                            if (gnode.ArgsDictionary.ContainsKey('R'))
                            {
                                // TODO Set Temp and Wait for inside window Segment
                            }
                            //_motion.ExtruderTemp = (float)_parser.GetCelsiusVal('R');
                            break;

                        case 140:  // Set Bed temperature M140 [S<temp>];
                            throw new NotImplementedException("Missing to implement on FW");
                            break;

                        case 141: // Set Chamber temperature M141 [S<temp>];
                            throw new NotImplementedException("Missing to implement on FW");
                            break;

                        //Linear Advance
                        case 900: //M900();
                            // TODO Set K-value Segment
                            break;

                        default:
                            //             _gnode = new Gnode();
                            break;
                    }
                    break;

                case 'T': //T(gnode.Code); 
                          // Update CNCStatus current Toolhead and current ControllerPort assignment
                          // In future add: Missing to define HAL.Registers 
                          // CNCSegmentTypes.Get_T9_WriteToUserArray(HAL.Registers.toolhead.ArrayType,
                          //    HAL.Registers.toolhead.index, HAL.Registers.toolhead.ArrayAxis);

                    break;
                case 'S': //Special Vendor Commands
                    switch (gnode.Code)
                    {

                        case 0: //AMC Codes
                            throw new NotImplementedException();
                        default:
                            //_parser.ThrowUnknownCommandError();
                            break;
                    }
                    break;
                case '0': // EmptyLine or Comment
                          // _gnode = new Gnode(_parser,_motion);
                    break;
                default: //_parser.ThrowUnknownCommandError(); 
                    break;
            }

            return Segments;
        }
        
        
    }
}
