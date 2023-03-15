using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Common;
using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public sealed partial class NullArgs : BaseMessage
    {
        partial void OnConstruction()
        {
            ArgsId = EventArgsIDs.NullArgsId;
        }

        public override string Describe(string Preface = "") { return Preface + typeof(NullArgs).Name; }
    }

    public sealed partial class DoubleArgs : BaseMessage
    {
        //partial void OnConstruction()
        //{
        //    ArgsId = EventArgsIDs.DoubleArgsId;
        //}

        public override string Describe(string Preface = "") { return Preface + D; }
    }
    public sealed partial class BoolArgs : BaseMessage
    {
        //partial void OnConstruction()
        //{
        //    ArgsId = EventArgsIDs.BoolArgsId;
        //}

        public override string Describe(string Preface = "") { return Preface + B; }
    }

    public sealed partial class IntArgs : BaseMessage
    {
        //partial void OnConstruction()
        //{
        //    ArgsId = EventArgsIDs.IntArgsId;
        //}

        public override string Describe(string Preface = "") { return Preface + I; }
    }

    public sealed partial class IntBoolArgs : BaseMessage
    {
        partial void OnConstruction()
        {
            ArgsId = EventArgsIDs.IntBoolArgsId;
        }

        public override string Describe(string Preface = "") { return $"{Preface} int: {I}, bool: {B}"; }
    }

    /// <summary>
    /// Set Digital output
    /// </summary>
    /// <param name="On"> True if to assert output, false otherwise</param>
    /// <param name="ChangeCompleted"> True if output change is completed, false for request to change</param>
    public sealed partial class DigitalOutArgs : BaseMessage
    {
        partial void OnConstruction()
        {
            ArgsId = EventArgsIDs.DigitalOutArgsId;
        }

        public override string Describe(string Preface = "") { return $"{Preface} On: {On}, Change: {ChangeCompleted}"; }
    }

    /// <summary>
    /// Set Analog output
    /// </summary>
    /// <param name="On"> Value to assign to analog output</param>
    /// <param name="ChangeCompleted"> True if output change is completed, false for request to change</param>
    public sealed partial class AnalogOutArgs : BaseMessage
    {
        partial void OnConstruction()
        {
            ArgsId = EventArgsIDs.AnalogOutArgsId;
        }

        public override string Describe(string Preface = "") { return $"{Preface} AnalogOutArgs: {D}, Change: {ChangeCompleted}"; }
    }

    public sealed partial class IntDoubleArgs : BaseMessage
    {
        partial void OnConstruction()
        {
            ArgsId = EventArgsIDs.IntDoubleArgsId;
        }

        public override string Describe(string Preface = "") { return $"{Preface} IntDoubleArgs, int: {I}, double: {D}"; }
    }

    public sealed partial class StringArgs : BaseMessage
    {
        partial void OnConstruction()
        {
            ArgsId = EventArgsIDs.StringArgsId;
        }

        public override string Describe(string Preface = "") { return $"{Preface} {S}"; }
    }

    public sealed partial class String2Args : BaseMessage
    {
        partial void OnConstruction()
        {
            ArgsId = EventArgsIDs.String2ArgsId;
        }

        public override string Describe(string Preface = "") { return $"{Preface} {S}, {S2}"; }
    }

}
