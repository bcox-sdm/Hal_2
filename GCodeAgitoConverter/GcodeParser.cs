#define USE_GCODE_SUBCODES //supported
//#define ENABLED_INCH_MODE_SUPPORT //supported
//#define ENABLED_TEMPERATURE_UNITS_SUPPORT //supported
//NO SUPPORT ULTIPANEL

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Essentium
{

    namespace Converter
    {
        using millis_t = UInt32;

        public class GcodeParser
        {   /**
             * GCode parser
             *
             *  - Parse a single gcode line for its letter, code, subcode, and parameters
             *  - FASTER_GCODE_PARSER:
             *    - Flags existing params (1 bit each)
             *    - Stores value offsets (1 byte each)
             *  - Provide accessors for parameters:
             *    - Parameter exists
             *    - Parameter has value
             *    - Parameter value in different units and types
             */

            private float _value;
            private bool _hasValue;

            private string _stringArg;  // ORIGINALY A POINTER change to string to pass filename
            public string StringArgs { get { return _stringArg; } }
            private char _commandLetter;
            public char CommandLetter { get { return _commandLetter; } }
            private int _codeNum;
            public int CodeNum { get { return _codeNum; } }

            public float Value { get { return HasValue ? _value : 0f; } }


            public int GetValueInt() { return (int)GetValueLong(); }
            public uint GetValueUint() { return (uint)GetValueLong(); }
            // Bool is true with no value or non-zero
            public bool GetValueBool() { return !HasValue || Convert.ToBoolean(GetValueByte()); }
            // Reduce to fewer bits
            public Int16 GetValueShort() { return (Int16)GetValueLong(); }
            public UInt16 GetValueUshort() { return (UInt16)GetValueLong(); }
            public sbyte GetValueByte() { return (sbyte)_CONSTRAIN(GetValueLong(), 0, 255); }
            // Code value as a long or ulong
            public Int64 GetValueLong() { return HasValue ? (Int64)_value : 0L; }
            public UInt64 GetValueUlong() { return HasValue ? (UInt64)_value : 0UL; }
            // Code value for use as time
            public millis_t GetValueMillis() { return GetValueUint(); }
            public millis_t GetValueMillisFromSeconds() { return (uint)(Value * 1000f); }


            private bool _volumetricEnabled;
            public bool VolumetricEnabled { get { return _volumetricEnabled; } set { _volumetricEnabled = value; } }


#if ENABLED_INCH_MODE_SUPPORT
            float linear_unit_factor, volumetric_unit_factor;
#endif

#if USE_GCODE_SUBCODES
            public int subCode;
#endif

#if ENABLED_TEMPERATURE_UNITS_SUPPORT
            TempUnit input_temp_units;
#endif

            private List<string> _commandArgs; // ORIGINALY A POINTER change to List of string to replace pointer based methods
            public Dictionary<char, Argvalue> argsDictionary;
            public struct Argvalue
            {
                public readonly bool has_value;
                public readonly float value;
                public Argvalue(bool has_number_val, float value_val)
                {
                    has_value = has_number_val;
                    value = value_val;
                }
            }

            /**
             * Clear all code-seen (and value pointers)
             * Since each param is set/cleared on seen codes,
             * this may be optimized by commenting out ZERO(param)
             */
            private void _reset()
            {
                _stringArg = null;                    // No whole line argument
                _commandLetter = '?';                 // No command letter
                _codeNum = 0;                          // No command code
#if USE_GCODE_SUBCODES
                subCode = 0;                        // No command sub-code
#endif
                argsDictionary = new Dictionary<char, Argvalue>();
            }

            public bool Seen(char c)
            {   /// Return true if char 'c' is seen in the arguments
                if (!argsDictionary.ContainsKey(c))
                    return false;
                _hasValue = argsDictionary[c].has_value;
                if (_hasValue)
                    _value = (argsDictionary[c].value);
                return true;
            }
            //public bool HasValue {get {return _has_value;} }
            public bool HasValue { get { return _hasValue; } }

            public bool SeenVal(char c)
            {
                /// Return true if the letter is seen in the arguments and has value
                return Seen(c) && HasValue;
            }

            public bool SeenAny()
            {
                /// return true if there is any argument
                return argsDictionary.Count > 0;
            }

            // Seen any axis parameter
            public bool SeenAxis()
            {   /// Return true if any of the axis is seen in the arguments X,Y,Z,E
                bool b = false;
                for (int i = Constants.X_AXIS; i <= Constants.E_AXIS; i++)
                {
                    string code = ((AxisEnum)i).ToString();
                    b |= argsDictionary.ContainsKey(code[0]);
                }

                return b;
            }

            // Seen any AgitoAxis parameter
            public bool SeenAgitoAxis()
            {   /// Return true if any of the axis is seen in the arguments X,Y,Z
                bool b = false;
                for (int i = Constants.X_AXIS; i <= Constants.Z_AXIS; i++)
                {
                    string code = ((AxisEnum)i).ToString();
                    b |= argsDictionary.ContainsKey(code[0]);
                }

                return b;
            }

#if ENABLED_INCH_MODE_SUPPORT

            void set_input_linear_units(LinearUnit units) {
              switch (units) {
                case LinearUnit.LINEARUNIT_INCH:
                  linear_unit_factor = 25.4f;
                  break;
                case LinearUnit.LINEARUNIT_MM:
                default:
                  linear_unit_factor = 1.0f;
                  break;
              }
              volumetric_unit_factor = (float)Math.Pow(linear_unit_factor, 3.0);
            }

            float axis_unit_factor(AxisEnum axis) {
              return ((int)axis >= Constants.E_AXIS && volumetric_enabled ? volumetric_unit_factor : linear_unit_factor);
            }

            float value_linear_units()               { return ValueFloat * linear_unit_factor; }
            float value_axis_units(AxisEnum axis)    { return ValueFloat * axis_unit_factor(axis); }
            float value_per_axis_unit(AxisEnum axis) { return ValueFloat / axis_unit_factor(axis); }

#else
            public float GetValueLinearUnits() { return Value; }
#pragma warning disable 169, 414
            public float GetValuePerAxisUnit(AxisEnum a) { return Value; }
            public float GetValueAxisUnits(AxisEnum axis) { return Value; }
#pragma warning restore 169, 414
#endif

#if ENABLED_TEMPERATURE_UNITS_SUPPORT

            void set_input_temp_units(TempUnit units) { input_temp_units = units; }

            float value_celsius() {
              float f = ValueFloat;
              switch (input_temp_units) {
                case TempUnit.TEMPUNIT_F:
                  return (f - 32.0f) * 0.5555555556f;
                case TempUnit.TEMPUNIT_K:
                  return f - 273.15f;
                case TempUnit.TEMPUNIT_C:
                default:
                  return f;
              }
            }

            float value_celsius_diff() {
              switch (input_temp_units) {
                case TempUnit.TEMPUNIT_F:
                  return ValueFloat * 0.5555555556f;
                case TempUnit.TEMPUNIT_C:
                case TempUnit.TEMPUNIT_K:
                default:
                  return ValueFloat;
              }
            }

#else // !TEMPERATURE_UNITS_SUPPORT
            public float GetValueCelsius() { return Value; }
            public float GetValueCelsiusDiff() { return Value; }
#endif // !TEMPERATURE_UNITS_SUPPORT

            public float GetValueFeedrate() { return GetValueLinearUnits(); }

            public void ThrowUnknownCommandError() { throw new Exception($"Unknown Command: {_commandLetter}{_codeNum}{(subCode > 0 ? subCode.ToString() : string.Empty)}"); }

            // Provide simple value accessors with default option
            public float GetFloatVal(char c, float dval = 0.0f) { return SeenVal(c) ? Value : dval; }
            public bool GetBoolVal(char c) { return SeenVal(c) ? GetValueBool() : Seen(c); }
            public sbyte GetByteVal(char c, sbyte dval = 0) { return SeenVal(c) ? GetValueByte() : dval; }
            public Int16 GetShortVal(char c, Int16 dval = 0) { return SeenVal(c) ? GetValueShort() : dval; }
            public Int32 GetIntVal(char c, Int32 dval = 0) { return SeenVal(c) ? GetValueInt() : dval; }
            public UInt16 GetUshortVal(char c, UInt16 dval = 0) { return SeenVal(c) ? GetValueUshort() : dval; }
            public Int64 GetLongVal(char c, Int64 dval = 0) { return SeenVal(c) ? GetValueLong() : dval; }
            public UInt64 GetUlongVal(char c, UInt64 dval = 0) { return SeenVal(c) ? GetValueUlong() : dval; }
            public float GetLinearVal(char c, float dval = 0.0f) { return SeenVal(c) ? GetValueLinearUnits() : dval; }
            public float GetCelsiusVal(char c, float dval = 0.0f) { return SeenVal(c) ? GetValueCelsius() : dval; }

            public void Parse(string GcodeLine)
            {

                _reset(); // No codes to report
                // Remove comments
                int start = GcodeLine.IndexOf(';', 0);
                if (start >= 0)
                    GcodeLine = GcodeLine.Remove(start);

                // Remove spaces at beginning and end
                GcodeLine.Trim();


                // Remove N[-0-9] if included in the command line  (Ignode Line (block) number in program)
                if (GcodeLine[0] == 'N' && _NUMERIC_SIGNED(GcodeLine[1]))
                {
                    int end = GcodeLine.IndexOf(" ");
                    GcodeLine = GcodeLine.Remove(0, end + 1);   // Remove N[-0-9], Remove space
                }

                GcodeLine = GcodeLine.Trim(); //Remove any remaining Space

                //Force to Uppercase
                GcodeLine = GcodeLine.ToUpper();

                // Split GcodeLine in Words
                //string[] words = GcodeLine.Split(' ');

                // Get the command letter, which must be G, M, or T
                int i = 0;
                //TODO Check Length
                char letter = GcodeLine[i++];

                // Bail if the letter is not G, M, or T
                switch (letter) { case 'G': case 'M': case 'T': break; default: throw new Exception($"Error in GcodeParser: '{letter}' command not supported"); }

                //skip all spaces
                while (GcodeLine[i] == ' ') i++;

                // Bail if there's no command code number
                if (!Char.IsDigit(GcodeLine[i])) throw new Exception($"Error in GcodeParser: Missing command code number");

                // Save the command letter at this point
                // A '?' signifies an unknown command
                _commandLetter = letter;

                // Get the code number - integer digits only
                _codeNum = 0;
                do
                {
                    _codeNum *= 10;
                    _codeNum += GcodeLine[i++] - '0';
                } while (char.IsDigit(GcodeLine[i]));

                // Allow for decimal point in command
#if USE_GCODE_SUBCODES
                if (GcodeLine[i] == '.')
                {
                    i++;
                    while (char.IsDigit(GcodeLine[i]))
                        subCode *= 10;
                    subCode += GcodeLine[i++] - '0';
                }
#endif

                // Skip all spaces to get to the first argument, or nul
                while (GcodeLine[i] == ' ') i++;

                // The command parameters (if any) start here, for sure!
                string commandArgsSection = GcodeLine.Substring(i);
                _commandArgs = new List<string>(commandArgsSection.Split(' '));
                _commandArgs.RemoveAll(item => string.IsNullOrEmpty(item)); //Remove all empty parameters

                // Only use string_arg for these M codes
                if (letter == 'M') switch (_codeNum) { case 23: case 28: case 30: case 117: case 928: _stringArg = commandArgsSection; return; default: break; }

                /**
                 * Find all parameters, set flags and pointers for fast parsing
                 *
                 * Most codes ignore 'string_arg', but those that want a string will get the right pointer.
                 * The following loop assigns the first "parameter" having no numeric value to 'string_arg'.
                 * This allows M0/M1 with expire time to work: "M0 S5 You Win!"
                 * For 'M118' you must use 'E1' and 'A1' rather than just 'E' or 'A'
                 */
                string[] string_args = new string[_commandArgs.Count];
                i = 0;
                string prevArg = "?";
                bool prevIsCode = false;
                foreach (string currentArg in _commandArgs)
                {
                    char code = currentArg[0];
                    if (char.IsLetter(code) && !_VALID_FLOAT(code))
                    {
                        if (currentArg.Length > 1) //is code with val
                        {
                            bool hasNum = float.TryParse(currentArg.Substring(1),
                                                          System.Globalization.NumberStyles.Float,
                                                          System.Globalization.CultureInfo.InvariantCulture,
                                                          out float value);
                            if (!hasNum)
                            {
                                string_args[i] = currentArg;
                            }
                            else
                            { _Set(code, value); }
                            prevIsCode = false;
                        }
                        else if (prevIsCode) { _Set(prevArg[0]); prevIsCode = true; }
                        else { prevIsCode = true; }; //If only letter mark for checking next section

                    }
                    else if (prevIsCode && _VALID_FLOAT(code))
                    {
                        bool hasNum = float.TryParse(currentArg,
                                                          System.Globalization.NumberStyles.Float,
                                                          System.Globalization.CultureInfo.InvariantCulture,
                                                          out float value);
                        if (!hasNum)
                        {
                            string_args[i] = currentArg;
                        }
                        else
                        { _Set(prevArg[0], value); }
                        prevIsCode = false;
                    }
                    else if (!prevIsCode)
                    {                     // Not A-Z?  keep as the string_arg
                        string_args[i] = currentArg;
                    }
                    prevArg = currentArg;
                    i++;
                }
                if (prevIsCode) { _Set(prevArg[0]); prevIsCode = false; };
                _stringArg = string.Join(" ", string_args);
            }

            private void _Set(char code)
            {
                argsDictionary.Add(code, new Argvalue(false, 0));
            }

            private void _Set(char code, float value)
            {
                argsDictionary.Add(code, new Argvalue(true, value));
            }

            private static bool _NUMERIC_SIGNED(char a) { return Char.IsDigit(a) || (a) == '-' || (a) == '+'; }
            private static bool _VALID_FLOAT(char a) { return char.IsDigit(a) || char.IsPunctuation(a) || a == '-' || a == '+'; }
            private static int _CONSTRAIN(long value, long min, long max) { return (value < min) ? (int)min : (value > max) ? (int)max : (int)value; }
        }
    }
}