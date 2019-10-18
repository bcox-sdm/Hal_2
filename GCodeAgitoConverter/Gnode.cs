using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium.Converter
{
    
    public class Gnode 
    {
        #region Constructors
        public int code;
        public int subcode;
        public char command;
        public float[] destination = new float[4];
        public Dictionary<char, GcodeParser.Argvalue> argsDictionary;
        public int Feedrate, activeTool;
        public string strArg;
        #endregion 


        public Gnode()
        {
            code = -1;
        }
        
        public Gnode(char command_val, int code_val, float[] destination_val, int F_val, int T_val, Dictionary<char,GcodeParser.Argvalue> argsDictionary_val, string str_val = "")
        {
            /// destination[0-2] is XYZ must be in absolute position
            /// destination[3] is Extruder must be in relative position
            command = command_val;
            code = code_val;
            destination = destination_val;
            Feedrate = F_val;
            activeTool = T_val;
            strArg = str_val;
            argsDictionary = argsDictionary_val;
        }

        
        public static GnodeFlags GetGnodeFlags(Gnode current, Gnode previous)
        {
            float _XDelta,  _YDelta, _ZDelta, _XYZPathDelta, _EDelta, _XYPathDelta, _EDeltaAbs;
            _XDelta = current.destination[Constants.X_AXIS] - previous.destination[Constants.X_AXIS];
            _YDelta = current.destination[Constants.Y_AXIS] - previous.destination[Constants.Y_AXIS];
            _ZDelta = current.destination[Constants.Z_AXIS] - previous.destination[Constants.Z_AXIS];
            _EDelta = current.destination[Constants.E_AXIS] - previous.destination[Constants.E_AXIS];

            _XYPathDelta = (float)Math.Sqrt(Math.Pow(_XDelta, 2) + Math.Pow(_YDelta, 2));
            _XYZPathDelta = (float)Math.Sqrt(Math.Pow(_XDelta, 2) + Math.Pow(_YDelta, 2) + Math.Pow(_ZDelta, 2));
            _EDeltaAbs = (float)Math.Abs(_EDelta);

            GnodeFlags gnodeFlags = new GnodeFlags
            {
                isPlaneMove = _XYPathDelta != 0 && _ZDelta == 0f,
                isOnlyEMove = _XYZPathDelta == 0 && _EDeltaAbs != 0,
                isOnlyZMove = _XYPathDelta == 0 && _ZDelta != 0f,
                isPrintMove = _XYPathDelta != 0 && _EDeltaAbs != 0,
                isNonPrintMove = _XYPathDelta != 0 && _EDeltaAbs == 0
            };
            gnodeFlags.ExtrusionRatio = gnodeFlags.isPrintMove ? _EDeltaAbs / _XYZPathDelta : 0;
            return gnodeFlags;
        }

        internal static GnodeFlags GetSingleGnodeFlags(Gnode currentGnode)
        {
            bool isG1G0 = (currentGnode.code == '1' || currentGnode.code == '0') && currentGnode.command == 'G';
            GnodeFlags gnodeFlags = new GnodeFlags
            {
                isPrintMove = isG1G0 && currentGnode.argsDictionary.ContainsKey('E') &&
                            (currentGnode.argsDictionary.ContainsKey('X') || currentGnode.argsDictionary.ContainsKey('Y')),
                isNonPrintMove = isG1G0 && (currentGnode.argsDictionary.ContainsKey('X') || currentGnode.argsDictionary.ContainsKey('Y')) &&
                                    !currentGnode.argsDictionary.ContainsKey('E'),
            };

            gnodeFlags.isPlaneMove = isG1G0 && gnodeFlags.isPrintMove || gnodeFlags.isNonPrintMove && !currentGnode.argsDictionary.ContainsKey('Z');
            gnodeFlags.isOnlyEMove = isG1G0 && (currentGnode.code == '1' || currentGnode.code == '0') && currentGnode.command == 'G'
                                     && currentGnode.argsDictionary.ContainsKey('E')
                                     && !currentGnode.argsDictionary.ContainsKey('X')
                                     && !currentGnode.argsDictionary.ContainsKey('Y')
                                     && !currentGnode.argsDictionary.ContainsKey('Z');
            gnodeFlags.isOnlyZMove = isG1G0 && currentGnode.argsDictionary.ContainsKey('Z')
                                     && !currentGnode.argsDictionary.ContainsKey('X')
                                     && !currentGnode.argsDictionary.ContainsKey('Y')
                                     && !currentGnode.argsDictionary.ContainsKey('E');
            if (gnodeFlags.isPrintMove)
            {
                gnodeFlags.ExtrusionRatio = (float)(Math.Abs(currentGnode.destination[Constants.E_AXIS]) /
                                                                 Math.Sqrt(Math.Pow(currentGnode.destination[Constants.X_AXIS], 2) +
                                                                  Math.Pow(currentGnode.destination[Constants.Y_AXIS], 2)));
            }
            else
            {
                gnodeFlags.ExtrusionRatio = 0;
            }

            return gnodeFlags;

        }

        public struct GnodeFlags
        {
            public bool isPrintMove;
            public bool isNonPrintMove;
            public bool isOnlyEMove;
            public bool isOnlyZMove;
            public bool isPlaneMove;
            public float ExtrusionRatio;
        }


    }
}
