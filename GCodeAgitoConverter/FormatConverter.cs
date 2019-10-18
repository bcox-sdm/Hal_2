using System;
using System.Collections.Generic;
namespace Essentium.Converter
{
    public class FormatConverter : Object
    {
        #region Fields
        public int target_extruder;
        public bool[] axisRelativeModes = { false, false, false, false };
        //Not sure of the use of this

        private Gnode _gnode;
        private List<CNCASegment> _segmentList;
        private int[] _involvedAxesList;
        private int _type;
        private int _autoCornerType;
        private readonly int _CNCMaxSpeed = 800000;

        private GcodeParser _parser;
        private MotionStatus _motion;
        #endregion

        #region Constructor
        public FormatConverter()
        {
            _motion = new MotionStatus();
            _motion.ZsafeHoming = 20000;
            _parser = new GcodeParser();
        }
        #endregion

        #region Methods
        private void _GetDestinationFromCommand()
        {

            for (int i = Constants.X_AXIS; i <= Constants.E_AXIS; i++)
            {
                if (_parser.SeenVal(Constants.axisCodes[i]))
                {
                    float v = _parser.GetValueAxisUnits((AxisEnum)i);
                    _motion.destination[i] = axisRelativeModes[i] ? _motion.currentPosition[i] + v * Constants.CountsPerMM[i] : v * Constants.CountsPerMM[i];
                }
                else
                    _motion.destination[i] = _motion.currentPosition[i];
            }
            if (_parser.GetLinearVal('F') > 0.0)
                _motion.feedrate = MMM_TO_UMS(_parser.GetValueFeedrate());

        }



        public List<CNCASegment> ConvertGnodesToSegments(List<Gnode> Gnodes, Constants.Corner corner)
        {
            _segmentList.Clear();
            Gnode currentGnode;
            Gnode prevGnode = new Gnode();
            Gnode.GnodeFlags gnodeFlags = new Gnode.GnodeFlags();
            //bool isFirstPrintMotion =  true;
            float prevExtrusionRatio = 0;

            //TODO Add configuration segments;
            // Extrusion Synchronization available
            _segmentList.Add(CNCASegment.GetConfigVectorParametersSegment());
            if (corner.Type != 0)
            {
                _segmentList.Add(CNCASegment.GetConfigAutoCornerSegment(corner));  //Missing
                _segmentList.Add(CNCASegment.GetConfigMaxAxesAccelSegment());
            }
            _segmentList.Add(CNCASegment.GetConfigESyncSegment());
            //Write body of CNC
            for (int i = 0; i <= Gnodes.Count; i++)
            {
                currentGnode = Gnodes[i];
                gnodeFlags = i > 0 ? Gnode.GetGnodeFlags(currentGnode, prevGnode): Gnode.GetSingleGnodeFlags(currentGnode);
                switch(currentGnode.command)
                {
                    case 'G':
                        switch(currentGnode.code)
                        {
                            //G0-1
                            case 0:
                            case 1:
                                if (gnodeFlags.isPrintMove)
                                {
                                    if (prevExtrusionRatio != gnodeFlags.ExtrusionRatio)
                                    {
                                        _segmentList.Add(CNCASegment.GetUpdateESyncSegment(gnodeFlags.ExtrusionRatio));
                                        prevExtrusionRatio = gnodeFlags.ExtrusionRatio;
                                    }

                                }
                                else
                                    prevExtrusionRatio = 0;
                                CNCASegment segment = CNCASegment.GetTypeAndParams(1, currentGnode);
                                bool stoppingSegmentAhead = false;

                                for(int j = i+1; j<= Gnodes.Count; j++)
                                {
                                    Gnode nextGnode = Gnodes[j];
                                    Gnode.GnodeFlags nextGnodeFlags = Gnode.GetSingleGnodeFlags(nextGnode);
                                    if (nextGnodeFlags.isPrintMove || nextGnodeFlags.isNonPrintMove)
                                        break;
                                    if (nextGnodeFlags.isOnlyEMove || nextGnodeFlags.isOnlyZMove)
                                        stoppingSegmentAhead = true;
                                    switch ($"{currentGnode.command}{currentGnode.code}") { case "G28": case "G92": case "M109": case "M900": stoppingSegmentAhead = true; break; }
                                    if (stoppingSegmentAhead)
                                        break;
                                }
                                // Add 
                                segment.AddParameter(stoppingSegmentAhead || corner.Type == 0 ? 0 : currentGnode.Feedrate);
                                // isOnlyEmove
                                if (gnodeFlags.isOnlyEMove )
                                {
                                    segment = CNCASegment.GetOnlyESegment(currentGnode, prevGnode);
                                }
                                // Add Segment to List
                                _segmentList.Add(segment);
                                // Check it need to add autocorner 
                                if (corner.Type > 0 && !stoppingSegmentAhead)
                                    _segmentList.Add(CNCASegment.GetAutoCornerSegment());
                                break;

                            case 92:
                                _segmentList.AddRange(CNCASegment.GetG92Segment(currentGnode));
                                break;


                        }
                        break;

                    case 'M':
                        switch (currentGnode.code)
                        {
                            case 104:
                            case 109:
                                _segmentList.Add(CNCASegment.GetSetTempSegment(currentGnode));
                                break;
                            case 900:
                                _segmentList.Add(CNCASegment.GetSetParameterSegment(currentGnode));
                                break;
                        }
                        break;

                }
                prevGnode = currentGnode;
                
            }
            return _segmentList;
        }


