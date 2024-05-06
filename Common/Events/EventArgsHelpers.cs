using Common.GatedEvents;
using System;
using System.ComponentModel;
using System.Text;
using System.Threading.Tasks;
using static Google.Protobuf.Reflection.SourceCodeInfo.Types;

namespace Common.Events
{
    public sealed partial class NullArgs : BaseArgs
    {
        public override string Describe() { return typeof(NullArgs).Name; }
    }

    public sealed partial class DoubleArgs : BaseArgs
    {
        public DoubleArgs(double d) : this()
        {
            D = d;
        }

        public override string Describe() { return D.ToString(); }
    }
    public sealed partial class BoolArgs : BaseArgs
    {
        public BoolArgs(bool b) : this()
        {
            B = b;
        }

       public override string Describe() { return B.ToString(); }
    }

    public sealed partial class IntArgs : BaseArgs
    {
        public IntArgs(int i) : this()
        {
            I = i;
        }

        public override string Describe() { return I.ToString(); }
    }

    public sealed partial class IntBoolArgs : BaseArgs
    {
        public IntBoolArgs(int i, bool b) : this()
        {
            I = i;
            B = b;
        }

        public override string Describe() { return $"I: {I}, {B}"; }
    }

    public sealed partial class DigitalStateArgs : BaseArgs
    {
        public DigitalStateArgs(bool asserted) : base()
        {
            State = asserted ? eDigitalState.True : eDigitalState.False;
        }

        public override string Describe() { return State.ToString(); }
    }



    /// <summary>
    /// Set Digital output
    /// </summary>
    /// <param name="On"> True if to assert output, false otherwise</param>
    /// <param name="ChangeCompleted"> True if output change is completed, false for request to change</param>
    public sealed partial class DigitalOutArgs : BaseArgs
    {
        public override string Describe() { return $"On: {On}, Change: {ChangeCompleted}"; }
    }

    /// <summary>
    /// Set Analog output
    /// </summary>
    /// <param name="On"> Value to assign to analog output</param>
    /// <param name="ChangeCompleted"> True if output change is completed, false for request to change</param>
    public sealed partial class AnalogOutArgs : BaseArgs
    {
        public override string Describe() { return $"AnalogOutArgs: {D}, Change: {ChangeCompleted}"; }
    }

    public sealed partial class IntDoubleArgs : BaseArgs
    {
        public IntDoubleArgs(int i, double d) : this()
        {
            I = i;
            D = d;
        }

        public override string Describe() { return $"I: {I}, D: {D}"; }
    }

    public sealed partial class Int2String2Args : BaseArgs
    {
        public Int2String2Args(System.Enum enumValue)
        {
            S = enumValue.ToString();
            string[] fields = S.Split(',');
            StringBuilder S2Build = new StringBuilder();
            foreach (string s in fields)
            {
                var field = enumValue.GetType().GetField(s.Trim());
                if (field != null)
                {
                    if (Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
                    {
                        if (S2Build.Length > 0)
                            S2Build.Append(", ");
                        S2Build.Append(attribute.Description);
                    }
                }
                else
                {
                    Logger.WriteError($"Unrecognized {s} in enumValue: {enumValue} for type {enumValue.GetType().Name}");
                }
            }
            S2 = S2Build.ToString();
        }

        public override string Describe() { return $"I: {I}, I2: {I2}, s: {S}, s2: {S2}"; }
    }

    public sealed partial class IntIntArgs : BaseArgs
    {
        public IntIntArgs(int i, int i2) : this()
        {
            I = i;
            I2 = i2;
        }

        public override string Describe() { return $"IntInt: {I}, {I2}"; }
    }

    public sealed partial class StringArgs : BaseArgs
    {
        public StringArgs(string s) : this()
        {
            S = s;
        }

        public override string Describe() { return S; }
    }

    public sealed partial class BoolStringArgs : BaseArgs
    {
        public BoolStringArgs(bool b, string s) : this()
        {
            B = b;
            S = s;
        }

        public override string Describe() { return $"B: {B}, S: {S}"; }
    }

    public sealed partial class String2Args : BaseArgs
    {
        public String2Args(string s, string s2) : this()
        {
            S = s;
            S2 = s2;
        }

        public override string Describe() { return $"s: {S}, s2: {S2}"; }
    }

