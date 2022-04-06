using Essentium3D.HAL.Builder.Models;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.HAL.Builder.Settings
{
    /// <summary>
    /// If you need a base class mark it as abstract. You can use a mix of default values and leave other values abstract. 
    /// Use virtual to allow overriding when appropriate. 
    /// </summary>
    public abstract class ExampleSettingsBase<T> : HseSerializableSettings<T> where T : class, ISerializableSettings, new()
    {
        public virtual int Value1 { get; set; } = 123;
        public virtual double Value2 { get; set; } = 1.23;
        public virtual string Value3 { get; set; } = "default value";
        public virtual object Value4 { get; set; } = new { str = "default value", value = 123, };
        public abstract int AbstractValue1 { get; set; }
        public abstract double AbstractValue2 { get; set; }
        public abstract string AbstractValue3 { get; set; }
        public abstract object AbstractValue4 { get; set; }

        public ExampleSettingsBase(string file) : base(file)
        {
            // optional ctor
        }

        public ExampleSettingsBase() : base()
        {
            // optional ctor
        }
    }
}
