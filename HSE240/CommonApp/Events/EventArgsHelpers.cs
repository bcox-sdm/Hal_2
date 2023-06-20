using System;
using System.ComponentModel;
using System.ServiceModel.Channels;
using System.Text;
using Common.Events;
using log4net.Repository.Hierarchy;
using static Google.Protobuf.Reflection.SourceCodeInfo.Types;

namespace CommonApp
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
                    log.Error($"Unrecognized {s} in enumValue: {enumValue}");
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

    public sealed partial class HseEventArgs : BaseArgs
    {
        public HseEventArgs(ErrorSeverity Severity, uint ErrorCode, ModelNames Model, string Message) 
        { 
            this.Severity = Severity;
            this.ErrorCode = ErrorCode;
            this.Model = Model;
            this.Message = Message;
        }

        public override string Describe(string Preface = "") { return $"{Preface} ErrorEventArgs: {Model}-{ErrorCode}: {Message}"; }
    }

}
