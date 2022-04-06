namespace Essentium3D.HAL.Builder.Settings
{
    /// <summary>
    /// Use self referencing generic to extend abstract base class values
    /// </summary>
    public class SpecificSettings1 : ExampleSettingsBase<SpecificSettings1>
    {
        public override int Value1 { get; set; } = 1;
        public override double Value2 { get; set; } = 2;
        public override string Value3 { get; set; } = "3";
        public override object Value4 { get; set; } = new { str = "4", value = 5 };
        public override int AbstractValue1 { get; set; } = 5;
        public override double AbstractValue2 { get; set; } = 4;
        public override string AbstractValue3 { get; set; } = "3";
        public override object AbstractValue4 { get; set; } = new { str = "2", value = 1 };
        public virtual double SpecificSetting1 {get; set;} = double.NaN;

        public SpecificSettings1(string file) : base(file)
        {
            // optional ctor
        }

        public SpecificSettings1()
        {
            // optional ctor
        }
    }
}