    public sealed partial class MovementArgs : BaseArgs
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="_AxisID">Axis to move</param>
        /// <param name="_Position">Displacement of move or absolute position to move to (mm)</param>
        /// <param name="_Velocity"> Velocity of move, mm/sec.  0 will move at default velocity</param>
        /// <param name="_IsPartCoordinates">If used with StartMove event: True if position in part coordinates (use Toolhead.Offset[AxisID] to correct to absolute machine coordinates) 
        ///                                  If used with StartMoveRelative, not used.</param>
        public MovementArgs(AxisID _AxisID, double _Position, double _Velocity = 0, bool _IsPartCoordinates = false)
        {
            AxisID = _AxisID;
            Position = _Position;
            IsPartCoordinates = _IsPartCoordinates;
            Speed = _Velocity;
        }

        public override string Describe() { return $"Axis: {AxisID}, Position: {Position}, IsPartCoordinates: {IsPartCoordinates}, Speed: {Speed}"; }
    }

    public sealed partial class HseEventArgs : BaseArgs
    {
        public HseEventArgs(ErrorSeverity Severity, uint ErrorCode, ModelNames Model, string Message) 
        { 
            this.Severity = Severity;
            this.ErrorCode = ErrorCode;
            this.Model = Model;
            this.Message = Message;
        }

        public static TaskEventBase Task(IDescribe Sender, ErrorSeverity Severity, uint ErrorCode, ModelNames Model, string Message, TaskEventBase Task = null)
        {
            var Args = new HseEventArgs()
            {
                Severity = Severity,
                ErrorCode = ErrorCode,
                Model = Model,
                Message = Message
            };

            return new TaskEvent<HseEventArgs>()
            {
                Sender = Sender,
                Event = CommonEvents.HseEvent,
                Args = Args,
                TaskToRunWhenDone = Task
            };
        }

        public static TaskEventBase Task(IDescribe Sender, HseEventArgs Args, TaskEventBase Task = null)
        {
            return new TaskEvent<HseEventArgs>()
            {
                Sender = Sender,
                Event = CommonEvents.HseEvent,
                Args = Args,
                TaskToRunWhenDone = Task
            };
        }

        public override string Describe() { return $"HseEventArgs: {Severity}, {Model}-{ErrorCode}: {Message}"; }
    }

    public static class ModelNameConversions
    {
        public static ModelNames Canister(int canister)
        {
            ModelNames ThisCanister;
            switch (canister)
            {
                case 0:
                    ThisCanister = ModelNames.Canister0;
                    break;
                case 1:
                    ThisCanister = ModelNames.Canister1;
                    break;
                case 2:
                    ThisCanister = ModelNames.Canister2;
                    break;
                case 3:
                    ThisCanister = ModelNames.Canister3;
                    break;
                default:
                    throw new NotImplementedException("Canister number does not exist");
            }
            return ThisCanister;
        }

        public static ModelNames Toolhead(int toolhead)
        {
            ModelNames ThisToolhead;
            switch (toolhead)
            {
                case 0:
                    ThisToolhead = ModelNames.ToolHead0;
                    break;
                case 1:
                    ThisToolhead = ModelNames.ToolHead1;
                    break;
                default:
                    throw new NotImplementedException("Toolhead number does not exist");
            }
            return ThisToolhead;
        }

        public static ModelNames Controller(int i)
        {
            ModelNames Response = ModelNames.NoName;
            switch (i)
            {
                case 0:
                    Response = ModelNames.Controller0;
                    break;
                case 1:
                    Response = ModelNames.Controller1;
                    break;
            }
            return Response;
        }

        public static ModelNames CNC(string cncName)
        {
            ModelNames ModelName = ModelNames.NoName;
            switch (cncName)
            {
                case "X0":
                    ModelName = ModelNames.AxisX;
                    break;
                case "Y0":
                    ModelName = ModelNames.AxisY;
                    break;
                case "Z":
                    ModelName = ModelNames.AxisZ;
                    break;
                case "E0":
                    ModelName = ModelNames.Extruder;
                    break;
                case "H0":
                    ModelName = ModelNames.Heater0;
                    break;
                case "H1":
                    ModelName = ModelNames.Heater1;
                    break;
            }
            return ModelName;
        }
    }
    public static class AttributeHelpers
    {
        public static string GetAttributesForEnum(Enum enumValue)
        {
            string[] fields = enumValue.ToString().Split(',');
            StringBuilder Attributes = new StringBuilder();
            foreach (string s in fields)
            {
                var field = enumValue.GetType().GetField(s.Trim());
                if (field != null)
                {
                    if (Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
                    {
                        if (Attributes.Length > 0)
                            Attributes.Append(", ");
                        Attributes.Append(attribute.Description);
                    }
                }
                else
                {
                    Logger.WriteError($"Unrecognized {s} in enumValue: {enumValue} for type {enumValue.GetType().Name}");
                }
            }
            return Attributes.ToString();
        }
    }
}
