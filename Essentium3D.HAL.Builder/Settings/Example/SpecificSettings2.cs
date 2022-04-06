namespace Essentium3D.HAL.Builder.Settings
{
    public class SpecificSettings2 : SpecificSettings1
    {
        public virtual double SpecificSetting2 { get; set; } = double.PositiveInfinity;

        public SpecificSettings2(string file) : base(file)
        {
            // Optional ctor
        }

        public SpecificSettings2() : base()
        {
            // Optional ctor
        }
    }
}
