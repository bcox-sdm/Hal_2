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
        public override string Describe(string Preface = "") { return Preface + typeof(NullArgs).Name; }
    }

    public sealed partial class DoubleArgs : BaseArgs
    {
        public override string Describe(string Preface = "") { return Preface + D; }
    }
    public sealed partial class BoolArgs : BaseArgs
    {
        public override string Describe(string Preface = "") { return Preface + B; }
    }

    public sealed partial class IntArgs : BaseArgs
    {
        public override string Describe(string Preface = "") { return Preface + I; }
    }

    public sealed partial class IntBoolArgs : BaseArgs
    {
        public override string Describe(string Preface = "") { return $"{Preface} int: {I}, bool: {B}"; }
    }

    public sealed partial class DigitalStateArgs : BaseArgs
    {
        public override string Describe(string Preface = "") { return Preface + State; }
    }



    /// <summary>
    /// Set Digital output
    /// </summary>
    /// <param name="On"> True if to assert output, false otherwise</param>
    /// <param name="ChangeCompleted"> True if output change is completed, false for request to change</param>
    public sealed partial class DigitalOutArgs : BaseArgs
    {
        public override string Describe(string Preface = "") { return $"{Preface} On: {On}, Change: {ChangeCompleted}"; }
    }

    /// <summary>
    /// Set Analog output
    /// </summary>
    /// <param name="On"> Value to assign to analog output</param>
    /// <param name="ChangeCompleted"> True if output change is completed, false for request to change</param>
    public sealed partial class AnalogOutArgs : BaseArgs
    {
        public override string Describe(string Preface = "") { return $"{Preface} AnalogOutArgs: {D}, Change: {ChangeCompleted}"; }
    }

    public sealed partial class IntDoubleArgs : BaseArgs
    {
        public override string Describe(string Preface = "") { return $"{Preface} IntDoubleArgs, int: {I}, double: {D}"; }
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
                    Logger.WriteError($"Unrecognized {s} in enumValue: {enumValue}");
                }
            }
            S2 = S2Build.ToString();
        }

        public override string Describe(string Preface = "") { return $"{Preface} Int2String2Args, int: {I}, {I2}, s: {S}, s2: {S2}"; }
    }

    public sealed partial class IntIntArgs : BaseArgs
    {
        public override string Describe(string Preface = "") { return $"{Preface} IntIntArgs, int: {I}, {I2}"; }
    }

    public sealed partial class StringArgs : BaseArgs
    {
        public override string Describe(string Preface = "") { return $"{Preface} {S}"; }
    }

    public sealed partial class String2Args : BaseArgs
    {
        public override string Describe(string Preface = "") { return $"{Preface} {S}, {S2}"; }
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

        public override string Describe(string Preface = "") { return $"{Preface}Axis: {AxisID}, Position: {Position}, IsPartCoordinates: {IsPartCoordinates}, Speed: {Speed}"; }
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

        public override string Describe(string Preface = "") { return $"{Preface} ErrorEventArgs: {Severity}, {Model}-{ErrorCode}: {Message}"; }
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
                    Logger.WriteError($"Unrecognized {s} in enumValue: {enumValue}");
                }
            }
            return Attributes.ToString();
        }
    }
}
