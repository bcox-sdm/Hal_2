using System;

using Common.GatedEvents;

namespace Common.Events
{
    public class StringArgs : BaseArgs, IDescribe
    {
        public string s;

        public StringArgs(string _s) { s = _s; }

        public string Describe(string Preface = "") { return Preface + s; }
    }

    public class String2Args : BaseArgs, IDescribe
    {
        public string s;
        public string s2;

        public String2Args(string s, string s2) { this.s = s; this.s2 = s2; }

        public string Describe(string Preface = "") { return Preface + s + ", " + s2; }
    }

    public class BoolArgs : BaseArgs, IDescribe
    {
        public bool b;

        public BoolArgs(bool _b) { b = _b; }

        public string Describe(string Preface = "") { return Preface + b; }
    }

    public class NullArgs : BaseArgs, IDescribe
    {
        public string Describe(string Preface = "") { return Preface; }
    }

    public class IntArgs : BaseArgs, IDescribe
    {
        public int i;

        public IntArgs(int _i) { i = _i; }

        public string Describe(string Preface = "") { return Preface + i; }
    }

    public class SingleArgs : BaseArgs, IDescribe
    {
        public Single d;

        public SingleArgs(Single _d) { d = _d; }

        public string Describe(string Preface = "") { return Preface + d; }
    }

    public class DoubleArgs : BaseArgs, IDescribe
    {
        public double d;

        public DoubleArgs(double _d) { d = _d; }

        public string Describe(string Preface = "") { return Preface + d; }
    }

    public class IntDoubleArgs : BaseArgs, IDescribe
    {
        public int i;
        public double d;

        public IntDoubleArgs(int i, double d) { this.d = d; this.i = i; }

        public string Describe(string Preface = "") { return Preface + "d: " + d + ", i:" + i; }
    }

    public class BoolStringArgs : BaseArgs, IDescribe
    {
        public string s;
        public bool b;

        public BoolStringArgs(string s, bool b = false) { this.s = s; this.b = b; }

        public string Describe(string Preface = "") { return Preface + "s: " + s + ", b:" + b; }
    }

    public class EventUpdateArgs : BaseArgs, IDescribe
    {
        public DateTime TimeStamp;
        public string ModuleName;
        public string ActionDesc;
        public string EventDesc;

        public EventUpdateArgs(string ModuleName, string ActionDesc, String EventDesc = "") 
        {
            TimeStamp = DateTime.Now;
            this.ModuleName = ModuleName; 
            this.ActionDesc = ActionDesc;
            this.EventDesc = EventDesc;
        }

        public override string ToString()
        {
            return Describe();
        }

        public string Describe(string Preface = "") { return Preface + ModuleName + " " + EventDesc + " " + ActionDesc; }
    }

    public class EventArgsException : Exception
    {
        public ErrorEventArgs Args;

        public EventArgsException(ErrorEventArgs Args) : base()
        {
            this.Args = Args;
        }
    }
}
