using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Common;
using Common.Events;
using Common.GatedEvents;
using Google.Protobuf.WellKnownTypes;

namespace CommonApp
{
    public sealed partial class NullArgs : BaseMessage
    {
        public override string Describe(string Preface = "") { return Preface + typeof(NullArgs).Name; }
    }

    public sealed partial class DoubleArgs : BaseMessage
    {
        public override string Describe(string Preface = "") { return Preface + D; }
    }
    public sealed partial class BoolArgs : BaseMessage
    {
        public override string Describe(string Preface = "") { return Preface + B; }
    }

    public sealed partial class IntArgs : BaseMessage
    {
        public override string Describe(string Preface = "") { return Preface + I; }
    }

    public sealed partial class IntBoolArgs : BaseMessage
    {
        public override string Describe(string Preface = "") { return $"{Preface} int: {I}, bool: {B}"; }
    }

    /// <summary>
    /// Set Digital output
    /// </summary>
    /// <param name="On"> True if to assert output, false otherwise</param>
    /// <param name="ChangeCompleted"> True if output change is completed, false for request to change</param>
    public sealed partial class DigitalOutArgs : BaseMessage
    {
        public override string Describe(string Preface = "") { return $"{Preface} On: {On}, Change: {ChangeCompleted}"; }
    }

    /// <summary>
    /// Set Analog output
    /// </summary>
    /// <param name="On"> Value to assign to analog output</param>
    /// <param name="ChangeCompleted"> True if output change is completed, false for request to change</param>
    public sealed partial class AnalogOutArgs : BaseMessage
    {
        public override string Describe(string Preface = "") { return $"{Preface} AnalogOutArgs: {D}, Change: {ChangeCompleted}"; }
    }

    public sealed partial class IntDoubleArgs : BaseMessage
    {
        public override string Describe(string Preface = "") { return $"{Preface} IntDoubleArgs, int: {I}, double: {D}"; }
    }

    public sealed partial class Int2String2Args : BaseMessage
    {
        public Int2String2Args(System.Enum enumValue) 
        {
            S = enumValue.ToString();
            var field = enumValue.GetType().GetField(S);
            if (field != null)
            {
                if (Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
                {
                    S2 = attribute.Description;
                }
            }
        }

        public override string Describe(string Preface = "") { return $"{Preface} Int2String2Args, int: {I}, {I2}, s: {S}, s2: {S2}"; }
    }

    public sealed partial class IntIntArgs : BaseMessage
    {
        public override string Describe(string Preface = "") { return $"{Preface} IntIntArgs, int: {I}, {I2}"; }
    }

    public sealed partial class StringArgs : BaseMessage
    {
        public override string Describe(string Preface = "") { return $"{Preface} {S}"; }
    }

    public sealed partial class String2Args : BaseMessage
    {
        public override string Describe(string Preface = "") { return $"{Preface} {S}, {S2}"; }
    }

}