        #endregion

        #region MAPPING_GCODES

        public Gnode ConvertToGnodesFromString(string GcodeLine)
        {
            _parser.Parse(GcodeLine);
            switch (_parser.CommandLetter)
            {
                case 'G':
                    switch (_parser.CodeNum)
                    {

                        // G0, G1
                        case 0:
                            if (_parser.SeenVal('T'))
                                _motion.activeTool = _parser.GetIntVal('T');
                            _GetDestinationFromCommand();
                            _gnode = new Gnode(_parser.CommandLetter, _parser.CodeNum, _motion.destination, _CNCMaxSpeed, T_val: _motion.activeTool, _parser.argsDictionary);
                            break;
                        case 1:
                            if (_parser.SeenVal('T'))
                                _motion.activeTool = _parser.GetIntVal('T');
                            _GetDestinationFromCommand();
                            _gnode = new Gnode(_parser.CommandLetter, _parser.CodeNum, _motion.destination, (int)_motion.feedrate, T_val: _motion.activeTool, _parser.argsDictionary);
                            break;
                        // G2, G3
                        // G2 [E<pos>] [F<rate>] I<offset> J<offset> R<radius> [X<pos>] [Y<pos>] [Z<pos>]
                        case 2: // G2: CW ARC
                        case 3: // G3: CCW ARC
                            if (_parser.SeenVal('T'))
                                _motion.activeTool = _parser.GetIntVal('T');
                            _GetDestinationFromCommand();
#if ENABLE_G2_3
                            _gnode = new Gnode(_parser.CommandLetter, _parser.CodeNum, _motion.destination, (int)_motion.feedrate, T_val: _motion.activeTool, _parser.argsDictionary);
#else
                            _gnode = new Gnode();
#endif
                            break;

                        case 28: // G28: Home all axes, one at a time
                            if (!_parser.SeenAxis())
                            { _motion.destination[0] = 0; _motion.destination[1] = 0; _motion.destination[2] = _motion.ZsafeHoming; _motion.destination[4] = 0; }
                            else
                                for (int i = Constants.X_AXIS; i <= Constants.E_AXIS; i++)
                                    _motion.destination[i] = _parser.Seen(Constants.axisCodes[i]) ? (_parser.HasValue ? _parser.Value : 0) : _motion.currentPosition[i];
#if ENABLE_G2_3
                            _gnode = new Gnode(_parser.CommandLetter, _parser.CodeNum, _motion.destination, (int)_motion.feedrate, T_val: _motion.activeTool, _parser.argsDictionary);
#else
                            _gnode = new Gnode();
#endif
                            break;

                        case 90: // G90
                            if (_parser.SeenVal('T'))
                                _motion.activeTool = _parser.GetIntVal('T');
                            for (int i = 0; i < axisRelativeModes.Length; i++)
                                axisRelativeModes[i] = false;
                            _motion.XYZrelativeMode = false;
                            _motion.ErelativeMode = false;
                            _gnode = new Gnode();
                            break;

                        case 91: // G91
                            if (_parser.SeenVal('T'))
                                _motion.activeTool = _parser.GetIntVal('T');
                            for(int i = 0; i < axisRelativeModes.Length; i++)
                                axisRelativeModes[i] = true;
                            _motion.XYZrelativeMode = true;
                            _motion.ErelativeMode = true;
                            _gnode = new Gnode();
                            break;

                        case 92: // G92 - Set current axis position(s)
                            if (_parser.SeenVal('T'))
                                _motion.activeTool = _parser.GetIntVal('T');
                            for (int i = Constants.X_AXIS; i <= Constants.E_AXIS; i++)
                                _motion.destination[i] = _parser.Seen(Constants.axisCodes[i]) ? (_parser.HasValue ? _parser.Value : 0) : _motion.currentPosition[i];
                            _gnode = new Gnode(_parser.CommandLetter, _parser.CodeNum, _motion.destination, (int)_motion.feedrate, T_val: _motion.activeTool, _parser.argsDictionary);
                            break;
                        default:
                            _gnode = new Gnode();
                            break;
                    }
                    break;

                case 'M':
                    switch (_parser.CodeNum)
                    {
                        case 104: //M104();
                            _gnode = new Gnode(_parser.CommandLetter, _parser.CodeNum, _motion.destination, (int)_motion.feedrate, T_val: _motion.activeTool, _parser.argsDictionary);
                            break;   // M104: Set hot end temperature
                        case 109: //M109();
                            _gnode = new Gnode(_parser.CommandLetter, _parser.CodeNum, _motion.destination, (int)_motion.feedrate, T_val: _motion.activeTool, _parser.argsDictionary);
                            break;    // M109: Wait for hotend temperature to reach target

                        case 106: //M106(); 
                            _gnode = new Gnode(_parser.CommandLetter, _parser.CodeNum, _motion.destination, (int)_motion.feedrate, T_val: _motion.activeTool, _parser.argsDictionary);
                            break;  // M106: Fan On

                        case 107: //M107(); 
                            _gnode = new Gnode(_parser.CommandLetter, _parser.CodeNum, _motion.destination, (int)_motion.feedrate, T_val: _motion.activeTool, _parser.argsDictionary);
                            break;  // M107: Fan Off

                        case 82: //M82();
                            axisRelativeModes[3] = false;
                            _motion.ErelativeMode = false;
                            _gnode = new Gnode();
                            break;      // M82: Set E axis normal mode (same as other axes)

                        case 83: //M83();
                            axisRelativeModes[3] = true;
                            _motion.ErelativeMode = true;
                            _gnode = new Gnode();
                            break;      // M83: Set E axis relative mode

                        //Linear Advance
                        case 900: //M900();
                            _gnode = new Gnode(_parser.CommandLetter, _parser.CodeNum, _motion.destination, (int)_motion.feedrate, T_val: _motion.activeTool, _parser.argsDictionary);
                            break;

                        default:
                            _gnode = new Gnode();
                            break;
                    }
                    break;

                case 'T': //T(_parser.codeNum); 
                    if (_parser.SeenVal('T'))
                        _motion.activeTool = _parser.GetIntVal('T');
                    _gnode = new Gnode();
                    break;

                default: _parser.ThrowUnknownCommandError(); break;
            }
            return _gnode;
        }

        private float MMM_TO_MMS(float MM_M) { return MM_M / (float)60.0; }
        private float MMM_TO_UMS(float MM_M) { return 1000 * MM_M / (float)60.0; }
        private float MMS_TO_MMM(float MM_S) { return MM_S * (float)60.0; }
        

#endregion
    }

}
