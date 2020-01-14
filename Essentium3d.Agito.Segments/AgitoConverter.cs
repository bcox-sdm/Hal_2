using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3d.Agito.Segments.Simulators;

namespace Essentium3d.Agito.Segments
{
    static class AgitoConverter
    {

        /*
        public static List<CNCSegment> ConvertGnodeToSegment(Gnode gnode)
        {
            List<CNCSegment> Segments = new List<CNCSegment>();
            CNCStatus CNC = CNCStatus.Instance;  //Not sure if this is how to use a singleton???

            switch (gnode.Command)
            {
                case 'G':
                    switch (gnode.Code)
                    {
                        // G0, G1
                        case 0:
                        case 1:
                            break;
                        // G2, G3
                        // G2 [E<pos>] [F<rate>] I<offset> J<offset> R<radius> [X<pos>] [Y<pos>] [Z<pos>]
                        case 2: // G2: CW ARC
                        case 3: // G3: CCW ARC
                            break;

                        case 28: 
                        case 90: 
                            break;

                        case 91: // G91  Change all to relative
                            break;

                        case 92: // G92 - Set current axis position(s)
                           
                            break;
                    }
                    break;

                case 'M':
                    switch (gnode.Code)
                    {
                        case 82: //M82();
                            //axisRelativeModes[3] = false;
                            //_motion.ErelativeMode = false;
                            break;      // M82: Set E axis normal mode (same as other axes)

                        case 83: //M83();
                            //axisRelativeModes[3] = true;
                            //_motion.ErelativeMode = true;
                            break;      // M83: Set E axis relative mode

                        case 104: // Set HotEnd temperature M104 [S<temp>],
                            //_motion.ExtruderTemp = (float)_parser.GetCelsiusVal('S');
                            break;   // M104: Set hot end temperature    // M109: Wait for hotend temperature to reach target

                        case 106: // Set Fan Speed M106 [S<Speed>], Speed 0 - 255;
                            //_motion.FanSpeed = (short)_parser.GetLinearVal('S');
                            break;  // M106: Fan On

                        case 107: // Turn Fan Off M107
                                //_motion.FanSpeed = 0;
                            break;
                        case 109: // Set HotEnd temperature and wait M109 [S<temp>],  wait for cold too  M109 [R<temp>]
                            if (gnode.ArgsDictionary.ContainsKey('S'))
                            { }
                            //_motion.ExtruderTemp = (float)_parser.GetCelsiusVal('S');
                            if (gnode.ArgsDictionary.ContainsKey('R'))
                            { }
                                    //_motion.ExtruderTemp = (float)_parser.GetCelsiusVal('R');
                            break;

                        case 140:  // Set Bed temperature M140 [S<temp>];
                            //_motion.BedTemp = (float)_parser.GetCelsiusVal('S');
                            //               _gnode = new Gnode(_parser, _motion);
                            break;   // M104: Set hot end temperature    // M109: Wait for hotend temperature to reach target

                        case 141: // Set Chamber temperature M141 [S<temp>];
                            //_motion.ChamberTemp = (float)_parser.GetCelsiusVal('S');
                            //              _gnode = new Gnode(_parser, _motion);
                            break;

                        //Linear Advance
                        case 900: //M900();
                            //_motion.KValue = (float)_parser.GetdoubleVal('K');
                            //              _gnode = new Gnode(_parser, _motion);
                            break;

                        default:
                            //             _gnode = new Gnode();
                            break;
                    }
                    break;

                case 'T': //T(_parser.codeNum); 
                    //_motion.ActiveTool = _parser.CodeNum;
                    break;
                case 'S': //Special Vendor Commands
                    switch (gnode.Code)
                    {

                        case 0: //AMC Codes
                            switch (gnode.SubCode)
                            {
                                case 0: //"TRANSMODE"
                                    //_motion.Transmode.ModeType = (short)_parser.GetIntVal('S');
                                    break;
                                case 1: //"TRANSPARAM"
                                    //_motion.Transmode.TransParam = (float)_parser.GetdoubleVal('S');
                                    break;
                                case 2: //"TRANSACCEL"
                                    //_motion.Transmode.TransAccel = (float)_parser.GetdoubleVal('S');
                                    break;
                                case 3: //"ACCEL"
                                    //_motion.CNC_XY_accel = (short)_parser.GetdoubleVal('S');
                                    break;
                                case 4: //"DECEL"
                                    //_motion.CNC_XY_decel = (short)_parser.GetdoubleVal('S');
                                    break;
                                case 5: //"JERK"
                                    //_motion.CNC_XY_jerk = (Int32)_parser.GetdoubleVal('S');
                                    break;
                                default:
                                    //_parser.ThrowUnknownCommandError();
                                    break;
                            }
                            break;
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
        */
        
    }
}
